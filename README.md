# Veteriner Kliniği Randevu ve Hasta Takip Sistemi

- **Öğrenci Numarası:** B241200071
- **Adı Soyadı:** Şeymanur Aras
- **Ders Grubu:** A
- **GitHub Deposu:** https://github.com/arasseymanur1/VeterinerKlinikSistemi

## Proje Hakkında
ASP.NET Core MVC (.NET 10 LTS) kullanılarak geliştirilen bu uygulama; veteriner kliniklerinin sunduğu hizmetleri, veteriner hekimlerin uzmanlık alanları ve mesai saatlerini, evcil hayvanların aşı ve muayene geçmişini ve hayvan sahiplerinin çakışma kontrollü randevularını yönetir. Ayrıca **REST API** raporlama uçları ve **Model Context Protocol (MCP)** sunucusu ile yapay zekâ istemcilerine doğrudan veri ve işlem araçları sunar.

## Kullanılan Teknolojiler
- **Backend:** ASP.NET Core MVC (.NET 10 LTS), C#
- **Veritabanı & ORM:** SQL Server, Entity Framework Core (Code First, Migration), LINQ
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity (Rol bazlı: `Admin`, `Veteriner`, `Uye`)
- **Yapay Zekâ Entegrasyonu:** `ModelContextProtocol.AspNetCore` (Streamable HTTP, Basic Auth)
- **Arayüz:** Bootstrap 5, HTML5, CSS3, JavaScript, jQuery

## Roller ve Örnek Hesaplar
- **Admin:** `b241200071@sakarya.edu.tr` / Şifre: `sau` — Klinik, hizmet, veteriner hekim, tüm randevular ve hizmet/ciro raporu yönetimi.
- **Veteriner:** `ahmet.yilmaz@sakarya.edu.tr` veya `elif.kaya@sakarya.edu.tr` / Şifre: `sau` — Kendisine atanan randevuları onaylama/reddetme, muayene notu ve aşı kaydı ekleme.
- **Üye (Hayvan Sahibi):** Kayıt Ol ekranından oluşturulan hesap — Evcil hayvan ve aşı takibi (ekleme, düzenleme, silme), müsait saatlere randevu oluşturma (ID üzerinden başka üyenin verisine erişim engellenmiştir).

## Veritabanı Modeli (ER Diyagramı)
```mermaid
erDiagram
    Klinik ||--o{ VeterinerHekim : "gorev yapar"
    ApplicationUser ||--o| VeterinerHekim : "hesap eslesmesi"
    ApplicationUser ||--o{ EvcilHayvan : "sahiptir"
    EvcilHayvan ||--o{ AsiKaydi : "asi gecmisi"
    EvcilHayvan ||--o{ Randevu : "randevular"
    VeterinerHekim ||--o{ Randevu : "bakar"
    Hizmet ||--o{ Randevu : "kapsar"
    VeterinerHekim }o--o{ Hizmet : "verebildigi hizmetler"

    ApplicationUser {
        string Id PK
        string AdSoyad
        string Email
    }

    Klinik {
        int Id PK
        string Ad
    }

    Hizmet {
        int Id PK
        string Ad
    }

    VeterinerHekim {
        int Id PK
        string AdSoyad
        string UzmanlikAlani
        time MesaiBaslangic
        time MesaiBitis
        string CalismaGunleri
        int KlinikId FK
        string UserId FK
    }

    EvcilHayvan {
        int Id PK
        string Ad
        string Tur
        string Irk
        date DogumTarihi
        double Kilo
        string FotografYolu
        string SahipId FK
    }

    AsiKaydi {
        int Id PK
        int EvcilHayvanId FK
        string AsiAdi
        date YapildigiTarih
        date SonrakiDozTarihi
    }

    Randevu {
        int Id PK
        int EvcilHayvanId FK
        int VeterinerHekimId FK
        int HizmetId FK
        datetime RandevuTarihi
        decimal Ucret
        int Durum
        string MuayeneNotu
    }
```

## REST API Uçları
Tüm API uçları entity yerine **DTO** döndürür, **LINQ** sorgularıyla filtreleme/raporlama yapar ve uygun HTTP durum kodlarını kullanır.

