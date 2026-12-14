using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinikSistemi.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Mcp;

[McpServerToolType]
public class VeterinerMcpTools
{
    private readonly IVeterinerKlinikService _klinikService;
    private readonly IHttpContextAccessor _httpContextAccessor;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public VeterinerMcpTools(
        IVeterinerKlinikService klinikService,
        IHttpContextAccessor httpContextAccessor)
    {
        _klinikService = klinikService;
        _httpContextAccessor = httpContextAccessor;
    }

    private (string? UserId, bool TumYetki) GetKullaniciYetkisi()
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        bool tumYetki = user?.IsInRole("Admin") == true || user?.IsInRole("Veteriner") == true;
        return (userId, tumYetki);
    }

    [McpServerTool(Name = "uygun_saatler")]
    [Description("Belirtilen hizmet ID ve tarih (yyyy-MM-dd) için müsait veteriner hekimleri ve uygun randevu saatlerini listeler.")]
    public async Task<string> UygunSaatlerAsync(
        [Description("Hizmet ID numarası (ör. 1: Genel Muayene, 2: Aşı Uygulaması)")] int hizmetId,
        [Description("Randevu tarihi (yyyy-MM-dd formatında, ör. 2026-12-16)")] string tarih)
    {
        if (!DateTime.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedTarih) &&
            !DateTime.TryParse(tarih, out parsedTarih))
        {
            return "Hata: Geçersiz tarih formatı. Lütfen 'yyyy-MM-dd' formatında bir tarih giriniz (ör. 2026-12-16).";
        }

        var sonuc = await _klinikService.UygunHekimVeSaatleriGetirAsync(hizmetId, parsedTarih);
        if (!sonuc.Basarili)
            return $"Hata ({sonuc.StatusCode}): {sonuc.Mesaj}";

        if (sonuc.Veri == null || sonuc.Veri.Count == 0)
            return $"{parsedTarih:yyyy-MM-dd} tarihinde seçilen hizmet için uygun hekim veya boş saat bulunamadı.";

        return JsonSerializer.Serialize(sonuc.Veri, JsonOptions);
    }

    [McpServerTool(Name = "asi_takvimi")]
    [Description("Giriş yapmış hayvan sahibine ait evcil hayvanın geçmiş ve yaklaşan aşı kayıtlarını getirir.")]
    public async Task<string> AsiTakvimiAsync(
        [Description("Evcil hayvanın adı (ör. Pamuk)")] string hayvanAdi)
    {
        var (userId, tumYetki) = GetKullaniciYetkisi();
        if (string.IsNullOrEmpty(userId))
            return "Hata (401): Bu aracı kullanmak için kimlik doğrulaması gereklidir.";

        var sonuc = await _klinikService.AsiTakvimiGetirAsync(null, hayvanAdi, userId, tumYetki);
        if (!sonuc.Basarili)
            return $"Hata ({sonuc.StatusCode}): {sonuc.Mesaj}";

        return JsonSerializer.Serialize(sonuc.Veri, JsonOptions);
    }

    [McpServerTool(Name = "randevu_olustur")]
    [Description("Evcil hayvan için 'Bekliyor' durumunda yeni randevu oluşturur; mesai dışı veya çakışma varsa nedenini açıklar.")]
    public async Task<string> RandevuOlusturAsync(
        [Description("Evcil hayvan ID numarası")] int evcilHayvanId,
        [Description("Veteriner hekim ID numarası")] int veterinerHekimId,
        [Description("Hizmet ID numarası")] int hizmetId,
        [Description("Randevu tarihi ve saati (yyyy-MM-dd HH:mm formatında, ör. 2026-12-16 14:00)")] string randevuTarihi)
    {
        var user = _httpContextAccessor.HttpContext?.User;
        var userId = user?.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return "Hata (401): Randevu oluşturmak için kimlik doğrulaması gereklidir.";

        bool adminYetkisi = user?.IsInRole("Admin") == true;

        if (!DateTime.TryParseExact(randevuTarihi, new[] { "yyyy-MM-dd HH:mm", "yyyy-MM-ddTHH:mm" }, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedTarih) &&
            !DateTime.TryParse(randevuTarihi, out parsedTarih))
        {
            return "Hata: Geçersiz tarih/saat formatı. Lütfen 'yyyy-MM-dd HH:mm' formatında giriniz (ör. 2026-12-16 14:00).";
        }

        var dto = new RandevuOlusturDto
        {
            EvcilHayvanId = evcilHayvanId,
            VeterinerHekimId = veterinerHekimId,
            HizmetId = hizmetId,
            RandevuTarihi = parsedTarih
        };

        var sonuc = await _klinikService.RandevuOlusturAsync(dto, userId, adminYetkisi);
        if (!sonuc.Basarili)
            return $"Randevu Oluşturulamadı ({sonuc.StatusCode}): {sonuc.Mesaj}";

        return $"Randevu Başarıyla Oluşturuldu:\n{JsonSerializer.Serialize(sonuc.Veri, JsonOptions)}";
    }

    [McpServerTool(Name = "veteriner_listesi")]
    [Description("Klinikte görev yapan veteriner hekimleri, uzmanlık alanlarını ve verebildikleri hizmetleri listeler.")]
    public async Task<string> VeterinerListesiAsync(
        [Description("İsteğe bağlı uzmanlık alanı filtresi (ör. Cerrahi, Küçük Hayvan)")] string? uzmanlik = null)
    {
        var liste = await _klinikService.TumVeterinerleriGetirAsync(uzmanlik);
        return JsonSerializer.Serialize(liste, JsonOptions);
    }
}
