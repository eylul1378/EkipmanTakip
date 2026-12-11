using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>
/// Bir ekipman için belirli bir tarihte yapılan FMEA risk değerlendirmesi.
/// RPN = Olasılık × Şiddet × Tespit (her biri 1-5 arası).
/// </summary>
public class RiskDegerlendirmesi : BaseEntity
{
    [Display(Name = "Ekipman")]
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;

    [Display(Name = "Değerlendirme Tarihi")]
    public DateTime DegerlendirmeTarihi { get; set; } = DateTime.Now;

    [Range(1, 5)]
    [Display(Name = "Olasılık")]
    public int Olasilik { get; set; }

    [Range(1, 5)]
    [Display(Name = "Şiddet")]
    public int Siddet { get; set; }

    [Range(1, 5)]
    [Display(Name = "Tespit")]
    public int Tespit { get; set; }

    [Display(Name = "Risk Puanı (RPN)")]
    public int RiskPuani { get; set; }

    [Display(Name = "Risk Seviyesi")]
    public RiskSeviyesi RiskSeviyesi { get; set; }

    /// <summary>Yapay zeka modelinin 30 gün içinde arıza olasılığı tahmini (0-1). Model çalışmadıysa boş.</summary>
    [Display(Name = "YZ Arıza Olasılığı")]
    public float? YapayZekaTahmini { get; set; }

    [MaxLength(50)]
    [Display(Name = "Hesaplama Yöntemi")]
    public string HesaplamaYontemi { get; set; } = string.Empty;

    [MaxLength(1000)]
    [Display(Name = "Öneriler")]
    public string? Oneriler { get; set; }

    public override string ToString() => $"{RiskPuani} ({RiskSeviyesi})";
}
