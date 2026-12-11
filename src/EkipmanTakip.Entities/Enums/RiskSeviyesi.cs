using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>FMEA risk öncelik sayısına (RPN) göre belirlenen risk sınıfı.</summary>
public enum RiskSeviyesi
{
    [Display(Name = "Düşük")] Dusuk = 1,
    [Display(Name = "Orta")] Orta = 2,
    [Display(Name = "Yüksek")] Yuksek = 3,
    [Display(Name = "Kritik")] Kritik = 4
}
