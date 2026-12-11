using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Ekipmanın fiziksel olarak bulunduğu yer.</summary>
public class Lokasyon : BaseEntity
{
    [Required, MaxLength(100)]
    [Display(Name = "Lokasyon Adı")]
    public string Ad { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Bina { get; set; }

    [MaxLength(50)]
    public string? Kat { get; set; }

    [MaxLength(500)]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public ICollection<Ekipman> Ekipmanlar { get; set; } = new List<Ekipman>();

    [Display(Name = "Tam Adres")]
    public string TamAd => string.Join(" / ", new[] { Bina, Kat, Ad }.Where(s => !string.IsNullOrWhiteSpace(s)));

    public override string ToString() => TamAd;
}
