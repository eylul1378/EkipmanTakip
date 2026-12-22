using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

/// <summary>
/// Arıza kayıtlarının iş akışını yönetir: bildir → teknisyen ata → çöz / iptal et.
/// Arıza açılınca ekipman "Arızalı", son açık arıza kapanınca tekrar "Çalışıyor" olur.
/// </summary>
public class ArizaServisi : ServisBase<ArizaKaydi>
{
    public ArizaServisi(Func<EkipmanTakipContext>? contextOlustur = null)
        : base(new ArizaKaydiDogrulayici(), contextOlustur)
    {
    }

    /// <summary>
    /// Arızaları ekipman, bildiren ve teknisyen bilgileriyle getirir (en yeni üstte).
    /// Durum seçilmişse sadece o durumdakiler, seçilmemişse "sadeceAciklar" ayarına göre açıklar veya hepsi gelir.
    /// </summary>
    public async Task<List<ArizaKaydi>> DetayliListeleAsync(bool sadeceAciklar = false, int? ekipmanId = null,
                                                             ArizaDurumu? durum = null, OncelikSeviyesi? oncelik = null)
    {
        var liste = await Repo.ListeleAsync(
            a => (durum != null
                      ? a.Durum == durum
                      : !sadeceAciklar || (a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal)) &&
                 (ekipmanId == null || a.EkipmanId == ekipmanId) &&
                 (oncelik == null || a.Oncelik == oncelik),
            false,
            a => a.Ekipman, a => a.BildirenKullanici, a => a.AtananTeknisyen);
        return liste.OrderByDescending(a => a.ArizaTarihi).ToList();
    }

    /// <summary>Yeni arıza kaydı açar ve ekipmanı "Arızalı" durumuna alır (tek işlemde).</summary>
    public override async Task<ArizaKaydi> EkleAsync(ArizaKaydi ariza)
    {
        Duzenle(ariza);
        Dogrulayici.Dogrula(ariza);

        await using var context = ContextOlustur();
        var ekipman = await context.Ekipmanlar.FirstOrDefaultAsync(e => e.Id == ariza.EkipmanId && e.AktifMi)
                      ?? throw new DogrulamaHatasi("Arıza bildirilen ekipman bulunamadı.");

        BaglantilariTemizle(ariza);
        context.ArizaKayitlari.Add(ariza);
        if (!ariza.KapaliMi)
            ekipman.Durum = EkipmanDurumu.Arizali;

        await context.SaveChangesAsync();
        return ariza;
    }

    public async Task TeknisyenAtaAsync(int arizaId, int teknisyenId)
    {
        await using var context = ContextOlustur();
        var ariza = await AcikArizayiGetir(context, arizaId);

        var teknisyen = await context.Kullanicilar.FirstOrDefaultAsync(k => k.Id == teknisyenId && k.AktifMi)
                        ?? throw new DogrulamaHatasi("Teknisyen bulunamadı.");
        if (teknisyen.Rol == KullaniciRolu.Operator)
            throw new DogrulamaHatasi("Arızaya sadece teknisyen veya yönetici atanabilir.");

        ariza.AtananTeknisyenId = teknisyenId;
        if (ariza.Durum == ArizaDurumu.Acik)
            ariza.Durum = ArizaDurumu.MudahaleEdiliyor;
        await context.SaveChangesAsync();
    }

    public async Task ParcaBekleniyorAsync(int arizaId)
    {
        await using var context = ContextOlustur();
        var ariza = await AcikArizayiGetir(context, arizaId);
        ariza.Durum = ArizaDurumu.ParcaBekleniyor;
        await context.SaveChangesAsync();
    }

    /// <summary>
    /// Arızayı "Müdahale Ediliyor" durumuna alır (ör. beklenen parça geldi). Önce teknisyen atanmış olmalıdır.
    /// </summary>
    public async Task MudahaleyeAlAsync(int arizaId)
    {
        await using var context = ContextOlustur();
        var ariza = await AcikArizayiGetir(context, arizaId);
        if (ariza.AtananTeknisyenId == null)
            throw new DogrulamaHatasi("Arızaya müdahale edilebilmesi için önce teknisyen atanmalıdır.");
        ariza.Durum = ArizaDurumu.MudahaleEdiliyor;
        await context.SaveChangesAsync();
    }

