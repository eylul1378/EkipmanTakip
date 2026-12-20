using System.Diagnostics;
using DevExpress.XtraSplashScreen;
using EkipmanTakip.Business.VeriTohumlama;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.WinUI.Altyapi;
using EkipmanTakip.WinUI.Formlar;

namespace EkipmanTakip.WinUI;

internal static class Program
{
    /// <summary>Uygulamanın başlangıç noktası.</summary>
    [STAThread]
    private static void Main()
    {
        // Hata yakalayıcılar her şeyden önce kurulur ki hiçbir hata programı çökertmesin.
        HataYoneticisi.Kaydet();
        ApplicationConfiguration.Initialize();
        TurkceYerellestirme.Uygula();
        TemaYoneticisi.Baslat();

        // Örnek veri yenilenecekse beklenir; normal açılışta veritabanı giriş ekranı açıkken arka planda hazırlanır.
        if (Environment.GetCommandLineArgs().Contains("--ornek-veriyi-yenile"))
        {
            if (!OrnekVeriyiYenile())
                return;
        }
        else
        {
            // Program bu bilgisayarda ilk kez çalışıyorsa (ayar dosyası yok) önce bağlantı bilgileri sorulur.
            if (!VeritabaniAyarlari.AyarVarMi())
            {
                using var ilkAyar = new VeritabaniBaglantiFormu("Program bu bilgisayarda ilk kez çalışıyor.");
                ilkAyar.ShowDialog();
            }
            AcilisEkraniniGoster();
        }

        // Kullanıcı "Çıkış Yap" dedikçe giriş ekranına geri dönülür; pencere kapatılırsa program biter.
        while (true)
        {
            using (var giris = new GirisFormu())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            // Yazı boyutu değişince ana pencere aynı oturumla ve aynı ekranla yeniden açılır.
            string? acilacakModul = null;
            bool oturumKapatildi;
            while (true)
            {
                using var anaForm = new AnaForm(acilacakModul);
                Application.Run(anaForm);
                if (!anaForm.YenidenAcilsin)
                {
                    oturumKapatildi = anaForm.OturumKapatildi;
                    break;
                }
                acilacakModul = anaForm.AcikModulAdi;
            }
            if (!oturumKapatildi)
                return;
        }
    }

    /// <summary>
    /// Logolu açılış ekranı gösterilir; bu sırada veritabanı arka planda hazırlanmaya başlar.
    /// Ekran en az 1,5 saniye açık kalır, veritabanı için en fazla 4 saniye beklenir
    /// (hazırlık bitmezse giriş ekranı açıkken sürer).
    /// </summary>
    private static void AcilisEkraniniGoster()
    {
        var sure = Stopwatch.StartNew();
        var secenekler = new FluentSplashScreenOptions
        {
            Title = "Ekipman Takip Sistemi",
            Subtitle = "Arıza Risk Değerlendirme ve Bakım Takip",
            LeftFooter = "YMH219 · Nesne Tabanlı Programlama",
            RightFooter = "Yükleniyor...",
            LoadingIndicatorType = FluentLoadingIndicatorType.Dots,
            OpacityColor = TemaYoneticisi.MenuRengi, // üst çubuk ve sol menüyle aynı mavi
            Opacity = 255, // tamamen opak: arkadaki pencereler görünmesin
        };
        secenekler.LogoImageOptions.SvgImage = Ikonlar.Logo();
        secenekler.LogoImageOptions.SvgImageSize = new Size(80, 80);
        SplashScreenManager.ShowFluentSplashScreen(secenekler, useFadeIn: true, useFadeOut: true);

        VeritabaniHazirligi.Baslat();
        VeritabaniHazirligi.KisaBekle(TimeSpan.FromSeconds(4));

        var kalan = TimeSpan.FromSeconds(1.5) - sure.Elapsed;
        if (kalan > TimeSpan.Zero)
            Thread.Sleep(kalan);
        SplashScreenManager.CloseForm(false);
    }

    /// <summary>"--ornek-veriyi-yenile" ile başlatılınca veritabanı boşaltılıp örnek veriler baştan yüklenir.</summary>
    private static bool OrnekVeriyiYenile()
    {
        SplashScreenManager.ShowDefaultWaitForm("Lütfen bekleyin", "Örnek veriler yükleniyor...");
        try
        {
            Task.Run(() => VeritabaniBaslatici.OrnekVeriyiYenileAsync()).GetAwaiter().GetResult();
            return true;
        }
        catch (Exception ex)
        {
            SplashScreenManager.CloseDefaultWaitForm();
            HataYoneticisi.Goster(ex);
            return false;
        }
        finally
        {
            if (SplashScreenManager.Default != null)
                SplashScreenManager.CloseDefaultWaitForm();
        }
    }
}
