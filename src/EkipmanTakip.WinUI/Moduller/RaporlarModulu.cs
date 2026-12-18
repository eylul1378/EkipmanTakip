using System.Diagnostics;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraPrinting.Preview;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Raporlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Raporlar ekranı: solda rapor listesi, üstte filtreler (tarih aralığı / ekipman), ortada sayfa önizlemesi.
/// Raporlar PDF'e aktarılabilir veya yazdırılabilir.
/// </summary>
public class RaporlarModulu : ModulKontrolu
{
    /// <summary>Listede görünen bir rapor ve nasıl oluşturulacağı.</summary>
    private sealed record RaporTanimi(string Ad, string Aciklama, string Ikon, bool TarihAraligi, bool EkipmanSecimi,
                                      Func<RaporlarModulu, Task<RaporBase>> Olustur);

    private static readonly RaporTanimi[] Tanimlar =
    {
        new("Arıza ve Maliyet", "Seçilen tarih aralığındaki arızalar, maliyet, duruş süresi ve en çok arızalanan ekipmanlar.",
            Ikonlar.Ariza, true, false,
            async m => new ArizaRaporuBelgesi(await m._servis.ArizaRaporuAsync(m.Baslangic, m.Bitis))),
        new("Bakım Uyumu", "Yapılan bakımlar, plana uyum oranı, teknisyenler ve geciken bakım planları.",
            Ikonlar.BakimKaydi, true, false,
            async m => new BakimRaporuBelgesi(await m._servis.BakimRaporuAsync(m.Baslangic, m.Bitis))),
        new("Risk ve Yapay Zeka", "Tüm ekipmanların FMEA risk durumu, 30 günlük arıza tahmini ve öneriler.",
            Ikonlar.Risk, false, false,
            async m =>
            {
                await new ArizaTahminServisi().HazirlaAsync(); // model başarısı da raporda yer alır
                return new RiskRaporuBelgesi(await m._servis.RiskRaporuAsync());
            }),
        new("Ekipman Geçmiş Kartı", "Seçilen ekipmanın bilgileri, risk durumu, bakım planları, arıza ve bakım geçmişi.",
            Ikonlar.Ekipman, false, true,
            async m => new EkipmanKartiBelgesi(await m._servis.EkipmanKartiAsync(m.SeciliEkipmanId))),
    };

    private static readonly (string Ad, Func<DateTime, DateTime> Baslangic)[] HizliAraliklar =
    {
        ("Bu ay", b => new DateTime(b.Year, b.Month, 1)),
        ("Son 3 ay", b => b.AddMonths(-3).AddDays(1)),
        ("Son 6 ay", b => b.AddMonths(-6).AddDays(1)),
        ("Son 12 ay", b => b.AddYears(-1).AddDays(1)),
        ("Bu yıl", b => new DateTime(b.Year, 1, 1)),
    };

    private readonly RaporServisi _servis = new();
    private RaporTanimi _secili = Tanimlar[0];
    private RaporBase? _rapor;
    private bool _yukleniyor;

    private readonly RibbonControl ribbon = new()
    {
        AllowMinimizeRibbon = false,
        RibbonStyle = RibbonControlStyle.Office2019,
        ShowApplicationButton = DevExpress.Utils.DefaultBoolean.False,
        ShowDisplayOptionsMenuButton = DevExpress.Utils.DefaultBoolean.False,
        ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.False,
        ShowPageHeadersMode = ShowPageHeadersMode.Hide,
        ShowQatLocationSelector = false,
        ShowToolbarCustomizeItem = false,
        ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden,
    };
    private readonly AccordionControl liste = new() { Name = "raporListesi", Dock = DockStyle.Left, Width = 270 };
    private readonly PanelControl pnlFiltre = new() { Dock = DockStyle.Top, Height = 54, Padding = new Padding(10, 10, 10, 6) };
    private readonly LabelControl lblAralik = new() { Text = "Tarih aralığı:" };
    private readonly DateEdit dtBaslangic = new() { Name = "dtBaslangic", Width = 135 };
    private readonly DateEdit dtBitis = new() { Name = "dtBitis", Width = 135 };
    private readonly ComboBoxEdit cmbHizli = new() { Name = "cmbHizliAralik", Width = 120 };
    private readonly LabelControl lblEkipman = new() { Text = "Ekipman:" };
    private readonly SearchLookUpEdit cmbEkipman = new() { Name = "cmbEkipman", Width = 320 };
    private readonly SimpleButton btnOlustur = new() { Name = "btnRaporuOlustur", Text = "Raporu Oluştur", Width = 160, Height = 30 };
    private readonly DocumentViewer onizleme = new() { Name = "raporOnizleme", Dock = DockStyle.Fill };

