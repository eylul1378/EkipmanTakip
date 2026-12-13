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
        };
    }
}
