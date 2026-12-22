using System.Globalization;
using System.Text;
using DevExpress.XtraEditors;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;
using EkipmanTakip.WinUI.Moduller;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Üst çubuktaki arama kutusundan veya Ctrl+K ile açılan hızlı arama penceresi. Ekranlar, ekipmanlar ve açık
/// arızalar tek yerden aranır; yukarı / aşağı ok ile seçilip Enter ile açılır.
/// </summary>
public class AramaPenceresi : XtraForm
{
    private const int AzamiSonuc = 9;
    private static readonly CompareInfo Karsilastirma = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

    private sealed record Sonuc(string Ikon, string Baslik, string Aciklama, string Tur, EkranIstegi Istek);

    private readonly IReadOnlyList<MenuOgesi> _ekranlar;
    private readonly List<Sonuc> _kaynak = new();
    private List<Sonuc> _bulunan = new();
    private int _secili;
    private bool _kapaniyor;

    private readonly TextEdit txtAra = new() { Name = "txtHizliArama", Dock = DockStyle.Top };
    private readonly HtmlKutu sonuclar = new() { Name = "aramaSonuclari", Dock = DockStyle.Fill };

    /// <summary>Kullanıcının seçtiği sonuç; vazgeçildiyse null.</summary>
    public EkranIstegi? Secim { get; private set; }

    /// <param name="ekranlar">Kullanıcının yetkisi olan ekranlar.</param>
    public AramaPenceresi(IReadOnlyList<MenuOgesi> ekranlar)
    {
        _ekranlar = ekranlar;
        var r = Renkler.Simdiki;
        Text = "Ara";
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        KeyPreview = true;
        StartPosition = FormStartPosition.Manual;
        Size = new Size(TemaYoneticisi.Px(620), TemaYoneticisi.Px(520));
        Padding = new Padding(TemaYoneticisi.Px(14));
        Appearance.BackColor = r.Kart;
        Appearance.Options.UseBackColor = true;

        txtAra.Properties.NullValuePrompt = "Ekipman, arıza veya ekran ara";
        txtAra.Properties.Appearance.Font = new Font(Renkler.YaziTipi, TemaYoneticisi.Yazi(13f));
        txtAra.Properties.ContextImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Ara);
        txtAra.Properties.ContextImageOptions.SvgImageSize = new Size(TemaYoneticisi.Px(18), TemaYoneticisi.Px(18));
        txtAra.EditValueChanged += (_, _) => Ara();
        sonuclar.Zemin = r.Kart;
        sonuclar.Tiklandi += (_, kimlik) =>
        {
            if (int.TryParse(kimlik.Replace("sonuc", ""), out int sira))
                Sec(sira);
        };
        Controls.Add(sonuclar);
        Controls.Add(txtAra);
        KeyDown += TusBasildi;
        Deactivate += (_, _) => Kapat();

        foreach (var e in ekranlar)
            _kaynak.Add(new Sonuc(e.Ikon, e.Baslik, string.IsNullOrEmpty(e.Grup) ? "Ana ekran" : e.Grup, "Ekran", new EkranIstegi(e.Kimlik)));
        Ara();
    }

    protected override async void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        txtAra.Focus();
        try
        {
            bool Gorebilir(string kimlik) => _ekranlar.Any(o => o.Kimlik == kimlik);
            var yeniler = new List<Sonuc>();
            if (Gorebilir(Ekranlar.Arizalar))
            {
                foreach (var a in await new ArizaServisi().DetayliListeleAsync(sadeceAciklar: true))
                    yeniler.Add(new Sonuc(Ikonlar.Ariza, a.Baslik, $"{a.Ekipman.Kod} · {a.Ekipman.Ad}", a.Durum.GorunenAd(),
                                          new EkranIstegi(Ekranlar.Arizalar, new EkranHedefi(KayitId: a.Id))));
            }
            if (Gorebilir(Ekranlar.Ekipmanlar))
            {
                foreach (var x in await new EkipmanServisi().DetayliListeleAsync())
                    yeniler.Add(new Sonuc(Ikonlar.Ekipman, $"{x.Kod}  {x.Ad}", $"{x.Lokasyon.Ad} · {x.Marka} {x.Model}", x.Durum.GorunenAd(),
                                          new EkranIstegi(Ekranlar.Ekipmanlar, new EkranHedefi(KayitId: x.Id))));
            }
            if (IsDisposed)
                return;
            _kaynak.AddRange(yeniler);
            Ara();
        }
        catch (Exception ex)
        {
            // Kayıtlar okunamazsa arama sadece ekranlar arasında çalışır.
            HataYoneticisi.Logla(ex);
        }
    }

    private void Ara()
    {
        // Yazılan her kelime sonuçta geçmelidir (büyük / küçük harf ve ı/i farkına bakılmaz).
        var kelimeler = txtAra.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        _bulunan = _kaynak
            .Where(s => kelimeler.All(k => Iceriyor(s.Baslik, k) || Iceriyor(s.Aciklama, k)))
            .Take(AzamiSonuc)
            .ToList();
        _secili = 0;
        Ciz();
    }

    private static bool Iceriyor(string metin, string aranan)
        => Karsilastirma.IndexOf(metin, aranan, CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;

    private void Ciz()
    {
        var r = Renkler.Simdiki;
        var html = new StringBuilder("<div class='kok'>");
        for (int i = 0; i < _bulunan.Count; i++)
        {
            var s = _bulunan[i];
            html.Append($"<div class='satir {(i == _secili ? "sec" : "")}' id='sonuc{i}'>{sonuclar.Ikon(s.Ikon, i == _secili ? r.VurguKoyu : r.MenuYazi)}" +
                        $"<div class='yazi'><div class='k'>{HtmlKutu.Metin(s.Baslik)}</div><div class='alt'>{HtmlKutu.Metin(s.Aciklama)}</div></div>" +
                        $"<div class='bos'></div><div class='alt'>{HtmlKutu.Metin(s.Tur)}</div></div>");
        }
        if (_bulunan.Count == 0)
            html.Append("<div class='yok'>Sonuç bulunamadı.</div>");
        html.Append("</div>");
        sonuclar.Yaz(html.ToString(), """
            .kok{padding-top:10px;}
            .satir{display:flex;align-items:center;height:46px;padding:0px 12px;border-radius:10px;}
            .satir:hover{background-color:~Uzerinde;}
            .sec{background-color:~VurguZemin;}
            .yazi{margin-left:14px;}
            .alt{color:~Soluk;font-size:12px;}
            .yok{color:~Soluk;padding:20px 12px;}
            """);
    }

    private void TusBasildi(object? sender, KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Escape:
                Kapat();
                break;
            case Keys.Enter:
                Sec(_secili);
                break;
            case Keys.Down or Keys.Up when _bulunan.Count > 0:
                _secili = (_secili + (e.KeyCode == Keys.Down ? 1 : _bulunan.Count - 1)) % _bulunan.Count;
                Ciz();
                break;
            default:
                return;
        }
        e.Handled = e.SuppressKeyPress = true;
    }

    private void Sec(int sira)
    {
        if (sira < 0 || sira >= _bulunan.Count)
            return;
        Secim = _bulunan[sira].Istek;
        Kapat();
    }

    private void Kapat()
    {
        if (_kapaniyor)
            return;
        _kapaniyor = true;
        DialogResult = Secim == null ? DialogResult.Cancel : DialogResult.OK;
        Close();
    }
}
