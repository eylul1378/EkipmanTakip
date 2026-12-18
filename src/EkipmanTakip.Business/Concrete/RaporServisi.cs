using System.ComponentModel.DataAnnotations;
using System.Reflection;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Business.Dto;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

/// <summary>Raporlar ekranındaki raporların verilerini hazırlar (arıza, bakım, risk, ekipman kartı).</summary>
public class RaporServisi
{
    /// <summary>Planlı bakım bu kadar güne kadar gecikmişse hâlâ "zamanında" sayılır (risk hesabıyla aynı).</summary>
    public const int ToleransGun = 7;

    private readonly Func<EkipmanTakipContext> _contextOlustur;

    public RaporServisi(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
    }

    private static void AraligiKontrolEt(DateTime baslangic, DateTime bitis)
    {
        if (bitis < baslangic)
            throw new DogrulamaHatasi("Bitiş tarihi başlangıç tarihinden önce olamaz.");
    }

    /// <summary>Tarih aralığındaki (iki gün dahil) arızaların özeti. İptal edilen arızalar sayılmaz.</summary>
    public async Task<ArizaRaporu> ArizaRaporuAsync(DateTime baslangic, DateTime bitis)
    {
        AraligiKontrolEt(baslangic, bitis);
        var son = bitis.Date.AddDays(1);
        await using var c = _contextOlustur();
        var arizalar = await c.ArizaKayitlari.AsNoTracking()
            .Where(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal &&
                        a.ArizaTarihi >= baslangic.Date && a.ArizaTarihi < son)
            .Include(a => a.Ekipman).ThenInclude(e => e.Kategori)
            .Include(a => a.AtananTeknisyen)
            .OrderBy(a => a.ArizaTarihi)
            .ToListAsync();

        var cozulenler = arizalar.Where(a => a.Durum == ArizaDurumu.Cozuldu && a.CozumTarihi.HasValue).ToList();
        return new ArizaRaporu
        {
            Baslangic = baslangic.Date,
            Bitis = bitis.Date,
            ToplamAriza = arizalar.Count,
            CozulenAriza = cozulenler.Count,
            AcikAriza = arizalar.Count - cozulenler.Count,
            ToplamMaliyet = arizalar.Sum(a => a.Maliyet),
            ToplamDurusSaat = arizalar.Sum(a => a.DurusSuresiSaat),
            OrtalamaCozumSaat = cozulenler.Count == 0 ? 0
                : cozulenler.Average(a => (a.CozumTarihi!.Value - a.ArizaTarihi).TotalHours),
            Kategoriler = arizalar.GroupBy(a => a.Ekipman.Kategori.Ad)
                .Select(g => new GrupOzeti { Ad = g.Key, Sayi = g.Count(), Maliyet = g.Sum(a => a.Maliyet), Saat = g.Sum(a => a.DurusSuresiSaat) })
                .OrderByDescending(g => g.Sayi).ThenBy(g => g.Ad).ToList(),
            // AsNoTracking'de her arızanın Ekipman nesnesi ayrıdır; bu yüzden Id ile gruplanır.
            EnCokArizalanan = arizalar.GroupBy(a => a.EkipmanId)
                .Select(g => new EkipmanArizaOzeti
                {
                    Kod = g.First().Ekipman.Kod,
                    Ad = g.First().Ekipman.Ad,
                    Kategori = g.First().Ekipman.Kategori.Ad,
                    ArizaSayisi = g.Count(),
                    DurusSaat = g.Sum(a => a.DurusSuresiSaat),
                    Maliyet = g.Sum(a => a.Maliyet),
                })
                .OrderByDescending(e => e.ArizaSayisi).ThenByDescending(e => e.Maliyet).Take(10).ToList(),
            Arizalar = arizalar,
        };
    }

