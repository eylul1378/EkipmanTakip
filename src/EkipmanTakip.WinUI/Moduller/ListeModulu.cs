using System.Collections;
using System.Globalization;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.Utils.Text;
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
/// Üstte sayfa başlığı ve ana düğmeler (Yeni, Yenile, Dışa aktar), altında arama ve filtreler, en altta tablo kartı
/// bulunur. Kartın üst şeridindeki düğmeler (Düzenle, Sil...) seçili kayıt için çalışır.
/// Alt sınıflar sadece "hangi veri, hangi sütunlar, hangi form" sorularını cevaplar;
/// düğmelerin, aramanın ve dışa aktarmanın kodu burada bir kez yazılmıştır.
/// </summary>
public partial class ListeModulu : ModulKontrolu
{
    protected static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    private bool _sutunlarHazir;
    private bool _yuklendi;

    // Başlıktaki düğmeler
    protected readonly Komut btnEkle;
    protected readonly Komut btnYenile;
    protected readonly Komut btnDisaAktar;

    // Seçili kayıt için çalışan düğmeler (tablo kartının üst şeridinde)
    protected readonly Komut btnDuzenle;
    protected readonly Komut btnSil;

    public ListeModulu()
    {
        InitializeComponent();
        filtrePaneli.Height = TemaYoneticisi.Px(46);
        filtrePaneli.Padding = new Padding(0, 0, 0, TemaYoneticisi.Px(10));
        aramaKutusu.Width = TemaYoneticisi.Px(230);
        btnYenile = sayfaBasligi.Ekle(new Komut("Yenile", Ikonlar.Yenile, () => VerileriYenileAsync(), KomutTuru.Simge));
        btnDisaAktar = sayfaBasligi.Ekle(new Komut("Dışa aktar", Ikonlar.Indir, () => { })
        {
            AltKomutlar = new[]
            {
                new Komut("Excel'e aktar", Ikonlar.Excel, () => DisaAktar("xlsx", "Excel dosyası (*.xlsx)|*.xlsx", gridControl.ExportToXlsx)),
                new Komut("PDF'e aktar", Ikonlar.Pdf, () => DisaAktar("pdf", "PDF dosyası (*.pdf)|*.pdf", PdfOlustur)),
            },
        });
        btnEkle = sayfaBasligi.Ekle(new Komut("Yeni kayıt", Ikonlar.Ekle, () => FormAcAsync(null), KomutTuru.Birincil));

        btnDuzenle = DugmeEkle("Düzenle", Ikonlar.Duzenle, async kayit => { await FormAcAsync(kayit); return false; });
        btnSil = DugmeEkle("Sil", Ikonlar.Sil, SorupSilAsync);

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
        gridView.FocusedRowObjectChanged += (_, _) => SecimYenilendi();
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
        // Yetkisi olmayan kullanıcı Yeni / Düzenle / Sil düğmelerini görmez.
        bool kayitIslemleri = KayitIslemiYapabilir;
        btnEkle.Gorunur = kayitIslemleri;
        btnDuzenle.Gorunur = kayitIslemleri;
        btnSil.Gorunur = kayitIslemleri && SilinebilirMi;
        kayitSeridi.Visible = _seritKomutlari.Any(k => k.Gorunur);
        await VerileriYenileAsync();
        _yuklendi = true;
    }

    private bool KayitIslemiYapabilir => KayitIslemleriVar && Oturum.YetkiliMi(DuzenlemeYetkisi);

