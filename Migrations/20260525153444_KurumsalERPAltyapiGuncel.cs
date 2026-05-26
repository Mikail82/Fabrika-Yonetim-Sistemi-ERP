using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliFabrikaERP.Migrations
{
    /// <inheritdoc />
    public partial class KurumsalERPAltyapiGuncel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Departman = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Malzemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MalzemeAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MevcutMiktar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    KritikStokSeviyesi = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Malzemeler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    KrediLimiti = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunKodu = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UrunAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UretimMaliyeti = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    SiparisTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToplamTutar = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Siparisler_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiparisSatirlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    Miktar = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisSatirlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiparisSatirlari_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiparisSatirlari_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UretimEmirleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UretimEmirleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UretimEmirleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UretimEmirleri_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Departman", "Email", "Rol" },
                values: new object[,]
                {
                    { 1, "Admin Yönetici", "Yönetim", "admin@fabrika.com", "Genel Müdür" },
                    { 2, "Ayşe Muhasebe", "Muhasebe", "muhasebe@fabrika.com", "Mali İşler Müdürü" },
                    { 3, "Mehmet Üretim", "Üretim", "uretim@fabrika.com", "Fabrika Şefi" }
                });

            migrationBuilder.InsertData(
                table: "Malzemeler",
                columns: new[] { "Id", "KritikStokSeviyesi", "MalzemeAdi", "MevcutMiktar" },
                values: new object[,]
                {
                    { 1, 1000m, "Ağır Sanayi Çelik Profil (80x80mm)", 4500m },
                    { 2, 40m, "Yüksek Basınçlı Hidrolik Silindir", 12m },
                    { 3, 10m, "Turbo Dizel Motor (110HP)", 4m }
                });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "AdSoyad", "KrediLimiti", "Telefon" },
                values: new object[,]
                {
                    { 1, "Anadolu Tarım Holding A.Ş.", 5000000m, "0332 111 2233" },
                    { 2, "Ege Ziraat Ekipmanları Ltd.", 2500000m, "0232 444 5566" },
                    { 3, "Çukurova Pamuk Üreticileri Koop.", 3500000m, "0322 777 8899" }
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "SatisFiyati", "UretimMaliyeti", "UrunAdi", "UrunKodu" },
                values: new object[,]
                {
                    { 1, 950000m, 600000m, "AgroMax 4WD Traktör (110HP)", "TRK-110" },
                    { 2, 2400000m, 1500000m, "HarvestKing Endüstriyel Biçerdöver", "BCD-280" },
                    { 3, 450000m, 280000m, "PrecisionSeed 8 Sıralı Ekim Makinesi", "EKM-008" }
                });

            migrationBuilder.InsertData(
                table: "Siparisler",
                columns: new[] { "Id", "MusteriId", "SiparisTarihi", "ToplamTutar" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1900000m },
                    { 2, 3, new DateTime(2026, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 450000m }
                });

            migrationBuilder.InsertData(
                table: "SiparisSatirlari",
                columns: new[] { "Id", "Miktar", "SiparisId", "UrunId" },
                values: new object[,]
                {
                    { 1, 2, 1, 1 },
                    { 2, 1, 2, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_MusteriId",
                table: "Siparisler",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisSatirlari_SiparisId",
                table: "SiparisSatirlari",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisSatirlari_UrunId",
                table: "SiparisSatirlari",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_UretimEmirleri_SiparisId",
                table: "UretimEmirleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_UretimEmirleri_UrunId",
                table: "UretimEmirleri",
                column: "UrunId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Malzemeler");

            migrationBuilder.DropTable(
                name: "SiparisSatirlari");

            migrationBuilder.DropTable(
                name: "UretimEmirleri");

            migrationBuilder.DropTable(
                name: "Siparisler");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Musteriler");
        }
    }
}
