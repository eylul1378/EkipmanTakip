using System.Text;
using DevExpress.Utils.Svg;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Programın simge takımı. Bütün simgeler aynı çizgi kalınlığında, tek renkli SVG çizimleridir; renkleri
/// temadan gelir. DevExpress'in SvgImage sınıfıyla oluşturulur ve bir kez üretilip saklanır.
/// </summary>
internal static class Ikonlar
{
    public const string AnaSayfa = "AnaSayfa";
    public const string Ekipman = "Ekipman";
    public const string Kategori = "Kategori";
    public const string Lokasyon = "Lokasyon";
    public const string Ariza = "Ariza";
    public const string BakimPlani = "BakimPlani";
    public const string BakimKaydi = "BakimKaydi";
    public const string Risk = "Risk";
    public const string YapayZeka = "YapayZeka";
    public const string Rapor = "Rapor";
    public const string Kullanici = "Kullanici";
    public const string Kilit = "Kilit";
    public const string Cikis = "Cikis";
    public const string Ekle = "Ekle";
    public const string Duzenle = "Duzenle";
    public const string Sil = "Sil";
    public const string Yenile = "Yenile";
    public const string Excel = "Excel";
    public const string Pdf = "Pdf";
    public const string TeknisyenAta = "TeknisyenAta";
    public const string ParcaBekleniyor = "ParcaBekleniyor";
    public const string Cozuldu = "Cozuldu";
    public const string Iptal = "Iptal";
    public const string Liste = "Liste";
    public const string Pano = "Pano";
    public const string Yazdir = "Yazdir";
    public const string KoyuTema = "KoyuTema";
    public const string AcikTema = "AcikTema";
    public const string YaziBoyutu = "YaziBoyutu";
    public const string Veritabani = "Veritabani";
    public const string Asistan = "Asistan";
    public const string Hesapla = "Hesapla";
    public const string Ara = "Ara";
    public const string Indir = "Indir";
    public const string Tamir = "Tamir";
    public const string Sag = "Sag";
    public const string Asagi = "Asagi";
    public const string Kucult = "Kucult";
    public const string Buyut = "Buyut";
    public const string Kapat = "Kapat";
    public const string Menu = "Menu";
    public const string Takvim = BakimPlani;
    public const string Saat = ParcaBekleniyor;

