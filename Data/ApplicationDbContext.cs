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

            // 1. SİSTEM KULLANICILARI (Müdür, Muhasebe, Üretim Şefi)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici { Id = 1, AdSoyad = "Admin Yönetici", Departman = "Yönetim", Rol = "Genel Müdür", Email = "admin@fabrika.com" },
                new Kullanici { Id = 2, AdSoyad = "Ayşe Muhasebe", Departman = "Muhasebe", Rol = "Mali İşler Müdürü", Email = "muhasebe@fabrika.com" },
                new Kullanici { Id = 3, AdSoyad = "Mehmet Üretim", Departman = "Üretim", Rol = "Fabrika Şefi", Email = "uretim@fabrika.com" }
            );

            // 2. MÜŞTERİLER
            modelBuilder.Entity<Musteri>().HasData(
                new Musteri { Id = 1, AdSoyad = "Anadolu Tarım Holding A.Ş.", Telefon = "0332 111 2233", KrediLimiti = 5000000 },
                new Musteri { Id = 2, AdSoyad = "Ege Ziraat Ekipmanları Ltd.", Telefon = "0232 444 5566", KrediLimiti = 2500000 },
                new Musteri { Id = 3, AdSoyad = "Çukurova Pamuk Üreticileri Koop.", Telefon = "0322 777 8899", KrediLimiti = 3500000 }
            );

            // 3. ÜRÜNLER (Maliyet ve Satış Fiyatları)
            modelBuilder.Entity<Urun>().HasData(
                new Urun { Id = 1, UrunKodu = "TRK-110", UrunAdi = "AgroMax 4WD Traktör (110HP)", SatisFiyati = 950000, UretimMaliyeti = 600000 },
                new Urun { Id = 2, UrunKodu = "BCD-280", UrunAdi = "HarvestKing Endüstriyel Biçerdöver", SatisFiyati = 2400000, UretimMaliyeti = 1500000 },
                new Urun { Id = 3, UrunKodu = "EKM-008", UrunAdi = "PrecisionSeed 8 Sıralı Ekim Makinesi", SatisFiyati = 450000, UretimMaliyeti = 280000 }
            );

            // 4. MALZEMELER
            modelBuilder.Entity<Malzeme>().HasData(
                new Malzeme { Id = 1, MalzemeAdi = "Ağır Sanayi Çelik Profil (80x80mm)", MevcutMiktar = 4500, KritikStokSeviyesi = 1000 },
                new Malzeme { Id = 2, MalzemeAdi = "Yüksek Basınçlı Hidrolik Silindir", MevcutMiktar = 12, KritikStokSeviyesi = 40 },
                new Malzeme { Id = 3, MalzemeAdi = "Turbo Dizel Motor (110HP)", MevcutMiktar = 4, KritikStokSeviyesi = 10 }
            );

            // 5. GEÇMİŞ SİPARİŞ KAYITLARI (Sabit Tarihli - Hatasız)
            modelBuilder.Entity<Siparis>().HasData(
                new Siparis { Id = 1, MusteriId = 1, SiparisTarihi = new DateTime(2026, 5, 10), ToplamTutar = 1900000 }, // 2 adet TRK-110 satışı
                new Siparis { Id = 2, MusteriId = 3, SiparisTarihi = new DateTime(2026, 5, 15), ToplamTutar = 450000 }   // 1 adet EKM-008 satışı
            );

            // 6. SİPARİŞ DETAY SATIRLARI
            modelBuilder.Entity<SiparisSatiri>().HasData(
                new SiparisSatiri { Id = 1, SiparisId = 1, UrunId = 1, Miktar = 2 },
                new SiparisSatiri { Id = 2, SiparisId = 2, UrunId = 3, Miktar = 1 }
            );
        }
    }
}