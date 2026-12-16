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
            .Where(a => a.AktifMi && a.ArizaTarihi >= ayBasi).SumAsync(a => (decimal?)a.Maliyet) ?? 0;
        decimal bakimMaliyeti = await c.BakimKayitlari
            .Where(b => b.AktifMi && b.BakimTarihi >= ayBasi).SumAsync(b => (decimal?)b.Maliyet) ?? 0;

        var bakimlar = await c.BakimPlanlari.AsNoTracking()
            .Where(p => p.AktifMi && p.Ekipman.AktifMi && p.SonrakiBakimTarihi <= sinir)
            .OrderBy(p => p.SonrakiBakimTarihi)
            .Select(p => new YaklasanBakimSatiri
            {
                Ekipman = p.Ekipman.Kod + " - " + p.Ekipman.Ad,
                Plan = p.Ad,
                Tarih = p.SonrakiBakimTarihi,
            })
            .ToListAsync();

        var arizalar = await acikArizaSorgusu
            .OrderByDescending(a => a.Oncelik).ThenBy(a => a.ArizaTarihi)
            .Select(a => new AcikArizaSatiri
            {
                Ekipman = a.Ekipman.Kod + " - " + a.Ekipman.Ad,
                Baslik = a.Baslik,
                Oncelik = a.Oncelik,
                Durum = a.Durum,
                Tarih = a.ArizaTarihi,
                Teknisyen = a.AtananTeknisyen != null ? a.AtananTeknisyen.Ad + " " + a.AtananTeknisyen.Soyad : "-",
            })
            .ToListAsync();

        // Son 12 ay (bu ay dahil) aylık arıza sayıları.
        var yilBasi = ayBasi.AddMonths(-11);
        var arizaTarihleri = await c.ArizaKayitlari.AsNoTracking()
            .Where(a => a.AktifMi && a.ArizaTarihi >= yilBasi)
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

        // Her ekipmanın en son risk değerlendirmesine göre seviye dağılımı.
        var sonSeviyeler = await c.RiskDegerlendirmeleri.AsNoTracking()
            .Where(r => r.AktifMi && r.Ekipman.AktifMi &&
                        r.DegerlendirmeTarihi == c.RiskDegerlendirmeleri
                            .Where(x => x.EkipmanId == r.EkipmanId && x.AktifMi)
                            .Max(x => x.DegerlendirmeTarihi))
            .Select(r => r.RiskSeviyesi)
            .ToListAsync();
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
                Deger = sonSeviyeler.Count(x => x == s),
                Seviye = s,
            })
            .ToList();

        return new GostergeOzeti
        {
            ToplamEkipman = await c.Ekipmanlar.CountAsync(e => e.AktifMi),
            ArizaliEkipman = await c.Ekipmanlar.CountAsync(e => e.AktifMi && e.Durum == EkipmanDurumu.Arizali),
            AcikAriza = arizalar.Count,
            GecikenBakim = bakimlar.Count(b => b.GecikmeGun > 0),
            BuAyArizaSayisi = await c.ArizaKayitlari.CountAsync(a => a.AktifMi && a.ArizaTarihi >= ayBasi),
            BuAyMaliyet = arizaMaliyeti + bakimMaliyeti,
            YaklasanBakimlar = bakimlar,
            AcikArizalar = arizalar,
            AylikArizalar = aylik,
            KategoriArizalari = kategoriler,
            RiskDagilimi = riskDagilimi,
        };
    }
}
