using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Concrete;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

public class EkipmanServisi : ServisBase<Ekipman>
{
    public EkipmanServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new EkipmanDogrulayici(), contextOlustur)
    {
    }

    /// <summary>Ekipmanları kategori ve lokasyon bilgileriyle birlikte getirir (grid için).</summary>
    public async Task<List<Ekipman>> DetayliListeleAsync(int? kategoriId = null, int? lokasyonId = null, EkipmanDurumu? durum = null)
    {
        var liste = await Repo.ListeleAsync(
            e => (kategoriId == null || e.KategoriId == kategoriId) &&
                 (lokasyonId == null || e.LokasyonId == lokasyonId) &&
                 (durum == null || e.Durum == durum),
            false,
            e => e.Kategori, e => e.Lokasyon);
        return liste.OrderBy(e => e.Kod).ToList();
    }

    public Task<Ekipman?> KodIleGetirAsync(string kod)
    {
        kod = KoduDuzenle(kod);
        return Repo.GetirAsync(e => e.Kod == kod && e.AktifMi, e => e.Kategori, e => e.Lokasyon);
    }

    public async Task DurumDegistirAsync(int ekipmanId, EkipmanDurumu yeniDurum)
    {
        var ekipman = await Repo.IdIleGetirAsync(ekipmanId)
                      ?? throw new DogrulamaHatasi("Ekipman bulunamadı.");
        ekipman.Durum = yeniDurum;
        await Repo.GuncelleAsync(ekipman);
    }

    /// <summary>Ekipman silinince (pasif yapılınca) bakım planları da pasif yapılır; listede ve takvimde kalmasınlar.</summary>
    public override async Task SilAsync(int id)
    {
        await base.SilAsync(id);
        await using var context = ContextOlustur();
        await context.BakimPlanlari
            .Where(p => p.EkipmanId == id && p.AktifMi)
            .ExecuteUpdateAsync(s => s.SetProperty(p => p.AktifMi, false));
    }

    protected override void Duzenle(Ekipman e)
    {
        e.Kod = KoduDuzenle(e.Kod);
        e.Ad = e.Ad?.Trim() ?? string.Empty;
    }

    protected override async Task EklemeKontrolleriAsync(Ekipman e)
    {
        if (await Repo.VarMiAsync(x => x.Kod == e.Kod && x.AktifMi))
            throw new DogrulamaHatasi($"'{e.Kod}' kodlu bir ekipman zaten kayıtlı.");
        // Silinen ekipmanın arıza ve bakım geçmişi saklandığı için kodu yeni bir ekipmana verilemez.
        if (await Repo.VarMiAsync(x => x.Kod == e.Kod))
            throw new DogrulamaHatasi($"'{e.Kod}' kodu daha önce silinmiş bir ekipmanda kullanıldı. Lütfen başka bir kod verin.");
    }

    protected override async Task GuncellemeKontrolleriAsync(Ekipman e)
    {
        if (await Repo.VarMiAsync(x => x.Id != e.Id && x.Kod == e.Kod))
            throw new DogrulamaHatasi($"'{e.Kod}' kodu başka bir ekipmanda (silinmiş olanlar dahil) kullanılıyor.");
    }

    protected override async Task SilmeKontrolleriAsync(Ekipman e)
    {
        var arizaRepo = new EfRepository<ArizaKaydi>(ContextOlustur);
        bool acikArizaVar = await arizaRepo.VarMiAsync(a => a.EkipmanId == e.Id && a.AktifMi &&
                                                             a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal);
        if (acikArizaVar)
            throw new DogrulamaHatasi("Açık arıza kaydı olan ekipman silinemez. Önce arızaları kapatın.");
    }

    /// <summary>Kodlar her zaman büyük harf ve boşluksuz saklanır (ör. " cnc-01 " → "CNC-01").</summary>
    private static string KoduDuzenle(string? kod)
        => (kod ?? string.Empty).Trim().ToUpperInvariant();
}
