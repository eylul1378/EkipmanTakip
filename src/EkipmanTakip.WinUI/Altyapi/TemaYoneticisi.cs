using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Görünüm ayarları: programın tamamı DevExpress "The Bezier" temasını kullanır. Bu tema, DevExpress'in
/// özel palet (renk takımı) özelliğini destekler: hazır "Office Colorful" (açık) ve "Office Black" (koyu)
/// paletleri kopyalanır, üst çubuk rengi ("Key Paint") logodaki laciverdin açık tonuna çevrilir.
/// Kullanıcı sadece açık / koyu renk ve yazı boyutunu seçer. Seçimler tercih dosyasına kaydedilir.
/// </summary>
internal static class TemaYoneticisi
{
    public const string Tema = "The Bezier";
    public const string AcikPalet = "Ekipman Mavi";
    public const string KoyuPalet = "Ekipman Mavi Koyu";
    private const string AcikTabanPalet = "Office Colorful";
    private const string KoyuTabanPalet = "Office Black";

    /// <summary>Üst çubuk ve sol menünün rengi (açık temada orta mavi, koyu temada koyu lacivert).</summary>
    public static Color MenuRengi => KoyuMu ? Color.FromArgb(22, 38, 61) : Color.FromArgb(36, 69, 111);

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
        string palet = koyu ? KoyuPalet : AcikPalet;
        if (!PaletKayitliMi(palet))
        {
            // Taban paleti etkin yapılır, renkleri kopyalanıp üst çubuk rengi değiştirilerek kaydedilir.
            UserLookAndFeel.Default.SetSkinStyle(Tema, koyu ? KoyuTabanPalet : AcikTabanPalet);
            OzelPaletiKaydet(palet, MenuRengi);
        }
        UserLookAndFeel.Default.SetSkinStyle(Tema, palet);
        if (kaydet)
        {
            var tercihler = KullaniciTercihleri.Yukle();
            tercihler.KoyuTema = koyu;
            tercihler.Kaydet();
        }
    }

    private static bool PaletKayitliMi(string ad) =>
        CommonSkins.GetSkin(UserLookAndFeel.Default).CustomSvgPalettes.Keys.Any(k => k.Name == ad);

    /// <summary>Etkin paletin renkleri yeni bir palete kopyalanır; sadece üst çubuk rengi değişir.</summary>
    private static void OzelPaletiKaydet(string ad, Color ustCubuk)
    {
        var skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
        var kaynak = skin.SvgPalettes.FirstOrDefault(kv => kv.Key.Name is not ("Normal" or "Disabled")).Value;
        if (kaynak == null)
            return;

        var palet = new SvgPalette();
        foreach (SvgColor renk in kaynak.Colors)
            palet.Colors.Add(new SvgColor(renk.Name, renk.Name == "Key Paint" ? ustCubuk : renk.Value));
        skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, ad), palet);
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