    /// <summary>Tarih aralığındaki bakımların özeti ve bugün itibarıyla geciken planlar.</summary>
    public async Task<BakimRaporu> BakimRaporuAsync(DateTime baslangic, DateTime bitis)
    {
        AraligiKontrolEt(baslangic, bitis);
        var son = bitis.Date.AddDays(1);
        await using var c = _contextOlustur();

        // Zamanında mı sorusu için her planın önceki bakımı da gerekir; bu yüzden plana bağlı tüm bakımlar okunur.
        var tumBakimlar = await c.BakimKayitlari.AsNoTracking()
            .Where(b => b.AktifMi && b.BakimTarihi < son)
            .Include(b => b.Teknisyen)
            .Include(b => b.BakimPlani)
            .OrderBy(b => b.BakimTarihi)
            .ToListAsync();
        var aralik = tumBakimlar.Where(b => b.BakimTarihi >= baslangic.Date).ToList();

        int planli = 0, zamaninda = 0;
        foreach (var grup in tumBakimlar.Where(b => b.BakimPlani != null).GroupBy(b => b.BakimPlaniId))
        {
            var liste = grup.ToList();
            for (int i = 1; i < liste.Count; i++)
            {
                if (liste[i].BakimTarihi < baslangic.Date)
                    continue;
                var vade = liste[i - 1].BakimTarihi.Date.AddDays(liste[i].BakimPlani!.PeriyotGun);
                planli++;
                if ((liste[i].BakimTarihi.Date - vade).Days <= ToleransGun)
                    zamaninda++;
            }
        }

        var gecikenler = await c.BakimPlanlari.AsNoTracking()
            .Where(p => p.AktifMi && p.Ekipman.AktifMi && p.SonrakiBakimTarihi < DateTime.Today)
            .Include(p => p.Ekipman)
            .OrderBy(p => p.SonrakiBakimTarihi)
            .ToListAsync();

        return new BakimRaporu
        {
            Baslangic = baslangic.Date,
            Bitis = bitis.Date,
            ToplamBakim = aralik.Count,
            PlanliBakim = planli,
            ZamanindaBakim = zamaninda,
            ToplamMaliyet = aralik.Sum(b => b.Maliyet),
            ToplamSureSaat = aralik.Sum(b => b.SureSaat),
            Turler = aralik.GroupBy(b => b.BakimTuru)
                .Select(g => new GrupOzeti { Ad = Ad(g.Key), Sayi = g.Count(), Maliyet = g.Sum(b => b.Maliyet), Saat = g.Sum(b => b.SureSaat) })
                .OrderByDescending(g => g.Sayi).ToList(),
            Teknisyenler = aralik.GroupBy(b => b.Teknisyen.AdSoyad)
                .Select(g => new GrupOzeti { Ad = g.Key, Sayi = g.Count(), Maliyet = g.Sum(b => b.Maliyet), Saat = g.Sum(b => b.SureSaat) })
                .OrderByDescending(g => g.Sayi).ThenBy(g => g.Ad).ToList(),
            GecikenPlanlar = gecikenler,
        };
    }

    /// <summary>Her ekipmanın son risk değerlendirmesi ve yapay zeka tahmini.</summary>
    public async Task<RiskRaporu> RiskRaporuAsync()
    {
        var riskler = await new RiskServisi(_contextOlustur).SonDegerlendirmelerAsync();
        var seviyeler = Enum.GetValues<RiskSeviyesi>().OrderByDescending(s => s)
            .Select(s => new GrupOzeti { Ad = Ad(s), Sayi = riskler.Count(r => r.RiskSeviyesi == s) })
            .ToList();

        return new RiskRaporu
        {
            Tarih = riskler.Count == 0 ? DateTime.Now : riskler.Max(r => r.DegerlendirmeTarihi),
            HesaplamaYontemi = string.Join(", ", riskler.Select(r => r.HesaplamaYontemi).Distinct()),
            Seviyeler = seviyeler,
            Satirlar = riskler.Select(r => new RiskRaporSatiri
            {
                Kod = r.Ekipman.Kod,
                Ad = r.Ekipman.Ad,
                Kategori = r.Ekipman.Kategori.Ad,
                RiskPuani = r.RiskPuani,
                RiskSeviyesi = r.RiskSeviyesi,
                SeviyeAdi = Ad(r.RiskSeviyesi),
                YzTahmini = r.YapayZekaTahmini,
                Oneriler = r.Oneriler,
            }).ToList(),
            ModelBasarisi = new ArizaTahminServisi(_contextOlustur).Basari,
        };
    }

    /// <summary>Bir ekipmanın bilgileri ile tüm arıza, bakım ve plan geçmişi.</summary>
    public async Task<EkipmanKarti> EkipmanKartiAsync(int ekipmanId)
    {
        await using var c = _contextOlustur();
        var ekipman = await c.Ekipmanlar.AsNoTracking()
                          .Include(e => e.Kategori).Include(e => e.Lokasyon)
                          .FirstOrDefaultAsync(e => e.Id == ekipmanId && e.AktifMi)
                      ?? throw new DogrulamaHatasi("Ekipman bulunamadı.");

        return new EkipmanKarti
        {
            Ekipman = ekipman,
            Arizalar = await c.ArizaKayitlari.AsNoTracking()
                .Where(a => a.AktifMi && a.EkipmanId == ekipmanId)
                .Include(a => a.AtananTeknisyen)
                .OrderByDescending(a => a.ArizaTarihi).ToListAsync(),
            Bakimlar = await c.BakimKayitlari.AsNoTracking()
                .Where(b => b.AktifMi && b.EkipmanId == ekipmanId)
                .Include(b => b.Teknisyen)
                .OrderByDescending(b => b.BakimTarihi).ToListAsync(),
            Planlar = await c.BakimPlanlari.AsNoTracking()
                .Where(p => p.AktifMi && p.EkipmanId == ekipmanId)
                .OrderBy(p => p.SonrakiBakimTarihi).ToListAsync(),
            SonRisk = await c.RiskDegerlendirmeleri.AsNoTracking()
                .Where(r => r.AktifMi && r.EkipmanId == ekipmanId)
                .OrderByDescending(r => r.DegerlendirmeTarihi).FirstOrDefaultAsync(),
        };
    }

    /// <summary>Enum'un Türkçe adı ([Display(Name = ...)]).</summary>
    private static string Ad(Enum deger)
        => deger.GetType().GetField(deger.ToString())?.GetCustomAttribute<DisplayAttribute>()?.GetName() ?? deger.ToString();
}
