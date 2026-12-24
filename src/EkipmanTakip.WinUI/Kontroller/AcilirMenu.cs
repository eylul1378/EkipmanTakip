using System.Text;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Programın açılır menüsü: kullanıcı kartı ve "Dışa aktar" gibi düğmeler kullanır. Diğer kartlarla aynı görünmesi için
/// DevExpress'in HTML/CSS ile çizilen açılır penceresiyle (HtmlContentPopup) yapılmıştır. Dışarı tıklanınca kapanır.
/// </summary>
public sealed class AcilirMenu
{
    /// <summary>Kartın çevresinde gölge için bırakılan pay ve satır ölçüleri (normal yazı boyutuna göre).</summary>
    private const int GolgePayi = 14, SatirYuksekligi = 40, AyracYuksekligi = 13, IcBosluk = 7;

    private const string Stil = """
        .dis{padding:14px;font-family:'~YaziTipi';font-size:13px;color:~Yazi;}
        .kart{display:flex;flex-direction:column;padding:6px;border:1px solid ~Kenar;border-radius:14px;background-color:~Kart;box-shadow:0px 4px 12px rgba(30,20,70,0.22);}
        .o{display:flex;align-items:center;height:40px;padding:0px 12px;border-radius:9px;color:~MenuYazi;font-family:'~KalinTip';}
        .t:hover{background-color:~Uzerinde;}
        .kirmizi{color:~KirmiziYazi;}
        .kirmizi:hover{background-color:~KirmiziZemin;}
        .pasif{opacity:0.45;}
        .i{width:18px;height:18px;}
        .ad{margin-left:12px;}
        .cz{height:1px;margin:6px 8px;background-color:~Ayrac;}
        .sec{display:flex;align-items:center;height:34px;margin:0px 8px 6px 8px;padding:3px;border-radius:10px;background-color:~Zemin;}
        .b{display:flex;align-items:center;justify-content:center;flex-grow:1;height:28px;padding:0px 8px;border-radius:8px;color:~MenuYazi;}
        .b:hover{background-color:~Plan;}
        .bs{background-color:~Vurgu;color:~VurguYazi;font-family:'~KalinTip';}
        .bs:hover{background-color:~Vurgu;}
        """;

    // Menü açıkken aynı düğmeye basılınca menü önce kapanır; bu tıklama onu hemen yeniden açmasın.
    private static Control? _sonSahip;
    private static long _sonKapanma;

    private readonly StringBuilder _html = new();
    private readonly SvgImageCollection _resimler = new();
    private readonly List<Action> _islemler = new();
    private int _yukseklik = 2 * IcBosluk;

    /// <summary>Menüye tıklanabilir bir satır ekler.</summary>
    public AcilirMenu Ekle(string ad, string? ikon, Action islem, bool etkin = true, bool kirmizi = false)
    {
        var r = Renkler.Simdiki;
        string kimlik = etkin ? $" id='oge{_islemler.Count}'" : "";
        string sinif = !etkin ? "o pasif" : kirmizi ? "o kirmizi" : "o t";
        _html.Append($"<div class='{sinif}'{kimlik}>{Resim(ikon, kirmizi ? r.KirmiziYazi : r.MenuYazi)}<div class='ad'>{HtmlKutu.Metin(ad)}</div></div>");
        if (etkin)
            _islemler.Add(islem);
        _yukseklik += SatirYuksekligi;
        return this;
    }

    /// <summary>Yan yana duran, biri seçili seçenekler ekler (ör. yazı boyutu).</summary>
    public AcilirMenu SecenekEkle(string baslik, string ikon, IEnumerable<string> adlar, int secili, Action<int> sec)
    {
        _html.Append($"<div class='o'>{Resim(ikon, Renkler.Simdiki.MenuYazi)}<div class='ad'>{HtmlKutu.Metin(baslik)}</div></div><div class='sec'>");
        int sira = 0;
        foreach (string ad in adlar)
        {
            int bu = sira++;
            _html.Append($"<div class='b{(bu == secili ? " bs" : "")}' id='oge{_islemler.Count}'>{HtmlKutu.Metin(ad)}</div>");
            _islemler.Add(() => sec(bu));
        }
        _html.Append("</div>");
        _yukseklik += 2 * SatirYuksekligi;
        return this;
    }

    public AcilirMenu AyracEkle()
    {
        _html.Append("<div class='cz'></div>");
        _yukseklik += AyracYuksekligi;
        return this;
    }

    /// <summary>Menüyü gösterir.</summary>
    /// <param name="sahip">Menüyü açan kontrol.</param>
    /// <param name="dugme">Tıklanan düğmenin kontrol içindeki yeri; menü bunun altında (sığmazsa üstünde) açılır.</param>
    /// <param name="genislik">Menünün genişliği (normal yazı boyutuna göre).</param>
    /// <param name="sagaHizala">true ise menünün sağ kenarı düğmenin sağ kenarına denk gelir.</param>
    public void Goster(Control sahip, Rectangle dugme, int genislik, bool sagaHizala = false)
    {
        if (_sonSahip == sahip && Environment.TickCount64 - _sonKapanma < 250)
            return;

        var pencere = new HtmlContentPopup { HtmlImages = _resimler, HideOnElementClick = DefaultBoolean.False };
        pencere.HtmlTemplate.Styles = Renkler.Uygula(Stil);
        pencere.HtmlTemplate.Template = $"<div class='dis'><div class='kart'>{_html}</div></div>";
        pencere.ElementMouseClick += (_, e) =>
        {
            if (HtmlKutu.TiklananKimlik(e.Element) is not { } kimlik || !kimlik.StartsWith("oge") || !int.TryParse(kimlik[3..], out int sira))
                return;
            pencere.Hide();
            sahip.BeginInvoke(_islemler[sira]);
        };
        pencere.Hidden += (_, _) =>
        {
            _sonSahip = sahip;
            _sonKapanma = Environment.TickCount64;
        };
        sahip.Disposed += (_, _) => pencere.Dispose();

        int pay = TemaYoneticisi.Px(GolgePayi);
        var boyut = new Size(TemaYoneticisi.Px(genislik), TemaYoneticisi.Px(_yukseklik));
        var hedef = sahip.RectangleToScreen(dugme);
        var ekran = Screen.FromControl(sahip).WorkingArea;
        int x = sagaHizala ? hedef.Right - boyut.Width : hedef.Left;
        int y = hedef.Bottom + TemaYoneticisi.Px(6);
        if (y + boyut.Height > ekran.Bottom)
            y = hedef.Top - TemaYoneticisi.Px(6) - boyut.Height;
        x = Math.Clamp(x, ekran.Left, Math.Max(ekran.Left, ekran.Right - boyut.Width));
        pencere.Show(sahip, new Rectangle(x - pay, y - pay, boyut.Width + 2 * pay, boyut.Height + 2 * pay));
    }

    private string Resim(string? ikon, Color renk)
    {
        if (ikon == null)
            return "";
        string ad = ikon + Renkler.Metin(renk)[1..];
        if (!_resimler.ContainsKey(ad))
            _resimler.Add(ad, Ikonlar.Getir(ikon, renk));
        return $"<img src='{ad}' class='i'>";
    }
}
