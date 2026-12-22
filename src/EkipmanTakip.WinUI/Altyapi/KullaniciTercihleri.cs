using System.Text.Json;

namespace EkipmanTakip.WinUI.Altyapi;

/// <summary>
/// Kullanıcının bilgisayara özel tercihleri (açık/koyu tema, yazı boyutu, menünün genişliği, son kullanıcı adı).
/// %AppData%\EkipmanTakip\tercihler.json dosyasında saklanır.
/// </summary>
internal sealed class KullaniciTercihleri
{
    private static readonly string Dosya = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "EkipmanTakip", "tercihler.json");

    /// <summary>Koyu tema seçiliyse true (WXI temasının koyu paleti).</summary>
    public bool KoyuTema { get; set; }

    /// <summary>0: Normal, 1: Büyük, 2: Çok büyük (bkz. TemaYoneticisi.YaziBoyutlari).</summary>
    public int YaziBoyutu { get; set; }
    /// <summary>Sol menü daraltılmış (yalnız simgeler) mi.</summary>
    public bool MenuDar { get; set; }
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
