using EkipmanTakip.Business.Concrete;
using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Tests;

/// <summary>
/// Asistanın dil modeline verdiği güncel bilgiler test edilir (dil modelinin kendisi gerekmez).
/// </summary>
[Collection("Veritabani")]
public class AsistanTestleri
{
    private readonly TestVeritabani _db;

    public AsistanTestleri(TestVeritabani db) => _db = db;

    private static void GirisYap(KullaniciRolu rol)
        => Oturum.Ornek.Baslat(new Kullanici { Id = 1, KullaniciAdi = "test", Ad = "Test", Soyad = "Kullanıcı", Rol = rol });

    [Fact]
    public async Task Yonetici_RiskVeTahminBilgileriniGorur_EkipmanKoduAyrintiGetirir()
    {
        var ekipman = (await new EkipmanServisi(_db.ContextOlustur).DetayliListeleAsync()).First();
        try
        {
            GirisYap(KullaniciRolu.Yonetici);
            var asistan = new AsistanServisi(_db.ContextOlustur);

            // Kod küçük harfle ve tiresiz yazılsa da tanınır (ör. "prs004").
            var soru = $"{ekipman.Kod.ToLowerInvariant().Replace("-", "")} neden riskli?";
            var baglam = await asistan.BaglamOlusturAsync(soru, "Gösterge Paneli");

            Assert.Contains("Açık arızalar:", baglam);
            Assert.Contains("FMEA risk puanına göre en riskli 5 ekipman:", baglam);
            Assert.Contains("Yapay zekaya göre", baglam);
            Assert.Contains($"{ekipman.Kod} AYRINTILARI: {ekipman.Ad}", baglam);
            Assert.Contains("Gösterge Paneli", baglam);
            Assert.Null(AsistanServisi.YetkisizKonuCevabi("En riskli 3 ekipman hangisi?"));
        }
        finally
        {
            Oturum.Ornek.Kapat();
        }
    }

    [Fact]
    public async Task Operator_YetkisiOlmayanBilgileriGormez()
    {
        try
        {
            GirisYap(KullaniciRolu.Operator);
            var baglam = await new AsistanServisi(_db.ContextOlustur).BaglamOlusturAsync("XYZ-999 nerede?", null);

            Assert.DoesNotContain("En riskli 5 ekipman", baglam);
            Assert.DoesNotContain("Yapay zekaya göre", baglam);
            Assert.DoesNotContain("bakımlar (en acil", baglam);
            Assert.Contains("YETKİ: Bu kullanıcı şunları göremez", baglam);
            Assert.Contains("XYZ-999 kodlu bir ekipman kayıtlı değil.", baglam);

            // Risk sorusunu model değil program cevaplar.
            Assert.NotNull(AsistanServisi.YetkisizKonuCevabi("En riskli 3 ekipman hangisi?"));
            Assert.Null(AsistanServisi.YetkisizKonuCevabi("Kaç açık arıza var?"));
        }
        finally
        {
            Oturum.Ornek.Kapat();
        }
    }
}