    public RaporlarModulu()
    {
        RibbonHazirla();
        ListeyiHazirla();
        FiltreleriHazirla();

        Controls.Add(onizleme);
        Controls.Add(pnlFiltre);
        Controls.Add(liste);
        Controls.Add(ribbon); // en son eklenen en üste yerleşir
    }

    public override string Baslik => "Raporlar";

    private DateTime Baslangic => dtBaslangic.DateTime.Date;
    private DateTime Bitis => dtBitis.DateTime.Date;
    private int SeciliEkipmanId => cmbEkipman.EditValue is int id ? id : throw new Business.Dogrulama.DogrulamaHatasi("Ekipman seçiniz.");

    public override async Task YukleAsync()
    {
        var ekipmanlar = await new EkipmanServisi().DetayliListeleAsync();
        if (IsDisposed)
            return;
        cmbEkipman.Properties.DataSource = ekipmanlar;
        cmbEkipman.EditValue = ekipmanlar.FirstOrDefault()?.Id;
        await RaporuOlusturAsync();
    }

    // ---- Kurulum ----

    private void RibbonHazirla()
    {
        var sayfa = new RibbonPage("Raporlar");
        var grpRapor = new RibbonPageGroup("Rapor") { AllowTextClipping = false };
        var grpAktar = new RibbonPageGroup("Dışa Aktar") { AllowTextClipping = false };
        sayfa.Groups.AddRange(new[] { grpRapor, grpAktar });
        ribbon.Pages.Add(sayfa);

        BarButtonItem Dugme(RibbonPageGroup grup, string baslik, string ikon, Func<Task> islem)
        {
            var d = new BarButtonItem(ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
            d.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
            d.ItemClick += async (_, _) => await islem();
            grup.ItemLinks.Add(d);
            return d;
        }

        Dugme(grpRapor, "Raporu Oluştur", Ikonlar.Yenile, RaporuOlusturAsync);
        Dugme(grpAktar, "PDF'e Aktar", Ikonlar.Pdf, () => { PdfeAktar(); return Task.CompletedTask; });
        Dugme(grpAktar, "Yazdır", Ikonlar.Yazdir, () => { Yazdir(); return Task.CompletedTask; });
    }

    private void ListeyiHazirla()
    {
        // Öğeler doğrudan listeye eklenir (kapanabilen bir grup içinde değil).
        liste.AllowItemSelection = true;
        liste.RootDisplayMode = AccordionControlRootDisplayMode.Default;
        foreach (var tanim in Tanimlar)
        {
            var oge = new AccordionControlElement(ElementStyle.Item) { Text = tanim.Ad, Hint = tanim.Aciklama, Tag = tanim, Name = "rapor" + tanim.Ad };
            oge.ImageOptions.SvgImage = Ikonlar.Getir(tanim.Ikon);
            oge.ImageOptions.SvgImageSize = new Size(24, 24);
            liste.Elements.Add(oge);
        }
        liste.SelectedElement = liste.Elements[0];
        liste.ElementClick += async (_, e) =>
        {
            if (e.Element.Tag is RaporTanimi tanim && tanim != _secili)
            {
                _secili = tanim;
                FiltreleriGoster();
                await RaporuOlusturAsync();
            }
        };
    }

    private void FiltreleriHazirla()
    {
        foreach (var (ad, _) in HizliAraliklar)
            cmbHizli.Properties.Items.Add(ad);
        cmbHizli.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        cmbHizli.SelectedIndexChanged += (_, _) =>
        {
            if (cmbHizli.SelectedIndex < 0)
                return;
            dtBitis.DateTime = DateTime.Today;
            dtBaslangic.DateTime = HizliAraliklar[cmbHizli.SelectedIndex].Baslangic(DateTime.Today);
        };
        cmbHizli.SelectedIndex = 1; // Son 3 ay

        EkipmanSecici.Hazirla(cmbEkipman);
        btnOlustur.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Yenile);
        btnOlustur.ImageOptions.SvgImageSize = new Size(16, 16);
        btnOlustur.Click += async (_, _) => await RaporuOlusturAsync();

        pnlFiltre.Controls.AddRange(new Control[] { lblAralik, dtBaslangic, dtBitis, cmbHizli, lblEkipman, cmbEkipman, btnOlustur });
        FiltreleriGoster();
    }

