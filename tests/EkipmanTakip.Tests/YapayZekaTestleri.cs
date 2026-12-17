using EkipmanTakip.Business.Concrete;

namespace EkipmanTakip.Tests;

[Collection("Veritabani")]
public class YapayZekaTestleri
{
    private readonly TestVeritabani _db;
    private readonly string _modelKlasoru = Path.Combine(Path.GetTempPath(), "EkipmanTakipTestModel");

    public YapayZekaTestleri(TestVeritabani db) => _db = db;

    [Fact]
    public async Task Model_EgitilirVeRastgeledenIyiTahminEder()
    {
        var servis = new ArizaTahminServisi(_db.ContextOlustur, _modelKlasoru);
        var basari = await servis.EgitAsync();

        Assert.True(basari.EgitimSatirSayisi > 1000, $"Eğitim satırı: {basari.EgitimSatirSayisi}");
        Assert.True(basari.TestSatirSayisi > 300, $"Test satırı: {basari.TestSatirSayisi}");
        // 0.5 yazı tura demektir; model geçmişten gerçek bir örüntü öğrenmiş olmalı.
        Assert.True(basari.Auc > 0.6, $"AUC: {basari.Auc}");
        // Modelin en riskli bulduğu ekipmanlar, genel ortalamadan daha sık arıza yapmalı.
        Assert.True(basari.IsabetKati > 1.2, $"İsabet katı: {basari.IsabetKati}");
        Assert.Equal(10, basari.OzellikOnemleri.Count);
        Assert.True(File.Exists(Path.Combine(_modelKlasoru, "ariza-tahmin-modeli.zip")));
    }

    [Fact]
    public async Task Tahminler_HerEkipmanIcinOlasilikVerir()
    {
        var servis = new ArizaTahminServisi(_db.ContextOlustur, _modelKlasoru);
        var tahminler = await servis.TahminleriGetirAsync();

        Assert.Equal(_db.EkipmanSayisi, tahminler.Count);
        Assert.All(tahminler, t => Assert.InRange(t.Olasilik, 0, 1));
        // En olası arıza en üstte sıralanır ve tahminler birbirinden farklıdır.
        Assert.True(tahminler[0].Olasilik >= tahminler[^1].Olasilik);
        Assert.True(tahminler.Select(t => t.Olasilik).Distinct().Count() > 20);

        // Tahmin ekipmanın son risk değerlendirmesine yazılır.
        var sonRiskler = await new RiskServisi(_db.ContextOlustur).SonDegerlendirmelerAsync();
        Assert.All(sonRiskler, r => Assert.NotNull(r.YapayZekaTahmini));
    }
}