    /// <summary>Ekran bir kayıt seçilerek açıldıysa o kayda gidilir; yeni kayıt istendiyse formu açılır.</summary>
    public override async Task HedefeGitAsync(EkranHedefi hedef)
    {
        if (hedef.KayitId is { } id)
            KaydiSec(id);
        if (hedef.YeniKayit && btnEkle.Gorunur)
            await FormAcAsync(null);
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
            using var g = gridControl.CreateGraphics();
            foreach (GridColumn sutun in gridView.Columns)
                // Büyük yazı boyutunda sütunlar da genişler; başlık, filtre simgesi çıkınca da kesilmez.
                sutun.MinWidth = Math.Max((int)(sutun.MinWidth * TemaYoneticisi.Olcek),
                    ModernGorunum.BaslikGenisligi(g, sutun.GetCaption(), gridView.Appearance.HeaderPanel.Font));
            _sutunlarHazir = true;
        }

        gridControl.DataSource = liste;
        if (ilkYukleme)
        {
            gridView.BestFitColumns();
            RozetSutunlariniGenislet();
            foreach (var sutun in gridView.VisibleColumns.ToArray())
            {
                int bosluk = ModernGorunum.SayiSonuBoslugu(sutun);
                sutun.MinWidth += bosluk;
                sutun.Width += bosluk;
            }
        }

        if (secilecekId.HasValue)
            KaydiSec(secilecekId.Value);