    /// <summary>Seçili rapora göre tarih aralığı veya ekipman seçimi gösterilir.</summary>
    private void FiltreleriGoster()
    {
        // Görünen kontroller soldan sağa sırayla dizilir.
        var tarih = new Control[] { lblAralik, dtBaslangic, dtBitis, cmbHizli };
        var ekipman = new Control[] { lblEkipman, cmbEkipman };
        foreach (var k in tarih)
            k.Visible = _secili.TarihAraligi;
        foreach (var k in ekipman)
            k.Visible = _secili.EkipmanSecimi;

        var gorunenler = (_secili.TarihAraligi ? tarih : [])
            .Concat(_secili.EkipmanSecimi ? ekipman : [])
            .Append(btnOlustur);
        int x = 10;
        foreach (var k in gorunenler)
        {
            k.Location = new Point(x, k is LabelControl ? 18 : k is SimpleButton ? 11 : 13);
            x += k.Width + (k is LabelControl ? 6 : k == dtBaslangic ? 4 : 14);
        }
    }

    // ---- İşlemler ----

    private async Task RaporuOlusturAsync()
    {
        if (_yukleniyor)
            return;
        _yukleniyor = true;
        var bekleme = SplashScreenManager.ShowOverlayForm(onizleme);
        try
        {
            var rapor = await _secili.Olustur(this);
            await rapor.CreateDocumentAsync();
            if (IsDisposed)
            {
                rapor.Dispose();
                return;
            }
            var eski = _rapor;
            _rapor = rapor;
            onizleme.DocumentSource = rapor;
            onizleme.SelectFirstPage(); // yeni rapor hep ilk sayfadan başlar
            eski?.Dispose();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                HataYoneticisi.Goster(ex, FindForm());
        }
        finally
        {
            SplashScreenManager.CloseOverlayForm(bekleme);
            _yukleniyor = false;
        }
    }

    private void PdfeAktar()
    {
        if (_rapor == null)
            return;
        var gecersiz = Path.GetInvalidFileNameChars();
        using var pencere = new XtraSaveFileDialog
        {
            Filter = "PDF dosyası (*.pdf)|*.pdf",
            FileName = new string(_rapor.DosyaAdi.Select(c => gecersiz.Contains(c) ? '-' : c).ToArray()) + ".pdf",
        };
        if (pencere.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            _rapor.ExportToPdf(pencere.FileName);
        }
        catch (IOException)
        {
            XtraMessageBox.Show(FindForm(), "PDF kaydedilemedi. Dosya başka bir programda açık olabilir.",
                                "PDF'e Aktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (XtraMessageBox.Show(FindForm(), "PDF kaydedildi. Şimdi açılsın mı?", "PDF'e Aktar",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
    }

    private void Yazdir()
    {
        if (_rapor != null)
            new ReportPrintTool(_rapor).PrintDialog();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _rapor?.Dispose();
        base.Dispose(disposing);
    }
}
