using System.Globalization;
using DevExpress.XtraBars.Navigation;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Ana penceredeki mavi sol menü (üst çubuk aynı rengi temanın özel paletinden alır, bkz. TemaYoneticisi).
/// Renkler logodaki laciverdin açık tonudur; koyu temada aynı renklerin daha koyusu kullanılır. Seçili sayfa parlak mavi zeminle gösterilir.
/// </summary>
internal static class KenarMenuGorunumu
{
    private sealed record Renkler(Color Zemin, Color Yazi, Color GrupBasligi, Color Uzerinde, Color Secili);

    private static readonly Renkler Acik = new(
        Color.FromArgb(36, 69, 111), Color.FromArgb(220, 230, 242), Color.FromArgb(143, 168, 200),
        Color.FromArgb(48, 86, 134), Color.FromArgb(59, 130, 246));

    private static readonly Renkler Koyu = new(
        Color.FromArgb(22, 38, 61), Color.FromArgb(200, 211, 224), Color.FromArgb(127, 147, 174),
        Color.FromArgb(32, 52, 79), Color.FromArgb(37, 99, 235));

    private static Renkler Simdiki => TemaYoneticisi.KoyuMu ? Koyu : Acik;

    /// <summary>Menüyü boyar; tema değişince yeniden çağrılır.</summary>
    public static void Uygula(AccordionControl menu)
    {
        MenuyuBoya(menu);
    }

    /// <summary>Bir kez çalışır: grup başlıkları büyük harf yapılır, seçili öğe vurgusu açılır.</summary>
    public static void Hazirla(AccordionControl menu)
    {
        var tr = new CultureInfo("tr-TR");
        foreach (var grup in menu.Elements.Where(o => o.Style == ElementStyle.Group))
            grup.Text = grup.Text.ToUpper(tr);

        // Seçili sayfa, DevExpress menüsünün kendi "seçili öğe" özelliğiyle vurgulanır.
        menu.AllowItemSelection = true;
        Uygula(menu);
    }

    private static void MenuyuBoya(AccordionControl menu)
    {
        var r = Simdiki;
        var gorunum = menu.Appearance;
        gorunum.AccordionControl.BackColor = r.Zemin;
        gorunum.AccordionControl.ForeColor = r.Yazi;
        gorunum.AccordionControl.Options.UseBackColor = true;
        gorunum.AccordionControl.Options.UseForeColor = true;

        gorunum.Item.Normal.ForeColor = r.Yazi;
        gorunum.Item.Normal.Options.UseForeColor = true;
        // Fareyle üzerine gelinen öğe biraz açık, seçili öğe parlak mavi zeminle gösterilir.
        foreach (var (durum, zemin) in new[] { (gorunum.Item.Hovered, r.Uzerinde), (gorunum.Item.Pressed, r.Secili) })
        {
            durum.ForeColor = Color.White;
            durum.BackColor = zemin;
            durum.Options.UseForeColor = true;
            durum.Options.UseBackColor = true;
        }

        foreach (var durum in new[] { gorunum.Group.Normal, gorunum.Group.Hovered, gorunum.Group.Pressed })
        {
            durum.ForeColor = r.GrupBasligi;
            durum.FontStyleDelta = FontStyle.Bold;
            durum.Options.UseForeColor = true;
            durum.Options.UseFont = true;
        }
        menu.Invalidate();
    }
}
