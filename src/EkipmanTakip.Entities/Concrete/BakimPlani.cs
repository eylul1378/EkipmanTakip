using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Bir ekipman için tanımlanan periyodik bakım.</summary>
public class BakimPlani : BaseEntity
{
    [Display(Name = "Ekipman")]
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;

    [Required, MaxLength(150)]
    [Display(Name = "Plan Adı")]
    public string Ad { get; set; } = string.Empty;

    [Display(Name = "Bakım Türü")]
    public BakimTuru BakimTuru { get; set; } = BakimTuru.Onleyici;

    [Display(Name = "Periyot (Gün)")]
    public int PeriyotGun { get; set; } = 90;

    [Display(Name = "Son Bakım")]
    public DateTime? SonBakimTarihi { get; set; }

    [Display(Name = "Sonraki Bakım")]
    public DateTime SonrakiBakimTarihi { get; set; } = DateTime.Today;

    [MaxLength(1000)]
    [Display(Name = "Yapılacak İşlemler")]
    public string? Talimatlar { get; set; }

    public ICollection<BakimKaydi> BakimKayitlari { get; set; } = new List<BakimKaydi>();

    /// <summary>Pozitif değer: bakım kaç gün gecikti. Negatif: kaç gün kaldı.</summary>
    [Display(Name = "Gecikme (Gün)")]
    public int GecikmeGun => (DateTime.Today - SonrakiBakimTarihi.Date).Days;

    [Display(Name = "Gecikmiş mi")]
    public bool GeciktiMi => GecikmeGun > 0;

    public override string ToString() => Ad;
}
