using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Risk;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Tests;

/// <summary>Risk hesaplama yöntemlerinin kurallarını kontrol eder (veritabanı gerekmez).</summary>
public class RiskHesaplamaTestleri
{
    private static RiskGirdisi IyiDurumdaEkipman() => new()
    {
        Kritiklik = KritiklikSeviyesi.Dusuk,
        YasYil = 2,
        Son12AyArizaSayisi = 1,
        OrtalamaDurusSaat = 3,
        BakimUyumOrani = 1,
        KategoriOrtalamaArizaPuani = 6,
    };

    private static RiskGirdisi KotuDurumdaEkipman() => new()
    {
        Kritiklik = KritiklikSeviyesi.CokYuksek,
        YasYil = 14,
        Son12AyArizaSayisi = 14,
        Son3AyArizaSayisi = 5,
        OrtalamaDurusSaat = 50,
        GecikenBakimGun = 60,
        BakimUyumOrani = 0.2,
        AcikArizaVar = true,
        KategoriOrtalamaArizaPuani = 6,
    };

    [Theory]
    [InlineData(1, RiskSeviyesi.Dusuk)]
    [InlineData(24, RiskSeviyesi.Dusuk)]
    [InlineData(25, RiskSeviyesi.Orta)]
    [InlineData(59, RiskSeviyesi.Orta)]
    [InlineData(60, RiskSeviyesi.Yuksek)]
    [InlineData(99, RiskSeviyesi.Yuksek)]
    [InlineData(100, RiskSeviyesi.Kritik)]
    [InlineData(125, RiskSeviyesi.Kritik)]
    public void SeviyeBelirle_RpnAraliklarinaUyar(int rpn, RiskSeviyesi beklenen)
        => Assert.Equal(beklenen, RiskHesaplayiciBase.SeviyeBelirle(rpn));

    [Fact]
    public void Yontemler_FarkliAdlaraSahip_VeAyniArayuzuUygular()
    {
        Assert.Equal(2, RiskServisi.Yontemler.Count);
        Assert.Equal(2, RiskServisi.Yontemler.Select(y => y.Ad).Distinct().Count());
        Assert.All(RiskServisi.Yontemler, y => Assert.IsAssignableFrom<IRiskHesaplayici>(y));
    }

    [Fact]
    public void HerYontemde_IyiDurumdakiEkipmanDusuk_KotuDurumdakiKritikCikar()
    {
        foreach (var yontem in RiskServisi.Yontemler)
        {
            var iyi = yontem.Hesapla(IyiDurumdaEkipman());
            var kotu = yontem.Hesapla(KotuDurumdaEkipman());

            Assert.Equal(RiskSeviyesi.Dusuk, iyi.Seviye);
            Assert.Equal(RiskSeviyesi.Kritik, kotu.Seviye);
            Assert.Equal(kotu.Olasilik * kotu.Siddet * kotu.Tespit, kotu.RiskPuani);
            Assert.InRange(kotu.RiskPuani, 1, 125);
        }
    }

    [Fact]
    public void Puanlar_HerZaman1ile5Arasinda()
    {
        var asiri = KotuDurumdaEkipman();
        foreach (var yontem in RiskServisi.Yontemler)
        {
            var s = yontem.Hesapla(asiri);
            Assert.InRange(s.Olasilik, 1, 5);
            Assert.InRange(s.Siddet, 1, 5);
            Assert.InRange(s.Tespit, 1, 5);
        }
    }

    [Fact]
    public void Oneriler_SorunlaraGoreYazilir()
    {
        var s = new FmeaRiskHesaplayici().Hesapla(KotuDurumdaEkipman());
        Assert.Contains("60 gün gecikmiş", s.Oneriler);
        Assert.Contains("kök neden", s.Oneriler);

        var iyi = new FmeaRiskHesaplayici().Hesapla(IyiDurumdaEkipman());
        Assert.Equal("Mevcut bakım düzeni sürdürülmeli.", iyi.Oneriler);
    }

    [Fact]
    public void GecmisVeriYontemi_KategoriOrtalamasinaGoreDegerlendirir()
    {
        var yontem = new GecmisVeriRiskHesaplayici();
        var ortalamada = new RiskGirdisi { Kritiklik = KritiklikSeviyesi.Orta, Son12AyArizaSayisi = 6, KategoriOrtalamaArizaPuani = 6 };
        var ortalamaninUcKati = new RiskGirdisi { Kritiklik = KritiklikSeviyesi.Orta, Son12AyArizaSayisi = 18, KategoriOrtalamaArizaPuani = 6 };

        Assert.Equal(3, yontem.Hesapla(ortalamada).Olasilik);
        Assert.Equal(5, yontem.Hesapla(ortalamaninUcKati).Olasilik);
    }
}

/// <summary>Risk servisinin gerçek test veritabanında doğru çalıştığını kontrol eder.</summary>
[Collection("Veritabani")]
public class RiskServisiTestleri
{
    private readonly TestVeritabani _db;

    public RiskServisiTestleri(TestVeritabani db) => _db = db;

    [Fact]
    public async Task OrnekVeri_HerEkipmanIcinRiskGecmisiIcerir()
    {
        var servis = new RiskServisi(_db.ContextOlustur);
        var sonlar = await servis.SonDegerlendirmelerAsync();

        Assert.Equal(_db.EkipmanSayisi, sonlar.Count);
        Assert.Equal(sonlar.Count, sonlar.Select(r => r.EkipmanId).Distinct().Count());
        Assert.All(sonlar, r => Assert.Equal(r.Olasilik * r.Siddet * r.Tespit, r.RiskPuani));
        Assert.Contains(sonlar, r => r.RiskSeviyesi >= RiskSeviyesi.Yuksek);
        Assert.Contains(sonlar, r => r.RiskSeviyesi == RiskSeviyesi.Dusuk);

        var gecmis = await servis.GecmisAsync(sonlar[0].EkipmanId);
        Assert.True(gecmis.Count >= 2, $"Geçmiş kayıt sayısı: {gecmis.Count}");
    }

    [Fact]
    public async Task GostergePaneli_GrafikVerileriTutarli()
    {
        var ozet = await new GostergePaneliServisi(_db.ContextOlustur).OzetGetirAsync();

        // 12 ay, kategoriler toplamı aylık toplamla aynı, risk dağılımı her ekipmanı bir kez sayar.
        Assert.Equal(12, ozet.AylikArizalar.Count);
        Assert.True(ozet.AylikArizalar.Sum(n => n.Deger) > 0);
        Assert.Equal(ozet.AylikArizalar.Sum(n => n.Deger), ozet.KategoriArizalari.Sum(n => n.Deger));
        Assert.Equal(4, ozet.RiskDagilimi.Count);
        Assert.Equal(_db.EkipmanSayisi, ozet.RiskDagilimi.Sum(n => n.Deger));
    }

    [Fact]
    public async Task HesaplaVeKaydet_YeniDegerlendirmeEnSonOlur()
    {
        var servis = new RiskServisi(_db.ContextOlustur);
        var yontem = RiskServisi.Yontemler.OfType<GecmisVeriRiskHesaplayici>().Single();

        int sayi = await servis.HesaplaVeKaydetAsync(yontem);
        var sonlar = await servis.SonDegerlendirmelerAsync();

        Assert.Equal(_db.EkipmanSayisi, sayi);
        Assert.All(sonlar, r => Assert.Equal(yontem.Ad, r.HesaplamaYontemi));
    }
}
