using System.Collections;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Views.Grid;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Business.Risk;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// FMEA risk değerlendirmesi. Solda her ekipmanın son risk puanı (en riskli üstte), sağda
/// 5×5 risk matrisi ve seçili ekipmanın risk geçmişi grafiği bulunur. "Riskleri Hesapla"
/// seçilen yöntemle (Strategy deseni) tüm ekipmanları yeniden hesaplar ve kaydeder.
/// </summary>
public class RiskDegerlendirmeModulu : ListeModulu
{
    private readonly RiskServisi _servis = new();
    private readonly ImageComboBoxEdit cmbSeviye = new() { Name = "cmbSeviyeFiltre" };

    private readonly BarEditItem cmbYontem;
    private readonly RepositoryItemComboBox _yontemListesi = new() { TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor };

    private readonly PanelControl pnlSag = new() { Dock = DockStyle.Right, Width = 410, BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, Padding = new Padding(8, 0, 0, 0) };
    private readonly GroupControl grpMatris = new() { Dock = DockStyle.Top, Height = 330, Text = "Risk Matrisi (Olasılık × Şiddet)" };
    private readonly RiskMatrisi matris = new() { Name = "riskMatrisi", Dock = DockStyle.Fill };
    private readonly GroupControl grpGecmis = new() { Dock = DockStyle.Fill, Text = "Risk Geçmişi" };
    private readonly GroupControl grpOneriler = new() { Dock = DockStyle.Bottom, Height = 150, Text = "Öneriler" };
    private readonly MemoEdit memoOneriler = new() { Name = "memoOneriler", Dock = DockStyle.Fill };
    private readonly ChartControl grafikGecmis = new() { Name = "grafikRiskGecmisi", Dock = DockStyle.Fill };

    private List<RiskDegerlendirmesi> _tumu = new();
    private int _gecmisIstegi;

    public RiskDegerlendirmeModulu()
    {
        EnumYardimcisi.Doldur<RiskSeviyesi>(cmbSeviye.Properties.Items);
        FiltreEkle(cmbSeviye, "Tüm seviyeler", 180);

        // "Risk" grubu: yöntem seçimi + hesapla düğmesi.
        var grpRisk = GrupEkle("Risk Hesaplama");
        foreach (var yontem in RiskServisi.Yontemler)
            _yontemListesi.Items.Add(yontem.Ad);
        cmbYontem = new BarEditItem(ribbon.Manager, _yontemListesi)
        {
            Caption = "Yöntem",
            EditWidth = 175,
            EditValue = RiskServisi.Yontemler[0].Ad,
        };
        var btnHesapla = new BarButtonItem(ribbon.Manager, "Riskleri Hesapla") { RibbonStyle = DevExpress.XtraBars.Ribbon.RibbonItemStyles.Large };
        btnHesapla.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Hesapla);
        btnHesapla.ItemClick += async (_, _) => await RiskleriHesaplaAsync();
        grpRisk.ItemLinks.Add(btnHesapla);
        grpRisk.ItemLinks.Add(cmbYontem);

        // Sağ panel: üstte matris, altta seçili ekipmanın risk geçmişi.
        grpMatris.Controls.Add(matris);
        grpGecmis.Controls.Add(grafikGecmis);
        memoOneriler.Properties.ReadOnly = true;
        memoOneriler.Properties.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;
        memoOneriler.Properties.ScrollBars = ScrollBars.Vertical;
        memoOneriler.TabStop = false;
        grpOneriler.Controls.Add(memoOneriler);
        pnlSag.Controls.Add(grpGecmis);
        pnlSag.Controls.Add(grpOneriler);
        pnlSag.Controls.Add(grpMatris);
        Controls.Add(pnlSag);
        Controls.SetChildIndex(pnlSag, 1); // tablonun sağına, arama kutusunun altına yerleşsin

        matris.HucreSecildi += (_, secili) => MatrisFiltresiUygula(secili);
        GrafigiHazirla();

