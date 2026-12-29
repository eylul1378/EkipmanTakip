using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Kontroller;
using EkipmanTakip.WinUI.Moduller;

namespace EkipmanTakip.WinUI.Formlar;

/// <summary>
/// Uygulamanın ana penceresi: solda menü, üstte arama ve hızlı düğmeler, ortada seçili ekran (modül).
/// Başlık çubuğu DevExpress'in HTML/CSS şablonuyla çizilir (DirectXForm). Aynı anda tek bir modül açıktır.
/// </summary>
public partial class AnaForm : DirectXForm
{
    /// <summary>Menüdeki bütün ekranlar: hangi modülü açtığı ve hangi yetkiyi gerektirdiği.</summary>
    private static readonly MenuOgesi[] TumEkranlar =
    {
        new(Ekranlar.Gosterge, "Gösterge", "", Ikonlar.AnaSayfa, Yetki.GostergePaneli, () => new GostergePaneliModulu()),
        new(Ekranlar.Ekipmanlar, "Ekipmanlar", "Ekipman", Ikonlar.Ekipman, Yetki.EkipmanGoruntuleme, () => new EkipmanlarModulu()),
        new(Ekranlar.Kategoriler, "Kategoriler", "Ekipman", Ikonlar.Kategori, Yetki.EkipmanYonetimi, () => new KategorilerModulu()),
        new(Ekranlar.Lokasyonlar, "Lokasyonlar", "Ekipman", Ikonlar.Lokasyon, Yetki.EkipmanYonetimi, () => new LokasyonlarModulu()),
        new(Ekranlar.Arizalar, "Arızalar", "Arıza ve bakım", Ikonlar.Ariza, Yetki.ArizaBildirme, () => new ArizaKayitlariModulu()),
        new(Ekranlar.BakimPlanlari, "Bakım planları", "Arıza ve bakım", Ikonlar.BakimPlani, Yetki.BakimYonetimi, () => new BakimPlanlariModulu()),
        new(Ekranlar.BakimKayitlari, "Bakım kayıtları", "Arıza ve bakım", Ikonlar.BakimKaydi, Yetki.BakimYonetimi, () => new BakimKayitlariModulu()),
        new(Ekranlar.Risk, "Risk değerlendirme", "Analiz ve yönetim", Ikonlar.Risk, Yetki.RiskDegerlendirme, () => new RiskDegerlendirmeModulu()),
        new(Ekranlar.YapayZeka, "Yapay zeka tahmini", "Analiz ve yönetim", Ikonlar.YapayZeka, Yetki.YapayZeka, () => new YapayZekaModulu()),
        new(Ekranlar.Raporlar, "Raporlar", "Analiz ve yönetim", Ikonlar.Rapor, Yetki.Raporlar, () => new RaporlarModulu()),
        new(Ekranlar.Kullanicilar, "Kullanıcılar", "Analiz ve yönetim", Ikonlar.Kullanici, Yetki.KullaniciYonetimi, () => new KullanicilarModulu()),
    };

    private const string BaslikStili = """
        .cerceve{width:100%;height:100%;display:flex;flex-direction:column;background-color:~Zemin;border:1px solid ~Kenar;font-family:'~YaziTipi';font-size:13px;color:~Yazi;}
        .baslik{display:flex;height:60px;min-height:60px;}
        .sol{display:flex;align-items:center;height:60px;padding:0px 0px 0px 19px;}
        .logo{width:34px;height:34px;}
        .marka{margin-left:11px;font-family:'~KalinTip';font-size:15px;}
        .orta{display:flex;align-items:center;flex-grow:1;height:60px;padding:0px 8px 0px 12px;}
        .mn{display:flex;align-items:center;justify-content:center;width:38px;height:38px;margin-right:10px;border-radius:19px;}
        .mn:hover{background-color:~Plan;}
        .ara{display:flex;align-items:center;width:390px;height:38px;padding:0px 14px 0px 14px;background-color:~Kart;border:1px solid ~Kenar;border-radius:20px;color:~Silik;}
        .ara:hover{border:1px solid ~Vurgu;}
        .ay{margin-left:10px;}
        .tus{font-size:11px;padding:1px 6px;border:1px solid ~Kenar;border-radius:5px;}
        .bos{flex-grow:1;}
        .i{width:18px;height:18px;}
        .iw{width:15px;height:15px;}
        .bt{display:flex;align-items:center;height:38px;padding:0px 15px;margin-left:8px;border:1px solid ~Kenar;border-radius:20px;background-color:~Kart;color:~MenuYazi;font-family:'~KalinTip';}
        .bt:hover{background-color:~Uzerinde;}
        .bti{padding:0px 10px;}
        .acik{background-color:~VurguZemin;border:1px solid ~VurguZemin;color:~VurguKoyu;}
        .ia{margin-left:8px;}
        .p{display:flex;align-items:center;justify-content:center;width:40px;height:32px;margin-left:2px;border-radius:7px;}
        .p1{margin-left:14px;}
        .p:hover{background-color:~Kenar;}
        .pk:hover{background-color:~KirmiziZemin;}
        .icerik{flex-grow:1;}
        """;

