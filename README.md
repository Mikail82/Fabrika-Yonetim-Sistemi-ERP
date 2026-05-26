🏭 Akıllı Fabrika ERP & SQL Server Web Manager
An enterprise-level Factory Automation and Enterprise Resource Planning (ERP) system built with C# .NET 10.0 Razor Pages and SQL Server (EF Core). This repository includes core business management modules alongside an advanced, interactive Web-Based SQL Server Management Simulator (inspired by the AgroERP schema) allowing live query execution directly from the browser.
---
📌 Repository Description (GitHub için Kısa Açıklama)
TR: C# .NET Core Razor Pages ve SQL Server ile geliştirilmiş kurumsal Fabrika ERP sistemi ve canlı tarayıcı tabanlı SQL Server Yönetim Simülatörü.
<br>
EN: Enterprise Factory ERP system and live browser-based SQL Server Management Simulator built with C# .NET Core Razor Pages and Entity Framework Core.
🎯 Topics / Tags: `dotnet-core`, `razor-pages`, `sql-server`, `entity-framework-core`, `erp-system`, `database-management`, `web-sql-editor`, `ado-net`
---
🇹🇷 TÜRKÇE DOKÜMANTASYON
🚀 Proje Hakkında
Bu proje, modern bir üretim tesisinin hammadde deposundan finansal ciro ve kâr analizine kadar olan tüm süreçlerini uçtan uca dijitalleştiren kurumsal bir ERP yazılımıdır. Projenin asıl ayırt edici özelliği, bünyesinde barındırdığı Canlı SQL Server Editörü modülüdür. Bu modül sayesinde harici bir araca (SSMS gibi) ihtiyaç duymadan, tarayıcı üzerinden veritabanı tabloları, şemaları ve kayıt sayıları anlık incelenebilir; ham `SELECT`, `JOIN` ve `GROUP BY` sorguları gerçek zamanlı çalıştırılabilir.
✨ Temel Özellikler
📊 Kurumsal Dashboard: Gerçek zamanlı Toplam Ciro, Net Kâr, Satılan Ürün Adedi ve Kritik Stok Seviyesi hesaplamaları.
🗄️ Canlı SQL Editörü (SSMS Simülatörü): SQL Server veritabanına doğrudan ADO.NET köprüsü ile ham SQL sorguları gönderme ve dinamik tablo dökümü alma.
🏗️ İlişkisel Şema Görünümü: Veritabanındaki tüm tabloları, veri tiplerini, Primary Key (PK) ve Foreign Key (FK) bağımlılıklarını gösteren dinamik şema kartları.
📦 Malzeme & Depo Yönetimi: Kritik stok eşik kontrolü ve otomatik eksik tedarik birim uyarı sistemi.
🛒 Sipariş & Fatura Girişi: Müşteri ve ürünleri ilişkisel olarak birleştiren, kâr ve maliyetleri arka planda hesaplayan akıllı sipariş modülü.
👤 Personel & Yetki Simülasyonu: Müdür, Muhasebe ve Üretim departman yetkililerinin hiyerarşik gösterimi.
🛠️ Teknoloji Yığını
Framework: .NET 10.0 (ASP.NET Core Razor Pages)
ORM / Veri Erişimi: Entity Framework Core & ADO.NET (Dinamik sorgu ayrıştırma için)
Veritabanı: Microsoft SQL Server (LocalDB)
Arayüz: Bootstrap 5, HTML5, CSS3, JavaScript (AJAX / Fetch API)
📊 Veritabanı Şeması ve İlişkiler
Sistem, ilişkisel veritabanı kurallarına ve normalizasyon standartlarına tam uyumludur:
Musteriler (1) ── (💥) Siparisler (💥) ── (1) Urunler: Çoka çok (Many-to-Many) ilişki yapısı, kurumsal standartlara uygun olarak SiparisSatirlari ara tablosu (Bridge Table) ile çözülmüştür.
Malzemeler: Fabrika üretim bandının ihtiyaç duyduğu hammadde stoklarını tutar.
Kullanicilar: Sisteme erişim sağlayan personelleri ve rollerini (Genel Müdür, Mali İşler Müdürü vb.) içerir.
🔧 Kurulum ve Çalıştırma
Projeyi klonlayın:
    ```bash
    git clone https://github.com/kullanici-adi/AkilliFabrikaERP.git
    ```
