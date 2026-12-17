using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.Business.Concrete;

/// <summary>Periyodik bakım planlarını yönetir ve yaklaşan / geciken bakımları bulur.</summary>
public class BakimPlaniServisi : ServisBase<BakimPlani>
{
    public BakimPlaniServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new BakimPlaniDogrulayici(), contextOlustur)
    {
    }

    /// <summary>Planları ekipman bilgisiyle getirir (en yakın bakım üstte).</summary>
    /// <param name="sonrakiEnGec">Verilirse sadece sonraki bakımı bu tarihe kadar olanlar gelir (gecikenler dahil).</param>
    public async Task<List<BakimPlani>> DetayliListeleAsync(int? ekipmanId = null, DateTime? sonrakiEnGec = null)
    {
        var liste = await Repo.ListeleAsync(
            p => p.Ekipman.AktifMi &&
                 (ekipmanId == null || p.EkipmanId == ekipmanId) &&
                 (sonrakiEnGec == null || p.SonrakiBakimTarihi <= sonrakiEnGec),
            false, p => p.Ekipman);
        return liste.OrderBy(p => p.SonrakiBakimTarihi).ToList();
    }

    /// <summary>Önümüzdeki 'gun' gün içinde yapılması gereken (gecikenler dahil) bakımlar.</summary>
    public async Task<List<BakimPlani>> YaklasanBakimlarAsync(int gun = 7)
    {
        var sinir = DateTime.Today.AddDays(gun);
        var liste = await Repo.ListeleAsync(p => p.SonrakiBakimTarihi <= sinir && p.Ekipman.AktifMi, false, p => p.Ekipman);
        return liste.OrderBy(p => p.SonrakiBakimTarihi).ToList();
    }

    public async Task<List<BakimPlani>> GecikenBakimlarAsync()
    {
        var bugun = DateTime.Today;
        var liste = await Repo.ListeleAsync(p => p.SonrakiBakimTarihi < bugun && p.Ekipman.AktifMi, false, p => p.Ekipman);
        return liste.OrderBy(p => p.SonrakiBakimTarihi).ToList();
    }

    /// <summary>Son bakım tarihi biliniyorsa sonraki bakım tarihi otomatik hesaplanır.</summary>
    protected override void Duzenle(BakimPlani p)
    {
        p.Ad = p.Ad?.Trim() ?? string.Empty;
        if (p.SonBakimTarihi.HasValue)
            p.SonrakiBakimTarihi = SonrakiTarihiHesapla(p.SonBakimTarihi.Value, p.PeriyotGun);
    }

    public static DateTime SonrakiTarihiHesapla(DateTime sonBakim, int periyotGun)
        => sonBakim.Date.AddDays(periyotGun);
}