    /// <summary>Arızayı yeniden "Açık" yapar: teknisyen ataması kaldırılır, arıza tekrar atama bekler.</summary>
    public async Task AcigaAlAsync(int arizaId)
    {
        await using var context = ContextOlustur();
        var ariza = await AcikArizayiGetir(context, arizaId);
        ariza.Durum = ArizaDurumu.Acik;
        ariza.AtananTeknisyenId = null;
        await context.SaveChangesAsync();
    }

    /// <summary>Arıza panosundaki kartlar: bütün açık arızalar ve son günlerde çözülenler.</summary>
    public async Task<List<ArizaKaydi>> PanoKayitlariAsync(int cozulenGun = 7, OncelikSeviyesi? oncelik = null)
    {
        var sinir = DateTime.Today.AddDays(-cozulenGun);
        var liste = await Repo.ListeleAsync(
            a => (oncelik == null || a.Oncelik == oncelik) &&
                 ((a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal) ||
                  (a.Durum == ArizaDurumu.Cozuldu && a.CozumTarihi >= sinir)),
            false,
            a => a.Ekipman, a => a.BildirenKullanici, a => a.AtananTeknisyen);
        return liste.OrderByDescending(a => a.Oncelik).ThenBy(a => a.ArizaTarihi).ToList();
    }

    /// <summary>Arızayı çözüldü olarak kapatır; ekipmanın başka açık arızası yoksa onu tekrar çalışır yapar.</summary>
    public async Task CozAsync(int arizaId, string cozumAciklamasi, double durusSuresiSaat, decimal maliyet, DateTime? cozumTarihi = null)
    {
        await using var context = ContextOlustur();
        var ariza = await AcikArizayiGetir(context, arizaId);

        ariza.Durum = ArizaDurumu.Cozuldu;
        ariza.CozumAciklamasi = cozumAciklamasi?.Trim();
        ariza.CozumTarihi = cozumTarihi ?? DateTime.Now;
        ariza.DurusSuresiSaat = durusSuresiSaat;
        ariza.Maliyet = maliyet;
        Dogrulayici.Dogrula(ariza);

        await EkipmanDurumunuGuncelle(context, ariza);
        await context.SaveChangesAsync();
    }

    public async Task IptalEtAsync(int arizaId, string neden)
    {
        await using var context = ContextOlustur();
        var ariza = await AcikArizayiGetir(context, arizaId);

        ariza.Durum = ArizaDurumu.Iptal;
        ariza.CozumTarihi = DateTime.Now;
        ariza.CozumAciklamasi = $"İptal: {neden}".Trim();

        await EkipmanDurumunuGuncelle(context, ariza);
        await context.SaveChangesAsync();
    }

    protected override void Duzenle(ArizaKaydi a)
    {
        a.Baslik = a.Baslik?.Trim() ?? string.Empty;
        a.Aciklama = a.Aciklama?.Trim();
    }

    private static async Task<ArizaKaydi> AcikArizayiGetir(EkipmanTakipContext context, int arizaId)
    {
        var ariza = await context.ArizaKayitlari.FirstOrDefaultAsync(a => a.Id == arizaId && a.AktifMi)
                    ?? throw new DogrulamaHatasi("Arıza kaydı bulunamadı.");
        if (ariza.KapaliMi)
            throw new DogrulamaHatasi("Bu arıza kaydı zaten kapatılmış.");
        return ariza;
    }

    /// <summary>Ekipmanın kapatılan arıza dışında açık arızası kalmadıysa durumunu "Çalışıyor" yapar.</summary>
    private static async Task EkipmanDurumunuGuncelle(EkipmanTakipContext context, ArizaKaydi kapatilan)
    {
        bool baskaAcikVar = await context.ArizaKayitlari.AnyAsync(a =>
            a.EkipmanId == kapatilan.EkipmanId && a.Id != kapatilan.Id && a.AktifMi &&
            a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal);
        if (baskaAcikVar)
            return;

        var ekipman = await context.Ekipmanlar.FindAsync(kapatilan.EkipmanId);
        if (ekipman is { Durum: EkipmanDurumu.Arizali })
            ekipman.Durum = EkipmanDurumu.Calisiyor;
    }

    /// <summary>Arayüzden gelen nesnedeki bağlı nesneler temizlenir ki EF onları yeniden eklemeye çalışmasın.</summary>
    private static void BaglantilariTemizle(ArizaKaydi a)
    {
        a.Ekipman = null!;
        a.BildirenKullanici = null!;
        a.AtananTeknisyen = null;
    }
}
