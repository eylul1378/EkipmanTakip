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
        TemaYoneticisi.Baslat();

        if (!VeritabaniniHazirla())
            return;

        // Kullanıcı "Çıkış Yap" dedikçe giriş ekranına geri dönülür; pencere kapatılırsa program biter.
        while (true)
        {
            using (var giris = new GirisFormu())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                    return;
            }

            using var anaForm = new AnaForm();
            Application.Run(anaForm);
            if (!anaForm.OturumKapatildi)
                return;
        }
    }

    /// <summary>Migration'ları uygular ve veritabanı boşsa örnek verileri yükler.</summary>
    private static bool VeritabaniniHazirla()
    {
        SplashScreenManager.ShowDefaultWaitForm("Lütfen bekleyin", "Veritabanı hazırlanıyor...");
        try
        {
            // "--ornek-veriyi-yenile" ile başlatılırsa veritabanı boşaltılıp örnek veriler baştan yüklenir.
            if (Environment.GetCommandLineArgs().Contains("--ornek-veriyi-yenile"))
                Task.Run(() => VeritabaniBaslatici.OrnekVeriyiYenileAsync()).GetAwaiter().GetResult();
            else
                Task.Run(() => VeritabaniBaslatici.BaslatAsync()).GetAwaiter().GetResult();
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
