using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.DTOs;
using VeterinerKlinikSistemi.Models;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Uye")]
public class RandevuController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IVeterinerKlinikService _klinikService;

    public RandevuController(ApplicationDbContext context, IVeterinerKlinikService klinikService)
    {
        _context = context;
        _klinikService = klinikService;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var randevular = await _klinikService.RandevulariGetirAsync(sahipId: userId);
        return View(randevular);
    }

    public async Task<IActionResult> Create()
    {
        var userId = GetUserId();
        var hayvanlar = await _context.EvcilHayvanlar
            .Where(e => e.SahipId == userId)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        if (hayvanlar.Count == 0)
        {
            TempData["Hata"] = "Randevu oluşturabilmek için önce en az bir evcil hayvan kaydı eklemelisiniz.";
            return RedirectToAction("Create", "EvcilHayvan");
        }

        var vm = new RandevuOlusturFormViewModel
        {
            EvcilHayvanlar = hayvanlar,
            Hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync(),
            Veterinerler = await _context.VeterinerHekimler
                .Include(v => v.VeterinerHizmetler)
                    .ThenInclude(vh => vh.Hizmet)
                .OrderBy(v => v.AdSoyad)
                .ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RandevuOlusturFormViewModel vm)
    {
        var userId = GetUserId();

        if (!TimeSpan.TryParse(vm.RandevuSaati, out var saat))
            ModelState.AddModelError(nameof(vm.RandevuSaati), "Geçerli bir saat seçiniz (ör. 10:00).");

        if (ModelState.IsValid)
        {
            var dto = new RandevuOlusturDto
            {
                EvcilHayvanId = vm.EvcilHayvanId,
                VeterinerHekimId = vm.VeterinerHekimId,
                HizmetId = vm.HizmetId,
                RandevuTarihi = vm.RandevuTarihi.Date.Add(saat)
            };

            var sonuc = await _klinikService.RandevuOlusturAsync(dto, userId, tumYetki: false);
            if (sonuc.Basarili)
            {
                TempData["Basari"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, sonuc.Mesaj);
        }

        vm.EvcilHayvanlar = await _context.EvcilHayvanlar.Where(e => e.SahipId == userId).OrderBy(e => e.Ad).ToListAsync();
        vm.Hizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
        vm.Veterinerler = await _context.VeterinerHekimler
            .Include(v => v.VeterinerHizmetler)
                .ThenInclude(vh => vh.Hizmet)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> UygunSaatlerGetir(int hizmetId, DateTime tarih)
    {
        var sonuc = await _klinikService.UygunHekimVeSaatleriGetirAsync(hizmetId, tarih);
        if (!sonuc.Basarili)
            return BadRequest(new { mesaj = sonuc.Mesaj });

        return Ok(sonuc.Veri);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> IptalEt(int id)
    {
        var userId = GetUserId();
        var randevu = await _context.Randevular
            .Include(r => r.EvcilHayvan)
            .FirstOrDefaultAsync(r => r.Id == id && r.EvcilHayvan != null && r.EvcilHayvan.SahipId == userId);

        if (randevu == null)
            return Forbid();

        if (randevu.Durum != RandevuDurumu.Bekliyor)
        {
            TempData["Hata"] = "Yalnızca 'Bekliyor' durumundaki randevular iptal edilebilir.";
            return RedirectToAction(nameof(Index));
        }

        _context.Randevular.Remove(randevu);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Randevu iptal edildi.";
        return RedirectToAction(nameof(Index));
    }
}
