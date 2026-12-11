using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>Arıza kaydının iş akışındaki aşaması.</summary>
public enum ArizaDurumu
{
    [Display(Name = "Açık")] Acik = 1,
    [Display(Name = "Müdahale Ediliyor")] MudahaleEdiliyor = 2,
    [Display(Name = "Parça Bekleniyor")] ParcaBekleniyor = 3,
    [Display(Name = "Çözüldü")] Cozuldu = 4,
    [Display(Name = "İptal")] Iptal = 5
}
