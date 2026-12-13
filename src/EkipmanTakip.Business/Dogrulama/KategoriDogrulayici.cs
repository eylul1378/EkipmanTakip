using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.Business.Dogrulama;

public class KategoriDogrulayici : DogrulayiciBase<Kategori>
{
    protected override void KurallariKontrolEt(Kategori k)
    {
        Zorunlu(k.Ad, "Kategori adı", 100);
        Kural(k.VarsayilanBakimPeriyoduGun is >= 1 and <= 3650,
              "Varsayılan bakım periyodu 1 ile 3650 gün arasında olmalıdır.");
    }
}
