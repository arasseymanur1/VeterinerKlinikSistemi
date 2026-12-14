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
| HTTP Metodu | Uç Nokta (Endpoint) | Açıklama | Durum Kodları |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/klinik/veterinerler?uzmanlik=...` | Tüm veteriner hekimleri veya uzmanlığa göre filtrelenmiş DTO listesini döner | `200` |
| `GET` | `/api/klinik/uygun-saatler?hizmetId=1&tarih=2026-12-16` | Seçilen hizmet ve tarih için boş hekim ve saatleri döner | `200`, `400`, `404` |
| `GET` | `/api/klinik/asi-takvimi/{hayvanId}` | Evcil hayvanın geçmiş ve yaklaşan aşılarını LINQ ile filtreleyerek döner | `200`, `400`, `404` |
| `GET` | `/api/klinik/rapor/hizmet-ciro` | Hizmet türüne göre randevu sayısı ve toplam ciro raporunu döner | `200` |
| `POST` | `/api/klinik/randevu` | Çakışma kontrolü yaparak `Bekliyor` durumunda yeni randevu oluşturur | `201`, `400`, `403`, `404` |

**Örnek İstek (`GET /api/klinik/veterinerler?uzmanlik=Cerrahi`):**
```json
[
  {
    "id": 2,
    "adSoyad": "Vet. Hek. Elif Kaya",
    "uzmanlikAlani": "Cerrahi ve Diş Sağlığı",
    "mesaiBaslangic": "10:00",
    "mesaiBitis": "18:00",
    "calismaGunleri": "1,2,3,4,5,6",
    "klinikAdi": "Serdivan Merkez Veteriner Kliniği",
    "verebildigiHizmetler": ["Genel Muayene", "Diş Temizliği", "Tıraş ve Bakım"]
  }
]
```

## 6. MCP Sunucusu ve Araçları

Uygulama, `ModelContextProtocol.AspNetCore` paketi kullanılarak `/mcp` uç noktasında yetkilendirme korumalı bir MCP sunucusu sunar. Tüm MCP araçları iş kurallarını MVC ve REST API katmanlarıyla ortak olarak `IVeterinerKlinikService` üzerinden çalıştırır ve yalnızca oturum açmış kullanıcının kendi verilerine erişir.

| Araç Adı | Parametreler | İşlevi | Veri İşlemi |
| :--- | :--- | :--- | :--- |
| `uygun_saatler` | `hizmetId`, `tarih` | Seçilen hizmet ve tarih için uygun hekimleri ve boş saatleri döner | Okuma |
| `asi_takvimi` | `hayvanAdi` | Kullanıcının sahip olduğu evcil hayvanın geçmiş ve yaklaşan aşılarını döner | Okuma (Kullanıcıya Özel) |
| `randevu_olustur` | `evcilHayvanId`, `veterinerHekimId`, `hizmetId`, `randevuTarihi` | Çakışma ve mesai kontrolü yaparak `Bekliyor` durumunda randevu oluşturur | Yazma (Kullanıcıya Özel) |
| `veteriner_listesi` | `uzmanlik` (opsiyonel) | Klinikteki veteriner hekimleri ve verebildikleri hizmetleri listeler | Okuma |

*(MCP Inspector üzerinden araç çağrılarına ait ekran görüntüleri test aşamasında eklenecektir.)*