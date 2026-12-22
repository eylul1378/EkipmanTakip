using EkipmanTakip.Business.Dto;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.Concrete;

/// <summary>Gösterge paneli için özet sayıları ve listeleri tek seferde hesaplar.</summary>
public class GostergePaneliServisi
{
    private readonly Func<EkipmanTakipContext> _contextOlustur;

    public GostergePaneliServisi(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
    }

    public async Task<GostergeOzeti> OzetGetirAsync(int yaklasanGun = 14)
    {
        await using var c = _contextOlustur();
        var bugun = DateTime.Today;
        var ayBasi = new DateTime(bugun.Year, bugun.Month, 1);
        var sinir = bugun.AddDays(yaklasanGun);

        var acikArizaSorgusu = c.ArizaKayitlari.AsNoTracking()
            .Where(a => a.AktifMi && a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal);

        decimal arizaMaliyeti = await c.ArizaKayitlari
            .Where(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal && a.ArizaTarihi >= ayBasi).SumAsync(a => (decimal?)a.Maliyet) ?? 0;
        decimal bakimMaliyeti = await c.BakimKayitlari
            .Where(b => b.AktifMi && b.BakimTarihi >= ayBasi).SumAsync(b => (decimal?)b.Maliyet) ?? 0;

        var bakimlar = await c.BakimPlanlari.AsNoTracking()
            .Where(p => p.AktifMi && p.Ekipman.AktifMi && p.SonrakiBakimTarihi <= sinir)
            .OrderBy(p => p.SonrakiBakimTarihi)
            .Select(p => new YaklasanBakimSatiri
            {
                PlanId = p.Id,
                EkipmanId = p.EkipmanId,
                Kod = p.Ekipman.Kod,
                EkipmanAdi = p.Ekipman.Ad,
                Ekipman = p.Ekipman.Kod + " - " + p.Ekipman.Ad,
                Plan = p.Ad,
                Tarih = p.SonrakiBakimTarihi,
            })
            .ToListAsync();

        var arizalar = await acikArizaSorgusu
            .OrderByDescending(a => a.Oncelik).ThenBy(a => a.ArizaTarihi)
            .Select(a => new AcikArizaSatiri
            {
                ArizaId = a.Id,
                Kod = a.Ekipman.Kod,
                EkipmanAdi = a.Ekipman.Ad,
                Ekipman = a.Ekipman.Kod + " - " + a.Ekipman.Ad,
                Baslik = a.Baslik,
                Oncelik = a.Oncelik,
                Durum = a.Durum,
                Tarih = a.ArizaTarihi,
                Teknisyen = a.AtananTeknisyen != null ? a.AtananTeknisyen.Ad + " " + a.AtananTeknisyen.Soyad : "-",
            })
            .ToListAsync();

        // Son 12 ay (bu ay dahil) aylık arıza sayıları. İptal edilenler raporlarda olduğu gibi burada da sayılmaz.
        var yilBasi = ayBasi.AddMonths(-11);
        var arizaTarihleri = await c.ArizaKayitlari.AsNoTracking()
            .Where(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal && a.ArizaTarihi >= yilBasi)
            .Select(a => new { a.ArizaTarihi, Kategori = a.Ekipman.Kategori.Ad })
            .ToListAsync();
        var tr = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
        var aylik = Enumerable.Range(0, 12)
            .Select(i => yilBasi.AddMonths(i))
            .Select(ay => new GrafikNoktasi
            {
                Etiket = ay.ToString("MMM yy", tr),
                Deger = arizaTarihleri.Count(a => a.ArizaTarihi.Year == ay.Year && a.ArizaTarihi.Month == ay.Month),
            })
            .ToList();
        var kategoriler = arizaTarihleri
            .GroupBy(a => a.Kategori)
            .Select(g => new GrafikNoktasi { Etiket = g.Key, Deger = g.Count() })
            .OrderByDescending(n => n.Deger)
            .ToList();

        // Her ekipmanın en son risk değerlendirmesi.
        var sonRiskler = await c.RiskDegerlendirmeleri.AsNoTracking()
            .Where(r => r.AktifMi && r.Ekipman.AktifMi &&
                        r.DegerlendirmeTarihi == c.RiskDegerlendirmeleri
                            .Where(x => x.EkipmanId == r.EkipmanId && x.AktifMi)
                            .Max(x => x.DegerlendirmeTarihi))
            .Select(r => new { r.EkipmanId, r.Ekipman.Kod, r.Ekipman.Ad, r.RiskSeviyesi, r.RiskPuani, r.YapayZekaTahmini })
            .ToListAsync();
        var riskSozlugu = sonRiskler.GroupBy(r => r.EkipmanId).ToDictionary(g => g.Key, g => g.First());
        var riskDagilimi = Enum.GetValues<RiskSeviyesi>()
            .Select(s => new GrafikNoktasi
            {
                Etiket = s switch
                {
                    RiskSeviyesi.Dusuk => "Düşük",
                    RiskSeviyesi.Orta => "Orta",
                    RiskSeviyesi.Yuksek => "Yüksek",
                    _ => "Kritik",
                },
                Deger = riskSozlugu.Values.Count(x => x.RiskSeviyesi == s),
                Seviye = s,
            })
            .ToList();

        var ekipmanlar = await c.Ekipmanlar.AsNoTracking().Where(e => e.AktifMi).Include(e => e.Lokasyon).ToListAsync();
        var harita = ekipmanlar
            .GroupBy(e => e.LokasyonId)
            .Select(g => new HaritaLokasyonu
            {
                Id = g.Key,
                Ad = g.First().Lokasyon.Ad,
                TamAd = g.First().Lokasyon.TamAd,
                Ekipmanlar = g
                    .Select(e => new HaritaEkipmani
                    {
                        Id = e.Id,
                        Kod = e.Kod,
                        Ad = e.Ad,
                        Durum = e.Durum,
                        Seviye = riskSozlugu.TryGetValue(e.Id, out var risk) ? risk.RiskSeviyesi : null,
                        RiskPuani = risk?.RiskPuani ?? 0,
                    })
                    .OrderByDescending(e => e.Seviye).ThenByDescending(e => e.RiskPuani).ThenBy(e => e.Kod)
                    .ToList(),
            })
            .OrderByDescending(l => l.Say(RiskSeviyesi.Kritik)).ThenByDescending(l => l.Say(RiskSeviyesi.Yuksek)).ThenBy(l => l.Ad)
            .ToList();

        return new GostergeOzeti
        {
            ToplamEkipman = ekipmanlar.Count,
            CalisanEkipman = ekipmanlar.Count(e => e.Durum == EkipmanDurumu.Calisiyor),
            ArizaliEkipman = ekipmanlar.Count(e => e.Durum == EkipmanDurumu.Arizali),
            BakimdaEkipman = ekipmanlar.Count(e => e.Durum == EkipmanDurumu.Bakimda),
            HaftalikAcikArizalar = await HaftalikAcikArizalarAsync(c),
            AylikMaliyetler = await AylikMaliyetlerAsync(c, ayBasi),
            AylikKritikEkipmanlar = await AylikKritikEkipmanlarAsync(c, ayBasi),
            EnYuksekTahmin = riskSozlugu.Values
                .Where(r => r.YapayZekaTahmini != null)
                .OrderByDescending(r => r.YapayZekaTahmini).ThenBy(r => r.Kod)
                .Select(r => new TahminSatiri(r.EkipmanId, r.Kod, r.Ad, r.YapayZekaTahmini!.Value))
                .FirstOrDefault(),
            Harita = harita,
            AcikAriza = arizalar.Count,
            AtanmamisAriza = arizalar.Count(a => a.Teknisyen == "-"),
            GecikenBakim = bakimlar.Count(b => b.GecikmeGun > 0),
            BuAyArizaSayisi = await c.ArizaKayitlari.CountAsync(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal && a.ArizaTarihi >= ayBasi),
            BuAyMaliyet = arizaMaliyeti + bakimMaliyeti,
            YaklasanBakimlar = bakimlar,
            AcikArizalar = arizalar,
            AylikArizalar = aylik,
            KategoriArizalari = kategoriler,
            RiskDagilimi = riskDagilimi,
        };
    }

