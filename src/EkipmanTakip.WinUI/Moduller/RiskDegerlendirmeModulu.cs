using System.Collections;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Base;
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
    private const string MatrisAciklamasi = "↑ olasılık   → şiddet";

    private readonly RiskServisi _servis = new();
    private readonly ImageComboBoxEdit cmbSeviye = new() { Name = "cmbSeviyeFiltre" };

    private readonly ComboBoxEdit cmbYontem = new() { Name = "cmbYontem" };

    private readonly PanelControl pnlSag = new() { Dock = DockStyle.Right, Width = TemaYoneticisi.Px(350), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, Padding = new Padding(TemaYoneticisi.Px(14), 0, 0, 0) };
    private readonly KartPanel grpMatris = new() { Dock = DockStyle.Top, Height = TemaYoneticisi.Px(272), Text = "Risk matrisi", Aciklama = MatrisAciklamasi };
    private readonly RiskMatrisi matris = new() { Name = "riskMatrisi", Dock = DockStyle.Fill };
    private readonly KartPanel grpGecmis = new() { Dock = DockStyle.Fill, Text = "Risk geçmişi" };
    private readonly HtmlKart oneriKarti = new() { Name = "oneriler", Dock = DockStyle.Fill };
    private readonly PanelControl pnlOneriler = new() { Dock = DockStyle.Bottom, Height = TemaYoneticisi.Px(190), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder, Padding = new Padding(0, TemaYoneticisi.Px(14), 0, 0) };
    private readonly ChartControl grafikGecmis = new() { Name = "grafikRiskGecmisi", Dock = DockStyle.Fill };

    private List<RiskDegerlendirmesi> _tumu = new();
    private int _gecmisIstegi;
    private RiskDegerlendirmesi? _oneriKaydi;

    public RiskDegerlendirmeModulu()
    {
        EnumYardimcisi.Doldur<RiskSeviyesi>(cmbSeviye.Properties.Items);
        FiltreEkle(cmbSeviye, "Tüm seviyeler", 180);

        // Hesaplama yöntemi filtrelerin yanında seçilir; "Riskleri hesapla" başlıktaki ana düğmedir.
        foreach (var yontem in RiskServisi.Yontemler)
            cmbYontem.Properties.Items.Add(yontem.Ad);
        cmbYontem.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
        cmbYontem.EditValue = RiskServisi.Yontemler[0].Ad;
        cmbYontem.ToolTip = "Riskleri hesaplarken kullanılacak yöntem";
        cmbYontem.Width = TemaYoneticisi.Px(190);
        filtrePaneli.Controls.Add(cmbYontem);
        sayfaBasligi.Ekle(new Komut("Riskleri hesapla", Ikonlar.Hesapla, RiskleriHesaplaAsync, KomutTuru.Birincil));

        // Sağ panel: üstte matris, altta seçili ekipmanın risk geçmişi.
        grpMatris.Controls.Add(matris);
        grpGecmis.Controls.Add(grafikGecmis);
        pnlOneriler.Controls.Add(oneriKarti);
        OnerileriYaz(null);
        pnlSag.Controls.Add(grpGecmis);
        pnlSag.Controls.Add(pnlOneriler);
        pnlSag.Controls.Add(new PanelControl { Dock = DockStyle.Top, Height = TemaYoneticisi.Px(14), BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder });
        pnlSag.Controls.Add(grpMatris);
        Controls.Add(pnlSag);
        Controls.SetChildIndex(pnlSag, 1); // tablonun sağına, arama kutusunun altına yerleşsin

        pnlSag.SizeChanged += (_, _) => SagPaneliYerlestir();
        matris.HucreSecildi += (_, secili) => MatrisFiltresiUygula(secili);
        GrafigiHazirla();
        gridView.CustomDrawCell += PuaniCiz;
    }

    /// <summary>Alçak ekranda önce öneriler kısalır (kaydırılabilir), hâlâ sığmıyorsa geçmiş grafiği gizlenir.</summary>
    private void SagPaneliYerlestir()
    {
        int kalan = pnlSag.Height - grpMatris.Height - TemaYoneticisi.Px(14), grafik = TemaYoneticisi.Px(125);
        int oneri = Math.Min(TemaYoneticisi.Px(190), kalan - grafik);
        grpGecmis.Visible = oneri >= TemaYoneticisi.Px(95);
        pnlOneriler.Height = grpGecmis.Visible ? oneri : Math.Max(TemaYoneticisi.Px(95), kalan);
        OnerileriYaz(_oneriKaydi);
    }

    private void PuaniCiz(object? sender, RowCellCustomDrawEventArgs e)
    {
        if (e.Column?.FieldName == nameof(RiskDegerlendirmesi.RiskPuani) && gridView.GetRow(e.RowHandle) is RiskDegerlendirmesi r)
            ModernGorunum.CubukCiz(e, (double)r.RiskPuani / EkipmanDetayPaneli.EnYuksekPuan, RiskRenkleri.EkranRengi(r.RiskSeviyesi), r.RiskPuani.ToString());
    }

    public override string Baslik => "Risk değerlendirme";

    protected override Yetki DuzenlemeYetkisi => Yetki.RiskDegerlendirme;

    protected override bool SilinebilirMi => false;

    // Risk kayıtları elle eklenip düzenlenmez; sadece hesaplanır.
    protected override bool KayitIslemleriVar => false;

    // ---- Liste ----

    protected override async Task<IList> VerileriGetirAsync()
    {
        _tumu = await _servis.SonDegerlendirmelerAsync();
        // Yapay zeka tahmini henüz yazılmamış kayıt varsa (ör. program ilk kez kurulduğunda) önce tahminler yazılır.
        if (_tumu.Any(r => r.YapayZekaTahmini == null))
        {
            await new ArizaTahminServisi().TahminleriGetirAsync();
            _tumu = await _servis.SonDegerlendirmelerAsync();
        }
        matris.Doldur(_tumu.Select(r => (r.Olasilik, r.Siddet)));
        return cmbSeviye.EditValue is RiskSeviyesi seviye
            ? _tumu.Where(r => r.RiskSeviyesi == seviye).ToList()
            : _tumu;
    }

    protected override void SutunlariOlustur()
    {
        SutunEkle("Ekipman.Kod", "Ekipman").MinWidth = 85;
        SutunEkle("Ekipman.Ad", "Ekipman Adı").MinWidth = 135;
        SutunEkle("Ekipman.Kategori.Ad", "Kategori").MinWidth = 105;
        SutunEkle("Ekipman.Kritiklik", "Kritiklik").MinWidth = 100;
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.Olasilik), "Olasılık", "0").MinWidth = 88;
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.Siddet), "Şiddet", "0").MinWidth = 80;
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.Tespit), "Tespit", "0").MinWidth = 62;

        // Risk puanı 0-125 arası bir çubukla gösterilir (bkz. PuaniCiz).
        SutunEkle(nameof(RiskDegerlendirmesi.RiskPuani), "Risk Puanı").MinWidth = 120;

        SutunEkle(nameof(RiskDegerlendirmesi.RiskSeviyesi), "Seviye").MinWidth = 80;
        // Yapay zekanın 30 günlük arıza olasılığı (Yapay Zeka Tahmini ekranıyla aynı değer).
        SayiSutunuEkle(nameof(RiskDegerlendirmesi.YapayZekaTahmini), "YZ Tahmini", "P0").MinWidth = 105;

        // Aşağıdakiler sağdaki kartlarda zaten var; ekranda yer kaplamaz ama Excel ve PDF dosyasına yazılır.
        var tarih = TarihSutunuEkle(nameof(RiskDegerlendirmesi.DegerlendirmeTarihi), "Hesaplama");
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        SadeceDosyada(tarih);
        SadeceDosyada(SutunEkle(nameof(RiskDegerlendirmesi.HesaplamaYontemi), "Yöntem"));
        SadeceDosyada(SutunEkle(nameof(RiskDegerlendirmesi.Oneriler), "Öneriler"));
    }

    /// <summary>Matriste bir kutu seçilince liste o olasılık-şiddet çiftine süzülür.</summary>
    private void MatrisFiltresiUygula((int Olasilik, int Siddet)? secili)
    {
        gridView.ActiveFilterString = secili is { } k
            ? $"[{nameof(RiskDegerlendirmesi.Olasilik)}] = {k.Olasilik} AND [{nameof(RiskDegerlendirmesi.Siddet)}] = {k.Siddet}"
            : string.Empty;
        grpMatris.Aciklama = secili is { } s
            ? $"Olasılık {s.Olasilik}, şiddet {s.Siddet} seçili"
            : MatrisAciklamasi;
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

    /// <summary>Sağ alttaki kart: hesaplamanın ürettiği öneriler, her biri ayrı satırda.</summary>
    private void OnerileriYaz(RiskDegerlendirmesi? kayit)
    {
        _oneriKaydi = kayit;
        var satirlar = (kayit?.Oneriler ?? "").Split(". ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(o => $"<div class='on'><div class='nk'></div><div class='oy'>{HtmlKutu.Metin(o.TrimEnd('.'))}</div></div>");
        oneriKarti.KartYaz(
            HtmlKart.BaslikSatiri("Öneriler", $"<div class='sn'>{HtmlKutu.Metin(kayit?.HesaplamaYontemi)}</div>") +
            $"<div class='ona' style='height:{Math.Max(40, (int)(oneriKarti.Height / TemaYoneticisi.EkranOlcegi) - TemaYoneticisi.Css(66))}px'>{string.Concat(satirlar)}</div>",
            """
            .ona{padding:0px 14px 0px 18px;overflow-y:auto;}
            .on{display:flex;margin-bottom:6px;}
            .nk{width:7px;height:7px;margin:6px 10px 0px 0px;border-radius:4px;background-color:~Vurgu;}
            .oy{flex-grow:1;flex-basis:0px;}
            """);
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
        diyagram.AxisY.WholeRange.SetMinMaxValues(0, 145);
        diyagram.AxisY.VisualRange.SetMinMaxValues(0, 145);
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
            grpGecmis.Text = "Risk geçmişi";
            OnerileriYaz(null);
            return;
        }

        OnerileriYaz(secili);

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
            grpGecmis.Text = $"Risk geçmişi · {secili.Ekipman.Kod} · {secili.HesaplamaYontemi}";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                HataYoneticisi.Goster(ex, FindForm());
        }
    }
}
