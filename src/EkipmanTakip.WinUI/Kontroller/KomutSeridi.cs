using System.ComponentModel;
using DevExpress.Utils.Html;
using DevExpress.Utils.Menu;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Kontroller;

/// <summary>
/// Komutları (bkz. <see cref="Komut"/>) düğme olarak çizen şerit. Tablo kartının üstünde kullanılır:
/// solda seçili kaydın bilgisi, sağda o kayda ait işlemler (Düzenle, Teknisyen ata, Çözüldü...).
/// </summary>
[ToolboxItem(false)]
public class KomutSeridi : HtmlKutu
{
    private readonly List<Komut> _komutlar = new();
    private string _bilgi = string.Empty;
    private bool _bekliyor;

    public KomutSeridi()
    {
        Dock = DockStyle.Top;
        Height = TemaYoneticisi.Px(54);
        Zemin = Renkler.Simdiki.Kart;
        AutoScroll = false;
    }

    protected IReadOnlyList<Komut> Komutlar => _komutlar;

    /// <summary>Soldaki yazı (ör. "154 kayıt").</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Bilgi
    {
        get => _bilgi;
        set
        {
            _bilgi = value;
            Yenile();
        }
    }

    public Komut Ekle(Komut komut, int sira = -1)
    {
        _komutlar.Insert(sira < 0 ? _komutlar.Count : sira, komut);
        komut.Degisti += (_, _) => Yenile();
        Yenile();
        return komut;
    }

    /// <summary>Art arda gelen değişiklikler tek çizimde toplanır (seçim değişince birkaç düğme birden açılıp kapanır).</summary>
    protected void Yenile()
    {
        if (!IsHandleCreated)
            return;
        if (_bekliyor)
            return;
        _bekliyor = true;
        BeginInvoke(() =>
        {
            _bekliyor = false;
            if (!IsDisposed)
                Ciz();
        });
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        Ciz();
    }

    protected virtual void Ciz() => Yaz(
        $"<div class='kok s tam'><div class='serit'><div class='sn'>{Metin(_bilgi)}</div><div class='bos'></div>{Dugmeler()}</div></div>",
        ".tam{height:100%;} .serit{display:flex;align-items:center;flex-grow:1;height:52px;padding:0px 14px 0px 18px;border-bottom:1px solid ~Ayrac;}");

    /// <summary>Görünür komutların düğmeleri.</summary>
    protected string Dugmeler()
    {
        var html = new System.Text.StringBuilder();
        for (int i = 0; i < _komutlar.Count; i++)
        {
            var k = _komutlar[i];
            if (!k.Gorunur)
                continue;
            bool birincil = k.Tur == KomutTuru.Birincil, simge = k.Tur == KomutTuru.Simge;
            var renk = DugmeRengi(birincil, k.Secili);
            string sinif = "bt" + (birincil ? " btm" : "") + (simge ? " bti" : "") + (k.Secili ? " bts" : "") + (k.Etkin ? "" : " pasif");
            string ikon = k.Ikon == null ? "" : Ikon(k.Ikon, renk);
            string ad = simge ? "" : $"<div class='{(k.Ikon == null ? "" : "ia")}'>{Metin(k.Ad)}</div>";
            string ok = k.AltKomutlar.Count > 0 ? $"<div class='ia'>{Ikon(Ikonlar.Asagi, renk, "ik")}</div>" : "";
            html.Append($"<div class='{sinif}' id='komut{i}' title='{Metin(k.Ad)}'>{ikon}{ad}{ok}</div>");
        }
        return html.ToString();
    }

    /// <summary>Düğmenin simge rengi; renkli zemin üzerindeki şeritler bunu değiştirir.</summary>
    protected virtual Color DugmeRengi(bool birincil, bool secili)
        => birincil ? Renkler.Simdiki.VurguYazi : secili ? Renkler.Simdiki.VurguKoyu : Renkler.Simdiki.MenuYazi;

    protected override async void OnTiklandi(string kimlik)
    {
        base.OnTiklandi(kimlik);
        if (!kimlik.StartsWith("komut") || !int.TryParse(kimlik[5..], out int sira) || sira >= _komutlar.Count)
            return;
        var komut = _komutlar[sira];
        if (!komut.Etkin)
            return;
        if (komut.AltKomutlar.Count > 0)
        {
            MenuGoster(komut);
            return;
        }
        await CalistirAsync(komut);
    }

    private async Task CalistirAsync(Komut komut)
    {
        try
        {
            await komut.Islem();
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private void MenuGoster(Komut komut)
    {
        var menu = new DXPopupMenu();
        foreach (var alt in komut.AltKomutlar)
        {
            var oge = new DXMenuItem(alt.Ad) { Enabled = alt.Etkin };
            if (alt.Ikon != null)
                oge.ImageOptions.SvgImage = Ikonlar.Getir(alt.Ikon);
            oge.Click += async (_, _) => await CalistirAsync(alt);
            menu.Items.Add(oge);
        }
        MenuManagerHelper.ShowMenu(menu, LookAndFeel, null, this, PointToClient(MousePosition));
    }
}