Visual Studio'da `.sln` dosyasını açın.
`appsettings.json` dosyasındaki SQL Server bağlantı adresini (Connection String) kendi local yapınıza göre kontrol edin:
    ```json
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AkilliFabrikaKurumsal_DB;Trusted_Connection=True;MultipleActiveResultSets=true"
    ```
Package Manager Console penceresini açın ve veritabanını tüm hazır kurumsal verilerle (Seed Data) birlikte otomatik ayağa kaldırmak için şu komutu çalıştırın:
    ```text
    Update-Database
    ```
`F5` tuşuna basarak projeyi çalıştırın.
⌨️ Test Edilebilecek Örnek SQL Sorguları
SQL Editörü modülünde sunum sırasında hocaya gösterilebilecek örnek senaryolar:
Gelişmiş Ciro ve Sipariş Adedi Analizi (JOIN & GROUP BY):
    ```sql
    SELECT m.AdSoyad, COUNT(s.Id) AS SiparisAdedi, SUM(s.ToplamTutar) AS ToplamCiro
    FROM Musteriler m
    LEFT JOIN Siparisler s ON m.Id = s.MusteriId
    GROUP BY m.AdSoyad
    ORDER BY ToplamCiro DESC;
    ```
Ürün Bazlı Net Kâr Marjı Analizi:
    ```sql
    SELECT UrunKodu, UrunAdi, SatisFiyati, UretimMaliyeti, (SatisFiyati - UretimMaliyeti) AS NetKar
    FROM Urunler
    ORDER BY NetKar DESC;
    ```
---
🇺🇸 ENGLISH DOCUMENTATION
🚀 About the Project
This project is an enterprise-grade Factory Automation and Enterprise Resource Planning (ERP) software that digitizes industrial pipelines from raw materials tracking to financial profit-and-loss analytics. The crown jewel of the system is the integrated Live SQL Server Manager interface. Inspired by the AgroERP layout, it allows administrators and instructors to inspect database schemas, view live row counts, and execute raw `SELECT`, `INNER JOIN`, and `GROUP BY` statements directly from the web browser without opening external database management tools.
✨ Core Features
📊 Enterprise Dashboard: Real-time KPIs including Total Revenue (Ciro), Net Profit, Total Units Sold, and Critical Stock Alerts.
🗄️ Web-Based SQL Editor: Direct ADO.NET abstraction layer executing raw SQL strings directly against SQL Server and returning dynamic tabular results.
🏗️ Relational Schema Viewer: Interactive visual cards map out all database tables, columns, data types, and primary/foreign key bounds.
📦 Inventory Control: Automatic shortfall calculation based on a comparison between current quantity and critical threshold values.
🛒 Order & Billing Pipeline: Relational transactional input automatically evaluating production costs vs market sales values behind the scenes.
🛠️ Tech Stack
Framework: .NET 10.0 (ASP.NET Core Razor Pages)
Data Access Layer: Entity Framework Core & Raw ADO.NET (For asynchronous dynamic result set mapping)
Database Engine: Microsoft SQL Server (LocalDB)
UI Framework: Bootstrap 5, Plain HTML5, Advanced CSS3 Theme, JavaScript (Fetch API / AJAX)
🔧 Installation & Running
Clone this repository:
    ```bash
    git clone https://github.com/username/AkilliFabrikaERP.git
    ```
Open the `.sln` solution inside Microsoft Visual Studio.
3. Verify your connection string in `appsettings.json`:
    ```json
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=AkilliFabrikaKurumsal_DB;Trusted_Connection=True;MultipleActiveResultSets=true"
    ```
Open the Package Manager Console and apply migrations to automatically scaffold and seed the SQL Server instance:
    ```text
    Update-Database
    ```
Press `F5` to start the application server.
⌨️ Practical SQL Query Showcase
Complex SQL server structures to run inside the live simulator during presentations:
Revenue & Order Volume Aggregation:
    ```sql
    SELECT m.AdSoyad, COUNT(s.Id) AS OrderCount, SUM(s.ToplamTutar) AS TotalRevenue
    FROM Musteriler m
    LEFT JOIN Siparisler s ON m.Id = s.MusteriId
    GROUP BY m.AdSoyad
    ORDER BY TotalRevenue DESC;
    ```
