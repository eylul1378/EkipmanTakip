using EkipmanTakip.WinUI.Altyapi;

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
        Application.Run(new Form1());
    }
}