    /// <summary>Menüdeki sayı rozetleri için açık arıza ve geciken bakım sayıları.</summary>
    public async Task<(int AcikAriza, int GecikenBakim)> MenuSayilariAsync()
    {
        await using var c = _contextOlustur();
        var bugun = DateTime.Today;
        int acikAriza = await c.ArizaKayitlari
            .CountAsync(a => a.AktifMi && a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal);
        int gecikenBakim = await c.BakimPlanlari
            .CountAsync(p => p.AktifMi && p.Ekipman.AktifMi && p.SonrakiBakimTarihi < bugun);
        return (acikAriza, gecikenBakim);
    }

    /// <summary>Son 8 haftanın her sonunda kaç arızanın açık olduğu, bildirim ve çözüm tarihlerinden hesaplanır.</summary>
    private static async Task<List<double>> HaftalikAcikArizalarAsync(EkipmanTakipContext c)
    {
        var simdi = DateTime.Now;
        var ilk = simdi.AddDays(-7 * 7);
        var tarihler = await c.ArizaKayitlari.AsNoTracking()
            .Where(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal && (a.CozumTarihi == null || a.CozumTarihi > ilk))
            .Select(a => new { a.ArizaTarihi, a.CozumTarihi })
            .ToListAsync();
        return Enumerable.Range(0, 8)
            .Select(i => ilk.AddDays(7 * i))
            .Select(an => (double)tarihler.Count(a => a.ArizaTarihi <= an && (a.CozumTarihi == null || a.CozumTarihi > an)))
            .ToList();
    }

