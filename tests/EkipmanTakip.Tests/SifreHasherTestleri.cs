using EkipmanTakip.Business.Guvenlik;

namespace EkipmanTakip.Tests;

public class SifreHasherTestleri
{
    [Fact]
    public void DogruSifre_Dogrulanir()
    {
        var hash = SifreHasher.Hashle("Deneme123");
        Assert.True(SifreHasher.Dogrula("Deneme123", hash));
    }

    [Fact]
    public void YanlisSifre_Reddedilir()
    {
        var hash = SifreHasher.Hashle("Deneme123");
        Assert.False(SifreHasher.Dogrula("deneme123", hash));
    }

    [Fact]
    public void AyniSifre_HerSeferindeFarkliHashUretir()
    {
        // Rastgele tuz (salt) sayesinde aynı şifrenin hash'i her seferinde farklıdır.
        Assert.NotEqual(SifreHasher.Hashle("Deneme123"), SifreHasher.Hashle("Deneme123"));
    }

    [Fact]
    public void Hash_DuzMetinSifreyiIcermez()
    {
        Assert.DoesNotContain("Deneme123", SifreHasher.Hashle("Deneme123"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("bozuk-hash")]
    [InlineData("100000.abc")]
    public void GecersizHash_HataVermedenReddedilir(string hash)
    {
        Assert.False(SifreHasher.Dogrula("Deneme123", hash));
    }
}