        gridView.RowCellStyle += SeviyeHucresiniBoya;
    }

    public override string Baslik => "Risk Değerlendirme";

    protected override Yetki DuzenlemeYetkisi => Yetki.RiskDegerlendirme;

    protected override bool SilinebilirMi => false;

    public override async Task YukleAsync()
    {
        await base.YukleAsync();
        // Risk kayıtları elle eklenip düzenlenmez; sadece hesaplanır.
        grpKayit.Visible = false;
    }

    // ---- Liste ----

    protected override async Task<IList> VerileriGetirAsync()
    {
        _tumu = await _servis.SonDegerlendirmelerAsync();
        matris.Doldur(_tumu.Select(r => (r.Olasilik, r.Siddet)));
        return cmbSeviye.EditValue is RiskSeviyesi seviye
            ? _tumu.Where(r => r.RiskSeviyesi == seviye).ToList()
            : _tumu;
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 150;
        SutunEkle("Ekipman.Kategori.Ad", "Kategori").MinWidth = 120;
        SutunEkle("Ekipman.Kritiklik", "Kritiklik").MinWidth = 100;
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.Olasilik), "Olasılık", "0").MinWidth = 88;
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.Siddet), "Şiddet", "0").MinWidth = 80;
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.Tespit), "Tespit", "0").MinWidth = 62;

        // Risk puanı 0-125 arası bir çubukla gösterilir.
        var cubuk = new RepositoryItemProgressBar { Minimum = 0, Maximum = 125, ShowTitle = true, PercentView = false };
        gridControl.RepositoryItems.Add(cubuk);
        var puan = SutunEkle(nameof(RiskDegerlendirmesi.RiskPuani), "Risk Puanı");
        puan.ColumnEdit = cubuk;
        puan.MinWidth = 120;

        SutunEkle(nameof(RiskDegerlendirmesi.RiskSeviyesi), "Seviye").MinWidth = 80;
        // Yapay zekanın 30 günlük arıza olasılığı (Yapay Zeka Tahmini ekranıyla aynı değer).
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.YapayZekaTahmini), "YZ Tahmini", "P0").MinWidth = 105;
        var tarih = TarihSutunuEkle(nameof(RiskDegerlendirmesi.DegerlendirmeTarihi), "Hesaplama");
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        tarih.MinWidth = 135;
        // Yöntem sütunu yer kaplamasın diye gizli (kullanıcı sütun seçiciden açabilir); sağdaki "Öneriler" başlığında yazar.
        var yontem = SutunEkle(nameof(RiskDegerlendirmesi.HesaplamaYontemi), "Yöntem");
        yontem.Visible = false;
        SutunEkle(nameof(RiskDegerlendirmesi.Oneriler), "Öneriler").MinWidth = 200;
    }

    /// <summary>Seviye hücresi seviyenin rengiyle boyanır (yeşil → kırmızı).</summary>
    private void SeviyeHucresiniBoya(object sender, RowCellStyleEventArgs e)
    {
        if (e.Column.FieldName != nameof(RiskDegerlendirmesi.RiskSeviyesi) ||
            gridView.GetRow(e.RowHandle) is not RiskDegerlendirmesi r)
            return;
        e.Appearance.BackColor = RiskRenkleri.Renk(r.RiskSeviyesi);
        e.Appearance.ForeColor = RiskRenkleri.YaziRengi(r.RiskSeviyesi);
        e.Appearance.FontStyleDelta = FontStyle.Bold;
        e.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
    }

    /// <summary>Matriste bir kutu seçilince liste o olasılık-şiddet çiftine süzülür.</summary>
    private void MatrisFiltresiUygula((int Olasilik, int Siddet)? secili)
    {
        gridView.ActiveFilterString = secili is { } k
            ? $"[{nameof(RiskDegerlendirmesi.Olasilik)}] = {k.Olasilik} AND [{nameof(RiskDegerlendirmesi.Siddet)}] = {k.Siddet}"
            : string.Empty;
        grpMatris.Text = secili is { } s
            ? $"Risk Matrisi · seçili: Olasılık {s.Olasilik} × Şiddet {s.Siddet}"
            : "Risk Matrisi (Olasılık × Şiddet)";
    }

    private async Task RiskleriHesaplaAsync()
    {
        var yontem = RiskServisi.Yontemler.First(y => y.Ad == (string)cmbYontem.EditValue);
        try
        {
            Cursor = Cursors.WaitCursor;
            int sayi = await _servis.HesaplaVeKaydetAsync(yontem);
            // Yeni kayıtlara yapay zeka tahmini de yazılır.
            await new ArizaTahminServisi().TahminleriGetirAsync();
            if (IsDisposed)
                return;
            matris.SecimiKaldir();
            MatrisFiltresiUygula(null);
            await VerileriYenileAsync();
            XtraMessageBox.Show(FindForm(),
                $"{sayi} ekipmanın riski \"{yontem.Ad}\" yöntemiyle hesaplandı ve kaydedildi.\n\n{yontem.Aciklama}",
                "Riskleri Hesapla", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

    // ---- Risk geçmişi grafiği ----

    private void GrafigiHazirla()
    {
        grafikGecmis.Legend.Visibility = DefaultBoolean.False;
        var seri = new Series("Risk puanı", ViewType.Line)
        {
            ArgumentScaleType = ScaleType.DateTime,
            ArgumentDataMember = nameof(RiskDegerlendirmesi.DegerlendirmeTarihi),
            LabelsVisibility = DefaultBoolean.False,
        };
        seri.ValueDataMembers.AddRange(nameof(RiskDegerlendirmesi.RiskPuani));
        var gorunum = (LineSeriesView)seri.View;
        gorunum.MarkerVisibility = DefaultBoolean.True;
        gorunum.LineStyle.Thickness = 3;
        grafikGecmis.Series.Add(seri);
        grafikGecmis.CrosshairOptions.ShowArgumentLine = true;
        seri.CrosshairLabelPattern = "{A:dd.MM.yyyy}: {V} puan";

        var diyagram = (XYDiagram)grafikGecmis.Diagram;
        diyagram.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        diyagram.AxisX.Label.TextPattern = "{A:MMM yy}";
        diyagram.AxisY.WholeRange.SetMinMaxValues(0, 130);
        diyagram.AxisY.VisualRange.SetMinMaxValues(0, 130);
        diyagram.AxisY.WholeRange.SideMarginsValue = 0;

        // Arka planda seviye bantları: yeşil (düşük) → kırmızı (kritik).
        BantEkle(diyagram, 0, 25, RiskRenkleri.Dusuk);
        BantEkle(diyagram, 25, 60, RiskRenkleri.Orta);
        BantEkle(diyagram, 60, 100, RiskRenkleri.Yuksek);
        BantEkle(diyagram, 100, 125, RiskRenkleri.Kritik);
    }

    private static void BantEkle(XYDiagram diyagram, int alt, int ust, Color renk)
    {
        var bant = new Strip($"{alt}-{ust}", alt, ust);
        bant.FillStyle.FillMode = FillMode.Solid;
        bant.Color = Color.FromArgb(45, renk);
        bant.ShowInLegend = false;
        diyagram.AxisY.Strips.Add(bant);
    }

    /// <summary>Seçili ekipman değişince risk geçmişi grafiği yeniden yüklenir.</summary>
    protected override async void SecimDegisti()
    {
        if (gridView.GetFocusedRow() is not RiskDegerlendirmesi secili)
        {
            grafikGecmis.DataSource = null;
            grpGecmis.Text = "Risk Geçmişi";
            memoOneriler.Text = string.Empty;
            return;
        }

        // Her öneri ayrı satırda gösterilir.
        memoOneriler.Text = secili.Oneriler?.Replace(". ", ".\r\n");
        grpOneriler.Text = $"Öneriler · {secili.HesaplamaYontemi}";

        // Hızlı satır değiştirirken sadece son seçimin sonucu ekrana basılır.
        int istek = ++_gecmisIstegi;
        try
        {
            // İki yöntemin puanları farklı ölçekte olduğundan sadece seçili kaydın yöntemiyle
            // yapılan hesaplamalar çizilir; yoksa yöntem değişince çizgi yapay olarak zıplar.
            var gecmis = (await _servis.GecmisAsync(secili.EkipmanId))
                .Where(r => r.HesaplamaYontemi == secili.HesaplamaYontemi)
                .ToList();
            if (IsDisposed || istek != _gecmisIstegi)
                return;
            grafikGecmis.DataSource = gecmis;
            grpGecmis.Text = $"Risk Geçmişi · {secili.Ekipman.Kod} · {secili.HesaplamaYontemi}";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                HataYoneticisi.Goster(ex, FindForm());
        }
    }
}
