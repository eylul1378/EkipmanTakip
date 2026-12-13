using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Concrete;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.Business.Concrete;

public class KategoriServisi : ServisBase<Kategori>
{
    public KategoriServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new KategoriDogrulayici(), contextOlustur)
    {
    }

    public override async Task<List<Kategori>> TumunuGetirAsync()
        => (await Repo.ListeleAsync()).OrderBy(k => k.Ad).ToList();

    protected override void Duzenle(Kategori k)
    {
        k.Ad = k.Ad?.Trim() ?? string.Empty;
    }

    protected override async Task EklemeKontrolleriAsync(Kategori k)
    {
        if (await Repo.VarMiAsync(x => x.Ad.ToLower() == k.Ad.ToLower()))
            throw new DogrulamaHatasi($"'{k.Ad}' adında bir kategori zaten var.");
    }

    protected override async Task GuncellemeKontrolleriAsync(Kategori k)
    {
        if (await Repo.VarMiAsync(x => x.Id != k.Id && x.Ad.ToLower() == k.Ad.ToLower()))
            throw new DogrulamaHatasi($"'{k.Ad}' adında başka bir kategori zaten var.");
    }

    protected override async Task SilmeKontrolleriAsync(Kategori k)
    {
        var ekipmanRepo = new EfRepository<Ekipman>(ContextOlustur);
        int adet = await ekipmanRepo.SayAsync(e => e.KategoriId == k.Id);
        if (adet > 0)
            throw new DogrulamaHatasi($"Bu kategoride {adet} ekipman var. Önce ekipmanları başka kategoriye taşıyın.");
    }
}
