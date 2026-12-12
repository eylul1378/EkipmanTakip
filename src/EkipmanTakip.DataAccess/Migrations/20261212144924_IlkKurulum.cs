using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace EkipmanTakip.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    VarsayilanBakimPeriyoduGun = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    KullaniciAdi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    SifreHash = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    Ad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Eposta = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Telefon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Rol = table.Column<int>(type: "integer", nullable: false),
                    SonGirisTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Lokasyonlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Ad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Bina = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Kat = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Aciklama = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Lokasyonlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ekipmanlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Kod = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Ad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Marka = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    SeriNo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    AlimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GarantiBitisTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AlimBedeli = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Kritiklik = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    Notlar = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    KategoriId = table.Column<int>(type: "integer", nullable: false),
                    LokasyonId = table.Column<int>(type: "integer", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ekipmanlar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ekipmanlar_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Ekipmanlar_Lokasyonlar_LokasyonId",
                        column: x => x.LokasyonId,
                        principalTable: "Lokasyonlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArizaKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    BildirenKullaniciId = table.Column<int>(type: "integer", nullable: false),
                    AtananTeknisyenId = table.Column<int>(type: "integer", nullable: true),
                    Baslik = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Aciklama = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ArizaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    CozumTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    Oncelik = table.Column<int>(type: "integer", nullable: false),
                    Durum = table.Column<int>(type: "integer", nullable: false),
                    CozumAciklamasi = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    DurusSuresiSaat = table.Column<double>(type: "double precision", nullable: false),
                    Maliyet = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArizaKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ArizaKayitlari_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArizaKayitlari_Kullanicilar_AtananTeknisyenId",
                        column: x => x.AtananTeknisyenId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_ArizaKayitlari_Kullanicilar_BildirenKullaniciId",
                        column: x => x.BildirenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BakimPlanlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    Ad = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    BakimTuru = table.Column<int>(type: "integer", nullable: false),
                    PeriyotGun = table.Column<int>(type: "integer", nullable: false),
                    SonBakimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    SonrakiBakimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Talimatlar = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimPlanlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakimPlanlari_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RiskDegerlendirmeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    DegerlendirmeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    Olasilik = table.Column<int>(type: "integer", nullable: false),
                    Siddet = table.Column<int>(type: "integer", nullable: false),
                    Tespit = table.Column<int>(type: "integer", nullable: false),
                    RiskPuani = table.Column<int>(type: "integer", nullable: false),
                    RiskSeviyesi = table.Column<int>(type: "integer", nullable: false),
                    YapayZekaTahmini = table.Column<float>(type: "real", nullable: true),
                    HesaplamaYontemi = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Oneriler = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RiskDegerlendirmeleri", x => x.Id);
                    table.CheckConstraint("CK_Risk_Olasilik", "\"Olasilik\" BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_Risk_Siddet", "\"Siddet\" BETWEEN 1 AND 5");
                    table.CheckConstraint("CK_Risk_Tespit", "\"Tespit\" BETWEEN 1 AND 5");
                    table.ForeignKey(
                        name: "FK_RiskDegerlendirmeleri_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BakimKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EkipmanId = table.Column<int>(type: "integer", nullable: false),
                    BakimPlaniId = table.Column<int>(type: "integer", nullable: true),
                    TeknisyenId = table.Column<int>(type: "integer", nullable: false),
                    BakimTuru = table.Column<int>(type: "integer", nullable: false),
                    BakimTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    YapilanIslemler = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    DegisenParcalar = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    SureSaat = table.Column<double>(type: "double precision", nullable: false),
                    Maliyet = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    AktifMi = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BakimKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_BakimPlanlari_BakimPlaniId",
                        column: x => x.BakimPlaniId,
                        principalTable: "BakimPlanlari",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Ekipmanlar_EkipmanId",
                        column: x => x.EkipmanId,
                        principalTable: "Ekipmanlar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BakimKayitlari_Kullanicilar_TeknisyenId",
                        column: x => x.TeknisyenId,
                        principalTable: "Kullanicilar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArizaKayitlari_ArizaTarihi",
                table: "ArizaKayitlari",
                column: "ArizaTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_ArizaKayitlari_AtananTeknisyenId",
                table: "ArizaKayitlari",
                column: "AtananTeknisyenId");

            migrationBuilder.CreateIndex(
                name: "IX_ArizaKayitlari_BildirenKullaniciId",
                table: "ArizaKayitlari",
                column: "BildirenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_ArizaKayitlari_EkipmanId",
                table: "ArizaKayitlari",
                column: "EkipmanId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_BakimPlaniId",
                table: "BakimKayitlari",
                column: "BakimPlaniId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_BakimTarihi",
                table: "BakimKayitlari",
                column: "BakimTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_EkipmanId",
                table: "BakimKayitlari",
                column: "EkipmanId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimKayitlari_TeknisyenId",
                table: "BakimKayitlari",
                column: "TeknisyenId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimPlanlari_EkipmanId",
                table: "BakimPlanlari",
                column: "EkipmanId");

            migrationBuilder.CreateIndex(
                name: "IX_BakimPlanlari_SonrakiBakimTarihi",
                table: "BakimPlanlari",
                column: "SonrakiBakimTarihi");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipmanlar_KategoriId",
                table: "Ekipmanlar",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Ekipmanlar_Kod",
                table: "Ekipmanlar",
                column: "Kod",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ekipmanlar_LokasyonId",
                table: "Ekipmanlar",
                column: "LokasyonId");

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_Ad",
                table: "Kategoriler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_KullaniciAdi",
                table: "Kullanicilar",
                column: "KullaniciAdi",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RiskDegerlendirmeleri_EkipmanId_DegerlendirmeTarihi",
                table: "RiskDegerlendirmeleri",
                columns: new[] { "EkipmanId", "DegerlendirmeTarihi" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ArizaKayitlari");

            migrationBuilder.DropTable(
                name: "BakimKayitlari");

            migrationBuilder.DropTable(
                name: "RiskDegerlendirmeleri");

            migrationBuilder.DropTable(
                name: "BakimPlanlari");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Ekipmanlar");

            migrationBuilder.DropTable(
                name: "Kategoriler");

            migrationBuilder.DropTable(
                name: "Lokasyonlar");
        }
    }
}
