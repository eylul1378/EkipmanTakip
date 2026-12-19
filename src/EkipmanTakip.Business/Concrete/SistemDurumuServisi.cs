using EkipmanTakip.DataAccess.Context;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace EkipmanTakip.Business.Concrete;

/// <summary>
/// Ana penceredeki alt durum çubuğu için veritabanı bilgisi ve bağlantı kontrolü.
/// Bağlantı cümlesindeki şifre hiçbir zaman dışarı verilmez; sadece sunucu ve veritabanı adı gösterilir.
/// </summary>
public class SistemDurumuServisi
{
    private readonly Func<EkipmanTakipContext> _contextOlustur;

    public SistemDurumuServisi(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        _contextOlustur = contextOlustur ?? (() => new EkipmanTakipContext());
    }

    /// <summary>"PostgreSQL · localhost / ekipman_takip" biçiminde, şifresiz bağlantı özeti.</summary>
    public string VeritabaniBilgisi()
    {
        try
        {
            using var context = _contextOlustur();
            var baglanti = new NpgsqlConnectionStringBuilder(context.Database.GetConnectionString());
            return $"PostgreSQL · {baglanti.Host} / {baglanti.Database}";
        }
        catch (Exception)
        {
            return "PostgreSQL";
        }
    }

    /// <summary>Veritabanına şu an bağlanılabiliyorsa true.</summary>
    public async Task<bool> BaglantiVarMiAsync()
    {
        try
        {
            await using var context = _contextOlustur();
            return await context.Database.CanConnectAsync();
        }
        catch (Exception)
        {
            return false;
        }
    }
}
