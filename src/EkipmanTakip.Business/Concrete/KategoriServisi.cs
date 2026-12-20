using Microsoft.EntityFrameworkCore;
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

    /// <summary>Her kategoriye kaç aktif ekipman bağlı olduğunu döner (kategori Id → ekipman sayısı).</summary>
    public async Task<Dictionary<int, int>> EkipmanSayilariAsync()
    {
        await using var context = ContextOlustur();
        return await context.Ekipmanlar
            .Where(e => e.AktifMi)
            .GroupBy(e => e.KategoriId)
            .ToDictionaryAsync(g => g.Key, g => g.Count());
    }

    protected override void Duzenle(Kategori k)
    {
        k.Ad = k.Ad?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Aynı adda daha önce silinmiş bir kategori varsa yeni kayıt açılmaz, o kategori yeni bilgilerle geri getirilir
    /// (kategori adı veritabanında benzersiz olduğu için).
    /// </summary>
    public override async Task<Kategori> EkleAsync(Kategori k)
    {
        Duzenle(k);
        var silinmis = await Repo.GetirAsync(x => !x.AktifMi && x.Ad.ToLower() == k.Ad.ToLower());
        if (silinmis == null)
            return await base.EkleAsync(k);

        k.Id = silinmis.Id;
        k.OlusturmaTarihi = silinmis.OlusturmaTarihi;
        k.AktifMi = true;
        Dogrulayici.Dogrula(k);
        await Repo.GuncelleAsync(k);
        return k;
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
