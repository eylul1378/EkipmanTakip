using EkipmanTakip.DataAccess.Context;
using Microsoft.EntityFrameworkCore;

namespace EkipmanTakip.Business.VeriTohumlama;

/// <summary>
/// Uygulama açılırken çağrılır: veritabanı yoksa oluşturur, eksik migration'ları uygular,
/// hiç kullanıcı yoksa örnek verileri yükler.
/// </summary>
public static class VeritabaniBaslatici
{
    public static async Task BaslatAsync(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        contextOlustur ??= () => new EkipmanTakipContext();

        await using (var context = contextOlustur())
        {
            await context.Database.MigrateAsync();
            if (await context.Kullanicilar.AnyAsync())
                return;
        }

        await new OrnekVeriOlusturucu(contextOlustur).OlusturAsync();
    }
}
