using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.VeriTohumlama;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Veritabanı hazırlığını (tabloları güncelleme, gerekirse örnek veri) arka planda yürütür.
/// Program açılır açılmaz başlatılır; giriş ekranı bu sırada gösterilir ve kullanıcı
/// "Giriş Yap"a bastığında hazırlığın bitmesi beklenir. Böylece açılışta beklenmez.
/// </summary>
public static class VeritabaniHazirligi
{
    private static Task? _gorev;

    /// <summary>Hazırlık bitti ve hatasız tamamlandıysa true.</summary>
    public static bool HazirMi => _gorev is { IsCompletedSuccessfully: true };

    public static void Baslat()
    {
        // Asistanın dil modeli de şimdiden belleğe alınır (ilk soru beklemesin). Hata olursa
        // asistan paneli açılınca durumu gösterir.
        _ = Task.Run(() => new AsistanServisi().HazirlaAsync());
        VeritabaniniHazirla();
    }

    /// <summary>Bağlantı ayarları değişince hazırlık yeni bilgilerle baştan yapılır.</summary>
    public static void YenidenBaslat()
    {
        _gorev = null;
        VeritabaniniHazirla();
    }

    private static void VeritabaniniHazirla()
    {
        _gorev ??= Task.Run(async () =>
        {
            await VeritabaniBaslatici.BaslatAsync();
            _ = Task.Run(SorgulariIsitAsync);
        });
    }

    /// <summary>
    /// Girişten sonra ilk açılan gösterge panelinin sorguları önceden bir kez çalıştırılır.
    /// Veritabanı katmanı sorguları ilk seferde derleyip sakladığı için panel daha hızlı açılır.
    /// </summary>
    private static async Task SorgulariIsitAsync()
    {
        try
        {
            await new GostergePaneliServisi().OzetGetirAsync();
            // Yapay zeka modeli de dosyadan yüklenir (ilk seferde eğitilir).
            await new ArizaTahminServisi().HazirlaAsync();
        }
        catch
        {
            // Isıtma başarısız olsa da önemli değil; panel açılırken hata zaten gösterilir.
        }
    }

    /// <summary>Hazırlığın bitmesini en fazla verilen süre kadar bekler (açılış ekranı için). Hata burada gösterilmez.</summary>
    public static void KisaBekle(TimeSpan enFazla)
    {
        try
        {
            _gorev?.Wait(enFazla);
        }
        catch (AggregateException)
        {
            // Hata, kullanıcı giriş yapmak istediğinde BekleAsync içinde gösterilir.
        }
    }

    /// <summary>Hazırlığın bitmesini bekler. Hata olursa bir sonraki denemede hazırlık baştan yapılır.</summary>
    public static async Task BekleAsync()
    {
        VeritabaniniHazirla();
        try
        {
            await _gorev!;
        }
        catch
        {
            _gorev = null;
            throw;
        }
    }
}
