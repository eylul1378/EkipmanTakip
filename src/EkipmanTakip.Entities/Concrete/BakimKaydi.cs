using System.ComponentModel.DataAnnotations;
using EkipmanTakip.Entities.Abstract;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Entities.Concrete;

/// <summary>Gerçekleştirilmiş bir bakım işlemi.</summary>
public class BakimKaydi : BaseEntity
{
    [Display(Name = "Ekipman")]
    public int EkipmanId { get; set; }
    public Ekipman Ekipman { get; set; } = null!;

    /// <summary>Plansız (düzeltici) bakımlarda boş olabilir.</summary>
    [Display(Name = "Bakım Planı")]
    public int? BakimPlaniId { get; set; }
    public BakimPlani? BakimPlani { get; set; }

    [Display(Name = "Teknisyen")]
    public int TeknisyenId { get; set; }
    public Kullanici Teknisyen { get; set; } = null!;

    [Display(Name = "Bakım Türü")]
    public BakimTuru BakimTuru { get; set; } = BakimTuru.Onleyici;

    [Display(Name = "Bakım Tarihi")]
    public DateTime BakimTarihi { get; set; } = DateTime.Now;

    [Required, MaxLength(2000)]
    [Display(Name = "Yapılan İşlemler")]
    public string YapilanIslemler { get; set; } = string.Empty;

    [MaxLength(1000)]
    [Display(Name = "Değişen Parçalar")]
    public string? DegisenParcalar { get; set; }

    [Display(Name = "Süre (Saat)")]
    public double SureSaat { get; set; }

    [Display(Name = "Maliyet (₺)")]
    public decimal Maliyet { get; set; }

    public override string ToString() => $"{BakimTarihi:dd.MM.yyyy} - {BakimTuru}";
}
