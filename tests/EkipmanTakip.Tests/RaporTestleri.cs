using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Tests;

/// <summary>Rapor verilerinin veritabanındaki kayıtlarla tutarlı olduğu test edilir.</summary>
[Collection("Veritabani")]
public class RaporTestleri
{
    private readonly TestVeritabani _db;
    private readonly RaporServisi _servis;

    public RaporTestleri(TestVeritabani db)
    {
        _db = db;
        _servis = new RaporServisi(db.ContextOlustur);
    }

    [Fact]
    public async Task ArizaRaporu_ToplamlarKayitlarlaTutarlidir()
    {
        var bas = DateTime.Today.AddMonths(-3);
        var rapor = await _servis.ArizaRaporuAsync(bas, DateTime.Today);

        await using var c = _db.ContextOlustur();
        var beklenen = await c.ArizaKayitlari.Where(a => a.AktifMi && a.Durum != ArizaDurumu.Iptal && a.ArizaTarihi >= bas)
            .ToListAsync();

        Assert.Equal(beklenen.Count, rapor.ToplamAriza);
        Assert.Equal(beklenen.Sum(a => a.Maliyet), rapor.ToplamMaliyet);
        Assert.Equal(rapor.ToplamAriza, rapor.CozulenAriza + rapor.AcikAriza);
        Assert.Equal(rapor.ToplamAriza, rapor.Kategoriler.Sum(k => k.Sayi));
        Assert.InRange(rapor.EnCokArizalanan.Count, 1, 10);
        // En çok arızalanan listesi büyükten küçüğe sıralıdır ve her ekipman bir kez geçer.
        Assert.True(rapor.EnCokArizalanan[0].ArizaSayisi >= rapor.EnCokArizalanan[^1].ArizaSayisi);
        Assert.Equal(rapor.EnCokArizalanan.Count, rapor.EnCokArizalanan.Select(e => e.Kod).Distinct().Count());
    }

    [Fact]
    public async Task BakimRaporu_UyumOraniVeGecikenlerDogrudur()
    {
        var rapor = await _servis.BakimRaporuAsync(DateTime.Today.AddYears(-1), DateTime.Today);

        Assert.True(rapor.ToplamBakim > 0);
        Assert.InRange(rapor.ZamanindaBakim, 0, rapor.PlanliBakim);
        Assert.InRange(rapor.UyumOrani, 0, 1);
        Assert.Equal(rapor.ToplamBakim, rapor.Turler.Sum(t => t.Sayi));
        Assert.Equal(rapor.ToplamBakim, rapor.Teknisyenler.Sum(t => t.Sayi));
        Assert.All(rapor.GecikenPlanlar, p => Assert.True(p.SonrakiBakimTarihi < DateTime.Today));
    }

    [Fact]
    public async Task RiskRaporu_HerEkipmaniBirKezIcerir()
    {
        var rapor = await _servis.RiskRaporuAsync();

        Assert.Equal(_db.EkipmanSayisi, rapor.Satirlar.Count);
        Assert.Equal(_db.EkipmanSayisi, rapor.Seviyeler.Sum(s => s.Sayi));
        Assert.All(rapor.Oncelikliler, s => Assert.True(s.RiskSeviyesi >= RiskSeviyesi.Yuksek));
    }

    [Fact]
    public async Task EkipmanKarti_EkipmaninKayitlariniGetirir()
    {
        await using var c = _db.ContextOlustur();
        var ekipmanId = await c.ArizaKayitlari.Where(a => a.AktifMi && a.Ekipman.AktifMi)
            .GroupBy(a => a.EkipmanId).OrderByDescending(g => g.Count()).Select(g => g.Key).FirstAsync();
        int arizaSayisi = await c.ArizaKayitlari.CountAsync(a => a.AktifMi && a.EkipmanId == ekipmanId);

        var kart = await _servis.EkipmanKartiAsync(ekipmanId);

        Assert.Equal(ekipmanId, kart.Ekipman.Id);
        Assert.NotNull(kart.Ekipman.Kategori);
        Assert.Equal(arizaSayisi, kart.Arizalar.Count);
        Assert.All(kart.Bakimlar, b => Assert.Equal(ekipmanId, b.EkipmanId));
        Assert.NotNull(kart.SonRisk);
    }

    [Fact]
    public async Task TersTarihAraligi_HataVerir()
    {
        await Assert.ThrowsAsync<DogrulamaHatasi>(() => _servis.ArizaRaporuAsync(DateTime.Today, DateTime.Today.AddDays(-1)));
    }
}
