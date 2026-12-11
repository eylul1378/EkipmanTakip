using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Abstract;

/// <summary>
/// Tüm varlık sınıflarının türediği soyut temel sınıf (kalıtım).
/// Ortak alanlar burada bir kez tanımlanır.
/// </summary>
public abstract class BaseEntity : IEntity
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Oluşturma Tarihi")]
    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    [Display(Name = "Güncelleme Tarihi")]
    public DateTime? GuncellemeTarihi { get; set; }

    /// <summary>Silinen kayıtlar veritabanından kaldırılmaz, pasife alınır (soft delete).</summary>
    [Display(Name = "Aktif")]
    public bool AktifMi { get; set; } = true;
}
