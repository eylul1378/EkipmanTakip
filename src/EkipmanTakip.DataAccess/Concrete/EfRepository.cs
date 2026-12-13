using System.Linq.Expressions;
using EkipmanTakip.DataAccess.Abstract;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.DataAccess.Concrete;

/// <summary>
/// IRepository arayüzünün Entity Framework Core ile yazılmış uygulaması.
/// Her işlem kendi kısa ömürlü DbContext nesnesini açıp kapatır.
/// </summary>
public class EfRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly Func<EkipmanTakipContext> _contextOlustur;

    public EfRepository() : this(() => new EkipmanTakipContext())
    {
    }

    /// <summary>Test veya farklı bağlantı için context üreten metot dışarıdan verilebilir.</summary>
    public EfRepository(Func<EkipmanTakipContext> contextOlustur)
    {
        _contextOlustur = contextOlustur;
    }

    public async Task<List<T>> ListeleAsync(Expression<Func<T, bool>>? filtre = null,
                                            bool pasiflerDahil = false,
                                            params Expression<Func<T, object?>>[] dahilEdilecekler)
    {
        await using var context = _contextOlustur();
        IQueryable<T> sorgu = SorguHazirla(context, dahilEdilecekler);

        if (!pasiflerDahil)
            sorgu = sorgu.Where(x => x.AktifMi);
        if (filtre != null)
            sorgu = sorgu.Where(filtre);

        return await sorgu.ToListAsync();
    }

    public async Task<T?> GetirAsync(Expression<Func<T, bool>> filtre,
                                     params Expression<Func<T, object?>>[] dahilEdilecekler)
    {
        await using var context = _contextOlustur();
        return await SorguHazirla(context, dahilEdilecekler).FirstOrDefaultAsync(filtre);
    }

    public async Task<T?> IdIleGetirAsync(int id)
    {
        await using var context = _contextOlustur();
        return await context.Set<T>().AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<int> SayAsync(Expression<Func<T, bool>>? filtre = null)
    {
        await using var context = _contextOlustur();
        var sorgu = context.Set<T>().Where(x => x.AktifMi);
        return filtre == null ? await sorgu.CountAsync() : await sorgu.CountAsync(filtre);
    }

    public async Task<bool> VarMiAsync(Expression<Func<T, bool>> filtre)
    {
        await using var context = _contextOlustur();
        return await context.Set<T>().AnyAsync(filtre);
    }

    public async Task<T> EkleAsync(T varlik)
    {
        await using var context = _contextOlustur();
        // Otomatik değişiklik taraması kapatılır: böylece sadece bu kayıt eklenir,
        // nesneye bağlı (Kategori, Lokasyon gibi) diğer nesneler yeniden eklenmeye çalışılmaz.
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        context.Entry(varlik).State = EntityState.Added;
        await context.SaveChangesAsync();
        return varlik;
    }

    public async Task GuncelleAsync(T varlik)
    {
        await using var context = _contextOlustur();
        // Sadece ana kayıt güncellenir; bağlı (navigation) nesneler olduğu gibi bırakılır.
        context.ChangeTracker.AutoDetectChangesEnabled = false;
        context.Entry(varlik).State = EntityState.Modified;
        context.Entry(varlik).Property(x => x.OlusturmaTarihi).IsModified = false;
        await context.SaveChangesAsync();
    }

    public async Task SilAsync(T varlik)
    {
        varlik.AktifMi = false;
        await GuncelleAsync(varlik);
    }

    /// <summary>Okuma sorgularında değişiklik takibi kapatılır (daha hızlı) ve istenen ilişkiler yüklenir.</summary>
    private static IQueryable<T> SorguHazirla(EkipmanTakipContext context, Expression<Func<T, object?>>[] dahilEdilecekler)
    {
        IQueryable<T> sorgu = context.Set<T>().AsNoTracking();
        foreach (var dahil in dahilEdilecekler)
            sorgu = sorgu.Include(dahil);
        return sorgu;
    }
}
