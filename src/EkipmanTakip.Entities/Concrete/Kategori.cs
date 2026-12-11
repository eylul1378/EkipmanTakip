using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Ekipman türü (ör. CNC Tezgahı, Kompresör, Forklift).</summary>
public class Kategori : BaseEntity
{
    [Required, MaxLength(100)]
    [Display(Name = "Kategori Adı")]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(500)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    /// <summary>Bu kategorideki yeni ekipmanlar için önerilen bakım aralığı.</summary>
    [Display(Name = "Varsayılan Bakım Periyodu (Gün)")]
    public int VarsayilanBakimPeriyoduGun { get; set; } = 90;

    public ICollection<Ekipman> Ekipmanlar { get; set; } = new List<Ekipman>();

    public override string ToString() => Ad;
}
