using DevExpress.XtraBars;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;
using EkipmanTakip.WinUI.Moduller;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Uygulamanın ana penceresi: solda gezinme menüsü, sağda seçili ekran (modül).
/// Aynı anda tek bir modül açıktır; menüden seçim yapılınca içerik değişir.
/// </summary>
public partial class AnaForm : FluentDesignForm
{
    /// <summary>Menüdeki her öğenin hangi modülü açtığı ve hangi yetkiyi gerektirdiği.</summary>
    private readonly Dictionary<AccordionControlElement, (Func<ModulKontrolu> Olustur, Yetki Yetki)> _moduller;

    private ModulKontrolu? _aktifModul;

    // Sağdaki asistan paneli; ilk açılışta oluşturulur.
    private AsistanPaneli? _asistanPaneli;
    private readonly BarCheckItem btnAsistan = new() { Caption = "Asistan", Name = "btnAsistan" };

    // Üst çubuktaki kullanıcı adı: tıklanınca "Şifremi Değiştir" menüsü açılır.
    private readonly BarSubItem mnuKullanici = new() { Name = "mnuKullanici" };
    private readonly BarButtonItem btnSifremiDegistir = new() { Caption = "Şifremi Değiştir", Name = "btnSifremiDegistir" };

    // Görünüm: yazı boyutu menüsü ve açık / koyu tema düğmesi.
    private readonly BarSubItem mnuYaziBoyutu = new() { Name = "mnuYaziBoyutu", Caption = "Yazı boyutu", Hint = "Yazı boyutu" };
    private readonly BarCheckItem btnKoyuTema = new() { Name = "btnKoyuTema", Caption = "Koyu tema" };

    // Açılışta gösterilecek ekran (yazı boyutu değişip pencere yeniden açılınca aynı ekrana dönülür).
    private readonly string? _acilacakModul;

    /// <summary>Kullanıcı "Çıkış Yap" dediyse true: Program tekrar giriş ekranını açar.</summary>
    public bool OturumKapatildi { get; private set; }

    /// <summary>Yazı boyutu değiştiyse true: Program ana pencereyi aynı oturumla yeniden açar.</summary>
    public bool YenidenAcilsin { get; private set; }

    /// <summary>Açık olan ekranın menü öğesi adı (pencere yeniden açılınca bu ekrana dönülür).</summary>
    public string? AcikModulAdi { get; private set; }

