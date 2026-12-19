using EkipmanTakip.Business.Concrete;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EkipmanTakip.Tests;

/// <summary>Durum çubuğundaki veritabanı bilgisi ve bağlantı kontrolü test edilir.</summary>
[Collection("Veritabani")]
public class SistemDurumuTestleri
{
    private readonly TestVeritabani _db;

    public SistemDurumuTestleri(TestVeritabani db)
    {
        _db = db;
    }

    [Fact]
    public async Task VeritabaniBilgisi_SunucuVeVeritabaniAdiniVerir_SifreyiVermez()
    {
        var servis = new SistemDurumuServisi(_db.ContextOlustur);
        string bilgi = servis.VeritabaniBilgisi();

        await using var c = _db.ContextOlustur();
        var baglanti = new NpgsqlConnectionStringBuilder(c.Database.GetConnectionString());
        Assert.Contains(baglanti.Host!, bilgi);
        Assert.Contains(baglanti.Database!, bilgi);
        Assert.False(string.IsNullOrEmpty(baglanti.Password));
        Assert.DoesNotContain(baglanti.Password!, bilgi);
    }

    [Fact]
    public async Task BaglantiVarMi_CalisanVeritabanindaTrue_OlmayanSunucudaFalse()
    {
        Assert.True(await new SistemDurumuServisi(_db.ContextOlustur).BaglantiVarMiAsync());

        // Var olmayan bir porta bağlanmaya çalışan context: hata fırlatmadan false dönmeli.
        await using var c = _db.ContextOlustur();
        var yanlis = new NpgsqlConnectionStringBuilder(c.Database.GetConnectionString()) { Port = 1, Timeout = 2 };
        var options = new DbContextOptionsBuilder<EkipmanTakip.DataAccess.Context.EkipmanTakipContext>()
            .UseNpgsql(yanlis.ConnectionString).Options;
        var servis = new SistemDurumuServisi(() => new EkipmanTakip.DataAccess.Context.EkipmanTakipContext(options));
        Assert.False(await servis.BaglantiVarMiAsync());
    }
}
