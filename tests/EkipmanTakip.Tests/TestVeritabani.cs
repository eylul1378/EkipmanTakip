using EkipmanTakip.Business.VeriTohumlama;
using EkipmanTakip.DataAccess.Context;
using EkipmanTakip.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EkipmanTakip.Tests;

/// <summary>
/// Entegrasyon testleri için ayrı bir test veritabanı (ekipman_takip_test) oluşturur,
/// örnek verileri yükler ve testler bitince siler. Gerçek veritabanına dokunulmaz.
/// </summary>
public class TestVeritabani : IAsyncLifetime
{
    public Func<EkipmanTakipContext> ContextOlustur { get; private set; } = null!;

    public int KullaniciSayisi { get; private set; }
    public int KategoriSayisi { get; private set; }
    public int EkipmanSayisi { get; private set; }
    public int ArizaSayisi { get; private set; }
    public int AcikArizaSayisi { get; private set; }
    public int BakimSayisi { get; private set; }

    public async Task InitializeAsync()
    {
        var ayarKlasoru = Path.Combine(CozumKlasoru(), "src", "EkipmanTakip.WinUI");
        var baglanti = new NpgsqlConnectionStringBuilder(VeritabaniAyarlari.BaglantiCumlesiniOku(ayarKlasoru))
        {
            Database = "ekipman_takip_test",
        }.ConnectionString;

        var options = new DbContextOptionsBuilder<EkipmanTakipContext>().UseNpgsql(baglanti).Options;
        ContextOlustur = () => new EkipmanTakipContext(options);

        await using (var context = ContextOlustur())
            await context.Database.EnsureDeletedAsync();

        await VeritabaniBaslatici.BaslatAsync(ContextOlustur);

        await using var c = ContextOlustur();
        KullaniciSayisi = await c.Kullanicilar.CountAsync();
        KategoriSayisi = await c.Kategoriler.CountAsync();
        EkipmanSayisi = await c.Ekipmanlar.CountAsync();
        ArizaSayisi = await c.ArizaKayitlari.CountAsync();
        AcikArizaSayisi = await c.ArizaKayitlari.CountAsync(a => a.Durum != ArizaDurumu.Cozuldu && a.Durum != ArizaDurumu.Iptal);
        BakimSayisi = await c.BakimKayitlari.CountAsync();
    }

    public async Task DisposeAsync()
    {
        await using var context = ContextOlustur();
        await context.Database.EnsureDeletedAsync();
    }

    internal static string CozumKlasoru()
    {
        var klasor = new DirectoryInfo(AppContext.BaseDirectory);
        while (klasor != null && !klasor.GetFiles("EkipmanTakip.sln").Any())
            klasor = klasor.Parent;
        return klasor?.FullName ?? throw new DirectoryNotFoundException("Çözüm klasörü bulunamadı.");
    }
}

[CollectionDefinition("Veritabani")]
public class VeritabaniKoleksiyonu : ICollectionFixture<TestVeritabani>
{
}
