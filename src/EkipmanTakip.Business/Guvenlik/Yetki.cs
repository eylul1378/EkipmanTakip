using System.ComponentModel.DataAnnotations;

namespace EkipmanTakip.Business.Guvenlik;

/// <summary>Uygulamadaki ekran ve işlemlere erişim yetkileri.</summary>
public enum Yetki
{
    [Display(Name = "Gösterge paneli")] GostergePaneli,
    [Display(Name = "Ekipmanları görüntüleme")] EkipmanGoruntuleme,
    [Display(Name = "Ekipman, kategori ve lokasyon yönetimi")] EkipmanYonetimi,
    [Display(Name = "Arıza bildirme")] ArizaBildirme,
    [Display(Name = "Arızaya müdahale (atama, çözme, iptal)")] ArizaMudahale,
    [Display(Name = "Bakım planları ve kayıtları")] BakimYonetimi,
    [Display(Name = "Risk değerlendirme")] RiskDegerlendirme,
    [Display(Name = "Yapay zeka tahmini")] YapayZeka,
    [Display(Name = "Raporlar")] Raporlar,
    [Display(Name = "Kullanıcı yönetimi")] KullaniciYonetimi,
}
