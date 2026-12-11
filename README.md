# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası:** B241200071
- **Adı Soyadı:** Şeymanur Aras
- **GitHub Bağlantısı:**[https://github.com/arasseymanur1/VeterinerKlinikSistemi]

---

## 1. Proje Tanıtımı
Bu proje, ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen bir **Veteriner Kliniği Randevu ve Hasta Takip Sistemi**dir. Sistem; veteriner kliniklerinin sunduğu hizmetleri, veteriner hekimlerin uzmanlık alanları ve müsaitlik saatlerini, hayvan sahiplerinin evcil hayvan ve aşı kayıtlarını, çakışma kontrollü randevu oluşturma ve onay süreçlerini yönetir. Uygulama ayrıca **Model Context Protocol (MCP)** sunucusu aracılığıyla yapay zekâ asistanlarının sistem verilerine erişmesini ve randevu oluşturmasını sağlar.

## 2. Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10 LTS), C#
- **Veritabanı & ORM:** SQL Server / SQLite, Entity Framework Core (Code First), LINQ
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Admin, Veteriner, Üye rolleri)
- **Yapay Zekâ Entegrasyonu:** `ModelContextProtocol.AspNetCore` (MCP C# SDK)
- **Frontend:** Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## 3. Veritabanı Modeli (ER Diyagramı)

```mermaid
erDiagram
    ApplicationUser ||--o{ EvcilHayvan : "sahip olur"
    ApplicationUser ||--o| VeterinerHekim : "hesabi"
    Klinik ||--o{ Hizmet : "sunar"
    Klinik ||--o{ VeterinerHekim : "calistirir"
    VeterinerHekim ||--o{ VeterinerHizmet : "verebilir"
    Hizmet ||--o{ VeterinerHizmet : "kapsar"
    EvcilHayvan ||--o{ AsiKaydi : "sahiptir"
    EvcilHayvan ||--o{ Randevu : "alir"
    VeterinerHekim ||--o{ Randevu : "bakar"
    Hizmet ||--o{ Randevu : "icerir"
```

## 4. Ekran Görüntüleri
Geliştirme sürecinde eklenecektir.

## 5. REST API Uçları ve Örnek İstek/Cevap
Geliştirme sürecinde eklenecektir.

## 6. MCP Sunucusu ve Araçları
Geliştirme sürecinde eklenecektir.