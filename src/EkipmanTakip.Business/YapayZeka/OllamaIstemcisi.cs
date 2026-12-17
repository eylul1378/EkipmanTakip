using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EkipmanTakip.Business.YapayZeka;

/// <summary>Sohbetteki bir mesaj: rol "system", "user" veya "assistant".</summary>
public record SohbetMesaji(
    [property: JsonPropertyName("role")] string Rol,
    [property: JsonPropertyName("content")] string Icerik);

/// <summary>
/// Bilgisayarda çalışan Ollama sunucusuyla (yerel dil modeli) konuşur. İnternet gerekmez:
/// istekler sadece bu bilgisayardaki http://localhost:11434 adresine gider.
/// </summary>
public class OllamaIstemcisi
{
    public const string VarsayilanAdres = "http://localhost:11434";

    // Isıtma ve sohbet aynı ayarları kullanmalı; bağlam boyutu farklı olursa Ollama modeli yeniden yükler.
    private static readonly object Ayarlar = new { temperature = 0.3, num_ctx = 8192 };

    private static readonly HttpClient Http = new() { BaseAddress = new Uri(VarsayilanAdres), Timeout = Timeout.InfiniteTimeSpan };

    /// <summary>Ollama sunucusu çalışıyor mu? (en fazla 2 saniye bekler)</summary>
    public async Task<bool> CalisiyorMuAsync()
    {
        try
        {
            using var zaman = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            using var cevap = await Http.GetAsync("/api/version", zaman.Token);
            return cevap.IsSuccessStatusCode;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return false;
        }
    }

    /// <summary>Sunucu kapalıysa "ollama serve" komutuyla arka planda başlatır ve hazır olmasını bekler.</summary>
    public async Task<bool> GerekirseBaslatAsync()
    {
        if (await CalisiyorMuAsync())
            return true;

        var program = OllamaYolunuBul();
        if (program == null)
            return false;

        Process.Start(new ProcessStartInfo(program, "serve")
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            WindowStyle = ProcessWindowStyle.Hidden,
        });

        for (int i = 0; i < 30; i++)
        {
            await Task.Delay(500);
            if (await CalisiyorMuAsync())
                return true;
        }
        return false;
    }

    /// <summary>İstenen model bilgisayara indirilmiş mi?</summary>
    public async Task<bool> ModelVarMiAsync(string model)
    {
        var liste = await Http.GetFromJsonAsync<JsonElement>("/api/tags");
        return liste.GetProperty("models").EnumerateArray()
            .Any(m => m.GetProperty("name").GetString() is { } ad &&
                      (ad == model || ad == model + ":latest"));
    }

    /// <summary>Modeli belleğe (ekran kartına) yükler; böylece ilk soru beklemeden cevaplanır.</summary>
    public async Task IsitAsync(string model)
    {
        using var cevap = await Http.PostAsJsonAsync("/api/generate", new { model, prompt = "", keep_alive = "60m", options = Ayarlar });
        cevap.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Mesajları modele gönderir; cevap parça parça geldikçe <paramref name="parcaGeldi"/> çağrılır
    /// (ekranda yazıyormuş gibi görünür). Tüm cevabı döndürür.
    /// </summary>
    public async Task<string> SohbetAsync(string model, IEnumerable<SohbetMesaji> mesajlar,
                                          Action<string>? parcaGeldi = null, CancellationToken iptal = default)
    {
        var istek = new
        {
            model,
            messages = mesajlar,
            stream = true,
            keep_alive = "60m",
            options = Ayarlar,
        };
        using var mesaj = new HttpRequestMessage(HttpMethod.Post, "/api/chat") { Content = JsonContent.Create(istek) };
        using var cevap = await Http.SendAsync(mesaj, HttpCompletionOption.ResponseHeadersRead, iptal);
        cevap.EnsureSuccessStatusCode();

        // Cevap satır satır JSON olarak akar: {"message":{"content":"..."},"done":false}
        var tumu = new StringBuilder();
        using var okuyucu = new StreamReader(await cevap.Content.ReadAsStreamAsync(iptal));
        while (await okuyucu.ReadLineAsync(iptal) is { } satir)
        {
            if (string.IsNullOrWhiteSpace(satir))
                continue;
            using var json = JsonDocument.Parse(satir);
            if (json.RootElement.TryGetProperty("error", out var hata))
                throw new InvalidOperationException(hata.GetString());
            if (json.RootElement.TryGetProperty("message", out var m) &&
                m.GetProperty("content").GetString() is { Length: > 0 } parca)
            {
                tumu.Append(parca);
                parcaGeldi?.Invoke(parca);
            }
            if (json.RootElement.TryGetProperty("done", out var bitti) && bitti.GetBoolean())
                break;
        }
        return tumu.ToString();
    }

    /// <summary>ollama.exe'yi önce PATH'te, sonra varsayılan kurulum klasöründe arar.</summary>
    private static string? OllamaYolunuBul()
    {
        var adaylar = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Select(k => Path.Combine(k.Trim(), "ollama.exe"))
            .Append(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                 "Programs", "Ollama", "ollama.exe"));
        return adaylar.FirstOrDefault(File.Exists);
    }
}
