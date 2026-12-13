using EkipmanTakip.Business.Dogrulama;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Tests;

public class DogrulamaTestleri
{
    private static Ekipman GecerliEkipman() => new()
    {
        Kod = "CNC-100", Ad = "Test Tezgahı", KategoriId = 1, LokasyonId = 1,
        AlimTarihi = DateTime.Today.AddYears(-1), Kritiklik = KritiklikSeviyesi.Orta,
    };

    [Fact]
    public void GecerliEkipman_HataVermez()
    {
        new EkipmanDogrulayici().Dogrula(GecerliEkipman());
    }

    [Fact]
    public void KodsuzEkipman_Reddedilir()
    {
        var e = GecerliEkipman();
        e.Kod = "  ";
        var hata = Assert.Throws<DogrulamaHatasi>(() => new EkipmanDogrulayici().Dogrula(e));
        Assert.Contains(hata.Hatalar, h => h.Contains("Ekipman kodu"));
    }

    [Fact]
    public void BirdenFazlaHata_BirlikteRaporlanir()
    {
        var e = GecerliEkipman();
        e.Kod = "";
        e.Ad = "";
        e.KategoriId = 0;
        e.AlimTarihi = DateTime.Today.AddDays(10);
        var hata = Assert.Throws<DogrulamaHatasi>(() => new EkipmanDogrulayici().Dogrula(e));
        Assert.Equal(4, hata.Hatalar.Count);
    }

    [Fact]
    public void CozulenAriza_CozumAciklamasiOlmadanReddedilir()
    {
        var a = new ArizaKaydi
        {
            EkipmanId = 1, BildirenKullaniciId = 1, Baslik = "Motor durdu",
            ArizaTarihi = DateTime.Now.AddHours(-3), Durum = ArizaDurumu.Cozuldu, CozumTarihi = DateTime.Now,
        };
        Assert.False(new ArizaKaydiDogrulayici().GecerliMi(a, out var hatalar));
        Assert.Contains(hatalar, h => h.Contains("Yapılan çözüm"));
    }

    [Fact]
    public void CozumTarihi_ArizaTarihindenOnceOlamaz()
    {
        var a = new ArizaKaydi
        {
            EkipmanId = 1, BildirenKullaniciId = 1, Baslik = "Motor durdu",
            ArizaTarihi = DateTime.Now, CozumTarihi = DateTime.Now.AddDays(-1),
        };
        Assert.False(new ArizaKaydiDogrulayici().GecerliMi(a, out _));
    }

    [Theory]
    [InlineData("abc", false)]        // rakam yok
    [InlineData("12345678", false)]   // harf yok
    [InlineData("ab12", false)]       // kısa
    [InlineData("Guclu123", true)]
    public void SifreKurallari(string sifre, bool gecerliMi)
    {
        Assert.Equal(gecerliMi, KullaniciDogrulayici.SifreKurallariniKontrolEt(sifre).Count == 0);
    }

    [Theory]
    [InlineData("ahmet.kaya", true)]
    [InlineData("Ahmet", false)]      // büyük harf
    [InlineData("ah", false)]         // kısa
    [InlineData("şükrü", false)]      // Türkçe karakter
    public void KullaniciAdiKurallari(string ad, bool gecerliMi)
    {
        var k = new Kullanici { KullaniciAdi = ad, Ad = "A", Soyad = "B", Rol = KullaniciRolu.Operator };
        Assert.Equal(gecerliMi, new KullaniciDogrulayici().GecerliMi(k, out _));
    }
}
