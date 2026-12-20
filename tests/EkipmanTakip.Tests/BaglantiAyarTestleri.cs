using EkipmanTakip.DataAccess.Context;
using Npgsql;

namespace EkipmanTakip.Tests;

/// <summary>Veritabanı Bağlantısı penceresindeki "Bağlantıyı Dene" işleminin testleri.</summary>
public class BaglantiAyarTestleri
{
    private static string GecerliBaglanti() => VeritabaniAyarlari.BaglantiCumlesiniOku(
        Path.Combine(TestVeritabani.CozumKlasoru(), "src", "EkipmanTakip.WinUI"));

    [Fact]
    public async Task DogruBilgiler_BasariliSayilir()
    {
        Assert.Null(await VeritabaniAyarlari.BaglantiyiDeneAsync(GecerliBaglanti()));
    }

    [Fact]
    public async Task HenuzOlmayanVeritabani_HataSayilmaz()
    {
        // Program ilk açılışta veritabanını kendisi oluşturduğu için olmayan veritabanı adı kabul edilir.
        var bilgi = new NpgsqlConnectionStringBuilder(GecerliBaglanti()) { Database = "ekipman_takip_olmayan_db" };
        Assert.Null(await VeritabaniAyarlari.BaglantiyiDeneAsync(bilgi.ConnectionString));
    }

    [Fact]
    public async Task YanlisSifre_AnlasilirMesajVerir()
    {
        var bilgi = new NpgsqlConnectionStringBuilder(GecerliBaglanti()) { Password = "kesinlikle-yanlis-sifre" };
        Assert.Equal("Kullanıcı adı veya şifre yanlış.", await VeritabaniAyarlari.BaglantiyiDeneAsync(bilgi.ConnectionString));
    }

    [Fact]
    public async Task KapaliPort_SunucuyaUlasilamadiDer()
    {
        var bilgi = new NpgsqlConnectionStringBuilder(GecerliBaglanti()) { Port = 5999 };
        var mesaj = await VeritabaniAyarlari.BaglantiyiDeneAsync(bilgi.ConnectionString);
        Assert.StartsWith("Sunucuya ulaşılamadı", mesaj);
    }
}
