using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dogrulama;

public class BakimPlaniDogrulayici : DogrulayiciBase<BakimPlani>
{
    protected override void KurallariKontrolEt(BakimPlani p)
    {
        Kural(p.EkipmanId > 0, "Ekipman seçilmelidir.");
        Zorunlu(p.Ad, "Plan adı", 150);
        Kural(p.PeriyotGun is >= 1 and <= 3650, "Bakım periyodu 1 ile 3650 gün arasında olmalıdır.");
        GecerliEnum<BakimTuru>(p.BakimTuru, "Bakım türü");
        if (p.SonBakimTarihi.HasValue)
            Kural(p.SonBakimTarihi.Value.Date <= DateTime.Today, "Son bakım tarihi gelecekte olamaz.");
    }
}
