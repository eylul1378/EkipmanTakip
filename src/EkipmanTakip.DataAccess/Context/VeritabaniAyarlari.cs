using Microsoft.Extensions.Configuration;

namespace EkipmanTakip.DataAccess.Context;

/// <summary>
/// Veritabanı bağlantı bilgisini appsettings.json dosyasından okur.
/// Şifre içerdiği için appsettings.json GitHub'a gönderilmez; örnek dosya appsettings.example.json'dur.
/// </summary>
public static class VeritabaniAyarlari
{
    public const string AyarDosyasi = "appsettings.json";
    private const string BaglantiAdi = "EkipmanTakip";

    public static string BaglantiCumlesiniOku(string? klasor = null)
    {
        klasor ??= AppContext.BaseDirectory;
        var dosyaYolu = Path.Combine(klasor, AyarDosyasi);

        if (!File.Exists(dosyaYolu))
            throw new FileNotFoundException(
                $"Veritabanı ayar dosyası bulunamadı: {dosyaYolu}\n" +
                "appsettings.example.json dosyasını appsettings.json adıyla kopyalayıp şifrenizi yazın.");

        var ayarlar = new ConfigurationBuilder()
            .SetBasePath(klasor)
            .AddJsonFile(AyarDosyasi, optional: false)
            .Build();

        return ayarlar.GetConnectionString(BaglantiAdi)
               ?? throw new InvalidOperationException($"'{BaglantiAdi}' bağlantı cümlesi ayar dosyasında yok.");
    }
}
