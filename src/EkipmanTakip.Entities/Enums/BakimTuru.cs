using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>Yapılan bakımın türü.</summary>
public enum BakimTuru
{
    [Display(Name = "Önleyici Bakım")] Onleyici = 1,
    [Display(Name = "Kestirimci Bakım")] Kestirimci = 2,
    [Display(Name = "Düzeltici Bakım")] Duzeltici = 3,
    [Display(Name = "Kalibrasyon")] Kalibrasyon = 4,
    [Display(Name = "Genel Kontrol")] GenelKontrol = 5
}
