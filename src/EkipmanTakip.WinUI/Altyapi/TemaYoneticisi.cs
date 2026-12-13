using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>Kayıtlı temayı açılışta uygular, kullanıcı tema değiştirdikçe kaydeder.</summary>
internal static class TemaYoneticisi
{
    public static void Baslat()
    {
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        WindowsFormsSettings.EnableFormSkins();
        // Ekran okuyucular ve otomatik arayüz testleri için UI Automation desteği.
        WindowsFormsSettings.UseUIAutomation = DevExpress.Utils.DefaultBoolean.True;

        var tercihler = KullaniciTercihleri.Yukle();
        try
        {
            if (string.IsNullOrEmpty(tercihler.PaletAdi))
                UserLookAndFeel.Default.SetSkinStyle(tercihler.TemaAdi);
            else
                UserLookAndFeel.Default.SetSkinStyle(tercihler.TemaAdi, tercihler.PaletAdi);
        }
        catch (Exception)
        {
            UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        }

        UserLookAndFeel.Default.StyleChanged += (_, _) =>
        {
            var guncel = KullaniciTercihleri.Yukle();
            guncel.TemaAdi = UserLookAndFeel.Default.ActiveSkinName;
            guncel.PaletAdi = UserLookAndFeel.Default.ActiveSvgPaletteName;
            guncel.Kaydet();
        };
    }
}
