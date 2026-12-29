using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Görünüm ayarları: programın tamamı DevExpress'in Windows 11 görünümlü "WXI" temasını kullanır. Temanın
/// renkleri, DevExpress'in özel palet (renk takımı) özelliğiyle programın kendi renklerine (bkz. Renkler) çevrilir;
/// böylece hazır kontroller ile HTML/CSS ile çizilen kartlar aynı renkte görünür.
/// Kullanıcı sadece açık / koyu renk ve yazı boyutunu seçer. Seçimler tercih dosyasına kaydedilir.
/// </summary>
internal static class TemaYoneticisi
{
    public const string Tema = "WXI";
    public const string AcikPalet = "Ekipman Açık";
    public const string KoyuPalet = "Ekipman Koyu";

    /// <summary>Açılış ekranının zemin rengi.</summary>
    public static Color AcilisRengi => KoyuMu ? Renkler.Koyu.Kart : Renkler.Acik.Serit2;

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
        // Kartlar ve HTML/CSS şablonları ekran kartıyla (DirectX) çizilir: yuvarlak köşeler ve yazılar pürüzsüz görünür.
        WindowsFormsSettings.ForceDirectXPaint();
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
        if (UserLookAndFeel.Default.SkinName != Tema) // zaten seçiliyse pencereler boşuna bir kez daha çizilmesin
            UserLookAndFeel.Default.SetSkinStyle(Tema);
        if (!PaletKayitliMi(palet))
            PaletiKaydet(palet, Renkler.Simdiki);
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

    /// <summary>
    /// WXI temasının varsayılan paleti kopyalanır ve her renk adına programın renk takımındaki karşılığı yazılır.
    /// Karşılığı olmayan renkler temadaki haliyle kalır.
    /// </summary>
    private static void PaletiKaydet(string ad, Renkler r)
    {
        var skin = CommonSkins.GetSkin(UserLookAndFeel.Default);
        var kaynak = skin.SvgPalettes.FirstOrDefault(kv => kv.Key.Name is not ("Normal" or "Disabled")).Value;
        if (kaynak == null)
            return;

        var palet = new SvgPalette();
        foreach (SvgColor renk in kaynak.Colors)
            palet.Colors.Add(new SvgColor(renk.Name, PaletRengi(renk.Name, r) ?? renk.Value));
        skin.CustomSvgPalettes.Add(new SvgPaletteKey(skin.CustomSvgPalettes.Count, ad), palet);
    }

    private static Color? PaletRengi(string ad, Renkler r) => ad switch
    {
        "Background 200" => r.Kart,
        "Background 100" => r.IcKart,
        "Background 0" => r.Zemin,
        "Background -100" => r.Ayrac,
        "Background -200" => r.Kenar,
        "Foreground 100" or "Edit Foreground 100" => r.Yazi,
        "Foreground 50" or "Edit Foreground 50" => r.Silik,
        "Foreground 25" or "Edit Foreground 25" => ModernGorunum.Karistir(r.Silik, r.Kart, 0.45f),
        "Edit Background 0" => r.Kart,
        "Edit Background -50" => r.Uzerinde,
        "Edit Background -100" => r.VurguZemin,
        "Edit Background -200" => ModernGorunum.Karistir(r.VurguZemin, r.Vurgu, 0.12f),
        "Edit Background -300" => r.Kenar,
        "Line 100" => ModernGorunum.Karistir(r.Silik, r.Kart, 0.3f),
        "Line 50" => ModernGorunum.Karistir(r.Silik, r.Kart, 0.65f),
        "Line 25" => r.Kenar,
        "Line Gradient 100" or "Line Gradient 50" => r.Kenar, // giriş kutularının kenarı
        "Primary Background 100" => ModernGorunum.Karistir(r.Vurgu, r.Kart, 0.7f),
        "Primary Background 0" => r.Vurgu,
        "Primary Background -100" => r.VurguUzerinde,
        "Primary Background -200" => r.VurguUzerinde,
        "Primary Foreground 100" => r.VurguYazi,
        "Primary Foreground 25" => ModernGorunum.Karistir(r.VurguYazi, r.Vurgu, 0.5f),
        "Secondary Background 0" => r.Kart,
        "Secondary Background -100" => r.Uzerinde,
        "Secondary Background -200" => r.Ayrac,
        "Secondary Foreground 100" => r.Yazi,
        "Secondary Foreground 25" => ModernGorunum.Karistir(r.Silik, r.Kart, 0.45f),
        "Red" => r.Kirmizi,
        "Green" => r.Yesil,
        "Blue" => r.Mavi,
        "Yellow" => r.Turuncu,
        "Black" => r.MenuYazi,
        "White" => r.Kart,
        _ => null,
    };

    /// <summary>
    /// Yazı boyutunu kaydeder ve varsayılan yazı tipini değiştirir. Ölçüler ekranlar oluşturulurken hesaplandığı
    /// için ana pencere bundan sonra ekranlarını yeniden oluşturur.
    /// </summary>
    public static void YaziBoyutunuAyarla(int sira)
    {
        YaziBoyutunuUygula(sira);
        var tercihler = KullaniciTercihleri.Yukle();
        tercihler.YaziBoyutu = YaziBoyutu;
        tercihler.Kaydet();
    }

    /// <summary>96 DPI'a göre yazılmış bir ölçüyü ekran ölçeğine ve seçili yazı boyutuna göre büyütür.</summary>
    public static int Px(double olcu) => (int)Math.Round(olcu * Olcek * EkranOlcegi);

    /// <summary>HTML içine doğrudan yazılan ölçü (ekran ölçeğini DevExpress kendisi uygular).</summary>
    public static int Css(double olcu) => (int)Math.Round(olcu * Olcek);

    /// <summary>Windows ekran ölçeği (%125 → 1,25).</summary>
    public static float EkranOlcegi { get; } = DpiProvider.Default.DpiScaleFactor;

    /// <summary>Normal boyuta göre yazılmış bir punto değerini seçili boyuta göre büyütür.</summary>
    public static float Yazi(float normalBoyut) => normalBoyut * Olcek;

    private static void YaziBoyutunuUygula(int sira)
    {
        YaziBoyutu = Math.Clamp(sira, 0, YaziBoyutlari.Length - 1);
        float boyut = YaziBoyutlari[YaziBoyutu].Boyut;
        Olcek = boyut / YaziBoyutlari[0].Boyut;
        WindowsFormsSettings.DefaultFont = new Font(Renkler.YaziTipi, boyut);
        WindowsFormsSettings.DefaultMenuFont = new Font(Renkler.YaziTipi, boyut);
    }
}
