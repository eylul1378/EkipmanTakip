using System.Collections;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Business.YapayZeka;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Yapay zeka (ML.NET) arıza tahmini. Solda her ekipmanın önümüzdeki 30 gün içinde arıza yapma
/// olasılığı (en olası en üstte), sağda modelin başarısı ve en çok dikkate aldığı özellikler.
/// "Modeli Yeniden Eğit" güncel kayıtlarla modeli baştan eğitir.
/// </summary>
public class YapayZekaModulu : ListeModulu
{
    private static readonly string[] Seviyeler = { "Çok yüksek", "Yüksek", "Orta", "Düşük" };

    private readonly ArizaTahminServisi _servis = new();
    private readonly ImageComboBoxEdit cmbSeviye = new() { Name = "cmbTahminSeviyesi" };

    private readonly PanelControl pnlSag = new() { Dock = DockStyle.Right, Width = 410, BorderStyle = BorderStyles.NoBorder, Padding = new Padding(8, 0, 0, 0) };
    private readonly GroupControl grpBasari = new() { Dock = DockStyle.Top, Height = 360, Text = "Model Başarısı" };
    private readonly LabelControl lblIsabet = new() { Name = "lblIsabet" };
    private readonly LabelControl lblIsabetAciklama = new();
    private readonly LabelControl lblAuc = new() { Name = "lblAuc" };
    private readonly LabelControl lblAucAciklama = new();
    private readonly LabelControl lblDetay = new() { Name = "lblModelDetay" };
    private readonly GroupControl grpOnem = new() { Dock = DockStyle.Fill, Text = "Modelin En Çok Dikkate Aldığı Bilgiler" };
    private readonly ChartControl grafikOnem = new() { Name = "grafikOzellikOnemi", Dock = DockStyle.Fill };

    public YapayZekaModulu()
    {
        foreach (var seviye in Seviyeler)
            cmbSeviye.Properties.Items.Add(new ImageComboBoxItem(seviye, seviye));
        FiltreEkle(cmbSeviye, "Tüm tahminler", 200);

        var grpYz = GrupEkle("Yapay Zeka");
        var btnEgit = new BarButtonItem(ribbon.Manager, "Modeli Yeniden Eğit") { RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large };
        btnEgit.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.YapayZeka);
        btnEgit.ItemClick += async (_, _) => await ModeliEgitAsync();
        grpYz.ItemLinks.Add(btnEgit);

        BasariPaneliniHazirla();
        OnemGrafiginiHazirla();
        pnlSag.Controls.Add(grpOnem);
        pnlSag.Controls.Add(grpBasari);
        Controls.Add(pnlSag);
        Controls.SetChildIndex(pnlSag, 1); // tablonun sağına, arama kutusunun altına

