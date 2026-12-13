using EkipmanTakip.Entities.Abstract;

namespace EkipmanTakip.Business.Abstract;

/// <summary>Arayüz katmanının kullandığı ortak servis işlemleri.</summary>
public interface IServis<T> where T : BaseEntity
{
    Task<List<T>> TumunuGetirAsync();
    Task<T?> GetirAsync(int id);
    Task<T> EkleAsync(T varlik);
    Task GuncelleAsync(T varlik);
    Task SilAsync(int id);
}