    /// <param name="acilacakModul">Açılışta gösterilecek menü öğesinin adı; null ise Gösterge Paneli.</param>
    public AnaForm(string? acilacakModul = null)
    {
        InitializeComponent();
        _acilacakModul = acilacakModul;

        // Sol menü masaüstü arka planını yarı saydam göstermesin; açık ve koyu temada temanın kendi rengiyle çizilsin.
        EnableAcrylicAccent = false;

        // Sol menünün yazıları da seçilen yazı boyutuna göre büyür.
        int fark = (int)Math.Round(TemaYoneticisi.Yazi(9f) - 9f);
        menu.Appearance.Item.Default.FontSizeDelta = fark;
        menu.Appearance.Group.Default.FontSizeDelta = fark;

        // Modüller alanı tamamen doldurur; kaydırma çubuğuna gerek yok. Hızlı ekran değişiminde
        // içerik yana kaymasın diye kaydırma kapatılır.
        anaKonteyner.AutoScroll = false;

        _moduller = new()
        {
            [elmGostergePaneli] = (() => new GostergePaneliModulu(), Yetki.GostergePaneli),
            [elmEkipmanlar] = (() => new EkipmanlarModulu(), Yetki.EkipmanGoruntuleme),
            [elmKategoriler] = (() => new KategorilerModulu(), Yetki.EkipmanYonetimi),
            [elmLokasyonlar] = (() => new LokasyonlarModulu(), Yetki.EkipmanYonetimi),
            [elmArizalar] = (() => new ArizaKayitlariModulu(), Yetki.ArizaBildirme),
            [elmBakimPlanlari] = (() => new BakimPlanlariModulu(), Yetki.BakimYonetimi),
            [elmBakimKayitlari] = (() => new BakimKayitlariModulu(), Yetki.BakimYonetimi),
            [elmRisk] = (() => new RiskDegerlendirmeModulu(), Yetki.RiskDegerlendirme),
            [elmYapayZeka] = (() => new YapayZekaModulu(), Yetki.YapayZeka),
            [elmRaporlar] = (() => new RaporlarModulu(), Yetki.Raporlar),
            [elmKullanicilar] = (() => new KullanicilarModulu(), Yetki.KullaniciYonetimi),
        };

        IkonlariAyarla();
        YetkileriUygula();

        var kullanici = Oturum.Ornek.AktifKullanici;
        lblKullanici.Caption = $"{kullanici.AdSoyad}  ({kullanici.Rol.GorunenAd()})";

        // Kullanıcı adı yazısının yerine aynı görünümde, tıklanınca menü açan bir öğe konur.
        mnuKullanici.Caption = lblKullanici.Caption;
        mnuKullanici.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kullanici);
        mnuKullanici.PaintStyle = BarItemPaintStyle.CaptionGlyph;
        btnSifremiDegistir.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kilit);
        btnSifremiDegistir.ItemClick += (_, _) => SifremiDegistir();
        baslikCubugu.Items.AddRange(new BarItem[] { mnuKullanici, btnSifremiDegistir });
        mnuKullanici.ItemLinks.Add(btnSifremiDegistir);
        int sira = baslikCubugu.TitleItemLinks.IndexOf(lblKullanici.Links[0]);
        baslikCubugu.TitleItemLinks.Insert(sira, mnuKullanici);
        baslikCubugu.TitleItemLinks.Remove(lblKullanici.Links[0]);

        // Üst çubukta, kullanıcı adının soluna "Asistan" düğmesi (her ekranda kullanılabilir).
        btnAsistan.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Asistan);
        btnAsistan.PaintStyle = BarItemPaintStyle.CaptionGlyph;
        btnAsistan.CheckedChanged += async (_, _) => await AsistaniGosterAsync(btnAsistan.Checked);
        baslikCubugu.Items.Add(btnAsistan);
        baslikCubugu.TitleItemLinks.Insert(0, btnAsistan);

        GorunumDugmeleriniHazirla();

        // Sol menü mavi (üst çubukla aynı renk); seçili sayfa parlak mavi zeminle gösterilir.
        KenarMenuGorunumu.Hazirla(menu);

        // Alt durum çubuğu (veritabanı bağlantısı, kullanıcı, oturum süresi) pencerenin tüm genişliğini kaplar.
        var durumCubugu = new DurumCubugu { Name = "durumCubugu" };
        Controls.Add(durumCubugu);
        Controls.SetChildIndex(durumCubugu, Controls.Count - 1);
    }

    /// <summary>Üst çubuğa, Çıkış Yap'ın soluna yazı boyutu menüsü ve açık / koyu tema düğmesi eklenir.</summary>
    private void GorunumDugmeleriniHazirla()
    {
        mnuYaziBoyutu.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.YaziBoyutu);
        mnuYaziBoyutu.PaintStyle = BarItemPaintStyle.CaptionGlyph;
        baslikCubugu.Items.Add(mnuYaziBoyutu);
        for (int i = 0; i < TemaYoneticisi.YaziBoyutlari.Length; i++)
        {
            int sira = i;
            var secenek = new BarCheckItem
            {
                Caption = TemaYoneticisi.YaziBoyutlari[i].Ad,
                Name = "btnYazi" + i,
                GroupIndex = 1, // aynı anda tek seçenek işaretli olur
                Checked = i == TemaYoneticisi.YaziBoyutu,
            };
            secenek.ItemClick += (_, _) => YaziBoyutunuDegistir(sira);
            baslikCubugu.Items.Add(secenek);
            mnuYaziBoyutu.ItemLinks.Add(secenek);
        }

        btnKoyuTema.PaintStyle = BarItemPaintStyle.Standard;
        btnKoyuTema.Checked = TemaYoneticisi.KoyuMu;
        KoyuTemaDugmesiniGuncelle();
        btnKoyuTema.CheckedChanged += (_, _) =>
        {
            TemaYoneticisi.KoyuTemaAyarla(btnKoyuTema.Checked);
            KoyuTemaDugmesiniGuncelle();
            KenarMenuGorunumu.Uygula(menu);
        };
        baslikCubugu.Items.Add(btnKoyuTema);

        int cikisSirasi = baslikCubugu.TitleItemLinks.IndexOf(btnCikisYap.Links[0]);
        baslikCubugu.TitleItemLinks.Insert(cikisSirasi, btnKoyuTema);
        baslikCubugu.TitleItemLinks.Insert(cikisSirasi, mnuYaziBoyutu);
    }

    /// <summary>Koyu temadayken güneş (açığa geç), açık temadayken ay (koyuya geç) simgesi gösterilir.</summary>
    private void KoyuTemaDugmesiniGuncelle()
    {
        bool koyu = btnKoyuTema.Checked;
        btnKoyuTema.ImageOptions.SvgImage = Ikonlar.Getir(koyu ? Ikonlar.AcikTema : Ikonlar.KoyuTema);
        btnKoyuTema.Hint = koyu ? "Açık temaya geç" : "Koyu temaya geç";
    }

    private void YaziBoyutunuDegistir(int sira)
    {
        if (sira == TemaYoneticisi.YaziBoyutu)
            return;
        TemaYoneticisi.YaziBoyutunuAyarla(sira);
        // Yeni yazı boyutu kontroller yeniden oluşturulunca uygulanır: pencere aynı oturum ve ekranla yeniden açılır.
        YenidenAcilsin = true;
        Close();
    }

    private async Task AsistaniGosterAsync(bool goster)
    {
        if (_asistanPaneli == null)
        {
            if (!goster)
                return;
            _asistanPaneli = new AsistanPaneli(() => _aktifModul?.Baslik) { Dock = DockStyle.Right, Name = "asistanPaneli" };
            _asistanPaneli.KapatIstendi += (_, _) => btnAsistan.Checked = false;
            Controls.Add(_asistanPaneli);
            Controls.SetChildIndex(_asistanPaneli, 1); // ekran alanının sağına, menüden sonra yerleşir
        }
        _asistanPaneli.Visible = goster;
        if (goster)
        {
            _asistanPaneli.SoruKutusunaOdaklan();
            await _asistanPaneli.HazirlaAsync();
        }
    }

    private async void AnaForm_Load(object? sender, EventArgs e)
    {
        var ilkEkran = _moduller.Keys.FirstOrDefault(o => o.Name == _acilacakModul && o.Visible) ?? elmGostergePaneli;
        await ModulAcAsync(ilkEkran);
    }

    private async void menu_ElementClick(object sender, ElementClickEventArgs e)
    {
        if (e.Element.Style == ElementStyle.Item)
            await ModulAcAsync(e.Element);
    }

    /// <summary>Seçilen menü öğesinin modülünü oluşturur, ekrana yerleştirir ve verilerini yükler.</summary>
    private async Task ModulAcAsync(AccordionControlElement oge)
    {
        if (!_moduller.TryGetValue(oge, out var tanim) || !Oturum.Ornek.YetkiliMi(tanim.Yetki))
            return;

        var yeniModul = tanim.Olustur();
        yeniModul.Dock = DockStyle.Fill;

        anaKonteyner.SuspendLayout();
        _aktifModul?.Dispose();
        anaKonteyner.Controls.Clear();
        anaKonteyner.Controls.Add(yeniModul);
        anaKonteyner.ResumeLayout();

        _aktifModul = yeniModul;
        AcikModulAdi = oge.Name;
        menu.SelectedElement = oge;
        Text = $"{yeniModul.Baslik} - Ekipman Takip Sistemi";

        // Veriler yüklenirken modülün üstünde "yükleniyor" animasyonu gösterilir.
        var yukleniyor = SplashScreenManager.ShowOverlayForm(anaKonteyner);
        try
        {
            await yeniModul.YukleAsync();
        }
        catch (Exception ex)
        {
            // Yükleme bitmeden başka ekrana geçildiyse eski ekranın hatası gösterilmez.
            if (yeniModul == _aktifModul && !yeniModul.IsDisposed)
                HataYoneticisi.Goster(ex, this);
        }
        finally
        {
            SplashScreenManager.CloseOverlayForm(yukleniyor);
        }
    }

    /// <summary>Kullanıcının yetkisi olmayan menü öğeleri gizlenir; içi boşalan gruplar da gizlenir.</summary>
    private void YetkileriUygula()
    {
        foreach (var (oge, tanim) in _moduller)
            oge.Visible = Oturum.Ornek.YetkiliMi(tanim.Yetki);

        foreach (AccordionControlElement grup in menu.Elements)
            grup.Visible = grup.Elements.Cast<AccordionControlElement>().Any(o => o.Visible);
    }

    private void IkonlariAyarla()
    {
        IconOptions.SvgImage = Ikonlar.Logo();
        elmGostergePaneli.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.AnaSayfa);
        elmEkipmanlar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Ekipman);
        elmKategoriler.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kategori);
        elmLokasyonlar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Lokasyon);
        elmArizalar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Ariza);
        elmBakimPlanlari.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.BakimPlani);
        elmBakimKayitlari.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.BakimKaydi);
        elmRisk.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Risk);
        elmYapayZeka.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.YapayZeka);
        elmRaporlar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Rapor);
        elmKullanicilar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kullanici);
        lblKullanici.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kullanici);
        btnCikisYap.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Cikis);
    }

    /// <summary>
    /// Giriş penceresi kapanınca Windows odağı başka bir programa verebiliyor ve ana pencere
    /// simge durumunda / arkada açılabiliyor. Açılışta tam ekran yapılıp öne getirilir.
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (WindowState == FormWindowState.Minimized)
            WindowState = FormWindowState.Maximized;
        Activate();
    }

    private void SifremiDegistir()
    {
        using var form = new SifreFormu(Oturum.Ornek.AktifKullanici, sifirlama: false);
        if (form.ShowDialog(this) == DialogResult.OK)
            XtraMessageBox.Show(this, "Şifreniz değiştirildi. Bir sonraki girişte yeni şifrenizi kullanın.",
                                "Şifremi Değiştir", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnCikisYap_ItemClick(object sender, ItemClickEventArgs e)
    {
        var cevap = XtraMessageBox.Show(this, "Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                                        "Çıkış Yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        Oturum.Ornek.Kapat();
        OturumKapatildi = true;
        Close();
    }
}
