using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Görünüm ayarları: programın tamamı DevExpress WXI temasını kullanır; kullanıcı sadece
/// açık / koyu renk ve yazı boyutunu seçer. Seçimler tercih dosyasına kaydedilir.
/// </summary>
internal static class TemaYoneticisi
{
    private const string Tema = "WXI";
    private const string AcikPalet = "DefaultSkinPalette"; // WXI temasının açık (Freshness) paleti
    private const string KoyuPalet = "Darkness";

    /// <summary>Seçilebilen yazı boyutları (punto). Projeksiyonda büyük yazı okunmayı kolaylaştırır.</summary>
    public static readonly (string Ad, float Boyut)[] YaziBoyutlari =
    {
        ("Normal", 9.75f),
        ("Büyük", 11.25f),
        ("Çok büyük", 12.75f),
    };

    /// <summary>Seçili yazı boyutunun normale oranı; özel yazı boyutu kullanan kontroller bununla büyür.</summary>
    public static float Olcek { get; private set; } = 1f;

    public static bool KoyuMu { get; private set; }

    public static int YaziBoyutu { get; private set; }

    public static void Baslat()
    {
        WindowsFormsSettings.EnableFormSkins();
        // Ekran okuyucular ve otomatik arayüz testleri için UI Automation desteği.
        WindowsFormsSettings.UseUIAutomation = DevExpress.Utils.DefaultBoolean.True;

        var tercihler = KullaniciTercihleri.Yukle();
        YaziBoyutunuUygula(tercihler.YaziBoyutu);
        KoyuTemaAyarla(tercihler.KoyuTema, kaydet: false);
    }

    /// <summary>Açık veya koyu renkleri uygular; değişiklik açık olan tüm pencerelere hemen yansır.</summary>
    public static void KoyuTemaAyarla(bool koyu, bool kaydet = true)
    {
        KoyuMu = koyu;
        UserLookAndFeel.Default.SetSkinStyle(Tema, koyu ? KoyuPalet : AcikPalet);
        if (kaydet)
        {
            var tercihler = KullaniciTercihleri.Yukle();
            tercihler.KoyuTema = koyu;
            tercihler.Kaydet();
        }
    }

    /// <summary>
    /// Yazı boyutunu kaydeder ve varsayılan yazı tipini değiştirir. DevExpress kontrolleri yazı tipini
    /// oluşturulurken aldığı için yeni boyut, ana pencere yeniden açılınca görünür.
    /// </summary>
    public static void YaziBoyutunuAyarla(int sira)
    {
        YaziBoyutunuUygula(sira);
        var tercihler = KullaniciTercihleri.Yukle();
        tercihler.YaziBoyutu = YaziBoyutu;
        tercihler.Kaydet();
    }

    /// <summary>Normal boyuta göre yazılmış bir punto değerini seçili boyuta göre büyütür.</summary>
    public static float Yazi(float normalBoyut) => normalBoyut * Olcek;

    private static void YaziBoyutunuUygula(int sira)
    {
        YaziBoyutu = Math.Clamp(sira, 0, YaziBoyutlari.Length - 1);
        float boyut = YaziBoyutlari[YaziBoyutu].Boyut;
        Olcek = boyut / YaziBoyutlari[0].Boyut;
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", boyut);
        WindowsFormsSettings.DefaultMenuFont = new Font("Segoe UI", boyut);
    }
}
