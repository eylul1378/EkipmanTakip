using EkipmanTakip.Entities.Concrete;

namespace EkipmanTakip.Business.Dogrulama;

public class LokasyonDogrulayici : DogrulayiciBase<Lokasyon>
{
    protected override void KurallariKontrolEt(Lokasyon l)
    {
        Zorunlu(l.Ad, "Lokasyon adı", 100);
    }
}
