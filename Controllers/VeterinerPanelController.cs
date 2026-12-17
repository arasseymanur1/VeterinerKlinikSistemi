using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Veteriner")]
public class VeterinerPanelController : Controller
{
    private readonly ApplicationDbContext _context;

    public VeterinerPanelController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task<VeterinerHekim?> GetAktifHekimAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var hekim = await _context.VeterinerHekimler
            .Include(v => v.Klinik)
            .FirstOrDefaultAsync(v => v.UserId == userId);

        if (hekim == null && !string.IsNullOrEmpty(userId))
        {
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                var adParcasi = (user.AdSoyad ?? string.Empty).Replace("Vet. Hek.", "").Trim();
                hekim = await _context.VeterinerHekimler
                    .Include(v => v.Klinik)
                    .FirstOrDefaultAsync(v => v.UserId == null &&
                        !string.IsNullOrEmpty(adParcasi) && v.AdSoyad.Contains(adParcasi));

                if (hekim != null)
                {
                    hekim.UserId = userId;
                    await _context.SaveChangesAsync();
                }
            }
        }

        return hekim;
    }

    public async Task<IActionResult> Index(string? durum = null)
    {
        var hekim = await GetAktifHekimAsync();
        if (hekim == null)
        {
            TempData["Hata"] = "Hesabınıza bağlı bir veteriner hekim profili bulunamadı.";
            return RedirectToAction("Index", "Home");
        }

        ViewBag.Hekim = hekim;
        ViewBag.SeciliDurum = durum;

        var sorgu = _context.Randevular
            .Where(r => r.VeterinerHekimId == hekim.Id)
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(durum) && Enum.TryParse<RandevuDurumu>(durum, out var parsedDurum))
        {
            sorgu = sorgu.Where(r => r.Durum == parsedDurum);
        }

        var randevular = await sorgu
            .OrderByDescending(r => r.RandevuTarihi)
            .ToListAsync();

        return View(randevular);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DurumGuncelle(int id, RandevuDurumu yeniDurum)
    {
        var hekim = await GetAktifHekimAsync();
        if (hekim == null) return Forbid();

        var randevu = await _context.Randevular
            .FirstOrDefaultAsync(r => r.Id == id && r.VeterinerHekimId == hekim.Id);

        if (randevu == null)
            return Forbid();

        randevu.Durum = yeniDurum;
        await _context.SaveChangesAsync();
        TempData["Basari"] = $"Randevu durumu '{yeniDurum}' olarak güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Muayene(int id)
    {
        var hekim = await GetAktifHekimAsync();
        if (hekim == null) return Forbid();

        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.Hizmet)
            .FirstOrDefaultAsync(r => r.Id == id && r.VeterinerHekimId == hekim.Id);

        if (randevu == null)
            return Forbid();

        var vm = new MuayeneNotuViewModel
        {
            RandevuId = randevu.Id,
            EvcilHayvanAdi = randevu.EvcilHayvan?.Ad ?? string.Empty,
            EvcilHayvanTurIrk = $"{randevu.EvcilHayvan?.Tur} / {randevu.EvcilHayvan?.Irk}",
            HizmetAdi = randevu.Hizmet?.Ad ?? string.Empty,
            RandevuTarihi = randevu.RandevuTarihi,
            MuayeneNotu = randevu.MuayeneNotu,
            Durum = randevu.Durum == RandevuDurumu.Bekliyor ? RandevuDurumu.Tamamlandi : randevu.Durum
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Muayene(MuayeneNotuViewModel vm)
    {
        var hekim = await GetAktifHekimAsync();
        if (hekim == null) return Forbid();

        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .FirstOrDefaultAsync(r => r.Id == vm.RandevuId && r.VeterinerHekimId == hekim.Id);

        if (randevu == null)
            return Forbid();

        if (!ModelState.IsValid)
            return View(vm);

        randevu.MuayeneNotu = vm.MuayeneNotu;
        randevu.Durum = vm.Durum;

        if (!string.IsNullOrWhiteSpace(vm.AsiAdi) && randevu.EvcilHayvanId > 0)
        {
            _context.AsiKayitlari.Add(new AsiKaydi
            {
                EvcilHayvanId = randevu.EvcilHayvanId,
                AsiAdi = vm.AsiAdi.Trim(),
                YapildigiTarih = DateTime.Today,
                SonrakiDozTarihi = vm.SonrakiDozTarihi
            });
        }

        await _context.SaveChangesAsync();
        TempData["Basari"] = "Muayene notu ve randevu bilgileri kaydedildi.";
        return RedirectToAction(nameof(Index));
    }
}
