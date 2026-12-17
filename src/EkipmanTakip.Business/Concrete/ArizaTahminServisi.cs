using System.Text.Json;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.Business.Risk;
using EkipmanTakip.Business.YapayZeka;
using EkipmanTakip.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

/// <summary>
/// Yapay zeka arıza tahmini: modeli eğitir, dosyaya kaydeder, her ekipman için 30 gün içinde
/// arıza olasılığını hesaplar ve sonucu ekipmanın son risk değerlendirmesine yazar.
/// Model bir kez eğitilince dosyadan yüklenir; program her açılışta yeniden eğitmez.
/// </summary>
public class ArizaTahminServisi
{
    private static readonly string VarsayilanKlasor = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EkipmanTakip", "Model");

    // Model tüm ekranlarda ortak kullanılır; aynı anda iki eğitim/yükleme olmasın diye kilitlenir.
    private static readonly SemaphoreSlim Kilit = new(1, 1);
    private static ArizaTahminModeli? _ortakModel;

    private readonly Func<EkipmanTakipContext> _contextOlustur;
    private readonly string _klasor;

    public ArizaTahminServisi(Func<EkipmanTakipContext>? contextOlustur = null, string? modelKlasoru = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
        _klasor = modelKlasoru ?? VarsayilanKlasor;
    }

    private string ModelDosyasi => Path.Combine(_klasor, "ariza-tahmin-modeli.zip");
    private string BasariDosyasi => Path.Combine(_klasor, "model-basarisi.json");

    public ModelBasarisi? Basari => _ortakModel?.Basari;

    /// <summary>Modeli veritabanındaki geçmişle baştan eğitir ve kaydeder.</summary>
    public async Task<ModelBasarisi> EgitAsync()
    {
        await Kilit.WaitAsync();
        try
        {
            return await EgitKilitsizAsync();
        }
        finally
        {
            Kilit.Release();
        }
    }

    /// <summary>
    /// Tüm aktif ekipmanlar için tahmin yapar (en olası arıza en üstte). <paramref name="kaydet"/> true ise
    /// tahminler ekipmanların son risk değerlendirmesine de yazılır.
    /// </summary>
    public async Task<List<ArizaTahmini>> TahminleriGetirAsync(bool kaydet = true)
    {
        await using var c = _contextOlustur();
        var veriler = await RiskServisi.EkipmanVerileriniYukleAsync(c);
        var model = await ModeliHazirlaAsync();

        var sonRiskler = await c.RiskDegerlendirmeleri
            .Where(r => r.AktifMi && r.DegerlendirmeTarihi == c.RiskDegerlendirmeleri
                .Where(x => x.EkipmanId == r.EkipmanId && x.AktifMi)
                .Max(x => x.DegerlendirmeTarihi))
            .ToDictionaryAsync(r => r.EkipmanId);

        var tahminler = await Task.Run(() => RiskGirdisiOlusturucu.Olustur(veriler, DateTime.Now)
            .Select(x => new ArizaTahmini
            {
                Ekipman = x.Ekipman,
                Girdi = x.Girdi,
                Olasilik = Math.Round(model.Tahmin(x.Girdi), 4),
                RiskSeviyesi = sonRiskler.TryGetValue(x.Ekipman.Id, out var r) ? r.RiskSeviyesi : null,
            })
            .OrderByDescending(t => t.Olasilik).ThenBy(t => t.Ekipman.Kod)
            .ToList());

        // Tahmin, ekipmanın son risk değerlendirmesine de yazılır (risk ekranında görünsün).
        if (kaydet)
        {
            foreach (var t in tahminler)
                if (sonRiskler.TryGetValue(t.Ekipman.Id, out var risk))
                    risk.YapayZekaTahmini = (float)t.Olasilik;
            await c.SaveChangesAsync();
        }

        return tahminler;
    }

    /// <summary>Modeli önceden hazırlar (program açılırken arka planda çağrılır; ekran açılınca beklenmesin).</summary>
    public Task HazirlaAsync() => ModeliHazirlaAsync();

    /// <summary>Model bellekte yoksa dosyadan yükler, dosya da yoksa eğitir.</summary>
    private async Task<ArizaTahminModeli> ModeliHazirlaAsync()
    {
        if (_ortakModel is { EgitildiMi: true })
            return _ortakModel;

        await Kilit.WaitAsync();
        try
        {
            if (_ortakModel is { EgitildiMi: true })
                return _ortakModel;

            if (File.Exists(ModelDosyasi) && File.Exists(BasariDosyasi))
            {
                try
                {
                    var basari = JsonSerializer.Deserialize<ModelBasarisi>(await File.ReadAllTextAsync(BasariDosyasi));
                    // Kayıtlı model başka (eski) bir veriyle eğitildiyse kullanılmaz, yeniden eğitilir.
                    if (basari != null && basari.VeriImzasi == await VeriImzasiAsync())
                    {
                        var model = new ArizaTahminModeli();
                        model.Yukle(ModelDosyasi, basari);
                        _ortakModel = model;
                        return model;
                    }
                }
                catch (Exception)
                {
                    // Dosya bozuksa model yeniden eğitilir.
                }
            }

            await EgitKilitsizAsync();
            return _ortakModel!;
        }
        finally
        {
            Kilit.Release();
        }
    }

    /// <summary>Verinin kısa özeti: ekipman sayısı, arıza sayısı ve en son arıza tarihi.</summary>
    private async Task<string> VeriImzasiAsync()
    {
        await using var c = _contextOlustur();
        int ekipman = await c.Ekipmanlar.CountAsync(e => e.AktifMi);
        int ariza = await c.ArizaKayitlari.CountAsync(a => a.AktifMi);
        var son = await c.ArizaKayitlari.Where(a => a.AktifMi).MaxAsync(a => (DateTime?)a.ArizaTarihi);
        return $"{ekipman}|{ariza}|{son:yyyyMMddHHmm}";
    }

    private async Task<ModelBasarisi> EgitKilitsizAsync()
    {
        List<EkipmanVerisi> veriler;
        await using (var c = _contextOlustur())
            veriler = await RiskServisi.EkipmanVerileriniYukleAsync(c);

        var model = new ArizaTahminModeli();
        var basari = await Task.Run(() => model.Egit(veriler, DateTime.Now));
        basari.VeriImzasi = await VeriImzasiAsync();

        model.Kaydet(ModelDosyasi);
        await File.WriteAllTextAsync(BasariDosyasi, JsonSerializer.Serialize(basari));
        _ortakModel = model;
        return basari;
    }
}
