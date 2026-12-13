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

    public async Task<List<BakimPlani>> DetayliListeleAsync(int? ekipmanId = null)
    {
        var liste = await Repo.ListeleAsync(p => ekipmanId == null || p.EkipmanId == ekipmanId, false, p => p.Ekipman);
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
