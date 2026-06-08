using AkilliFabrikaERP.Models;
using Microsoft.EntityFrameworkCore;
using System;

namespace AkilliFabrikaERP.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Urun> Urunler { get; set; }
        public DbSet<Siparis> Siparisler { get; set; }
        public DbSet<SiparisSatiri> SiparisSatirlari { get; set; }
        public DbSet<UretimEmri> UretimEmirleri { get; set; }
        public DbSet<Malzeme> Malzemeler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. SİSTEM KULLANICILARI (Müdür, Muhasebe, Üretim Şefi, Planlama, Ar-Ge, Depo, Satış, Kalite Kontrol)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici { Id = 1, AdSoyad = "Admin Yönetici", Departman = "Yönetim", Rol = "Genel Müdür", Email = "admin@fabrika.com" },
                new Kullanici { Id = 2, AdSoyad = "Ayşe Muhasebe", Departman = "Muhasebe", Rol = "Mali İşler Müdürü", Email = "muhasebe@fabrika.com" },
                new Kullanici { Id = 3, AdSoyad = "Mehmet Üretim", Departman = "Üretim", Rol = "Fabrika Şefi", Email = "uretim@fabrika.com" },
                new Kullanici { Id = 4, AdSoyad = "Fatma Planlama", Departman = "Üretim", Rol = "Üretim Planlama Mühendisi", Email = "planlama@fabrika.com" },
                new Kullanici { Id = 5, AdSoyad = "Ahmet Arge", Departman = "Ar-Ge", Rol = "Tasarım Lideri", Email = "arge@fabrika.com" },
                new Kullanici { Id = 6, AdSoyad = "Veli Depo", Departman = "Lojistik", Rol = "Depo Sorumlusu", Email = "depo@fabrika.com" },
                new Kullanici { Id = 7, AdSoyad = "Zeynep Satis", Departman = "Satış", Rol = "Yurtiçi Satış Temsilcisi", Email = "satis@fabrika.com" },
                new Kullanici { Id = 8, AdSoyad = "Mustafa Kalite", Departman = "Kalite", Rol = "Kalite Kontrol Şefi", Email = "kalite@fabrika.com" }
            );

            // 2. MÜŞTERİLER (Türkiye genelindeki büyük üreticiler ve kooperatifler)
            modelBuilder.Entity<Musteri>().HasData(
                new Musteri { Id = 1, AdSoyad = "Anadolu Tarım Holding A.Ş.", Telefon = "0332 111 2233", KrediLimiti = 5000000 },
                new Musteri { Id = 2, AdSoyad = "Ege Ziraat Ekipmanları Ltd.", Telefon = "0232 444 5566", KrediLimiti = 2500000 },
                new Musteri { Id = 3, AdSoyad = "Çukurova Pamuk Üreticileri Koop.", Telefon = "0322 777 8899", KrediLimiti = 3500000 },
                new Musteri { Id = 4, AdSoyad = "Marmara Birlik Zeytin Tarım Satış Koop.", Telefon = "0224 222 3344", KrediLimiti = 4000000 },
                new Musteri { Id = 5, AdSoyad = "Konya Şeker Fabrikaları T.A.Ş.", Telefon = "0332 333 4455", KrediLimiti = 10000000 },
                new Musteri { Id = 6, AdSoyad = "Trakya Birlik Yağlı Tohumlar Koop.", Telefon = "0284 444 1122", KrediLimiti = 6500000 },
                new Musteri { Id = 7, AdSoyad = "GAP Bölge Kalkınma Tarım Ltd.", Telefon = "0414 555 6677", KrediLimiti = 5500000 },
                new Musteri { Id = 8, AdSoyad = "Akdeniz Narenciye İhracat A.Ş.", Telefon = "0324 666 7788", KrediLimiti = 8000000 },
                new Musteri { Id = 9, AdSoyad = "Doğu Anadolu Hayvancılık Entegre Tesisi", Telefon = "0442 777 8899", KrediLimiti = 3000000 },
                new Musteri { Id = 10, AdSoyad = "Karadeniz Çay ve Fındık Üreticileri San.", Telefon = "0462 888 9900", KrediLimiti = 4500000 }
            );

            // 3. ÜRÜNLER (36 Adet Traktör, Biçerdöver, Ekim, Pulluk, Balya, İlaçlama vb.)
            modelBuilder.Entity<Urun>().HasData(
                new Urun { Id = 1, UrunKodu = "TRK-110", UrunAdi = "AgroMax 4WD Traktör (110HP)", SatisFiyati = 950000, UretimMaliyeti = 600000 },
                new Urun { Id = 2, UrunKodu = "BCD-280", UrunAdi = "HarvestKing Endüstriyel Biçerdöver", SatisFiyati = 2400000, UretimMaliyeti = 1500000 },
                new Urun { Id = 3, UrunKodu = "EKM-008", UrunAdi = "PrecisionSeed 8 Sıralı Ekim Makinesi", SatisFiyati = 450000, UretimMaliyeti = 280000 },
                new Urun { Id = 4, UrunKodu = "TRK-090", UrunAdi = "AgroMax 4WD Traktör (90HP)", SatisFiyati = 800000, UretimMaliyeti = 500000 },
                new Urun { Id = 5, UrunKodu = "TRK-150", UrunAdi = "PowerPull Ağır Hizmet Traktörü (150HP)", SatisFiyati = 1600000, UretimMaliyeti = 1000000 },
                new Urun { Id = 6, UrunKodu = "TRK-075", UrunAdi = "GardenLine Bahçe Traktörü (75HP)", SatisFiyati = 650000, UretimMaliyeti = 400000 },
                new Urun { Id = 7, UrunKodu = "TRK-055", UrunAdi = "MiniCrop Kompakt Traktör (55HP)", SatisFiyati = 450000, UretimMaliyeti = 280000 },
                new Urun { Id = 8, UrunKodu = "KBN-040", UrunAdi = "Kabinli AgroMax Traktör Kabini", SatisFiyati = 120000, UretimMaliyeti = 70000 },
                new Urun { Id = 9, UrunKodu = "BCD-220", UrunAdi = "CropMaster Kompakt Biçerdöver", SatisFiyati = 1800000, UretimMaliyeti = 1150000 },
                new Urun { Id = 10, UrunKodu = "HST-010", UrunAdi = "Silaj Hasat Makinesi", SatisFiyati = 550000, UretimMaliyeti = 350000 },
                new Urun { Id = 11, UrunKodu = "HST-020", UrunAdi = "Pamuk Toplama Makinesi", SatisFiyati = 2800000, UretimMaliyeti = 1850000 },
                new Urun { Id = 12, UrunKodu = "HST-030", UrunAdi = "Patates Sökme Makinesi", SatisFiyati = 480000, UretimMaliyeti = 300000 },
                new Urun { Id = 13, UrunKodu = "EKM-004", UrunAdi = "PrecisionSeed 4 Sıralı Ekim Makinesi", SatisFiyati = 250000, UretimMaliyeti = 150000 },
                new Urun { Id = 14, UrunKodu = "EKM-012", UrunAdi = "HydroSeeder 12 Sıralı Pnömatik Ekim Makinesi", SatisFiyati = 680000, UretimMaliyeti = 420000 },
                new Urun { Id = 15, UrunKodu = "DKM-002", UrunAdi = "Fide Dikim Makinesi (2 Sıralı)", SatisFiyati = 180000, UretimMaliyeti = 110000 },
                new Urun { Id = 16, UrunKodu = "PLT-005", UrunAdi = "5 Kulaklı Döner Kulaklı Pulluk", SatisFiyati = 120000, UretimMaliyeti = 75000 },
                new Urun { Id = 17, UrunKodu = "PLT-004", UrunAdi = "4 Kulaklı Yaylı Pulluk", SatisFiyati = 90000, UretimMaliyeti = 55000 },
                new Urun { Id = 18, UrunKodu = "DRG-003", UrunAdi = "Diskaro (Ağır Tip 24 Diskli)", SatisFiyati = 160000, UretimMaliyeti = 100000 },
                new Urun { Id = 19, UrunKodu = "KLT-009", UrunAdi = "Kültivatör (Kazer - 9 Ayaklı)", SatisFiyati = 80000, UretimMaliyeti = 48000 },
                new Urun { Id = 20, UrunKodu = "TRL-002", UrunAdi = "Toprak Frezesi (Rotovatör)", SatisFiyati = 110000, UretimMaliyeti = 68000 },
                new Urun { Id = 21, UrunKodu = "ILC-600", UrunAdi = "Asılır Tip İlaçlama Makinesi (600L)", SatisFiyati = 70000, UretimMaliyeti = 40000 },
                new Urun { Id = 22, UrunKodu = "ILC-1000", UrunAdi = "Çekilir Tip İlaçlama Makinesi (1000L)", SatisFiyati = 140000, UretimMaliyeti = 85000 },
                new Urun { Id = 23, UrunKodu = "GBR-500", UrunAdi = "Diskli Gübre Serpme Makinesi (500L)", SatisFiyati = 50000, UretimMaliyeti = 28000 },
                new Urun { Id = 24, UrunKodu = "GBR-1000", UrunAdi = "Çift Diskli Gübre Serpme (1000L)", SatisFiyati = 95000, UretimMaliyeti = 58000 },
                new Urun { Id = 25, UrunKodu = "BLY-002", UrunAdi = "Rulo Balya Makinesi", SatisFiyati = 380000, UretimMaliyeti = 240000 },
                new Urun { Id = 26, UrunKodu = "BLY-001", UrunAdi = "Prizmatik Kare Balya Makinesi", SatisFiyati = 290000, UretimMaliyeti = 180000 },
                new Urun { Id = 27, UrunKodu = "YMK-005", UrunAdi = "Yem Karma ve Dağıtma Makinesi (5 m3)", SatisFiyati = 220000, UretimMaliyeti = 135000 },
                new Urun { Id = 28, UrunKodu = "YMK-010", UrunAdi = "Yem Karma ve Dağıtma Makinesi (10 m3)", SatisFiyati = 390000, UretimMaliyeti = 245000 },
                new Urun { Id = 29, UrunKodu = "RMR-005", UrunAdi = "Tek Dingilli Tarım Römorku (5 Ton)", SatisFiyati = 950000, UretimMaliyeti = 55000 },
                new Urun { Id = 30, UrunKodu = "RMR-010", UrunAdi = "Çift Dingilli Tarım Römorku (10 Ton)", SatisFiyati = 180000, UretimMaliyeti = 110000 },
                new Urun { Id = 31, UrunKodu = "RMR-015", UrunAdi = "Damperli Ağır Hizmet Römorku (15 Ton)", SatisFiyati = 290000, UretimMaliyeti = 180000 },
                new Urun { Id = 32, UrunKodu = "YKL-001", UrunAdi = "Traktör Ön Yükleyici Ataşmanı", SatisFiyati = 75000, UretimMaliyeti = 45000 },
                new Urun { Id = 33, UrunKodu = "DRB-050", UrunAdi = "AgroDrone İlaçlama Dronu (50L)", SatisFiyati = 620000, UretimMaliyeti = 380000 },
                new Urun { Id = 34, UrunKodu = "SLM-010", UrunAdi = "Akıllı Yağmurlama Sulama Sistemi", SatisFiyati = 320000, UretimMaliyeti = 195000 },
                new Urun { Id = 35, UrunKodu = "SNS-005", UrunAdi = "Kablosuz Toprak Analiz Sensör Kiti", SatisFiyati = 45000, UretimMaliyeti = 25000 },
                new Urun { Id = 36, UrunKodu = "YZL-ERP", UrunAdi = "Akıllı Çiftlik Yönetim Yazılımı Lisansı", SatisFiyati = 150000, UretimMaliyeti = 10000 }
            );

            // 4. MALZEMELER (25 Adet Üretim Parçası ve Stok Durumu)
            modelBuilder.Entity<Malzeme>().HasData(
                new Malzeme { Id = 1, MalzemeAdi = "Ağır Sanayi Çelik Profil (80x80mm)", MevcutMiktar = 4500, KritikStokSeviyesi = 1000 },
                new Malzeme { Id = 2, MalzemeAdi = "Yüksek Basınçlı Hidrolik Silindir", MevcutMiktar = 12, KritikStokSeviyesi = 40 },
                new Malzeme { Id = 3, MalzemeAdi = "Turbo Dizel Motor (110HP)", MevcutMiktar = 4, KritikStokSeviyesi = 10 },
                new Malzeme { Id = 4, MalzemeAdi = "Turbo Dizel Motor (150HP)", MevcutMiktar = 8, KritikStokSeviyesi = 5 },
                new Malzeme { Id = 5, MalzemeAdi = "Turbo Dizel Motor (75HP)", MevcutMiktar = 3, KritikStokSeviyesi = 8 },
                new Malzeme { Id = 6, MalzemeAdi = "Biçerdöver Hasat Tablası Ünitesi", MevcutMiktar = 2, KritikStokSeviyesi = 4 },
                new Malzeme { Id = 7, MalzemeAdi = "Büyük Boy Kauçuk Traktör Lastiği (Arka)", MevcutMiktar = 48, KritikStokSeviyesi = 20 },
                new Malzeme { Id = 8, MalzemeAdi = "Küçük Boy Kauçuk Traktör Lastiği (Ön)", MevcutMiktar = 56, KritikStokSeviyesi = 20 },
                new Malzeme { Id = 9, MalzemeAdi = "Güç Aktarım Şaftı (P.T.O.)", MevcutMiktar = 15, KritikStokSeviyesi = 30 },
                new Malzeme { Id = 10, MalzemeAdi = "Döküm Demir Pulluk Bıçağı", MevcutMiktar = 120, KritikStokSeviyesi = 50 },
                new Malzeme { Id = 11, MalzemeAdi = "Hidrolik Pompa ve Valf Bloğu", MevcutMiktar = 22, KritikStokSeviyesi = 15 },
                new Malzeme { Id = 12, MalzemeAdi = "Çelik Tel Örgülü Balya İpi", MevcutMiktar = 850, KritikStokSeviyesi = 200 },
                new Malzeme { Id = 13, MalzemeAdi = "Karbon Çelik Disk Levhası (Diskaro için)", MevcutMiktar = 140, KritikStokSeviyesi = 80 },
                new Malzeme { Id = 14, MalzemeAdi = "Alüminyum İlaçlama Borusu & Nozül Seti", MevcutMiktar = 35, KritikStokSeviyesi = 10 },
                new Malzeme { Id = 15, MalzemeAdi = "Elektronik GPS Kontrol Ünitesi", MevcutMiktar = 18, KritikStokSeviyesi = 8 },
                new Malzeme { Id = 16, MalzemeAdi = "Telemetri Sensör Kartı ve Verici Modülü", MevcutMiktar = 65, KritikStokSeviyesi = 30 },
                new Malzeme { Id = 17, MalzemeAdi = "Dron Pervanesi ve Karbon Fiber Gövde Kiti", MevcutMiktar = 9, KritikStokSeviyesi = 12 },
                new Malzeme { Id = 18, MalzemeAdi = "Yüksek Kapasiteli Lityum Batarya (Dron)", MevcutMiktar = 7, KritikStokSeviyesi = 10 },
                new Malzeme { Id = 19, MalzemeAdi = "Sulama Selenoid Valfi (3 İnç)", MevcutMiktar = 40, KritikStokSeviyesi = 25 },
                new Malzeme { Id = 20, MalzemeAdi = "Galvanizli Çelik Su Borusu (110mm)", MevcutMiktar = 1200, KritikStokSeviyesi = 500 },
                new Malzeme { Id = 21, MalzemeAdi = "Elektrikli Şanzıman ve Motor Sürücü", MevcutMiktar = 14, KritikStokSeviyesi = 10 },
                new Malzeme { Id = 22, MalzemeAdi = "Epoksi Astar ve Endüstriyel Metal Boyası (Mavi)", MevcutMiktar = 450, KritikStokSeviyesi = 100 },
                new Malzeme { Id = 23, MalzemeAdi = "Epoksi Astar ve Endüstriyel Metal Boyası (Yeşil)", MevcutMiktar = 380, KritikStokSeviyesi = 100 },
                new Malzeme { Id = 24, MalzemeAdi = "Epoksi Astar ve Endüstriyel Metal Boyası (Kırmızı)", MevcutMiktar = 520, KritikStokSeviyesi = 100 },
                new Malzeme { Id = 25, MalzemeAdi = "Poliüretan Koltuk ve Direksiyon Seti", MevcutMiktar = 32, KritikStokSeviyesi = 15 }
            );

            // 5. SİPARİŞ KAYITLARI (Farklı tarih aralıklarında alınmış zengin sipariş geçmişi)
            modelBuilder.Entity<Siparis>().HasData(
                new Siparis { Id = 1, MusteriId = 1, SiparisTarihi = new DateTime(2026, 5, 10), ToplamTutar = 1900000 }, 
                new Siparis { Id = 2, MusteriId = 3, SiparisTarihi = new DateTime(2026, 5, 15), ToplamTutar = 450000 },   
                new Siparis { Id = 3, MusteriId = 2, SiparisTarihi = new DateTime(2026, 5, 18), ToplamTutar = 2030000 },   
                new Siparis { Id = 4, MusteriId = 5, SiparisTarihi = new DateTime(2026, 5, 20), ToplamTutar = 6160000 },   
                new Siparis { Id = 5, MusteriId = 6, SiparisTarihi = new DateTime(2026, 5, 22), ToplamTutar = 2780000 },   
                new Siparis { Id = 6, MusteriId = 4, SiparisTarihi = new DateTime(2026, 5, 25), ToplamTutar = 1440000 },   
                new Siparis { Id = 7, MusteriId = 8, SiparisTarihi = new DateTime(2026, 5, 28), ToplamTutar = 800000 },    
                new Siparis { Id = 8, MusteriId = 7, SiparisTarihi = new DateTime(2026, 6, 01), ToplamTutar = 2230000 },   
                new Siparis { Id = 9, MusteriId = 9, SiparisTarihi = new DateTime(2026, 6, 03), ToplamTutar = 680000 },    
                new Siparis { Id = 10, MusteriId = 10, SiparisTarihi = new DateTime(2026, 6, 05), ToplamTutar = 1240000 }, 
                new Siparis { Id = 11, MusteriId = 1, SiparisTarihi = new DateTime(2026, 6, 07), ToplamTutar = 2800000 }   
            );

            // 6. SİPARİŞ SATIRLARI (Hangi siparişin hangi ürünleri içerdiği detayları)
            modelBuilder.Entity<SiparisSatiri>().HasData(
                new SiparisSatiri { Id = 1, SiparisId = 1, UrunId = 1, Miktar = 2 },
                new SiparisSatiri { Id = 2, SiparisId = 2, UrunId = 3, Miktar = 1 },
                new SiparisSatiri { Id = 3, SiparisId = 3, UrunId = 9, Miktar = 1 },
                new SiparisSatiri { Id = 4, SiparisId = 3, UrunId = 17, Miktar = 2 },
                new SiparisSatiri { Id = 5, SiparisId = 3, UrunId = 23, Miktar = 1 },
                new SiparisSatiri { Id = 6, SiparisId = 4, UrunId = 5, Miktar = 3 },
                new SiparisSatiri { Id = 7, SiparisId = 4, UrunId = 14, Miktar = 2 },
                new SiparisSatiri { Id = 8, SiparisId = 5, UrunId = 2, Miktar = 1 },
                new SiparisSatiri { Id = 9, SiparisId = 5, UrunId = 25, Miktar = 1 },
                new SiparisSatiri { Id = 10, SiparisId = 6, UrunId = 6, Miktar = 2 },
                new SiparisSatiri { Id = 11, SiparisId = 6, UrunId = 21, Miktar = 2 },
                new SiparisSatiri { Id = 12, SiparisId = 7, UrunId = 33, Miktar = 1 },
                new SiparisSatiri { Id = 13, SiparisId = 7, UrunId = 35, Miktar = 4 },
                new SiparisSatiri { Id = 14, SiparisId = 8, UrunId = 4, Miktar = 2 },
                new SiparisSatiri { Id = 15, SiparisId = 8, UrunId = 3, Miktar = 1 },
                new SiparisSatiri { Id = 16, SiparisId = 8, UrunId = 30, Miktar = 1 },
                new SiparisSatiri { Id = 17, SiparisId = 9, UrunId = 28, Miktar = 1 },
                new SiparisSatiri { Id = 18, SiparisId = 9, UrunId = 26, Miktar = 1 },
                new SiparisSatiri { Id = 19, SiparisId = 10, UrunId = 7, Miktar = 2 },
                new SiparisSatiri { Id = 20, SiparisId = 10, UrunId = 29, Miktar = 2 },
                new SiparisSatiri { Id = 21, SiparisId = 10, UrunId = 36, Miktar = 1 },
                new SiparisSatiri { Id = 22, SiparisId = 11, UrunId = 11, Miktar = 1 }
            );

            // 7. ÜRETİM EMRİ SEED DATA
            modelBuilder.Entity<UretimEmri>().HasData(
                new UretimEmri { Id = 1, SiparisId = 1, UrunId = 1, Durum = "Bitti" },
                new UretimEmri { Id = 2, SiparisId = 2, UrunId = 3, Durum = "Bitti" },
                new UretimEmri { Id = 3, SiparisId = 3, UrunId = 9, Durum = "Bitti" },
                new UretimEmri { Id = 4, SiparisId = 3, UrunId = 17, Durum = "Üretimde" },
                new UretimEmri { Id = 5, SiparisId = 4, UrunId = 5, Durum = "Planlandı" },
                new UretimEmri { Id = 6, SiparisId = 4, UrunId = 14, Durum = "Planlandı" },
                new UretimEmri { Id = 7, SiparisId = 5, UrunId = 2, Durum = "Bitti" },
                new UretimEmri { Id = 8, SiparisId = 6, UrunId = 6, Durum = "Üretimde" },
                new UretimEmri { Id = 9, SiparisId = 7, UrunId = 33, Durum = "Bitti" },
                new UretimEmri { Id = 10, SiparisId = 8, UrunId = 4, Durum = "Planlandı" },
                new UretimEmri { Id = 11, SiparisId = 9, UrunId = 28, Durum = "Bitti" },
                new UretimEmri { Id = 12, SiparisId = 10, UrunId = 7, Durum = "Bitti" },
                new UretimEmri { Id = 13, SiparisId = 11, UrunId = 11, Durum = "Üretimde" }
            );
        }
    }
}