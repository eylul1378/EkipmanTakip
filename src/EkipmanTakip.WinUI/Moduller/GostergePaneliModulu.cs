using System.Globalization;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>Girişten sonra açılan özet ekran: sayı kartları, grafikler, yaklaşan bakımlar ve açık arızalar.</summary>
public partial class GostergePaneliModulu : ModulKontrolu
{
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");
    private readonly GostergePaneliServisi _servis = new();

    private readonly ChartControl grafikAylik = new() { Name = "grafikAylikAriza", Dock = DockStyle.Fill };
    private readonly ChartControl grafikKategori = new() { Name = "grafikKategoriAriza", Dock = DockStyle.Fill };
    private readonly ChartControl grafikRisk = new() { Name = "grafikRiskDagilimi", Dock = DockStyle.Fill };

    public GostergePaneliModulu()
    {
        InitializeComponent();
        GrafikleriEkle();
    }

    /// <summary>Kartların altına üç grafiklik bir satır eklenir (tabloların üstünde).</summary>
    private void GrafikleriEkle()
    {
        var panel = new TablePanel { Dock = DockStyle.Top, Height = 270, Padding = new Padding(0, 4, 0, 8) };
        panel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 1.25f));
        panel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 1.25f));
        panel.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 0.9f));
        panel.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1f));

        GrafikKutusu(panel, 0, "Aylık Arıza Sayısı (son 12 ay)", grafikAylik);
        GrafikKutusu(panel, 1, "Kategoriye Göre Arızalar (son 12 ay)", grafikKategori);
        GrafikKutusu(panel, 2, "Risk Seviyesi Dağılımı", grafikRisk);

        // Aylık trend: işaretli çizgi.
        var aylik = new Series("Arıza", ViewType.Spline) { ArgumentScaleType = ScaleType.Qualitative, LabelsVisibility = DefaultBoolean.True };
        aylik.ArgumentDataMember = nameof(GrafikNoktasi.Etiket);
        aylik.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
        ((SplineSeriesView)aylik.View).MarkerVisibility = DefaultBoolean.True;
        ((SplineSeriesView)aylik.View).LineStyle.Thickness = 3;
        grafikAylik.Series.Add(aylik);
        grafikAylik.Legend.Visibility = DefaultBoolean.False;

        // Kategoriler: yatay çubuk, en çok arızalı üstte.
        var kategori = new Series("Arıza", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative, LabelsVisibility = DefaultBoolean.True };
        kategori.ArgumentDataMember = nameof(GrafikNoktasi.Etiket);
        kategori.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
        ((BarSeriesView)kategori.View).ColorEach = false;
        grafikKategori.Series.Add(kategori);
        grafikKategori.Legend.Visibility = DefaultBoolean.False;
        var diyagram = (XYDiagram)grafikKategori.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true;
        diyagram.AxisX.Label.Font = new Font("Segoe UI", 8f);
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;

        // Risk dağılımı: halka grafik, ortada toplam ekipman.
        var risk = new Series("Risk", ViewType.Doughnut) { LabelsVisibility = DefaultBoolean.True };
        var halka = (DoughnutSeriesView)risk.View;
        halka.HoleRadiusPercent = 60;
        halka.TotalLabel.Visible = true;
        halka.TotalLabel.TextPattern = "{TV}\nekipman";
        halka.TotalLabel.Font = new Font("Segoe UI Semibold", 10f);
        risk.Label.TextPattern = "{V}";
        risk.LegendTextPattern = "{A}: {V}";
        grafikRisk.Series.Add(risk);
        grafikRisk.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        grafikRisk.Legend.AlignmentVertical = LegendAlignmentVertical.Center;

        Controls.Add(panel);
        Controls.SetChildIndex(panel, 1); // kartların altına, tabloların üstüne yerleşsin
    }

    private static void GrafikKutusu(TablePanel panel, int sutun, string baslik, ChartControl grafik)
    {
        var kutu = new GroupControl { Text = baslik, Dock = DockStyle.Fill, Margin = new Padding(sutun == 0 ? 0 : 6, 0, sutun == 2 ? 0 : 6, 0) };
        kutu.Controls.Add(grafik);
        panel.Controls.Add(kutu);
        panel.SetCell(kutu, 0, sutun);
    }

    public override string Baslik => "Gösterge Paneli";

    public override async Task YukleAsync()
    {
        var ozet = await _servis.OzetGetirAsync();
        // Veriler gelene kadar başka ekrana geçildiyse bu ekran kapatılmıştır; bir şey yapılmaz.
        if (IsDisposed)
            return;

        lblBaslik.Text = $"Gösterge Paneli  ·  {DateTime.Today.ToString("d MMMM yyyy, dddd", Tr)}";

        kartToplamEkipman.Deger = ozet.ToplamEkipman.ToString();
        kartToplamEkipman.Aciklama = "Aktif ekipman sayısı";
        kartArizaliEkipman.Deger = ozet.ArizaliEkipman.ToString();
        kartArizaliEkipman.Aciklama = OranYazisi(ozet.ArizaliEkipman, ozet.ToplamEkipman);
        kartAcikAriza.Deger = ozet.AcikAriza.ToString();
        kartAcikAriza.Aciklama = "Çözüm bekleyen kayıt";
        kartGecikenBakim.Deger = ozet.GecikenBakim.ToString();
        kartGecikenBakim.Aciklama = "Tarihi geçmiş bakım planı";
        kartBuAyAriza.Deger = ozet.BuAyArizaSayisi.ToString();
        kartBuAyAriza.Aciklama = DateTime.Today.ToString("MMMM yyyy", Tr);
        kartBuAyMaliyet.Deger = ozet.BuAyMaliyet.ToString("C0", Tr);
        kartBuAyMaliyet.Aciklama = "Arıza + bakım giderleri";

        grafikAylik.DataSource = ozet.AylikArizalar;
        grafikKategori.DataSource = ozet.KategoriArizalari;
        var riskSerisi = grafikRisk.Series[0];
        riskSerisi.Points.Clear();
        foreach (var n in ozet.RiskDagilimi.Where(n => n.Deger > 0))
            riskSerisi.Points.Add(new SeriesPoint(n.Etiket, n.Deger) { Color = RiskRenkleri.Renk(n.Seviye!.Value) });

        gridBakimlar.DataSource = ozet.YaklasanBakimlar;
        gridArizalar.DataSource = ozet.AcikArizalar;
        gridViewBakimlar.BestFitColumns();
        gridViewArizalar.BestFitColumns();
        gridViewBakimlar.Columns[nameof(YaklasanBakimSatiri.Durum)].MinWidth = 110;
        gridViewBakimlar.Columns[nameof(YaklasanBakimSatiri.Tarih)].MinWidth = 90;
    }

    private static string OranYazisi(int parca, int toplam)
        => toplam == 0 ? "-" : $"Ekipmanların %{100.0 * parca / toplam:0}'i";

    /// <summary>Gecikmiş bakımlar kırmızı, bugün yapılacaklar turuncu gösterilir.</summary>
    private void gridViewBakimlar_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridViewBakimlar.GetRow(e.RowHandle) is not YaklasanBakimSatiri satir)
            return;
        if (satir.GecikmeGun > 0)
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        else if (satir.GecikmeGun == 0)
            e.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
    }

    /// <summary>Acil arızalar kırmızı, yüksek öncelikliler turuncu gösterilir.</summary>
    private void gridViewArizalar_RowStyle(object sender, RowStyleEventArgs e)
    {
        if (gridViewArizalar.GetRow(e.RowHandle) is not AcikArizaSatiri satir)
            return;
        e.Appearance.ForeColor = satir.Oncelik switch
        {
            OncelikSeviyesi.Acil => DXSkinColors.ForeColors.Critical,
            OncelikSeviyesi.Yuksek => DXSkinColors.ForeColors.Warning,
            _ => e.Appearance.ForeColor,
        };
    }
}
