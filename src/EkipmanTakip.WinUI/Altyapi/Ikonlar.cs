using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>DevExpress'in hazır SVG ikon kütüphanesinden ikon getirir.</summary>
internal static class Ikonlar
{
    public const string AnaSayfa = "svgimages/business objects/bo_dashboard.svg";
    public const string Ekipman = "svgimages/business objects/bo_product.svg";
    public const string Kategori = "svgimages/business objects/bo_category.svg";
    public const string Lokasyon = "svgimages/icon builder/travel_mappointer.svg";
    public const string Ariza = "svgimages/icon builder/security_warning.svg";
    public const string BakimPlani = "svgimages/icon builder/actions_calendar.svg";
    public const string BakimKaydi = "svgimages/business objects/bo_task.svg";
    public const string Risk = "svgimages/icon builder/business_piechart.svg";
    public const string YapayZeka = "svgimages/icon builder/business_linearchart.svg";
    public const string Rapor = "svgimages/business objects/bo_report.svg";
    public const string Kullanici = "svgimages/business objects/bo_user.svg";
    public const string Kilit = "svgimages/icon builder/security_lock.svg";
    public const string Cikis = "svgimages/icon builder/actions_fullscreenexit.svg";
    public const string Ekle = "svgimages/icon builder/actions_addcircled.svg";
    public const string Duzenle = "svgimages/icon builder/actions_edit.svg";
    public const string Sil = "svgimages/icon builder/actions_delete.svg";
    public const string Yenile = "svgimages/icon builder/actions_refresh.svg";
    public const string Excel = "svgimages/export/exporttoxlsx.svg";
    public const string Pdf = "svgimages/export/exporttopdf.svg";
    public const string TeknisyenAta = "svgimages/icon builder/actions_user.svg";
    public const string ParcaBekleniyor = "svgimages/icon builder/actions_clock.svg";
    public const string Cozuldu = "svgimages/icon builder/actions_checkcircled.svg";
    public const string Iptal = "svgimages/outlook inspired/cancel.svg";
    public const string Liste = "svgimages/icon builder/actions_list.svg";
    public const string Takvim = "svgimages/icon builder/actions_calendar.svg";
    public const string Yazdir = "svgimages/print/print.svg";
    public const string KoyuTema = "svgimages/icon builder/weather_moon.svg";
    public const string AcikTema = "svgimages/icon builder/weather_sunny.svg";
    public const string YaziBoyutu = "svgimages/richedit/fontsize.svg";
    public const string Veritabani = "svgimages/icon builder/actions_database.svg";
    public const string Saat = "svgimages/icon builder/actions_clock.svg";
    public const string Asistan = "svgimages/icon builder/actions_comment.svg";
    public const string Hesapla = "svgimages/spreadsheet/calculatesheet.svg";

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

    /// <summary>İkonu bulamazsa null döner (ikon eksikliği programı durdurmasın).</summary>
    public static SvgImage? Getir(string yol)
    {
        try
        {
            // Kaynak anahtarlarında boşluklar %20 olarak saklanır.
            return ImageResourceCache.Default.GetSvgImage(yol.Replace(" ", "%20"));
        }
        catch (Exception)
        {
            return null;
        }
    }
}
