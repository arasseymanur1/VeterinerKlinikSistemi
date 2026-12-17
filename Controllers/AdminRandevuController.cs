using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminRandevuController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminRandevuController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index(string? durum = null)
    {
        ViewBag.SeciliDurum = durum;

        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan)
                .ThenInclude(e => e!.Sahip)
            .Include(r => r.VeterinerHekim)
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
        var randevu = await _context.Randevular.FindAsync(id);
        if (randevu == null) return NotFound();

        randevu.Durum = yeniDurum;
        await _context.SaveChangesAsync();
        TempData["Basari"] = $"Randevu durumu '{yeniDurum}' olarak güncellendi.";
        return RedirectToAction(nameof(Index));
    }
}
