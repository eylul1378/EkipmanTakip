using EkipmanTakip.Business.Guvenlik;
using EkipmanTakip.Entities.Concrete;
using EkipmanTakip.Entities.Enums;

namespace EkipmanTakip.Tests;

public class OturumTestleri
{
    [Fact]
    public void Oturum_TekNesnedir()
    {
        Assert.Same(Oturum.Ornek, Oturum.Ornek);
    }

    [Theory]
    [InlineData(KullaniciRolu.Yonetici, Yetki.KullaniciYonetimi, true)]
    [InlineData(KullaniciRolu.Teknisyen, Yetki.KullaniciYonetimi, false)]
    [InlineData(KullaniciRolu.Teknisyen, Yetki.ArizaMudahale, true)]
    [InlineData(KullaniciRolu.Operator, Yetki.ArizaBildirme, true)]
    [InlineData(KullaniciRolu.Operator, Yetki.ArizaMudahale, false)]
    [InlineData(KullaniciRolu.Operator, Yetki.EkipmanYonetimi, false)]
    public void RolYetkileri(KullaniciRolu rol, Yetki yetki, bool beklenen)
    {
        Assert.Equal(beklenen, Oturum.RolYetkileri(rol).Contains(yetki));
    }

    [Fact]
    public void YoneticiTumYetkilereSahiptir()
    {
        Assert.Equal(Enum.GetValues<Yetki>().Length, Oturum.RolYetkileri(KullaniciRolu.Yonetici).Count);
    }
}