- **`GET /api/klinik/veterinerler?uzmanlik=Cerrahi`** — Veteriner hekimleri uzmanlık alanına göre filtreleyerek DTO olarak listeler.
- **`GET /api/klinik/uygun-saatler?hizmetId=1&tarih=2026-12-21`** — Seçilen tarih ve hizmet için müsait hekim ve saatleri döndürür.
- **`GET /api/klinik/rapor/hizmet-ciro`** — Hizmet türüne göre randevu sayısı, durum özeti ve toplam ciro raporunu döndürür.

### Örnek İstek ve Cevap
**İstek:**
```http
GET /api/klinik/veterinerler?uzmanlik=Cerrahi HTTP/1.1
Host: localhost:5117
```

**Cevap (`200 OK`):**
```json
[
  {
    "Id": 2,
    "AdSoyad": "Vet. Hek. Elif Kaya",
    "UzmanlikAlani": "Cerrahi ve Diş Sağlığı",
    "MesaiBaslangic": "10:00",
    "MesaiBitis": "18:00",
    "CalismaGunleri": "1,2,3,4,5,6",
    "KlinikAdi": "Serdivan Merkez Veteriner Kliniği",
    "VerebildigiHizmetler": [
      "Genel Muayene",
      "Diş Temizliği",
      "Tıraş ve Bakım"
    ]
  }
]
```

## MCP (Model Context Protocol) Entegrasyonu
Uygulama, MVC ve REST API ile aynı ortak servis katmanını (`IVeterinerKlinikService`) kullanan ve yetkilendirme (Basic Auth) ile korunan `/mcp` (**Streamable HTTP**) ucunu sunar.

- **`uygun_saatler`**: Belirtilen tarih ve hizmet için müsait hekim ve saatleri listeler.
- **`asi_takvimi`**: Evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını döndürür.
- **`randevu_olustur`**: Veri yazan araç; çakışma kontrolü yaparak `Bekliyor` durumunda randevu oluşturur.
- **`veteriner_listesi`**: Klinikteki veteriner hekimleri, uzmanlık alanlarını ve verebildikleri hizmetleri listeler (isteğe bağlı `uzmanlik` filtresi).

## Kurulum ve Çalıştırma
```powershell
dotnet restore
dotnet ef database update
dotnet run
```
Uygulama varsayılan olarak `http://localhost:5117` adresinde çalışır.

## Ekran Görüntüleri
### adminhizmetyönetimiekranı
![adminhizmetyönetimiekranı](screenshots/adminhizmety%C3%B6netimiekran%C4%B1.png)

### adminpaneli
![adminpaneli](screenshots/adminpaneli.png)

### adminrandevuonayekranı
![adminrandevuonayekranı](screenshots/adminrandevuonayekran%C4%B1.png)

### açılışekranı
![açılışekranı](screenshots/a%C3%A7%C4%B1l%C4%B1%C5%9Fekran%C4%B1.png)

### girişekranı
![girişekranı](screenshots/giri%C5%9Fekran%C4%B1.png)

### hekimyönetimiekranı
![hekimyönetimiekranı](screenshots/hekimy%C3%B6netimiekran%C4%B1.png)

### MCPınspecter
![MCPınspecter](screenshots/MCP%C4%B1nspecter.png)

### randevuekranı
![randevuekranı](screenshots/randevuekran%C4%B1.png)

### veterinerpanelimuaynekaydıekranı
![veterinerpanelimuaynekaydıekranı](screenshots/veterinerpanelimuaynekayd%C4%B1ekran%C4%B1.png)

### üyeekranı
![üyeekranı](screenshots/%C3%BCyeekran%C4%B1.png)

### üyeekranıevcilhayvanlarbölümü
![üyeekranıevcilhayvanlarbölümü](screenshots/%C3%BCyeekran%C4%B1evcilhayvanlarb%C3%B6l%C3%BCm%C3%BC.png)

### REST API Hizmet ve Ciro Raporu (GET /api/klinik/rapor/hizmet-ciro)
![rest-api-rapor](screenshots/rest-api-rapor.png)