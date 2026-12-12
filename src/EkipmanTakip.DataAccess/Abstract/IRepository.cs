using System.Linq.Expressions;
using EkipmanTakip.Entities.Abstract;

namespace EkipmanTakip.DataAccess.Abstract;

/// <summary>
/// Tüm tablolar için ortak veri erişim işlemleri (Generic Repository deseni).
/// T yerine Ekipman, ArizaKaydi gibi herhangi bir varlık sınıfı gelebilir.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    Task<List<T>> ListeleAsync(Expression<Func<T, bool>>? filtre = null,
                               bool pasiflerDahil = false,
                               params Expression<Func<T, object?>>[] dahilEdilecekler);

    Task<T?> GetirAsync(Expression<Func<T, bool>> filtre,
                        params Expression<Func<T, object?>>[] dahilEdilecekler);

    Task<T?> IdIleGetirAsync(int id);

    Task<int> SayAsync(Expression<Func<T, bool>>? filtre = null);

    Task<bool> VarMiAsync(Expression<Func<T, bool>> filtre);

    Task<T> EkleAsync(T varlik);

    Task GuncelleAsync(T varlik);

    /// <summary>Kaydı pasife alır (soft delete). Kayıt veritabanında kalır.</summary>
    Task SilAsync(T varlik);
}
