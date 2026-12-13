using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dogrulama;

public class BakimKaydiDogrulayici : DogrulayiciBase<BakimKaydi>
{
    protected override void KurallariKontrolEt(BakimKaydi b)
    {
        Kural(b.EkipmanId > 0, "Ekipman seçilmelidir.");
        Kural(b.TeknisyenId > 0, "Bakımı yapan teknisyen seçilmelidir.");
        Zorunlu(b.YapilanIslemler, "Yapılan işlemler", 2000);
        Kural(b.BakimTarihi <= DateTime.Now.AddMinutes(5), "Bakım tarihi gelecekte olamaz.");
        Kural(b.SureSaat >= 0, "Bakım süresi negatif olamaz.");
        Kural(b.Maliyet >= 0, "Maliyet negatif olamaz.");
        GecerliEnum<BakimTuru>(b.BakimTuru, "Bakım türü");
    }
}
