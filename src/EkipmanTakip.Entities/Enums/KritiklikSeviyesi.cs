using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Entities.Enums;

/// <summary>Ekipmanın üretim/hizmet sürecindeki önemi (FMEA şiddet puanına etki eder).</summary>
public enum KritiklikSeviyesi
{
    [Display(Name = "Çok Düşük")] CokDusuk = 1,
    [Display(Name = "Düşük")] Dusuk = 2,
    [Display(Name = "Orta")] Orta = 3,
    [Display(Name = "Yüksek")] Yuksek = 4,
    [Display(Name = "Çok Yüksek")] CokYuksek = 5
}
