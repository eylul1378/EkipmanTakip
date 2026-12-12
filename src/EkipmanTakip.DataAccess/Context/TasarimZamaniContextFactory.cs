using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EkipmanTakip.DataAccess.Context;

/// <summary>
/// "dotnet ef migrations" komutları çalışırken (uygulama açık değilken) context'in nasıl
/// oluşturulacağını EF Core'a söyler. Bağlantı bilgisi WinUI projesindeki ayar dosyasından alınır.
/// </summary>
public class TasarimZamaniContextFactory : IDesignTimeDbContextFactory<EkipmanTakipContext>
{
    public EkipmanTakipContext CreateDbContext(string[] args)
    {
        var aday = new[]
        {
            Directory.GetCurrentDirectory(),
            Path.Combine(Directory.GetCurrentDirectory(), "..", "EkipmanTakip.WinUI"),
            Path.Combine(Directory.GetCurrentDirectory(), "src", "EkipmanTakip.WinUI"),
        };
        var klasor = aday.FirstOrDefault(k => File.Exists(Path.Combine(k, VeritabaniAyarlari.AyarDosyasi)))
                     ?? aday[1];

        var options = new DbContextOptionsBuilder<EkipmanTakipContext>()
            .UseNpgsql(VeritabaniAyarlari.BaglantiCumlesiniOku(klasor))
            .Options;

        return new EkipmanTakipContext(options);
    }
}