        sayfaBasligi.Bilgi = OzetYazisi(liste);
        SecimYenilendi();
    }

    /// <summary>Başlığın altındaki kısa bilgi.</summary>
    protected virtual string OzetYazisi(IList liste) => $"{liste.Count} kayıt";

    /// <summary>Kartın üst şeridine seçili kaydın adı yazılır; düğmeler seçime göre açılıp kapanır.</summary>
    protected void SecimYenilendi()
    {
        var secili = SeciliKayit;
        kayitSeridi.Bilgi = secili?.ToString() ?? "Kayıt seçilmedi";
        btnDuzenle.Etkin = secili != null;
        btnSil.Etkin = secili != null;
        foreach (var komut in _seritKomutlari)
            komut.Etkin = secili != null;
        SecimDegisti();
    }

    protected virtual void KaydiSec(int id)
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
        SagaYasla(sutun);
        return sutun;
    }

    /// <summary>Sayı sütununun başlığı da sayılar gibi sağa yaslanır; başlık ile değer alt alta durur.</summary>
    private static void SagaYasla(GridColumn sutun)
    {
        sutun.AppearanceHeader.TextOptions.HAlignment = sutun.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
        sutun.AppearanceHeader.Options.UseTextOptions = sutun.AppearanceCell.Options.UseTextOptions = true;
    }

    // Yer kazanmak için ekranda gizli duran, Excel ve PDF dosyasına ise yazılan sütunlar.
    private readonly List<(GridColumn Sutun, int Sira)> _dosyaSutunlari = new();

    /// <summary>Sütun tabloda gösterilmez (ör. detay kartında zaten var) ama dışa aktarılan dosyada yer alır.</summary>
    /// <param name="sira">Dosyadaki yeri; verilmezse tanımlandığı sırayla en sona yazılır.</param>
    protected void SadeceDosyada(GridColumn sutun, int sira = -1)
    {
        sutun.Visible = false;
        _dosyaSutunlari.Add((sutun, sira));
    }

    protected GridColumn HesaplananSutunEkle(string alan, string baslik, UnboundColumnType tur)
    {
        var sutun = SutunEkle(alan, baslik);
        sutun.UnboundType = tur;
        if (tur != UnboundColumnType.String)
            SagaYasla(sutun);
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

    /// <summary>Filtre değişince listeyi yeniden yükler (ekran ilk açılırken bir şey yapmaz).</summary>
    protected async Task FiltreyiUygulaAsync()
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
    }

    /// <summary>Filtre paneline herhangi bir düzenleyici ekler (ör. "Kapananları da göster" kutucuğu).
    /// Değeri değişince liste yeniden yüklenir.</summary>
    protected void FiltreEkle(BaseEdit filtre, int genislik)
    {
        filtre.EditValueChanged += async (_, _) => await FiltreyiUygulaAsync();
        filtre.Width = TemaYoneticisi.Px(genislik);
        filtre.Margin = new Padding(0, 0, 10, 0);
        filtrePaneli.Controls.Add(filtre);
    }

    // ---- Ekrana özel düğmeler ----

    private readonly List<Komut> _seritKomutlari = new();

    /// <summary>
    /// Kartın üst şeridine seçili kayıt için çalışan bir düğme ekler. İşlem başarılı olursa (true) liste
    /// yenilenir, hata olursa kullanıcıya gösterilir.
    /// </summary>
    protected Komut DugmeEkle(string baslik, string ikon, Func<BaseEntity, Task<bool>> islem, KomutTuru tur = KomutTuru.Normal, int sira = -1)
    {
        var komut = new Komut(baslik, ikon, async () =>
        {
            if (SeciliKayit is { } kayit && await islem(kayit))
            {
                await VerileriYenileAsync(kayit.Id);
                VeriDegistiBildir();
            }
        }, tur);
        _seritKomutlari.Insert(sira < 0 ? _seritKomutlari.Count : sira, komut);
        return kayitSeridi.Ekle(komut, sira);
    }

    private async void gridView_DoubleClick(object? sender, EventArgs e)
    {
        var tiklanan = gridView.CalcHitInfo(gridControl.PointToClient(MousePosition));
        if (tiklanan.InRow && KayitIslemiYapabilir && SeciliKayit is { } kayit)
            await FormAcAsync(kayit);
    }

    /// <summary>Yeni kayıt veya düzenleme formunu açar; kaydedilirse liste yenilenir.</summary>
    protected async Task FormAcAsync(BaseEntity? secili)
    {
        try
        {
            using var form = await FormOlusturAsync(secili);
            if (form != null && form.ShowDialog(FindForm()) == DialogResult.OK)
            {
                await VerileriYenileAsync(form.KaydedilenId);
                VeriDegistiBildir();
            }
        }
        catch (Exception ex)
        {
            HataYoneticisi.Goster(ex, FindForm());
        }
    }

    private async Task<bool> SorupSilAsync(BaseEntity kayit)
    {
        var cevap = XtraMessageBox.Show(FindForm(), SilmeSorusu(kayit), "Onay",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return false;
        await SilAsync(kayit);
        return true;
    }

    /// <summary>Tabloyu yatay A4 sayfaya, üstte başlık ve tarih, altta sayfa numarasıyla PDF'e aktarır.</summary>
    private void PdfOlustur(string dosya)
    {
        // Sütunlar sayfaya göre yeniden ölçülür; ekrandaki genişlikler ve satır yüksekliği sonda geri verilir.
        var ekranGenislikleri = gridView.Columns.ToDictionary(s => s, s => (s.MinWidth, s.Width));
        int satirYuksekligi = gridView.RowHeight;
        var ekranYazisi = gridView.Appearance.Row.Font;
        gridView.RowHeight = -1;
        gridView.Appearance.Row.Font = gridView.AppearancePrint.Row.Font;
        foreach (var sutun in ekranGenislikleri.Keys)
            sutun.MinWidth = 0;
        var olculen = YaziGenislikleri();
        foreach (var (sutun, genislik) in olculen)
            sutun.Width = genislik;

        // Sığmayan uzun yazılar (ör. lokasyon) kesilmesin, hücre içinde alt satıra kaysın.
        var otomatikYukseklik = gridView.OptionsView.RowAutoHeight;
        gridView.OptionsView.RowAutoHeight = true;
        var cokSatirli = new RepositoryItemMemoEdit { WordWrap = true };
        var yaziSutunlari = gridView.Columns
            .Where(s => s.ColumnEdit == null && s.ColumnType == typeof(string))
            .ToList();
        foreach (var sutun in yaziSutunlari)
            sutun.ColumnEdit = cokSatirli;

        // Tarih, sayı ve durum sütunları kesilmesin diye genişlikleri sabitlenir; kalan yeri yazı sütunları paylaşır.
        var sabitSutunlar = gridView.VisibleColumns.Where(s => !yaziSutunlari.Contains(s) || s.Width <= TemaYoneticisi.Px(80))
            .Where(s => !s.OptionsColumn.FixedWidth).ToList();
        foreach (var sutun in sabitSutunlar)
            sutun.OptionsColumn.FixedWidth = true;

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
            foreach (var sutun in sabitSutunlar)
                sutun.OptionsColumn.FixedWidth = false;
            foreach (var (sutun, (enAz, genislik)) in ekranGenislikleri)
            {
                sutun.MinWidth = enAz;
                sutun.Width = genislik;
            }
            gridView.RowHeight = satirYuksekligi;
            gridView.Appearance.Row.Font = ekranYazisi;
            gridView.OptionsView.RowAutoHeight = otomatikYukseklik;
            foreach (var sutun in yaziSutunlari)
                sutun.ColumnEdit = null;
            cokSatirli.Dispose();
        }
    }

    /// <summary>Her görünen sütunun, PDF'teki yazı boyutuyla en uzun yazısının genişliği (çok uzun yazılar alt satıra kayar).</summary>
    private Dictionary<GridColumn, int> YaziGenislikleri()
    {
        int enFazla = TemaYoneticisi.Px(230), bosluk = TemaYoneticisi.Px(13);
        var sonuc = new Dictionary<GridColumn, int>();
        using var g = gridControl.CreateGraphics();
        foreach (var sutun in gridView.VisibleColumns.ToArray())
        {
            int genislik = TextUtils.GetStringSize(g, sutun.GetCaption(), gridView.AppearancePrint.HeaderPanel.Font).Width;
            for (int i = 0; i < gridView.RowCount && genislik < enFazla; i++)
                genislik = Math.Max(genislik, TextUtils.GetStringSize(g, gridView.GetRowCellDisplayText(gridView.GetVisibleRowHandle(i), sutun), gridView.AppearancePrint.Row.Font).Width);
            sonuc[sutun] = Math.Min(genislik, enFazla) + bosluk;
        }
        return sonuc;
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

        _aktariliyor = true;
        gridView.BeginUpdate();
        _dosyaSutunlari.ForEach(s => s.Sutun.VisibleIndex = s.Sira >= 0 ? s.Sira : gridView.VisibleColumns.Count);
        try
        {
            DosyaYardimcisi.KaydetVeSor(FindForm(), pencere.FileName, aktar, "Dışa Aktar");
        }
        finally
        {
            _aktariliyor = false;
            _dosyaSutunlari.ForEach(s => s.Sutun.Visible = false);
            gridView.EndUpdate();
        }
    }

    // ---- Tablo olayları ----

    private void gridView_CustomColumnDisplayText(object? sender, CustomColumnDisplayTextEventArgs e)
    {
        // Enum değerleri tabloda Türkçe adlarıyla görünür (Arizali → Arızalı).
        if (e.Value is Enum deger)
            e.DisplayText = deger.GorunenAd();
        else if (!_aktariliyor && gridView.DataSource is IList liste && e.ListSourceRowIndex >= 0 && e.ListSourceRowIndex < liste.Count &&
                 liste[e.ListSourceRowIndex] is { } satir && IkinciSatir(satir, e.Column.FieldName) is { Length: > 0 } ek)
            e.DisplayText = $"{e.DisplayText} {ek}";
    }

    private bool _aktariliyor;

    /// <summary>
    /// İki satırlı hücrelerin alt satırında yazan bilgi. Arama kutusu hücrenin yazısında aradığı için bu bilgi
    /// hücre yazısına eklenir; dosyaya aktarırken eklenmez, orada ayrı sütundur.
    /// </summary>
    protected virtual string? IkinciSatir(object satir, string alan) => null;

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
                sutun.Width += TemaYoneticisi.Px(20);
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
