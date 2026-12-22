using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace EkipmanTakip.DataAccess.Context;

/// <summary>
/// Veritabanı bağlantı bilgisini okur, dener ve kaydeder.
/// Önce kullanıcının kaydettiği ayar (%APPDATA%\EkipmanTakip\appsettings.json), yoksa program
/// klasöründeki appsettings.json kullanılır. Program "Program Files" altına kurulduğunda o klasöre
/// yazılamadığı için Veritabanı Bağlantısı penceresinde girilen bilgiler kullanıcı klasörüne yazılır.
/// Şifre içerdiği için appsettings.json GitHub'a gönderilmez; örnek dosya appsettings.example.json'dur.
/// </summary>
public static class VeritabaniAyarlari
{
    public const string AyarDosyasi = "appsettings.json";
    private const string BaglantiAdi = "EkipmanTakip";

    /// <summary>Hiç ayar yokken pencerede önerilen değerler (PostgreSQL'in varsayılan kurulumu).</summary>
    public const string VarsayilanBaglanti = "Host=localhost;Port=5432;Database=ekipman_takip;Username=postgres";

    /// <summary>Kullanıcının Veritabanı Bağlantısı penceresinden kaydettiği ayar dosyası.</summary>
    public static string KullaniciAyarDosyasi => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EkipmanTakip", AyarDosyasi);

    /// <summary>Deneme çalıştırmalarında başka bir ayar dosyası göstermek için ortam değişkeni (gerçek kayıtlara dokunulmaz).</summary>
    public const string AyarDosyasiDegiskeni = "EKIPMAN_TAKIP_AYAR";

    // Her veritabanı işleminde dosya yeniden okunmasın diye okunan değer saklanır.
    private static string? _okunan;

    /// <summary>Kullanılabilecek bir ayar dosyası var mı?</summary>
    public static bool AyarVarMi() => AyarDosyasiniBul(null) != null;

    public static string BaglantiCumlesiniOku(string? klasor = null)
    {
        if (klasor == null && _okunan != null)
            return _okunan;

        var dosya = AyarDosyasiniBul(klasor)
                    ?? throw new FileNotFoundException(
                        "Veritabanı bağlantı ayarı bulunamadı. Giriş ekranındaki \"Veritabanı ayarları\" " +
                        "bağlantısından PostgreSQL bilgilerinizi girin.", AyarDosyasi);

        var ayarlar = new ConfigurationBuilder()
            .SetBasePath(Path.GetDirectoryName(dosya)!)
            .AddJsonFile(Path.GetFileName(dosya), optional: false)
            .Build();

        var baglanti = ayarlar.GetConnectionString(BaglantiAdi)
                       ?? throw new InvalidOperationException($"'{BaglantiAdi}' bağlantı cümlesi ayar dosyasında yok.");
        if (klasor == null)
            _okunan = baglanti;
        return baglanti;
    }

    /// <summary>
    /// Kullanılacak ayar dosyasını bulur: klasör verildiyse sadece o klasöre bakılır; verilmediyse sırayla ortam
    /// değişkeninin gösterdiği dosyaya, kullanıcının kaydettiği dosyaya ve program klasörüne. Hiçbiri yoksa null.
    /// </summary>
    private static string? AyarDosyasiniBul(string? klasor)
    {
        var adaylar = klasor != null
            ? new string?[] { Path.Combine(klasor, AyarDosyasi) }
            : new[] { Environment.GetEnvironmentVariable(AyarDosyasiDegiskeni), KullaniciAyarDosyasi, Path.Combine(AppContext.BaseDirectory, AyarDosyasi) };
        return adaylar.FirstOrDefault(File.Exists);
    }

    /// <summary>Kayıtlı bağlantı bilgisi (yoksa varsayılan değerler); pencere açılırken alanları doldurmak için.</summary>
    public static string MevcutVeyaVarsayilan()
    {
        try
        {
            return BaglantiCumlesiniOku();
        }
        catch (Exception ex) when (ex is FileNotFoundException or InvalidOperationException or FormatException)
        {
            return VarsayilanBaglanti;
        }
    }

    /// <summary>Bağlantı bilgisini kullanıcının ayar dosyasına yazar; bundan sonraki bağlantılar bu bilgiyi kullanır.</summary>
    public static void Kaydet(string baglanti)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(KullaniciAyarDosyasi)!);
        var icerik = new Dictionary<string, Dictionary<string, string>>
        {
            ["ConnectionStrings"] = new() { [BaglantiAdi] = baglanti },
        };
        File.WriteAllText(KullaniciAyarDosyasi, JsonSerializer.Serialize(icerik, new JsonSerializerOptions { WriteIndented = true }));
        _okunan = baglanti;
    }

    /// <summary>
    /// Verilen bilgilerle PostgreSQL'e bağlanmayı dener. Başarılıysa null, değilse kullanıcıya gösterilecek
    /// açıklamayı döndürür. Veritabanı henüz yoksa bu bir hata sayılmaz: program ilk açılışta oluşturur.
    /// </summary>
    public static async Task<string?> BaglantiyiDeneAsync(string baglanti)
    {
        var bilgi = new NpgsqlConnectionStringBuilder(baglanti) { Timeout = 5 };
        try
        {
            await using var baglan = new NpgsqlConnection(bilgi.ConnectionString);
            await baglan.OpenAsync();
            return null;
        }
        catch (PostgresException pg) when (pg.SqlState == PostgresErrorCodes.InvalidCatalogName)
        {
            // Veritabanı yok: sunucu ve şifre doğru mu diye varsayılan "postgres" veritabanıyla denenir.
            bilgi.Database = "postgres";
            return await BaglantiyiDeneAsync(bilgi.ConnectionString);
        }
        catch (PostgresException pg) when (pg.SqlState == PostgresErrorCodes.InvalidPassword)
        {
            return "Kullanıcı adı veya şifre yanlış.";
        }
        catch (PostgresException pg)
        {
            return $"PostgreSQL bağlantıyı reddetti: {pg.MessageText}";
        }
        catch (Exception ex) when (SunucuyaUlasilamadi(ex))
        {
            return "Sunucuya ulaşılamadı. PostgreSQL'in kurulu ve çalışır durumda olduğunu, sunucu adı ile portun doğru olduğunu kontrol edin.";
        }
        catch (NpgsqlException) when (string.IsNullOrEmpty(bilgi.Password))
        {
            return "Şifre girilmedi. Bu PostgreSQL sunucusu şifre istiyor.";
        }
        catch (Exception ex) when (ex is NpgsqlException or ArgumentException)
        {
            return $"Bağlantı kurulamadı: {ex.Message}";
        }
    }

    /// <summary>Hata, sunucuya hiç ulaşılamamasından mı (kapalı, yanlış sunucu adı / port, zaman aşımı)?</summary>
    private static bool SunucuyaUlasilamadi(Exception? hata)
    {
        for (; hata != null; hata = hata.InnerException)
            if (hata is System.Net.Sockets.SocketException or TimeoutException or IOException)
                return true;
        return false;
    }
}
