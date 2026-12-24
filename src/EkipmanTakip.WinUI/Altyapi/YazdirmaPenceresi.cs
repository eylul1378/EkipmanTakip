using DevExpress.LookAndFeel;
using DevExpress.XtraLayout;
using DevExpress.XtraPrinting.Preview;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// DevExpress'in "Yazdır" penceresini Türkçe gösterir. Bu pencerenin yazıları çeviri sınıflarından (Localizer)
/// gelmediği için pencere açılırken alan adları ve düğmeler tek tek çevrilir.
/// </summary>
internal sealed class YazdirmaPenceresi : DefaultPrintDialogRunner
{
    private static readonly Dictionary<string, string> Ceviri = new()
    {
        ["Print"] = "Yazdır",
        ["Cancel"] = "İptal",
        ["Preferences"] = "Tercihler",
        ["Printer name:"] = "Yazıcı:",
        ["Status:"] = "Durum:",
        ["Location:"] = "Konum:",
        ["Comment:"] = "Açıklama:",
        ["Document(s) in queue:"] = "Sıradaki belge:",
        ["Number of copies:"] = "Kopya sayısı:",
        ["Collate"] = "Harmanla",
        ["Page range:"] = "Sayfa aralığı:",
        ["All"] = "Tümü",
        ["Current page"] = "Geçerli sayfa",
        ["Selection"] = "Seçim",
        ["Pages:"] = "Sayfalar:",
        ["For example, 5-12"] = "Örnek: 5-12",
        ["Print on both sides:"] = "Çift taraflı:",
        ["Paper source:"] = "Kağıt kaynağı:",
        ["Print to file:"] = "Dosyaya yazdır:",
        ["File path:"] = "Dosya yolu:",
    };

    public override DialogResult Run(System.Drawing.Printing.PrintDocument belge, UserLookAndFeel gorunum,
        IWin32Window sahip, PrintDialogAllowFlags izinler)
    {
        using var pencere = CreatePrintDialog(belge, gorunum, izinler);
        Cevir(pencere);
        return pencere.ShowDialog(sahip);
    }

    private static void Cevir(Control kontrol)
    {
        kontrol.Text = Karsilik(kontrol.Text);
        if (kontrol is LayoutControl duzen)
        {
            foreach (var oge in duzen.Items.OfType<BaseLayoutItem>())
                oge.Text = Karsilik(oge.Text);
        }
        foreach (Control alt in kontrol.Controls)
            Cevir(alt);
    }

    private static string Karsilik(string yazi) => Ceviri.GetValueOrDefault(yazi.Trim(), yazi);
}
