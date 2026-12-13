using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Business.Dogrulama;

public class EkipmanDogrulayici : DogrulayiciBase<Ekipman>
{
    protected override void KurallariKontrolEt(Ekipman e)
    {
        Zorunlu(e.Kod, "Ekipman kodu", 30);
        Zorunlu(e.Ad, "Ekipman adı", 150);
        Kural(e.KategoriId > 0, "Kategori seçilmelidir.");
        Kural(e.LokasyonId > 0, "Lokasyon seçilmelidir.");
        Kural(e.AlimTarihi.Date <= DateTime.Today, "Alım tarihi gelecekte olamaz.");
        Kural(e.AlimBedeli >= 0, "Alım bedeli negatif olamaz.");
        Kural(!e.GarantiBitisTarihi.HasValue || e.GarantiBitisTarihi.Value >= e.AlimTarihi,
              "Garanti bitiş tarihi alım tarihinden önce olamaz.");
        GecerliEnum<KritiklikSeviyesi>(e.Kritiklik, "Kritiklik");
        GecerliEnum<EkipmanDurumu>(e.Durum, "Durum");
    }
}
