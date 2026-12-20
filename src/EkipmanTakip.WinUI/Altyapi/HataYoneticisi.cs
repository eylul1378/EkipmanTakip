using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Business.Dogrulama;
using DevExpress.XtraEditors;
using Npgsql;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Uygulamadaki tüm hataların tek merkezden ele alındığı sınıf.
/// Hata türüne göre kullanıcıya anlaşılır bir mesaj gösterir, beklenmeyen hataları dosyaya yazar.
/// </summary>
internal static class HataYoneticisi
{
    private static readonly string LogDosyasi = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EkipmanTakip", "hata.log");

    /// <summary>Yakalanmamış hataların programı kapatmasını engeller (Program.Main başında çağrılır).</summary>
    public static void Kaydet()
    {
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Goster(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                Logla(ex);
        };
        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            Logla(e.Exception);
            e.SetObserved();
        };
    }

    public static void Goster(Exception hata, IWin32Window? sahip = null)
    {
        if (hata is AggregateException { InnerExceptions.Count: 1 } toplu)
            hata = toplu.InnerExceptions[0];

        if (Bul<DogrulamaHatasi>(hata) is { } dogrulama)
        {
            var maddeler = string.Join(Environment.NewLine, dogrulama.Hatalar.Select(h => "•  " + h));
            XtraMessageBox.Show(sahip, maddeler, "Lütfen kontrol edin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (Bul<PostgresException>(hata) is { } pg)
        {
            var mesaj = pg.SqlState switch
            {
                PostgresErrorCodes.UniqueViolation => "Bu bilgilere sahip bir kayıt zaten var.",
                PostgresErrorCodes.ForeignKeyViolation => "Bu kayıt başka kayıtlarda kullanıldığı için işlem yapılamadı.",
                PostgresErrorCodes.CheckViolation => "Girilen değerlerden biri izin verilen aralığın dışında.",
                PostgresErrorCodes.InvalidPassword => "Veritabanı şifresi yanlış. Giriş ekranındaki \"Veritabanı ayarları\" bağlantısından düzeltin.",
                _ => null,
            };
            if (mesaj != null)
            {
                XtraMessageBox.Show(sahip, mesaj, "Veritabanı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        if (Bul<NpgsqlException>(hata) != null || Bul<System.Net.Sockets.SocketException>(hata) != null)
        {
            Logla(hata);
            XtraMessageBox.Show(sahip,
                "Veritabanına bağlanılamadı.\n\nPostgreSQL servisinin çalıştığından ve giriş ekranındaki " +
                "\"Veritabanı ayarları\" bölümündeki bilgilerin doğru olduğundan emin olun.",
                "Bağlantı hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (Bul<FileNotFoundException>(hata) is { } dosya)
        {
            XtraMessageBox.Show(sahip, dosya.Message, "Dosya bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        Logla(hata);
        XtraMessageBox.Show(sahip,
            $"Beklenmeyen bir hata oluştu:\n{hata.Message}\n\nAyrıntılar hata kaydına yazıldı:\n{LogDosyasi}",
            "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Hata veritabanına bağlanamamaktan mı kaynaklanıyor (sunucu kapalı, şifre yanlış, ayar yok)?
    /// Öyleyse giriş ekranı Veritabanı Bağlantısı penceresini açar; açıklama <paramref name="sorun"/> ile verilir.
    /// </summary>
    public static bool BaglantiHatasiMi(Exception hata, out string sorun)
    {
        sorun = string.Empty;
        if (Bul<FileNotFoundException>(hata) is { FileName: VeritabaniAyarlari.AyarDosyasi })
            sorun = "Veritabanı bağlantı ayarı bulunamadı.";
        else if (Bul<PostgresException>(hata) is { } pg)
            sorun = pg.SqlState is PostgresErrorCodes.InvalidPassword or PostgresErrorCodes.InvalidAuthorizationSpecification
                ? "Veritabanı kullanıcı adı veya şifresi yanlış."
                : string.Empty;
        else if (Bul<NpgsqlException>(hata) != null || Bul<System.Net.Sockets.SocketException>(hata) != null)
            sorun = "Veritabanı sunucusuna bağlanılamadı.";
        return sorun.Length > 0;
    }

    /// <summary>Hata zincirinde (InnerException) istenen türde bir hata arar.</summary>
    private static T? Bul<T>(Exception? hata) where T : Exception
    {
        while (hata != null)
        {
            if (hata is T aranan)
                return aranan;
            hata = hata.InnerException;
        }
        return null;
    }

    private static void Logla(Exception hata)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(LogDosyasi)!);
            File.AppendAllText(LogDosyasi, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {hata}{Environment.NewLine}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // Log yazılamıyorsa programı ayrıca bozmayalım.
        }
    }
}
