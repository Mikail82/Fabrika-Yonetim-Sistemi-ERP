using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AkilliFabrikaERP.Migrations
{
    /// <inheritdoc />
    public partial class SeedMediumDatabaseData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Kullanicilar",
                columns: new[] { "Id", "AdSoyad", "Departman", "Email", "Rol" },
                values: new object[,]
                {
                    { 4, "Fatma Planlama", "Üretim", "planlama@fabrika.com", "Üretim Planlama Mühendisi" },
                    { 5, "Ahmet Arge", "Ar-Ge", "arge@fabrika.com", "Tasarım Lideri" },
                    { 6, "Veli Depo", "Lojistik", "depo@fabrika.com", "Depo Sorumlusu" },
                    { 7, "Zeynep Satis", "Satış", "satis@fabrika.com", "Yurtiçi Satış Temsilcisi" },
                    { 8, "Mustafa Kalite", "Kalite", "kalite@fabrika.com", "Kalite Kontrol Şefi" }
                });

            migrationBuilder.InsertData(
                table: "Malzemeler",
                columns: new[] { "Id", "KritikStokSeviyesi", "MalzemeAdi", "MevcutMiktar" },
                values: new object[,]
                {
                    { 4, 5m, "Turbo Dizel Motor (150HP)", 8m },
                    { 5, 8m, "Turbo Dizel Motor (75HP)", 3m },
                    { 6, 4m, "Biçerdöver Hasat Tablası Ünitesi", 2m },
                    { 7, 20m, "Büyük Boy Kauçuk Traktör Lastiği (Arka)", 48m },
                    { 8, 20m, "Küçük Boy Kauçuk Traktör Lastiği (Ön)", 56m },
                    { 9, 30m, "Güç Aktarım Şaftı (P.T.O.)", 15m },
                    { 10, 50m, "Döküm Demir Pulluk Bıçağı", 120m },
                    { 11, 15m, "Hidrolik Pompa ve Valf Bloğu", 22m },
                    { 12, 200m, "Çelik Tel Örgülü Balya İpi", 850m },
                    { 13, 80m, "Karbon Çelik Disk Levhası (Diskaro için)", 140m },
                    { 14, 10m, "Alüminyum İlaçlama Borusu & Nozül Seti", 35m },
                    { 15, 8m, "Elektronik GPS Kontrol Ünitesi", 18m },
                    { 16, 30m, "Telemetri Sensör Kartı ve Verici Modülü", 65m },
                    { 17, 12m, "Dron Pervanesi ve Karbon Fiber Gövde Kiti", 9m },
                    { 18, 10m, "Yüksek Kapasiteli Lityum Batarya (Dron)", 7m },
                    { 19, 25m, "Sulama Selenoid Valfi (3 İnç)", 40m },
                    { 20, 500m, "Galvanizli Çelik Su Borusu (110mm)", 1200m },
                    { 21, 10m, "Elektrikli Şanzıman ve Motor Sürücü", 14m },
                    { 22, 100m, "Epoksi Astar ve Endüstriyel Metal Boyası (Mavi)", 450m },
                    { 23, 100m, "Epoksi Astar ve Endüstriyel Metal Boyası (Yeşil)", 380m },
                    { 24, 100m, "Epoksi Astar ve Endüstriyel Metal Boyası (Kırmızı)", 520m },
                    { 25, 15m, "Poliüretan Koltuk ve Direksiyon Seti", 32m }
                });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "AdSoyad", "KrediLimiti", "Telefon" },
                values: new object[,]
                {
                    { 4, "Marmara Birlik Zeytin Tarım Satış Koop.", 4000000m, "0224 222 3344" },
                    { 5, "Konya Şeker Fabrikaları T.A.Ş.", 10000000m, "0332 333 4455" },
                    { 6, "Trakya Birlik Yağlı Tohumlar Koop.", 6500000m, "0284 444 1122" },
                    { 7, "GAP Bölge Kalkınma Tarım Ltd.", 5500000m, "0414 555 6677" },
                    { 8, "Akdeniz Narenciye İhracat A.Ş.", 8000000m, "0324 666 7788" },
                    { 9, "Doğu Anadolu Hayvancılık Entegre Tesisi", 3000000m, "0442 777 8899" },
                    { 10, "Karadeniz Çay ve Fındık Üreticileri San.", 4500000m, "0462 888 9900" }
                });

            migrationBuilder.InsertData(
                table: "Siparisler",
                columns: new[] { "Id", "MusteriId", "SiparisTarihi", "ToplamTutar" },
                values: new object[,]
                {
                    { 3, 2, new DateTime(2026, 5, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 2030000m },
                    { 11, 1, new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 2800000m }
                });

            migrationBuilder.InsertData(
                table: "UretimEmirleri",
                columns: new[] { "Id", "Durum", "SiparisId", "UrunId" },
                values: new object[,]
                {
                    { 1, "Bitti", 1, 1 },
                    { 2, "Bitti", 2, 3 }
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "SatisFiyati", "UretimMaliyeti", "UrunAdi", "UrunKodu" },
                values: new object[,]
                {
                    { 4, 800000m, 500000m, "AgroMax 4WD Traktör (90HP)", "TRK-090" },
                    { 5, 1600000m, 1000000m, "PowerPull Ağır Hizmet Traktörü (150HP)", "TRK-150" },
                    { 6, 650000m, 400000m, "GardenLine Bahçe Traktörü (75HP)", "TRK-075" },
                    { 7, 450000m, 280000m, "MiniCrop Kompakt Traktör (55HP)", "TRK-055" },
                    { 8, 120000m, 70000m, "Kabinli AgroMax Traktör Kabini", "KBN-040" },
                    { 9, 1800000m, 1150000m, "CropMaster Kompakt Biçerdöver", "BCD-220" },
                    { 10, 550000m, 350000m, "Silaj Hasat Makinesi", "HST-010" },
                    { 11, 2800000m, 1850000m, "Pamuk Toplama Makinesi", "HST-020" },
                    { 12, 480000m, 300000m, "Patates Sökme Makinesi", "HST-030" },
                    { 13, 250000m, 150000m, "PrecisionSeed 4 Sıralı Ekim Makinesi", "EKM-004" },
                    { 14, 680000m, 420000m, "HydroSeeder 12 Sıralı Pnömatik Ekim Makinesi", "EKM-012" },
                    { 15, 180000m, 110000m, "Fide Dikim Makinesi (2 Sıralı)", "DKM-002" },
                    { 16, 120000m, 75000m, "5 Kulaklı Döner Kulaklı Pulluk", "PLT-005" },
                    { 17, 90000m, 55000m, "4 Kulaklı Yaylı Pulluk", "PLT-004" },
                    { 18, 160000m, 100000m, "Diskaro (Ağır Tip 24 Diskli)", "DRG-003" },
                    { 19, 80000m, 48000m, "Kültivatör (Kazer - 9 Ayaklı)", "KLT-009" },
                    { 20, 110000m, 68000m, "Toprak Frezesi (Rotovatör)", "TRL-002" },
                    { 21, 70000m, 40000m, "Asılır Tip İlaçlama Makinesi (600L)", "ILC-600" },
                    { 22, 140000m, 85000m, "Çekilir Tip İlaçlama Makinesi (1000L)", "ILC-1000" },
                    { 23, 50000m, 28000m, "Diskli Gübre Serpme Makinesi (500L)", "GBR-500" },
                    { 24, 95000m, 58000m, "Çift Diskli Gübre Serpme (1000L)", "GBR-1000" },
                    { 25, 380000m, 240000m, "Rulo Balya Makinesi", "BLY-002" },
                    { 26, 290000m, 180000m, "Prizmatik Kare Balya Makinesi", "BLY-001" },
                    { 27, 220000m, 135000m, "Yem Karma ve Dağıtma Makinesi (5 m3)", "YMK-005" },
                    { 28, 390000m, 245000m, "Yem Karma ve Dağıtma Makinesi (10 m3)", "YMK-010" },
                    { 29, 950000m, 55000m, "Tek Dingilli Tarım Römorku (5 Ton)", "RMR-005" },
                    { 30, 180000m, 110000m, "Çift Dingilli Tarım Römorku (10 Ton)", "RMR-010" },
                    { 31, 290000m, 180000m, "Damperli Ağır Hizmet Römorku (15 Ton)", "RMR-015" },
                    { 32, 75000m, 45000m, "Traktör Ön Yükleyici Ataşmanı", "YKL-001" },
                    { 33, 620000m, 380000m, "AgroDrone İlaçlama Dronu (50L)", "DRB-050" },
                    { 34, 320000m, 195000m, "Akıllı Yağmurlama Sulama Sistemi", "SLM-010" },
                    { 35, 45000m, 25000m, "Kablosuz Toprak Analiz Sensör Kiti", "SNS-005" },
                    { 36, 150000m, 10000m, "Akıllı Çiftlik Yönetim Yazılımı Lisansı", "YZL-ERP" }
                });

            migrationBuilder.InsertData(
                table: "SiparisSatirlari",
                columns: new[] { "Id", "Miktar", "SiparisId", "UrunId" },
                values: new object[,]
                {
                    { 3, 1, 3, 9 },
                    { 4, 2, 3, 17 },
                    { 5, 1, 3, 23 },
                    { 22, 1, 11, 11 }
                });

            migrationBuilder.InsertData(
                table: "Siparisler",
                columns: new[] { "Id", "MusteriId", "SiparisTarihi", "ToplamTutar" },
                values: new object[,]
                {
                    { 4, 5, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 6160000m },
                    { 5, 6, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), 2780000m },
                    { 6, 4, new DateTime(2026, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 1440000m },
                    { 7, 8, new DateTime(2026, 5, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), 800000m },
                    { 8, 7, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2230000m },
                    { 9, 9, new DateTime(2026, 6, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 680000m },
                    { 10, 10, new DateTime(2026, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 1240000m }
                });

            migrationBuilder.InsertData(
                table: "UretimEmirleri",
                columns: new[] { "Id", "Durum", "SiparisId", "UrunId" },
                values: new object[,]
                {
                    { 3, "Bitti", 3, 9 },
                    { 4, "Üretimde", 3, 17 },
                    { 13, "Üretimde", 11, 11 }
                });

            migrationBuilder.InsertData(
                table: "SiparisSatirlari",
                columns: new[] { "Id", "Miktar", "SiparisId", "UrunId" },
                values: new object[,]
                {
                    { 6, 3, 4, 5 },
                    { 7, 2, 4, 14 },
                    { 8, 1, 5, 2 },
                    { 9, 1, 5, 25 },
                    { 10, 2, 6, 6 },
                    { 11, 2, 6, 21 },
                    { 12, 1, 7, 33 },
                    { 13, 4, 7, 35 },
                    { 14, 2, 8, 4 },
                    { 15, 1, 8, 3 },
                    { 16, 1, 8, 30 },
                    { 17, 1, 9, 28 },
                    { 18, 1, 9, 26 },
                    { 19, 2, 10, 7 },
                    { 20, 2, 10, 29 },
                    { 21, 1, 10, 36 }
                });

            migrationBuilder.InsertData(
                table: "UretimEmirleri",
                columns: new[] { "Id", "Durum", "SiparisId", "UrunId" },
                values: new object[,]
                {
                    { 5, "Planlandı", 4, 5 },
                    { 6, "Planlandı", 4, 14 },
                    { 7, "Bitti", 5, 2 },
                    { 8, "Üretimde", 6, 6 },
                    { 9, "Bitti", 7, 33 },
                    { 10, "Planlandı", 8, 4 },
                    { 11, "Bitti", 9, 28 },
                    { 12, "Bitti", 10, 7 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Kullanicilar",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Malzemeler",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "SiparisSatirlari",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "UretimEmirleri",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Siparisler",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Urunler",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
