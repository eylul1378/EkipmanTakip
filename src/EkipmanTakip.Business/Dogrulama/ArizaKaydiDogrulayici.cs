using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dogrulama;

public class ArizaKaydiDogrulayici : DogrulayiciBase<ArizaKaydi>
{
    protected override void KurallariKontrolEt(ArizaKaydi a)
    {
        Kural(a.EkipmanId > 0, "Ekipman seçilmelidir.");
        Kural(a.BildirenKullaniciId > 0, "Arızayı bildiren kullanıcı belirtilmelidir.");
        Zorunlu(a.Baslik, "Arıza başlığı", 150);
        Kural(a.ArizaTarihi <= DateTime.Now.AddMinutes(5), "Arıza tarihi gelecekte olamaz.");
        Kural(a.DurusSuresiSaat >= 0, "Duruş süresi negatif olamaz.");
        Kural(a.Maliyet >= 0, "Maliyet negatif olamaz.");
        GecerliEnum<OncelikSeviyesi>(a.Oncelik, "Öncelik");
        GecerliEnum<ArizaDurumu>(a.Durum, "Durum");

        if (a.Durum == ArizaDurumu.Cozuldu)
        {
            Kural(a.CozumTarihi.HasValue, "Çözülen arıza için çözüm tarihi girilmelidir.");
            Zorunlu(a.CozumAciklamasi, "Yapılan çözüm");
        }
        if (a.CozumTarihi.HasValue)
            Kural(a.CozumTarihi.Value >= a.ArizaTarihi, "Çözüm tarihi arıza tarihinden önce olamaz.");
    }
}