    /// <summary>Simge adı → 24×24'lük alandaki SVG çizimi.</summary>
    private static readonly Dictionary<string, string> Cizimler = new()
    {
        [AnaSayfa] = "<path d='M3 11l9-8 9 8v9a1 1 0 0 1-1 1h-5v-7H9v7H4a1 1 0 0 1-1-1z'/>",
        [Ekipman] = "<path d='M12 3l8 4.5v9L12 21l-8-4.5v-9z'/><path d='M4 7.5l8 4.5 8-4.5M12 12v9'/>",
        [Kategori] = "<path d='M3 12V4a1 1 0 0 1 1-1h8l9 9-9 9z'/><circle cx='8' cy='8' r='1.3'/>",
        [Lokasyon] = "<path d='M12 21s7-6.2 7-11.5A7 7 0 0 0 5 9.5C5 14.8 12 21 12 21z'/><circle cx='12' cy='9.5' r='2.5'/>",
        [Ariza] = "<path d='M12 4L2.5 20h19z'/><path d='M12 10v4.5M12 17.2v.3'/>",
        [BakimPlani] = "<rect x='3.5' y='5' width='17' height='15.5' rx='2'/><path d='M3.5 10h17M8 3v4M16 3v4'/>",
        [BakimKaydi] = "<rect x='4' y='4' width='16' height='17' rx='2'/><path d='M8.5 13l2.5 2.5 4.5-5M9 2.8h6v3H9z'/>",
        [Risk] = "<path d='M4 18a9 9 0 1 1 16 0'/><path d='M12 14l4-5'/><circle cx='12' cy='14' r='1.5'/>",
        [YapayZeka] = "<path d='M12 3l1.9 5.6L19.5 10.5l-5.6 1.9L12 18l-1.9-5.6L4.5 10.5l5.6-1.9z'/><path d='M19 16v5M16.5 18.5h5'/>",
        [Rapor] = "<path d='M6 3h8l5 5v13H6z'/><path d='M14 3v5h5M9 17v-3M12.5 17v-6M16 17v-2'/>",
        [Kullanici] = "<circle cx='12' cy='8' r='4'/><path d='M4 21c.8-4.5 4-6.5 8-6.5s7.2 2 8 6.5'/>",
        [Kilit] = "<rect x='5' y='11' width='14' height='10' rx='2'/><path d='M8 11V7.5a4 4 0 0 1 8 0V11M12 15v2'/>",
        [Cikis] = "<path d='M9 4H5a1 1 0 0 0-1 1v14a1 1 0 0 0 1 1h4'/><path d='M15 8l4 4-4 4M19 12H9'/>",
        [Ekle] = "<path d='M12 5v14M5 12h14'/>",
        [Duzenle] = "<path d='M4 20l1-4.5L16 4.5 19.5 8 8.5 19z'/>",
        [Sil] = "<path d='M4 7h16M9 7V4h6v3M6 7l1 13h10l1-13M10 11v5M14 11v5'/>",
        [Yenile] = "<path d='M20 11a8 8 0 1 0-2 6.3'/><path d='M20 5v6h-6'/>",
        [Excel] = "<rect x='3.5' y='4' width='17' height='16' rx='2'/><path d='M3.5 9.5h17M3.5 15h17M9.5 9.5V20'/>",
        [Pdf] = "<path d='M6 3h8l5 5v13H6z'/><path d='M14 3v5h5M12.5 11v6M10 14.8l2.5 2.5 2.5-2.5'/>",
        [TeknisyenAta] = "<circle cx='10' cy='8' r='4'/><path d='M3 21c.7-4.5 3.5-6.5 7-6.5 1.5 0 2.8.3 3.9 1'/><path d='M18 14v6M15 17h6'/>",
        [ParcaBekleniyor] = "<circle cx='12' cy='12' r='8.5'/><path d='M12 7v5l3.5 2'/>",
        [Cozuldu] = "<circle cx='12' cy='12' r='8.5'/><path d='M8 12.3l2.8 2.7L16 9.5'/>",
        [Iptal] = "<circle cx='12' cy='12' r='8.5'/><path d='M9 9l6 6M15 9l-6 6'/>",
        [Liste] = "<path d='M8 6h12M8 12h12M8 18h12M4 6h.2M4 12h.2M4 18h.2'/>",
        [Pano] = "<rect x='3.5' y='4' width='5' height='16' rx='1.3'/><rect x='10' y='4' width='5' height='11' rx='1.3'/><rect x='16.5' y='4' width='4' height='8' rx='1.3'/>",
        [Yazdir] = "<path d='M7 9V4h10v5M7 17H4.5a1 1 0 0 1-1-1v-6a1 1 0 0 1 1-1h15a1 1 0 0 1 1 1v6a1 1 0 0 1-1 1H17'/><path d='M7 14h10v6H7z'/>",
        [KoyuTema] = "<path d='M20 14.5A8.5 8.5 0 1 1 9.5 4a7 7 0 0 0 10.5 10.5z'/>",
        [AcikTema] = "<circle cx='12' cy='12' r='4'/><path d='M12 2.5v2.5M12 19v2.5M2.5 12H5M19 12h2.5M5.3 5.3L7 7M17 17l1.7 1.7M18.7 5.3L17 7M7 17l-1.7 1.7'/>",
        [YaziBoyutu] = "<path d='M3 18L8 6l5 12M4.7 14h6.6'/><path d='M14.5 18l3-7.5 3 7.5M15.5 15.5h4'/>",
        [Veritabani] = "<path d='M5 6c0-1.7 3.1-3 7-3s7 1.3 7 3-3.1 3-7 3-7-1.3-7-3z'/><path d='M5 6v12c0 1.7 3.1 3 7 3s7-1.3 7-3V6M5 12c0 1.7 3.1 3 7 3s7-1.3 7-3'/>",
        [Asistan] = "<path d='M4 5h16v11H10l-5 4v-4H4z'/>",
        [Hesapla] = "<rect x='5' y='3' width='14' height='18' rx='2'/><path d='M8.5 7h7M8.5 12h.2M12 12h.2M15.5 12h.2M8.5 16.5h.2M12 16.5h.2M15.5 16.5h.2'/>",
        [Ara] = "<circle cx='10.5' cy='10.5' r='6.5'/><path d='M15.5 15.5L21 21'/>",
        [Indir] = "<path d='M12 4v11M7 11l5 5 5-5M5 20h14'/>",
        [Tamir] = "<path d='M20 7.5a5 5 0 0 1-6.7 4.7L6.5 19a2 2 0 0 1-2.8-2.8l6.8-6.8A5 5 0 0 1 16.5 3l-3 3 .6 2.6 2.6.6z'/>",
        [Sag] = "<path d='M9 5l7 7-7 7'/>",
        [Asagi] = "<path d='M6 9l6 6 6-6'/>",
        [Kucult] = "<path d='M6 12h12'/>",
        [Buyut] = "<rect x='6.5' y='6.5' width='11' height='11' rx='1'/>",
        [Menu] = "<rect x='3.5' y='4.5' width='17' height='15' rx='2.5'/><path d='M9.5 4.5v15'/><path d='M16 9.5L13.5 12l2.5 2.5'/>",
        [Kapat] = "<path d='M6.5 6.5l11 11M17.5 6.5l-11 11'/>",
    };

    private static readonly Dictionary<(string, Color), SvgImage> Onbellek = new();
    private static SvgImage? _logo;

    /// <summary>Programın kendi logosu (Kaynaklar/logo.svg, exe'nin içine gömülü).</summary>
    public static SvgImage? Logo()
    {
        if (_logo != null)
            return _logo;
        using var akis = typeof(Ikonlar).Assembly.GetManifestResourceStream("EkipmanTakip.WinUI.Kaynaklar.logo.svg");
        _logo = akis == null ? null : SvgImage.FromStream(akis);
        return _logo;
    }

    /// <summary>Simgeyi temanın menü yazısı renginde getirir (düğmeler ve menüler için).</summary>
    public static SvgImage Getir(string ad) => Getir(ad, Renkler.Simdiki.MenuYazi);

    /// <summary>Simgeyi verilen renkte getirir.</summary>
    public static SvgImage Getir(string ad, Color renk)
    {
        if (Onbellek.TryGetValue((ad, renk), out var hazir))
            return hazir;
        var svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 24 24'>" +
                  $"<g fill='none' stroke='{Renkler.Metin(renk)}' stroke-width='1.7' stroke-linecap='round' stroke-linejoin='round'>" +
                  Cizimler[ad] + "</g></svg>";
        return Onbellek[(ad, renk)] = SvgdenOlustur(svg);
    }

    /// <summary>SVG metninden DevExpress resmi üretir (mini grafikler ve risk halkası da bunu kullanır).</summary>
    public static SvgImage SvgdenOlustur(string svg)
    {
        using var akis = new MemoryStream(Encoding.UTF8.GetBytes(svg));
        return SvgImage.FromStream(akis);
    }
}
