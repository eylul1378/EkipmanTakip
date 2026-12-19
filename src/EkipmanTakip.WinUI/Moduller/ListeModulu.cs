using System.Collections;
using System.Diagnostics;
using System.Globalization;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Links;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;

namespace EkipmanTakip.WinUI.Moduller;

/// <summary>
/// Kayıt listeleyen tüm ekranların ortak temel sınıfı.
/// Üstte Ribbon şerit (Yeni, Düzenle, Sil, Yenile, Excel, PDF), altında arama kutusu ve tablo bulunur.
/// Alt sınıflar sadece "hangi veri, hangi sütunlar, hangi form" sorularını cevaplar;
/// düğmelerin, aramanın ve dışa aktarmanın kodu burada bir kez yazılmıştır.
/// </summary>
public partial class ListeModulu : ModulKontrolu
{
    protected static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private bool _sutunlarHazir;
    private bool _yuklendi;

    public ListeModulu()
    {
        InitializeComponent();
        btnEkle.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Ekle);
        btnDuzenle.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Duzenle);
        btnSil.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Sil);
        btnYenile.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Yenile);
        btnExcel.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Excel);
        btnPdf.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Pdf);

        // Yazdırma / PDF görünümü: küçük yazı, uzun metinler alt satıra kayar.
        gridView.OptionsPrint.AutoWidth = true;
        gridView.OptionsPrint.UsePrintStyles = true;
        gridView.AppearancePrint.HeaderPanel.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
        gridView.AppearancePrint.HeaderPanel.TextOptions.WordWrap = WordWrap.Wrap;
        gridView.AppearancePrint.Row.Font = new Font("Segoe UI", 8F);
        gridView.AppearancePrint.Row.TextOptions.WordWrap = WordWrap.Wrap;

        // Ferah tablo görünümü; durum gibi sütunlar renkli rozet olarak çizilir.
        ModernGorunum.Tablo(gridView, RozetRengi);

        // Satır numarası aynı kalsa da (ör. arama sonrası 0. satırda başka kayıt) seçili kayıt değişirse tetiklenir.
        gridView.FocusedRowObjectChanged += (_, _) => SecimDegisti();
    }

    // ---- Alt sınıfların ezdiği (override) metotlar ----

    /// <summary>Ekle / Düzenle / Sil düğmelerini görmek için gereken yetki.</summary>
    protected virtual Yetki DuzenlemeYetkisi => Yetki.EkipmanYonetimi;

    /// <summary>Tabloda gösterilecek kayıtları getirir.</summary>
    protected virtual Task<IList> VerileriGetirAsync() => Task.FromResult<IList>(new List<object>());

    /// <summary>Tablonun sütunlarını tanımlar (ilk yüklemede bir kez çağrılır).</summary>
    protected virtual void SutunlariOlustur() { }

    /// <summary>Yeni kayıt (secili = null) veya düzenleme için açılacak formu oluşturur.</summary>
    protected virtual Task<KayitFormu?> FormOlusturAsync(BaseEntity? secili) => Task.FromResult<KayitFormu?>(null);

    /// <summary>Seçili kaydı siler.</summary>
    protected virtual Task SilAsync(BaseEntity secili) => Task.CompletedTask;

    /// <summary>Veritabanında olmayan, hesaplanarak gösterilen sütunların değeri.</summary>
    protected virtual object? HesaplananDeger(object satir, string alan) => null;

    /// <summary>Enum olmayan bir hücrenin rozet rengi (ör. bakım planında "12 gün gecikti"); rozet yoksa null.</summary>
    protected virtual Color? RozetRengi(object satir, string alan) => null;

    /// <summary>Satırın görünümünü belirler (ör. kapanmış kayıt gri).</summary>
    protected virtual void SatirStili(object satir, RowStyleEventArgs e) { }

    /// <summary>Tabloda seçili satır değişince çağrılır (ör. düğmeleri seçili kayda göre açıp kapatmak için).</summary>
    protected virtual void SecimDegisti() { }

    /// <summary>Kayıtlar silinebilir mi? Silinmemesi gereken kayıtlarda (ör. arıza geçmişi) Sil düğmesi gizlenir.</summary>
    protected virtual bool SilinebilirMi => true;

    /// <summary>Ekranda Yeni / Düzenle / Sil işlemleri var mı (ör. risk ve tahmin kayıtları elle eklenmez).</summary>
    protected virtual bool KayitIslemleriVar => true;

    /// <summary>Sil düğmesine basınca sorulan onay sorusu.</summary>
    protected virtual string SilmeSorusu(BaseEntity kayit) => $"\"{kayit}\" kaydı silinsin mi?";

    // ---- Ortak davranış ----

    public override async Task YukleAsync()
    {
        // Yetkisi olmayan kullanıcı Yeni / Düzenle / Sil düğmelerini görmez. Sade şerit grup gizlemeyi
        // her zaman yansıtmadığı için düğmeler de tek tek gizlenir.
        bool kayitIslemleri = KayitIslemleriVar && Oturum.YetkiliMi(DuzenlemeYetkisi);
        grpKayit.Visible = kayitIslemleri;
        btnEkle.Visibility = kayitIslemleri ? BarItemVisibility.Always : BarItemVisibility.Never;
        btnDuzenle.Visibility = btnEkle.Visibility;
        btnSil.Visibility = kayitIslemleri && SilinebilirMi ? BarItemVisibility.Always : BarItemVisibility.Never;
        await VerileriYenileAsync();
        _yuklendi = true;
    }

    /// <summary>Seçili kayıt. Tablo dışında görünümü olan ekranlar (ör. takvim) bunu ezebilir.</summary>
    protected virtual BaseEntity? SeciliKayit => gridView.GetFocusedRow() as BaseEntity;

    /// <summary>Verileri yeniden yükler; mümkünse önceki (veya verilen) kayıt seçili kalır.</summary>
    protected async Task VerileriYenileAsync(int? secilecekId = null)
    {
        if (IsDisposed)
            return;
        secilecekId ??= SeciliKayit?.Id;
        var liste = await VerileriGetirAsync();

        // Veriler gelene kadar başka ekrana geçildiyse bu ekran kapatılmıştır; tabloya dokunulmaz.
        if (IsDisposed)
            return;

        bool ilkYukleme = !_sutunlarHazir;
        if (ilkYukleme)
        {
            SutunlariOlustur();
            _sutunlarHazir = true;
        }

        gridControl.DataSource = liste;
        if (ilkYukleme)
        {
            gridView.BestFitColumns();
            RozetSutunlariniGenislet();
        }

        if (secilecekId.HasValue)
            KaydiSec(secilecekId.Value);

        lblKayitSayisi.Text = $"{liste.Count} kayıt";
        SecimDegisti();
    }

    private void KaydiSec(int id)
    {
        for (int i = 0; i < gridView.RowCount; i++)
        {
            int satir = gridView.GetVisibleRowHandle(i);
            if (gridView.GetRow(satir) is BaseEntity kayit && kayit.Id == id)
            {
                gridView.FocusedRowHandle = satir;
                return;
            }
        }
    }

    // ---- Sütun tanımlama yardımcıları ----

    protected GridColumn SutunEkle(string alan, string baslik)
        => gridView.Columns.AddVisible(alan, baslik);

    protected GridColumn TarihSutunuEkle(string alan, string baslik)
    {
        var sutun = SutunEkle(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.DateTime;
        sutun.DisplayFormat.FormatString = "dd.MM.yyyy";
        return sutun;
    }

    protected GridColumn SayiSutunuEkle(string alan, string baslik, string bicim)
    {
        var sutun = SutunEkle(alan, baslik);
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = bicim;
        sutun.DisplayFormat.Format = Tr;
        return sutun;
    }

    protected GridColumn HesaplananSutunEkle(string alan, string baslik, UnboundColumnType tur)
    {
        var sutun = SutunEkle(alan, baslik);
        sutun.UnboundType = tur;
        return sutun;
    }

    /// <summary>Filtre panelindeki arama kutusunun yanına hızlı filtre ekler (ör. kategori seçimi).</summary>
    protected void FiltreEkle(ButtonEdit filtre, string bosYazi, int genislik)
    {
        filtre.Properties.NullText = bosYazi;
        filtre.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Delete) { ToolTip = "Filtreyi temizle" });
        filtre.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Delete)
                filtre.EditValue = null;
        };
        FiltreEkle((BaseEdit)filtre, genislik);
    }

    /// <summary>Filtre paneline herhangi bir düzenleyici ekler (ör. "Kapananları da göster" kutucuğu).
    /// Değeri değişince liste yeniden yüklenir.</summary>
    protected void FiltreEkle(BaseEdit filtre, int genislik)
    {
        filtre.EditValueChanged += async (_, _) =>
        {
            if (!_yuklendi)
                return;
            try
            {
                await VerileriYenileAsync();
            }
            catch (Exception ex)
            {
                HataYoneticisi.Goster(ex, FindForm());
            }
        };
        filtre.Size = new Size(genislik, 28);
        filtre.Margin = new Padding(3, 3, 12, 3);
        filtrePaneli.Controls.Add(filtre);
    }

    // ---- Ekrana özel Ribbon düğmeleri ----

    /// <summary>Ribbon'a, Kayıt grubunun hemen sağına yeni bir düğme grubu ekler.</summary>
    protected RibbonPageGroup GrupEkle(string baslik)
    {
        var grup = new RibbonPageGroup(baslik) { AllowTextClipping = false, ShowCaptionButton = false };
        sayfaIslemler.Groups.Insert(sayfaIslemler.Groups.IndexOf(grpKayit) + 1, grup);
        return grup;
    }

    /// <summary>
    /// Gruba büyük bir düğme ekler. Düğmeye basılınca verilen işlem çalışır;
    /// işlem başarılı olursa liste yenilenir, hata olursa kullanıcıya gösterilir.
    /// </summary>
    protected BarButtonItem DugmeEkle(RibbonPageGroup grup, string baslik, string ikon, Func<BaseEntity, Task<bool>> islem)
    {
        var dugme = new BarButtonItem(ribbon.Manager, baslik) { RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ItemClick += async (_, _) =>
        {
            if (SeciliKayit is not { } kayit)
            {
                XtraMessageBox.Show(FindForm(), "Lütfen önce bir kayıt seçin.", baslik,
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                if (await islem(kayit))
                    await VerileriYenileAsync(kayit.Id);
            }
            catch (Exception ex)
            {
                HataYoneticisi.Goster(ex, FindForm());
            }
        };
        grup.ItemLinks.Add(dugme);
        return dugme;
    }

    // ---- Düğmeler ----

    private async void btnEkle_ItemClick(object sender, ItemClickEventArgs e) => await FormAcAsync(null);

    private async void btnDuzenle_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (SeciliKayit is { } kayit)
            await FormAcAsync(kayit);
    }

    private async void gridView_DoubleClick(object? sender, EventArgs e)
    {
        var tiklanan = gridView.CalcHitInfo(gridControl.PointToClient(MousePosition));
        if (tiklanan.InRow && grpKayit.Visible && SeciliKayit is { } kayit)
            await FormAcAsync(kayit);
    }

    /// <summary>Yeni kayıt veya düzenleme formunu açar; kaydedilirse liste yenilenir.</summary>
    protected async Task FormAcAsync(BaseEntity? secili)
    {
        try
        {
            using var form = await FormOlusturAsync(secili);
            if (form != null && form.ShowDialog(FindForm()) == DialogResult.OK)
                await VerileriYenileAsync(form.KaydedilenId);
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private async void btnSil_ItemClick(object sender, ItemClickEventArgs e)
    {
        if (SeciliKayit is not { } kayit)
            return;

        var cevap = XtraMessageBox.Show(FindForm(), SilmeSorusu(kayit), "Onay",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        try
        {
            await SilAsync(kayit);
            await VerileriYenileAsync();
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private async void btnYenile_ItemClick(object sender, ItemClickEventArgs e)
    {
        try
        {
            await VerileriYenileAsync();
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private void btnExcel_ItemClick(object sender, ItemClickEventArgs e)
        => DisaAktar("xlsx", "Excel dosyası (*.xlsx)|*.xlsx", gridControl.ExportToXlsx);

    private void btnPdf_ItemClick(object sender, ItemClickEventArgs e)
        => DisaAktar("pdf", "PDF dosyası (*.pdf)|*.pdf", PdfOlustur);

    /// <summary>Tabloyu yatay A4 sayfaya, üstte başlık ve tarih, altta sayfa numarasıyla PDF'e aktarır.</summary>
    private void PdfOlustur(string dosya)
    {
        // Ekrandaki en az genişlik sınırları PDF'te diğer sütunları sıkıştırmasın diye geçici olarak kaldırılır.
        var enAzGenislikler = gridView.Columns.ToDictionary(s => s, s => s.MinWidth);
        foreach (var sutun in enAzGenislikler.Keys)
            sutun.MinWidth = 0;

        // Sığmayan uzun yazılar (ör. lokasyon) kesilmesin, hücre içinde alt satıra kaysın.
        var otomatikYukseklik = gridView.OptionsView.RowAutoHeight;
        gridView.OptionsView.RowAutoHeight = true;
        var cokSatirli = new RepositoryItemMemoEdit { WordWrap = true };
        var yaziSutunlari = gridView.Columns
            .Where(s => s.ColumnEdit == null && s.ColumnType == typeof(string))
            .ToList();
        foreach (var sutun in yaziSutunlari)
            sutun.ColumnEdit = cokSatirli;

        try
        {
            using var yazdirma = new PrintingSystem();
            using var link = new PrintableComponentLink(yazdirma)
            {
                Component = gridControl,
                Landscape = true,
                Margins = new System.Drawing.Printing.Margins(30, 30, 40, 40),
            };
            link.PageHeaderFooter = new PageHeaderFooter(
                new PageHeaderArea(new[] { Baslik, "", DateTime.Now.ToString("dd.MM.yyyy HH:mm") },
                                   new Font("Segoe UI", 11F, FontStyle.Bold), BrickAlignment.Near),
                new PageFooterArea(new[] { "Ekipman Takip Sistemi", "", "Sayfa [Page # of Pages #]" },
                                   new Font("Segoe UI", 8F), BrickAlignment.Near));
            link.CreateDocument();
            link.ExportToPdf(dosya);
        }
        finally
        {
            foreach (var (sutun, enAz) in enAzGenislikler)
                sutun.MinWidth = enAz;
            gridView.OptionsView.RowAutoHeight = otomatikYukseklik;
            foreach (var sutun in yaziSutunlari)
                sutun.ColumnEdit = null;
            cokSatirli.Dispose();
        }
    }

    /// <summary>Tabloyu (arama ve filtreler uygulanmış haliyle) seçilen dosyaya aktarır.</summary>
    private void DisaAktar(string uzanti, string dosyaTuru, Action<string> aktar)
    {
        using var pencere = new XtraSaveFileDialog
        {
            Filter = dosyaTuru,
            // Dosya adında saat de olduğu için her aktarım ayrı bir dosyaya kaydedilir.
            FileName = $"{Baslik} {DateTime.Now:yyyy-MM-dd HH.mm}.{uzanti}",
        };
        if (pencere.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            aktar(pencere.FileName);
        }
        catch (IOException)
        {
            XtraMessageBox.Show(FindForm(), "Dosya kaydedilemedi. Dosya başka bir programda açık olabilir.",
                                "Dışa Aktar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var cevap = XtraMessageBox.Show(FindForm(), "Dosya kaydedildi. Şimdi açılsın mı?", "Dışa Aktar",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Information);
        if (cevap == DialogResult.Yes)
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
    }

    // ---- Tablo olayları ----

    private void gridView_CustomColumnDisplayText(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        // Enum değerleri tabloda Türkçe adlarıyla görünür (Arizali → Arızalı).
        if (e.Value is Enum deger)
            e.DisplayText = deger.GorunenAd();
    }

    /// <summary>Rozetli sütunlar, rozetin kenar boşluğu sığsın diye biraz genişletilir.</summary>
    private void RozetSutunlariniGenislet()
    {
        if (gridView.RowCount == 0 || gridView.GetRow(gridView.GetVisibleRowHandle(0)) is not { } ilk)
            return;
        // Genişlik değişince tablo görünen sütun listesini yeniler; bu yüzden listenin kopyası üzerinde dönülür.
        foreach (var sutun in gridView.VisibleColumns.ToArray())
        {
            var deger = gridView.GetRowCellValue(gridView.GetVisibleRowHandle(0), sutun);
            if ((deger is Enum e && ModernGorunum.EnumRengi(e) != null) || RozetRengi(ilk, sutun.FieldName) != null)
                sutun.Width += 18;
        }
    }

    private void gridView_CustomUnboundColumnData(object? sender, CustomColumnDataEventArgs e)
    {
        if (e.IsGetData && e.Row != null)
            e.Value = HesaplananDeger(e.Row, e.Column.FieldName);
    }

    private void gridView_RowStyle(object? sender, RowStyleEventArgs e)
    {
        if (gridView.GetRow(e.RowHandle) is { } satir)
            SatirStili(satir, e);
    }
}
