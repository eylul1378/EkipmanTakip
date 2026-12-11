using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>Ekipmanın anlık çalışma durumu.</summary>
public enum EkipmanDurumu
{
    [Display(Name = "Çalışıyor")] Calisiyor = 1,
    [Display(Name = "Arızalı")] Arizali = 2,
    [Display(Name = "Bakımda")] Bakimda = 3,
    [Display(Name = "Hizmet Dışı")] HizmetDisi = 4
}
