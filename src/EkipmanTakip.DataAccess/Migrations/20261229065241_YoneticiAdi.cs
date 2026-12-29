using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EkipmanTakip.DataAccess.Migrations
{
    /// <summary>
    /// Örnek yönetici kullanıcısının adı değişti. Örnek verileri daha önce yüklenmiş veritabanlarında da güncellenir;
    /// adı kullanıcı tarafından değiştirilmiş hesaba dokunulmaz.
    /// </summary>
    public partial class YoneticiAdi : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder) => AdiDegistir(migrationBuilder, "Ahmet", "Kaya", "Deniz", "Aksoy");

        protected override void Down(MigrationBuilder migrationBuilder) => AdiDegistir(migrationBuilder, "Deniz", "Aksoy", "Ahmet", "Kaya");

        private static void AdiDegistir(MigrationBuilder migrationBuilder, string eskiAd, string eskiSoyad, string ad, string soyad)
            => migrationBuilder.Sql(
                $"""UPDATE "Kullanicilar" SET "Ad" = '{ad}', "Soyad" = '{soyad}' WHERE "KullaniciAdi" = 'yonetici' AND "Ad" = '{eskiAd}' AND "Soyad" = '{eskiSoyad}'""");
    }
}