        gridView.RowCellStyle += TahminHucresiniBoya;
    }

    public override string Baslik => "Yapay Zeka Tahmini";

    protected override Yetki DuzenlemeYetkisi => Yetki.YapayZeka;

    protected override bool SilinebilirMi => false;

    public override async Task YukleAsync()
    {
        await base.YukleAsync();
        grpKayit.Visible = false; // tahminler elle eklenmez
    }

    // ---- Liste ----

    protected override async Task<IList> VerileriGetirAsync()
    {
        var tahminler = await _servis.TahminleriGetirAsync();
        if (!IsDisposed && _servis.Basari is { } basari)
            BasariyiGoster(basari);
        return cmbSeviye.EditValue is string seviye
            ? tahminler.Where(t => t.TahminSeviyesi == seviye).ToList()
            : tahminler;
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 150;
        SutunEkle("Ekipman.Kategori.Ad", "Kategori").MinWidth = 120;

        // Olasılık 0-100 arası bir çubukla gösterilir.
        var cubuk = new RepositoryItemProgressBar { Minimum = 0, Maximum = 100, ShowTitle = true, PercentView = true };
        gridControl.RepositoryItems.Add(cubuk);
        var olasilik = SutunEkle(nameof(ArizaTahmini.OlasilikYuzde), "Olasılık (30 gün)");
        olasilik.ColumnEdit = cubuk;
        olasilik.MinWidth = 150;

        SutunEkle(nameof(ArizaTahmini.TahminSeviyesi), "Tahmin").MinWidth = 110;
        SutunEkle(nameof(ArizaTahmini.RiskSeviyesi), "FMEA").MinWidth = 80;
        SayiSutunuEkle(nameof(ArizaTahmini.Son3AyAriza), "Son 3 Ay", "0 'arıza'").MinWidth = 85;
        SayiSutunuEkle(nameof(ArizaTahmini.Son12AyAriza), "Son 12 Ay", "0 'arıza'").MinWidth = 90;
        SayiSutunuEkle(nameof(ArizaTahmini.BakimGecikmesi), "Gecikme", "0 'gün'").MinWidth = 80;
        SayiSutunuEkle(nameof(ArizaTahmini.BakimUyumu), "Uyum", "P0").MinWidth = 65;
        SayiSutunuEkle(nameof(ArizaTahmini.Yas), "Yaş", "0.0 'yıl'").MinWidth = 70;
    }

    /// <summary>Tahmin hücresi seviyeye göre renklenir (risk ekranıyla aynı renkler).</summary>
    private void TahminHucresiniBoya(object sender, RowCellStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is not ArizaTahmini t)
            return;
        if (e.Column.FieldName == nameof(ArizaTahmini.TahminSeviyesi))
        {
            var seviye = SeviyeKarsiligi(t.TahminSeviyesi);
            e.Appearance.BackColor = RiskRenkleri.Renk(seviye);
            e.Appearance.ForeColor = RiskRenkleri.YaziRengi(seviye);
            e.Appearance.FontStyleDelta = FontStyle.Bold;
            e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
        }
        else if (e.Column.FieldName == nameof(ArizaTahmini.RiskSeviyesi) && t.RiskSeviyesi is { } risk)
        {
            e.Appearance.ForeColor = risk == RiskSeviyesi.Orta ? Color.FromArgb(190, 150, 0) : RiskRenkleri.Renk(risk);
            e.Appearance.FontStyleDelta = FontStyle.Bold;
        }
    }

    private static RiskSeviyesi SeviyeKarsiligi(string tahminSeviyesi) => tahminSeviyesi switch
    {
        "Çok yüksek" => RiskSeviyesi.Kritik,
        "Yüksek" => RiskSeviyesi.Yuksek,
        "Orta" => RiskSeviyesi.Orta,
        _ => RiskSeviyesi.Dusuk,
    };

    private async Task ModeliEgitAsync()
    {
        try
        {
            Cursor = Cursors.WaitCursor;
            var basari = await _servis.EgitAsync();
            if (IsDisposed)
                return;
            await VerileriYenileAsync();
            XtraMessageBox.Show(FindForm(),
                $"Model {basari.EgitimSatirSayisi + basari.TestSatirSayisi:N0} geçmiş kayıtla yeniden eğitildi.\n\n" +
                $"En riskli bulduğu çeyrekte gerçek arıza oranı: %{basari.EnRiskliCeyrekArizaOrani * 100:0}\n" +
                $"Tüm ekipmanlarda: %{basari.GercekArizaOrani * 100:0}",
                "Modeli Yeniden Eğit", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
        finally
        {
            Cursor = Cursors.Default;
        }
    }

    // ---- Sağ panel ----

    private void BasariPaneliniHazirla()
    {
        var tablo = new TablePanel { Dock = DockStyle.Fill, Padding = new Padding(6) };
        tablo.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 1f));
        tablo.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 1f));
        tablo.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, 56));
        tablo.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, 88));
        tablo.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 1f));

        foreach (var buyuk in new[] { lblIsabet, lblAuc })
        {
            buyuk.Appearance.Font = new Font("Segoe UI Semibold", 22f);
            buyuk.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
            buyuk.Dock = DockStyle.Fill;
        }
        foreach (var aciklama in new[] { lblIsabetAciklama, lblAucAciklama, lblDetay })
        {
            aciklama.AutoSizeMode = LabelAutoSizeMode.None;
            aciklama.Dock = DockStyle.Fill;
            aciklama.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
            aciklama.Appearance.TextOptions.VAlignment = VertAlignment.Top;
            aciklama.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
        }
        lblDetay.Appearance.ForeColor = Color.Empty;

        lblIsabetAciklama.Text = "En riskli çeyrekte gerçekten\narıza yapanların oranı";
        lblAucAciklama.Text = "Ayırt etme gücü (AUC)\n0,5 = yazı tura, 1 = kusursuz";

        tablo.Controls.Add(lblIsabet); tablo.SetCell(lblIsabet, 0, 0);
        tablo.Controls.Add(lblAuc); tablo.SetCell(lblAuc, 0, 1);
        tablo.Controls.Add(lblIsabetAciklama); tablo.SetCell(lblIsabetAciklama, 1, 0);
        tablo.Controls.Add(lblAucAciklama); tablo.SetCell(lblAucAciklama, 1, 1);
        tablo.Controls.Add(lblDetay); tablo.SetCell(lblDetay, 2, 0); tablo.SetColumnSpan(lblDetay, 2);
        grpBasari.Controls.Add(tablo);
    }

    private void BasariyiGoster(ModelBasarisi b)
    {
        lblIsabet.Text = $"%{b.EnRiskliCeyrekArizaOrani * 100:0}";
        lblAuc.Text = b.Auc.ToString("0.00");
        lblDetay.Text =
            $"Genel arıza oranı %{b.GercekArizaOrani * 100:0}: model rastgele seçime göre {b.IsabetKati:0.0} kat isabetli.\n" +
            $"Doğruluk %{b.Dogruluk * 100:0} · Kesinlik %{b.Kesinlik * 100:0} · Duyarlılık %{b.Duyarlilik * 100:0}\n" +
            $"Eğitim {b.EgitimSatirSayisi:N0} kayıt · Ölçüm {b.TestSatirSayisi:N0} kayıt (son 4 ay, eğitimde görülmedi)\n" +
            $"FastTree (karar ağaçları) · {b.EgitimTarihi:dd.MM.yyyy HH:mm}";
        grafikOnem.DataSource = b.OzellikOnemleri.Take(8).ToList();
    }

    private void OnemGrafiginiHazirla()
    {
        var seri = new Series("Önem", ViewType.Bar)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            ArgumentDataMember = nameof(OzellikOnemi.Ad),
            LabelsVisibility = DefaultBoolean.False,
        };
        seri.ValueDataMembers.AddRange(nameof(OzellikOnemi.Onem));
        grafikOnem.Series.Add(seri);
        grafikOnem.Legend.Visibility = DefaultBoolean.False;
        seri.CrosshairLabelPattern = "{A}";

        var diyagram = (XYDiagram)grafikOnem.Diagram;
        diyagram.Rotated = true;
        diyagram.AxisX.Reverse = true;      // en önemli en üstte
        diyagram.AxisY.Visibility = DefaultBoolean.False;
        diyagram.AxisY.GridLines.Visible = false;
        diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
        grpOnem.Controls.Add(grafikOnem);
    }
}
