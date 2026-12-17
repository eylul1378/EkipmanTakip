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

    /// <summary>
    /// Tüm tabloları boşaltıp örnek verileri baştan oluşturur (sunum öncesi temiz başlangıç için).
    /// Program "--ornek-veriyi-yenile" ile başlatılınca çağrılır. Elle girilen tüm kayıtlar silinir.
    /// </summary>
    public static async Task OrnekVeriyiYenileAsync(Func<EkipmanTakipContext>? contextOlustur = null)
    {
        contextOlustur ??= () => new EkipmanTakipContext();

        await using (var context = contextOlustur())
        {
            await context.Database.MigrateAsync();
            var tablolar = context.Model.GetEntityTypes()
                .Select(t => t.GetTableName())
                .Where(ad => ad != null)
                .Distinct()
                .Select(ad => $"\"{ad}\"");
            // TRUNCATE ... RESTART IDENTITY: tablolar boşalır ve Id'ler 1'den başlar.
            // Tablo adları kullanıcıdan değil, programın kendi veri modelinden gelir; SQL enjeksiyonu riski yoktur.
            var komut = $"TRUNCATE TABLE {string.Join(", ", tablolar)} RESTART IDENTITY CASCADE";
            await context.Database.ExecuteSqlRawAsync(komut);
        }

        await new OrnekVeriOlusturucu(contextOlustur).OlusturAsync();
    }
}