    /// <summary>Üst çubukta tıklanabilen öğelerin kimlikleri.</summary>
    private static readonly string[] BaslikDugmeleri = { "btnMenu", "btnAra", "btnAsistan", "btnTema" };

    private readonly List<MenuOgesi> _ekranlar;
    private readonly KenarMenu menu;
    private readonly SvgImageCollection _baslikResimleri = new();
    private DurumCubugu _durumCubugu = null!;
    private ModulKontrolu? _aktifModul;

    // Açılmış ekranlar saklanır; aynı ekrana dönülünce baştan kurulmaz, hemen görünür ve verisi arkada yenilenir.
    private readonly Dictionary<string, ModulKontrolu> _acikEkranlar = new();
    private int _hazirlikSirasi;

    // Sağdaki asistan paneli; ilk açılışta oluşturulur.
    private AsistanPaneli? _asistanPaneli;

    /// <summary>Kullanıcı "Çıkış Yap" dediyse true: Program tekrar giriş ekranını açar.</summary>
    public bool OturumKapatildi { get; private set; }

    // Açık olan ekranın kimliği (tema veya yazı boyutu değişince aynı ekrana dönülür).
    private string? _acikEkran;

    // Görünüm değişirken pencereyi örten perde ve değişikliğin sürdüğünü gösteren işaret.
    private GecisPerdesi? _perde;
    private bool _gecisVar;

    private bool AsistanAcik => _asistanPaneli is { Visible: true };

    public AnaForm()
    {
        InitializeComponent();
        IconOptions.SvgImage = Ikonlar.Logo();
        HtmlImages = _baslikResimleri;
        HtmlElementMouseClick += (_, e) =>
        {
            // Düğmenin içindeki simgeye veya yazıya tıklanınca da düğme çalışsın.
            if (e.Button == MouseButtons.Left)
                BaslikTiklandi(HtmlKutu.TiklananKimlik(e.Element));
        };

        // Kullanıcının yetkisi olmayan ekranlar menüye hiç konmaz.
        _ekranlar = TumEkranlar.Where(o => Oturum.Ornek.YetkiliMi(o.Yetki)).ToList();
        menu = new KenarMenu(_ekranlar, KullaniciTercihleri.Yukle().MenuDar);
        menu.EkranSecildi += async (_, kimlik) => await ModulAcAsync(new EkranIstegi(kimlik));
        menu.KullaniciTiklandi += (_, _) => KullaniciMenusunuGoster();
        govde.Controls.Add(menu);
        govde.Controls.SetChildIndex(menu, govde.Controls.Count - 1);

        GorunumuUygula();
    }

    // ---- Üst çubuk ----

    /// <summary>Üst çubuğu, durum çubuğunu ve menüyü seçili temanın renkleriyle (yeniden) çizer.</summary>
    private void GorunumuUygula()
    {
        anaKonteyner.Appearance.BackColor = Renkler.Simdiki.Zemin;
        anaKonteyner.Appearance.Options.UseBackColor = true;
        BaslikCubugunuCiz();
        menu.GorunumuYenile();

        _durumCubugu?.Dispose();
        _durumCubugu = new DurumCubugu { Name = "durumCubugu" };
        govde.Controls.Add(_durumCubugu);
        govde.Controls.SetChildIndex(_durumCubugu, 1); // menünün sağında, ekranın altında
    }

