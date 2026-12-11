namespace EkipmanTakip.Entities.Abstract;

/// <summary>
/// Veritabanında saklanan tüm varlıkların uyduğu temel sözleşme.
/// Generic Repository bu arayüz üzerinden çalışır.
/// </summary>
public interface IEntity
{
    int Id { get; set; }
}
