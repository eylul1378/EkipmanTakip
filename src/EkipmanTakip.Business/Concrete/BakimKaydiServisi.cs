using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

/// <summary>
/// Yapılan bakımları kaydeder. Bir plana bağlı bakım girildiğinde planın son/sonraki
/// bakım tarihleri otomatik güncellenir.
/// </summary>
public class BakimKaydiServisi : ServisBase<BakimKaydi>
{
    public BakimKaydiServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new BakimKaydiDogrulayici(), contextOlustur)
    {
    }

    /// <summary>Bakım kayıtlarını ekipman, teknisyen ve plan bilgisiyle getirir (en yeni üstte).</summary>
    public async Task<List<BakimKaydi>> DetayliListeleAsync(int? ekipmanId = null, BakimTuru? tur = null, int? teknisyenId = null)
    {
        var liste = await Repo.ListeleAsync(
            b => (ekipmanId == null || b.EkipmanId == ekipmanId) &&
                 (tur == null || b.BakimTuru == tur) &&
                 (teknisyenId == null || b.TeknisyenId == teknisyenId),
            false,
                                            b => b.Ekipman, b => b.Teknisyen, b => b.BakimPlani);
        return liste.OrderByDescending(b => b.BakimTarihi).ToList();
    }

    public override async Task<BakimKaydi> EkleAsync(BakimKaydi kayit)
    {
        kayit.YapilanIslemler = kayit.YapilanIslemler?.Trim() ?? string.Empty;
        Dogrulayici.Dogrula(kayit);

        await using var context = ContextOlustur();
        var ekipman = await context.Ekipmanlar.FirstOrDefaultAsync(e => e.Id == kayit.EkipmanId && e.AktifMi)
                      ?? throw new DogrulamaHatasi("Bakım yapılan ekipman bulunamadı.");

        if (kayit.BakimPlaniId.HasValue)
        {
            var plan = await context.BakimPlanlari.FirstOrDefaultAsync(p => p.Id == kayit.BakimPlaniId && p.AktifMi)
                       ?? throw new DogrulamaHatasi("Seçilen bakım planı bulunamadı.");
            if (plan.EkipmanId != kayit.EkipmanId)
                throw new DogrulamaHatasi("Seçilen bakım planı bu ekipmana ait değil.");

            // Daha eski tarihli bir bakım girildiyse planı geriye almayız.
            if (plan.SonBakimTarihi == null || kayit.BakimTarihi.Date >= plan.SonBakimTarihi.Value.Date)
            {
                plan.SonBakimTarihi = kayit.BakimTarihi.Date;
                plan.SonrakiBakimTarihi = BakimPlaniServisi.SonrakiTarihiHesapla(kayit.BakimTarihi, plan.PeriyotGun);
            }
        }

        if (ekipman.Durum == EkipmanDurumu.Bakimda)
            ekipman.Durum = EkipmanDurumu.Calisiyor;

        kayit.Ekipman = null!;
        kayit.Teknisyen = null!;
        kayit.BakimPlani = null;
        context.BakimKayitlari.Add(kayit);
        await context.SaveChangesAsync();
        return kayit;
    }
}