    /// <summary>Her ayın sonunda, ekipmanların o güne kadarki son değerlendirmesine göre kaçının kritik olduğu.</summary>
    private static async Task<List<double>> AylikKritikEkipmanlarAsync(EkipmanTakipContext c, DateTime ayBasi)
    {
        var gecmis = (await c.RiskDegerlendirmeleri.AsNoTracking()
                .Where(r => r.AktifMi && r.Ekipman.AktifMi)
                .Select(r => new { r.EkipmanId, r.DegerlendirmeTarihi, r.RiskSeviyesi })
                .ToListAsync())
            .GroupBy(r => r.EkipmanId)
            .Select(g => g.OrderByDescending(r => r.DegerlendirmeTarihi).ToList())
            .ToList();
        return Enumerable.Range(0, 8)
            .Select(i => ayBasi.AddMonths(i - 6)) // bir sonraki ayın başı = ayın sonu
            .Select(son => (double)gecmis.Count(g => g.FirstOrDefault(r => r.DegerlendirmeTarihi < son)?.RiskSeviyesi == RiskSeviyesi.Kritik))
            .ToList();
    }

    /// <summary>Son 8 ayın arıza ve bakım giderleri toplamı.</summary>
    private static async Task<List<double>> AylikMaliyetlerAsync(EkipmanTakipContext c, DateTime ayBasi)
    {
        var ilk = ayBasi.AddMonths(-7);
        var arizalar = await c.ArizaKayitlari.AsNoTracking().Where(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal && a.ArizaTarihi >= ilk)
            .Select(a => new { Tarih = a.ArizaTarihi, a.Maliyet }).ToListAsync();
        var bakimlar = await c.BakimKayitlari.AsNoTracking().Where(b => b.AktifMi && b.BakimTarihi >= ilk)
            .Select(b => new { Tarih = b.BakimTarihi, b.Maliyet }).ToListAsync();
        var giderler = arizalar.Concat(bakimlar).ToList();
        return Enumerable.Range(0, 8)
            .Select(i => ilk.AddMonths(i))
            .Select(ay => (double)giderler.Where(g => g.Tarih >= ay && g.Tarih < ay.AddMonths(1)).Sum(g => g.Maliyet))
            .ToList();
    }
}