    private void BaslikCubugunuCiz()
    {
        var r = Renkler.Simdiki;
        string asistan = AsistanAcik ? "bt acik" : "bt";
        bool koyu = TemaYoneticisi.KoyuMu;
        HtmlTemplate.Styles = Renkler.Uygula(BaslikStili);
        HtmlTemplate.Template =
            "<div class='cerceve' id='frame'><div class='baslik' id='titlebar'>" +
            $"<div class='sol' style='width:{TemaYoneticisi.Css(menu.Genislik - 19)}px'>{Resim("logo", "logo")}{(menu.Dar ? "" : "<div class='marka'>Ekipman Takip</div>")}</div><div class='orta'>" +
            $"<div class='mn' id='btnMenu' title='{(menu.Dar ? "Menüyü genişlet" : "Menüyü daralt")} (Ctrl+B)'>{Resim(Ikonlar.Menu, "i", r.MenuYazi)}</div>" +
            $"<div class='ara' id='btnAra'>{Resim(Ikonlar.Ara, "i", r.Silik)}<div class='ay'>Ekipman, arıza veya ekran ara</div><div class='bos'></div><div class='tus'>Ctrl K</div></div>" +
            "<div class='bos'></div>" +
            $"<div class='{asistan}' id='btnAsistan'>{Resim(Ikonlar.Asistan, "i", AsistanAcik ? r.VurguKoyu : r.MenuYazi)}<div class='ia'>Asistan</div></div>" +
            $"<div class='bt bti' id='btnTema' title='{(koyu ? "Açık temaya geç" : "Koyu temaya geç")}'>{Resim(koyu ? Ikonlar.AcikTema : Ikonlar.KoyuTema, "i", r.MenuYazi)}</div>" +
            $"<div class='p p1' id='minimizebutton'>{Resim(Ikonlar.Kucult, "iw", r.MenuYazi)}</div>" +
            $"<div class='p' id='maximizebutton'>{Resim(Ikonlar.Buyut, "iw", r.MenuYazi)}</div>" +
            $"<div class='p pk' id='closebutton'>{Resim(Ikonlar.Kapat, "iw", r.MenuYazi)}</div>" +
            "</div></div><div class='icerik' id='content'></div></div>";
    }

    /// <summary>Üst çubukta kullanılacak simgeyi hazırlar ve HTML etiketini döndürür.</summary>
    private string Resim(string ad, string sinif, Color? renk = null)
    {
        string anahtar = renk is { } c ? ad + Renkler.Metin(c)[1..] : ad;
        if (!_baslikResimleri.ContainsKey(anahtar))
            _baslikResimleri.Add(anahtar, renk is { } x ? Ikonlar.Getir(ad, x) : Ikonlar.Logo());
        return $"<img src='{anahtar}' class='{sinif}'>";
    }

    private async void BaslikTiklandi(string? kimlik)
    {
        switch (kimlik)
        {
            case "btnMenu":
                await MenuyuDaraltGenisletAsync();
                break;
            case "btnAra":
                await AramaAcAsync();
                break;
            case "btnAsistan":
                await AsistaniGosterAsync(!AsistanAcik);
                break;
            case "btnTema":
                await TemayiDegistirAsync();
                break;
        }
    }

    /// <summary>Sol menü yalnız simgelere daralır veya yeniden açılır; seçim bir sonraki açılışta hatırlanır.</summary>
    private async Task MenuyuDaraltGenisletAsync()
    {
        await GecisleAsync(() =>
        {
            govde.SuspendLayout();
            menu.Dar = !menu.Dar;
            govde.ResumeLayout();
            BaslikCubugunuCiz();
            return Task.CompletedTask;
        });
        var tercihler = KullaniciTercihleri.Yukle();
        tercihler.MenuDar = menu.Dar;
        tercihler.Kaydet();
    }

