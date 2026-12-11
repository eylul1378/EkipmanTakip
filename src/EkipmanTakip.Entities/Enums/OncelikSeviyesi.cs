using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>Arıza kaydının aciliyeti.</summary>
public enum OncelikSeviyesi
{
    [Display(Name = "Düşük")] Dusuk = 1,
    [Display(Name = "Normal")] Normal = 2,
    [Display(Name = "Yüksek")] Yuksek = 3,
    [Display(Name = "Acil")] Acil = 4
}
