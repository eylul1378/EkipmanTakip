using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Tests;

public class VarlikTestleri
{
    [Fact]
    public void EkipmanYasi_AlimTarihindenHesaplanir()
    {
        var e = new Ekipman { AlimTarihi = DateTime.Today.AddYears(-3) };
        Assert.InRange(e.Yas, 2.9, 3.1);
    }

    [Fact]
    public void BakimPlani_GecikmeGunuDogruHesaplanir()
    {
        var p = new BakimPlani { SonrakiBakimTarihi = DateTime.Today.AddDays(-5) };
        Assert.Equal(5, p.GecikmeGun);
        Assert.True(p.GeciktiMi);

        p.SonrakiBakimTarihi = DateTime.Today.AddDays(3);
        Assert.Equal(-3, p.GecikmeGun);
        Assert.False(p.GeciktiMi);
    }

    [Theory]
    [InlineData(ArizaDurumu.Acik, false)]
    [InlineData(ArizaDurumu.ParcaBekleniyor, false)]
    [InlineData(ArizaDurumu.Cozuldu, true)]
    [InlineData(ArizaDurumu.Iptal, true)]
    public void ArizaKapaliMi(ArizaDurumu durum, bool beklenen)
    {
        Assert.Equal(beklenen, new ArizaKaydi { Durum = durum }.KapaliMi);
    }

    [Fact]
    public void Lokasyon_TamAd_BosParcalariAtlar()
    {
        var l = new Lokasyon { Ad = "Depo", Bina = "Lojistik", Kat = null };
        Assert.Equal("Lojistik / Depo", l.TamAd);
    }
}
