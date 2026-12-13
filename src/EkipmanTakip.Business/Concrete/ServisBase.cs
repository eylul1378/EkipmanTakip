using EkipmanTakip.Business.Abstract;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Abstract;
using EkipmanTakip.DataAccess.Concrete;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Abstract;

namespace EkipmanTakip.Business.Concrete;

/// <summary>
/// Tüm servislerin ortak davranışını içeren soyut temel sınıf.
/// Ekle / Güncelle / Sil adımları sabittir (doğrula → kontrol et → kaydet);
/// alt sınıflar sadece kendine özel kontrolleri "virtual" metotları ezerek ekler (Template Method deseni).
/// </summary>
public abstract class ServisBase<T> : IServis<T> where T : BaseEntity
{
    protected readonly Func<EkipmanTakipContext> ContextOlustur;
    protected readonly IRepository<T> Repo;
    protected readonly DogrulayiciBase<T> Dogrulayici;

    protected ServisBase(DogrulayiciBase<T> dogrulayici, Func<EkipmanTakipContext>? contextOlustur = null)
    {
        ContextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
        Repo = new EfRepository<T>(ContextOlustur);
        Dogrulayici = dogrulayici;
    }

    public virtual Task<List<T>> TumunuGetirAsync() => Repo.ListeleAsync();

    public virtual Task<T?> GetirAsync(int id) => Repo.IdIleGetirAsync(id);

    public virtual async Task<T> EkleAsync(T varlik)
    {
        Duzenle(varlik);
        Dogrulayici.Dogrula(varlik);
        await EklemeKontrolleriAsync(varlik);
        return await Repo.EkleAsync(varlik);
    }

    public virtual async Task GuncelleAsync(T varlik)
    {
        Duzenle(varlik);
        Dogrulayici.Dogrula(varlik);
        await GuncellemeKontrolleriAsync(varlik);
        await Repo.GuncelleAsync(varlik);
    }

    public virtual async Task SilAsync(int id)
    {
        var varlik = await Repo.IdIleGetirAsync(id)
                     ?? throw new DogrulamaHatasi("Silinmek istenen kayıt bulunamadı.");
        await SilmeKontrolleriAsync(varlik);
        await Repo.SilAsync(varlik);
    }

    /// <summary>Kaydetmeden önce veriyi düzenler (ör. boşlukları kırpma). Varsayılan: hiçbir şey yapmaz.</summary>
    protected virtual void Duzenle(T varlik) { }

    protected virtual Task EklemeKontrolleriAsync(T varlik) => Task.CompletedTask;

    protected virtual Task GuncellemeKontrolleriAsync(T varlik) => Task.CompletedTask;

    protected virtual Task SilmeKontrolleriAsync(T varlik) => Task.CompletedTask;
}