    /// <summary>
    /// Windows üst çubuğun tamamını pencereyi taşıma alanı sayar ve oradaki tıklamaları düğmelere iletmez. Fare bir
    /// düğmenin üzerindeyse o noktanın taşıma alanı olmadığı bildirilir; düğme dışındaki yerlerden pencere yine taşınır.
    /// </summary>
    protected override void WndProc(ref Message m)
    {
        const int WM_NCHITTEST = 0x84, HTCLIENT = 1, HTCAPTION = 2;
        base.WndProc(ref m);
        if (m.Msg != WM_NCHITTEST || m.Result != HTCAPTION)
            return;
        long konum = m.LParam.ToInt64();
        var fare = PointToClient(new Point((short)(konum & 0xFFFF), (short)((konum >> 16) & 0xFFFF)));
        if (BaslikDugmeleri.Any(d => FindElementById(d)?.AbsoluteBounds.Contains(fare) == true))
            m.Result = HTCLIENT;
    }

    /// <summary>Ctrl+K her ekranda hızlı aramayı açar, Ctrl+B menüyü daraltır.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.K))
        {
            BeginInvoke(async () => await AramaAcAsync());
            return true;
        }
        if (keyData == (Keys.Control | Keys.B))
        {
            BeginInvoke(async () => await MenuyuDaraltGenisletAsync());
            return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async Task AramaAcAsync()
    {
        using var pencere = new AramaPenceresi(_ekranlar);
        // Pencere üst çubuktaki arama kutusunun olduğu yerde açılır.
        pencere.Location = PointToScreen(new Point(menu.Width + TemaYoneticisi.Px(60), TemaYoneticisi.Px(6)));
        if (pencere.ShowDialog(this) == DialogResult.OK && pencere.Secim is { } secim)
            await ModulAcAsync(secim);
    }

    /// <summary>
    /// Pencerenin görünümünü değiştiren işi perde arkasında yapar; kullanıcı yarım çizilmiş hâlini görmez.
    /// Bir geçiş bitmeden ikincisi başlamaz (düğmeye arka arkaya basılırsa).
    /// </summary>
    private async Task GecisleAsync(Func<Task> degisiklik, bool yumusak = false)
    {
        if (_gecisVar)
            return;
        _gecisVar = true;
        try
        {
            _perde = await GecisPerdesi.OrtAsync(this, yumusak);
            var calisan = degisiklik();
            if (_perde != null)
                await _perde.KaldirAsync(calisan);
            await calisan;
        }
        finally
        {
            _perde?.Kapat();
            _perde = null;
            _gecisVar = false;
        }
    }

    private Task TemayiDegistirAsync() => GorunumuYenileAsync(() => TemaYoneticisi.KoyuTemaAyarla(!TemaYoneticisi.KoyuMu));

    /// <summary>
    /// Tema veya yazı boyutu değişince pencere kapanmadan her şey yeni görünümle çizilir ve aynı ekrana dönülür.
    /// </summary>
    private async Task GorunumuYenileAsync(Action ayarla)
    {
        await GecisleAsync(async () =>
        {
            _hazirlikSirasi++; // arkada süren ekran hazırlığı durur, geçişten sonra baştan başlar
            EkranlariBirak(); // eski görünümle oluşturulmuş ekranlar kullanılmaz
            ayarla();
            govde.SuspendLayout();
            GorunumuUygula();
            _asistanPaneli?.GorunumuYenile();
            govde.ResumeLayout();
            if (_acikEkran != null)
                await ModulAcAsync(new EkranIstegi(_acikEkran));
        }, yumusak: true);
        await EkranlariOnHazirlaAsync();
    }

    private async Task AsistaniGosterAsync(bool goster)
    {
        if (goster == AsistanAcik)
            return;
        await GecisleAsync(() =>
        {
            govde.SuspendLayout();
            if (_asistanPaneli == null)
            {
                _asistanPaneli = new AsistanPaneli(() => _aktifModul?.Baslik) { Dock = DockStyle.Right, Name = "asistanPaneli" };
                _asistanPaneli.KapatIstendi += async (_, _) => await AsistaniGosterAsync(false);
                govde.Controls.Add(_asistanPaneli);
                govde.Controls.SetChildIndex(_asistanPaneli, 1); // ekran alanının sağına, menüden sonra yerleşir
            }
            _asistanPaneli.Visible = goster;
            govde.ResumeLayout();
            BaslikCubugunuCiz();
            return Task.CompletedTask;
        });
        if (goster && AsistanAcik)
        {
            _asistanPaneli!.SoruKutusunaOdaklan();
            await _asistanPaneli.HazirlaAsync();
        }
    }

    // ---- Kullanıcı menüsü ----

    private void KullaniciMenusunuGoster()
    {
        new AcilirMenu()
            .Ekle("Şifremi değiştir", Ikonlar.Kilit, SifremiDegistir)
            .SecenekEkle("Yazı boyutu", Ikonlar.YaziBoyutu, TemaYoneticisi.YaziBoyutlari.Select(b => b.Ad), TemaYoneticisi.YaziBoyutu, YaziBoyutunuDegistir)
            .AyracEkle()
            .Ekle("Çıkış yap", Ikonlar.Cikis, CikisYap, kirmizi: true)
            .Goster(menu, menu.KullaniciKarti, 272);
    }

    private async void YaziBoyutunuDegistir(int sira)
    {
        if (sira == TemaYoneticisi.YaziBoyutu)
            return;
        await GorunumuYenileAsync(() => TemaYoneticisi.YaziBoyutunuAyarla(sira));
    }

    private void SifremiDegistir()
    {
        using var form = new SifreFormu(Oturum.Ornek.AktifKullanici, sifirlama: false);
        if (form.ShowDialog(this) == DialogResult.OK)
            XtraMessageBox.Show(this, "Şifreniz değiştirildi. Bir sonraki girişte yeni şifrenizi kullanın.",
                                "Şifremi Değiştir", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void CikisYap()
    {
        var cevap = XtraMessageBox.Show(this, "Oturumu kapatıp giriş ekranına dönmek istiyor musunuz?",
                                        "Çıkış Yap", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap != DialogResult.Yes)
            return;

        Oturum.Ornek.Kapat();
        OturumKapatildi = true;
        Close();
    }

    // ---- Ekranlar ----

    private async void AnaForm_Load(object? sender, EventArgs e)
    {
        await ModulAcAsync(new EkranIstegi(Ekranlar.Gosterge));
        await EkranlariOnHazirlaAsync();
    }

    /// <summary>
    /// İstenen ekranı gösterir, verilerini yükler ve varsa istenen kayda gider. Daha önce açılmış ekran yeniden
    /// kullanılır; belirli bir kayda gidilecekse eski filtreler kaydı gizlemesin diye ekran baştan kurulur.
    /// </summary>
    private async Task ModulAcAsync(EkranIstegi istek)
    {
        if (_ekranlar.FirstOrDefault(o => o.Kimlik == istek.Kimlik) is not { } ekran)
            return;

        ModulKontrolu? kayitli = null;
        bool hazir = istek.Hedef == null && _acikEkranlar.TryGetValue(ekran.Kimlik, out kayitli);
        var yeniModul = hazir ? kayitli! : EkranOlustur(ekran);

        anaKonteyner.SuspendLayout();
        var eskiModul = _aktifModul;
        if (!hazir)
        {
            anaKonteyner.Controls.Add(yeniModul);
            if (istek.Hedef == null)
                _acikEkranlar[ekran.Kimlik] = yeniModul;
        }
        yeniModul.Visible = true;
        yeniModul.BringToFront();
        if (eskiModul != null && eskiModul != yeniModul)
        {
            if (_acikEkranlar.ContainsValue(eskiModul))
                eskiModul.Visible = false;
            else
                eskiModul.Dispose();
        }
        anaKonteyner.ResumeLayout();

        _aktifModul = yeniModul;
        _acikEkran = ekran.Kimlik;
        menu.Secili = ekran.Kimlik;
        Text = $"{yeniModul.Baslik} - Ekipman Takip Sistemi";

        // İlk yükleme uzun sürerse "yükleniyor" animasyonu çıkar; kısa sürerse ekran boşuna yanıp sönmez.
        var yukleniyor = hazir || _perde != null ? null : SplashScreenManager.ShowOverlayForm(anaKonteyner, YuklemeAyari);
        try
        {
            await yeniModul.YukleAsync();
        }
        catch (Exception ex)
        {
            // Yükleme bitmeden başka ekrana geçildiyse eski ekranın hatası gösterilmez.
            if (yeniModul == _aktifModul && !yeniModul.IsDisposed)
            {
                _perde?.Kapat(); // mesaj perdenin altında kalmasın
                HataYoneticisi.Goster(ex, this);
            }
            return;
        }
        finally
        {
            if (yukleniyor != null)
                SplashScreenManager.CloseOverlayForm(yukleniyor);
        }

        await MenuSayilariniYenileAsync();
        if (istek.Hedef is { } hedef && yeniModul == _aktifModul && !yeniModul.IsDisposed)
            await yeniModul.HedefeGitAsync(hedef);
    }

    private static readonly OverlayWindowOptions YuklemeAyari = new(startupDelay: 400, fadeIn: false, fadeOut: false);

    private ModulKontrolu EkranOlustur(MenuOgesi ekran)
    {
        var modul = ekran.Olustur();
        modul.Dock = DockStyle.Fill;
        modul.EkranIstendi += (_, i) => BeginInvoke(async () => await ModulAcAsync(i));
        modul.VeriDegisti += async (_, _) => await MenuSayilariniYenileAsync();
        return modul;
    }

    /// <summary>
    /// Kullanıcı ilk ekrana bakarken diğer ekranlar açık ekranın arkasında tek tek hazırlanır; menüden ilk kez
    /// açıldıklarında da beklenmez. Rapor üretmek uzun sürdüğü için Raporlar ekranı en sona kalır.
    /// </summary>
    private async Task EkranlariOnHazirlaAsync()
    {
        int sira = ++_hazirlikSirasi;
        foreach (var ekran in _ekranlar.OrderBy(o => o.Kimlik == Ekranlar.Raporlar))
        {
            await Task.Delay(150); // arada kullanıcının tıklamaları işlenir
            if (IsDisposed || sira != _hazirlikSirasi) // görünüm değiştiyse hazırlık baştan başlamıştır
                return;
            if (_acikEkranlar.ContainsKey(ekran.Kimlik))
                continue;

            var modul = EkranOlustur(ekran);
            _acikEkranlar[ekran.Kimlik] = modul;
            modul.ArkadaHazirlaniyor = true;
            try
            {
                anaKonteyner.Controls.Add(modul);
                modul.SendToBack();
                await modul.YukleAsync();
                if (!modul.IsDisposed && modul != _aktifModul)
                    modul.Visible = false;
            }
            catch (Exception ex)
            {
                // Görünüm değiştiği için kapatılan ekranın yarım kalan yüklemesi hata sayılmaz.
                if (modul.IsDisposed)
                    continue;
                // Hazırlanamayan ekran menüden açılınca baştan kurulur; hata varsa o zaman gösterilir.
                HataYoneticisi.Logla(ex);
                if (modul != _aktifModul)
                {
                    _acikEkranlar.Remove(ekran.Kimlik);
                    modul.Dispose();
                }
            }
            finally
            {
                modul.ArkadaHazirlaniyor = false;
            }
        }
    }

    /// <summary>Saklanan bütün ekranları kapatır.</summary>
    private void EkranlariBirak()
    {
        _aktifModul?.Dispose();
        _aktifModul = null;
        foreach (var modul in _acikEkranlar.Values)
            modul.Dispose();
        _acikEkranlar.Clear();
    }

    /// <summary>Menüdeki açık arıza ve geciken bakım sayılarını yeniler.</summary>
    private async Task MenuSayilariniYenileAsync()
    {
        try
        {
            var (acikAriza, gecikenBakim) = await new GostergePaneliServisi().MenuSayilariAsync();
            if (IsDisposed)
                return;
            menu.RozetAyarla(Ekranlar.Arizalar, acikAriza);
            menu.RozetAyarla(Ekranlar.BakimPlanlari, gecikenBakim);
        }
        catch (Exception ex)
        {
            // Sayılar okunamazsa menü eski sayılarla kalır; asıl ekran kendi hatasını gösterir.
            HataYoneticisi.Logla(ex);
        }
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
        // Tam ekran açılışta başlık yüksekliği ekran ölçeği (%125 gibi) katılmadan hesaplanıyor; bir kez yenilenir.
        HtmlTemplate.Template = string.Empty;
        BaslikCubugunuCiz();
        Activate();
    }
}
