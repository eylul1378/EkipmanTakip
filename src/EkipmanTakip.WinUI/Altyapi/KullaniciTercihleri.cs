using System.Text.Json;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Kullanıcının bilgisayara özel tercihleri (tema, son kullanıcı adı).
/// %AppData%\EkipmanTakip\tercihler.json dosyasında saklanır.
/// </summary>
internal sealed class KullaniciTercihleri
{
    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EkipmanTakip", "tercihler.json");

    public string TemaAdi { get; set; } = "WXI";
    public string? PaletAdi { get; set; } = "Freshness";
    public bool KullaniciAdiniHatirla { get; set; } = true;
    public string? SonKullaniciAdi { get; set; }

    public static KullaniciTercihleri Yukle()
    {
        try
        {
            if (File.Exists(Dosya))
                return JsonSerializer.Deserialize<KullaniciTercihleri>(File.ReadAllText(Dosya)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            // Dosya bozuksa varsayılan tercihlerle devam edilir.
        }
        return new KullaniciTercihleri();
    }

    public void Kaydet()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Dosya)!);
            File.WriteAllText(Dosya, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Tercih kaydedilemezse uygulama çalışmaya devam eder.
        }
    }
}
