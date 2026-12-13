namespace EkipmanTakip.Business.Guvenlik;

/// <summary>Uygulamadaki ekran ve işlemlere erişim yetkileri.</summary>
public enum Yetki
{
    GostergePaneli,
    EkipmanGoruntuleme,
    EkipmanYonetimi,     // ekipman / kategori / lokasyon ekleme, düzenleme, silme
    ArizaBildirme,
    ArizaMudahale,       // teknisyen atama, çözme, iptal
    BakimYonetimi,
    RiskDegerlendirme,
    YapayZeka,
    Raporlar,
    KullaniciYonetimi,
}
