using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Concrete;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.Business.Concrete;

public class LokasyonServisi : ServisBase<Lokasyon>
{
    public LokasyonServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new LokasyonDogrulayici(), contextOlustur)
    {
    }

    public override async Task<List<Lokasyon>> TumunuGetirAsync()
        => (await Repo.ListeleAsync()).OrderBy(l => l.Bina).ThenBy(l => l.Ad).ToList();

    protected override void Duzenle(Lokasyon l)
    {
        l.Ad = l.Ad?.Trim() ?? string.Empty;
        l.Bina = l.Bina?.Trim();
        l.Kat = l.Kat?.Trim();
    }

    protected override async Task SilmeKontrolleriAsync(Lokasyon l)
    {
        var ekipmanRepo = new EfRepository<Ekipman>(ContextOlustur);
        int adet = await ekipmanRepo.SayAsync(e => e.LokasyonId == l.Id);
        if (adet > 0)
            throw new DogrulamaHatasi($"Bu lokasyonda {adet} ekipman var. Önce ekipmanları başka lokasyona taşıyın.");
    }
}
