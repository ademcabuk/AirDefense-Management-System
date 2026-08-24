# 🎯 Taktiksel Hava Savunma Yönetim Sistemi (Tactical Air Defense System)

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![MS SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)

Bu proje, bir hava savunma kontrol merkezinin radar takip, tehdit analizi ve mühimmat yönetim süreçlerini simüle eden, C# Windows Forms ve MS SQL Server mimarisiyle geliştirilmiş profesyonel bir masaüstü yazılımıdır. 

Sistem, tespit edilen tehditlere karşı stok ve menzil kontrollerini yaparak en uygun önleyici füzeyi (Stored Procedure algoritmaları ile) otonom olarak seçer ve imha sekansını yönetir.

## 🚀 Temel Özellikler

- **Taktiksel Kullanıcı Arayüzü (UI):** Savunma sanayii standartlarına uygun, operatör göz yorgunluğunu minimize eden karanlık tema (Dark Taktiksel) ve özel tasarım ikonlar/butonlar.
- **Otonom Karar Mekanizması:** Radardan gelen hedef uzaklığı verisini işleyerek, envanterdeki füzeler arasından *menzili yeten*, *stoğu bulunan* ve *maliyeti en düşük olan* füzeyi SQL Stored Procedure (`EnUygunFuze`) ile otomatik olarak seçer.
- **Dinamik Mühimmat ve Radar Yönetimi:** Fırlatma (İmha) onayı verildiğinde radar kayıtları temizlenir ve mühimmat stoğu veritabanı üzerinden anlık/güvenli (Transaction mantığı) olarak düşülür.
- **Güvenli Veri Akışı:** DBNull kontrolleri, Exception Handling (Hata Yönetimi) ve Tip uyuşmazlığı (Type Mismatch) kalkanları ile çökmeye karşı dayanıklı (bulletproof) kod mimarisi.

## 🛠️ Kullanılan Teknolojiler ve Mimari

*   **Dil:** C# (Nesne Yönelimli Programlama - OOP)
*   **Arayüz:** Windows Forms (WinForms)
*   **Veritabanı:** Microsoft SQL Server
*   **Veri Erişimi:** ADO.NET (`SqlCommand`, `SqlDataReader`, `ExecuteScalar`)
*   **Veritabanı Programlama:** T-SQL, Stored Procedures

## ⚙️ Kurulum ve Çalıştırma

Projeyi kendi bilgisayarınızda derleyip çalıştırabilmek için aşağıdaki adımları izleyin:

1. Bu repoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/ademcabuk/AirDefense-Management-System.git
   ```
2. Proje dizininde bulunan `HavaSavunmaDB.sql` script dosyasını SQL Server Management Studio (SSMS) üzerinden çalıştırarak gerekli veritabanını, tabloları ve `EnUygunFuze` isimli yordamı (Stored Procedure) oluşturun.
3. Projeyi Visual Studio ile açın.
4. Kod içerisindeki `connectionString` (Bağlantı Cümlesi) değişkenini kendi SQL Server sunucu adınıza göre güncelleyin.
5. Projeyi derleyin (`F5`) ve giriş yapın.

## 👨‍💻 Geliştirici

**Adem Çabuk**  
Gümüşhane Üniversitesi Yazılım Mühendisliği Bölümü  

Bu sistem, savunma sanayii yazılımlarına olan yoğun ilgim ve geçmişteki Teknofest Hava Savunma Sistemleri (konsept ve raporlama) tecrübelerimin yazılım mimarisine dökülmüş bir yansıması olarak geliştirilmiştir.

🔗 https://github.com/ademcabuk
 🔗 https://linkedin.com/in/ademcbk


