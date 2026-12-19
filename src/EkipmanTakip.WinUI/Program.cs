using DevExpress.XtraSplashScreen;
using EkipmanTakip.Business.VeriTohumlama;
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
            VeritabaniHazirligi.Baslat();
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

    /// <summary>Migration'ları uygular ve veritabanı boşsa örnek verileri yükler.</summary>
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
