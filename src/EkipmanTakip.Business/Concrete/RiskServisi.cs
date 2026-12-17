using EkipmanTakip.Business.Risk;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

/// <summary>Ekipmanların risk puanlarını hesaplar, kaydeder ve listeler.</summary>
public class RiskServisi
{
    /// <summary>Kullanılabilir hesaplama yöntemleri (ekrandaki "Yöntem" listesi buradan dolar).</summary>
    public static IReadOnlyList<IRiskHesaplayici> Yontemler { get; } =
        new IRiskHesaplayici[] { new FmeaRiskHesaplayici(), new GecmisVeriRiskHesaplayici() };

    private readonly Func<EkipmanTakipContext> _contextOlustur;

    public RiskServisi(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
    }

    /// <summary>Tüm aktif ekipmanların riskini seçilen yöntemle hesaplar ve bugünün tarihiyle kaydeder.</summary>
    /// <returns>Kaydedilen değerlendirme sayısı.</returns>
    public async Task<int> HesaplaVeKaydetAsync(IRiskHesaplayici yontem)
    {
        await using var c = _contextOlustur();
        var veriler = await EkipmanVerileriniYukleAsync(c);

        var simdi = DateTime.Now;
        var kayitlar = RiskGirdisiOlusturucu.Olustur(veriler, simdi)
            .Select(x => RiskGirdisiOlusturucu.KayitOlustur(x.Ekipman, yontem.Hesapla(x.Girdi), yontem, simdi))
            .ToList();

        c.RiskDegerlendirmeleri.AddRange(kayitlar);
        await c.SaveChangesAsync();
        return kayitlar.Count;
    }

    /// <summary>Her aktif ekipmanın en son risk değerlendirmesi (en riskli üstte).</summary>
    public async Task<List<RiskDegerlendirmesi>> SonDegerlendirmelerAsync()
    {
        await using var c = _contextOlustur();
        return await c.RiskDegerlendirmeleri.AsNoTracking()
            .Where(r => r.AktifMi && r.Ekipman.AktifMi &&
                        r.DegerlendirmeTarihi == c.RiskDegerlendirmeleri
                            .Where(x => x.EkipmanId == r.EkipmanId && x.AktifMi)
                            .Max(x => x.DegerlendirmeTarihi))
            .Include(r => r.Ekipman).ThenInclude(e => e.Kategori)
            .Include(r => r.Ekipman).ThenInclude(e => e.Lokasyon)
            .OrderByDescending(r => r.RiskPuani).ThenBy(r => r.Ekipman.Kod)
            .ToListAsync();
    }

    /// <summary>Aktif ekipmanları arıza, bakım ve plan kayıtlarıyla birlikte yükler (risk ve yapay zeka ortak kullanır).</summary>
    internal static async Task<List<EkipmanVerisi>> EkipmanVerileriniYukleAsync(EkipmanTakipContext c)
    {
        var ekipmanlar = await c.Ekipmanlar.AsNoTracking().Where(e => e.AktifMi)
            .Include(e => e.Kategori).ToListAsync();
        var arizalar = await c.ArizaKayitlari.AsNoTracking().Where(a => a.AktifMi).ToListAsync();
        var bakimlar = await c.BakimKayitlari.AsNoTracking().Where(b => b.AktifMi).ToListAsync();
        var planlar = await c.BakimPlanlari.AsNoTracking().Where(p => p.AktifMi).ToListAsync();

        var arizaGruplari = arizalar.ToLookup(a => a.EkipmanId);
        var bakimGruplari = bakimlar.ToLookup(b => b.EkipmanId);
        var planGruplari = planlar.ToLookup(p => p.EkipmanId);
        return ekipmanlar.Select(e => new EkipmanVerisi(
            e, arizaGruplari[e.Id].ToList(), bakimGruplari[e.Id].ToList(), planGruplari[e.Id].ToList())).ToList();
    }

    /// <summary>Bir ekipmanın tüm risk değerlendirmeleri (eskiden yeniye), grafik için.</summary>
    public async Task<List<RiskDegerlendirmesi>> GecmisAsync(int ekipmanId)
    {
        await using var c = _contextOlustur();
        return await c.RiskDegerlendirmeleri.AsNoTracking()
            .Where(r => r.EkipmanId == ekipmanId && r.AktifMi)
            .OrderBy(r => r.DegerlendirmeTarihi)
            .ToListAsync();
    }
}
