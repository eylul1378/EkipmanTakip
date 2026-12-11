using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>Sistem kullanıcılarının yetki seviyesi.</summary>
public enum KullaniciRolu
{
    [Display(Name = "Yönetici")] Yonetici = 1,
    [Display(Name = "Teknisyen")] Teknisyen = 2,
    [Display(Name = "Operatör")] Operator = 3
}
