using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminKlinikController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminKlinikController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var klinikler = await _context.Klinikler
            .Include(k => k.Hizmetler)
            .Include(k => k.VeterinerHekimler)
            .ToListAsync();
        return View(klinikler);
    }

    public IActionResult Create()
    {
        return View(new Klinik());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Klinik klinik)
    {
        if (klinik.KapanisSaati <= klinik.AcilisSaati)
            ModelState.AddModelError(nameof(klinik.KapanisSaati), "Kapanış saati açılış saatinden sonra olmalıdır.");

        if (!ModelState.IsValid)
            return View(klinik);

        _context.Klinikler.Add(klinik);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Klinik başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var klinik = await _context.Klinikler.FindAsync(id);
        if (klinik == null) return NotFound();
        return View(klinik);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Klinik klinik)
    {
        if (id != klinik.Id) return BadRequest();

        if (klinik.KapanisSaati <= klinik.AcilisSaati)
            ModelState.AddModelError(nameof(klinik.KapanisSaati), "Kapanış saati açılış saatinden sonra olmalıdır.");

        if (!ModelState.IsValid)
            return View(klinik);

        _context.Update(klinik);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Klinik bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var klinik = await _context.Klinikler.FindAsync(id);
        if (klinik == null) return NotFound();
        return View(klinik);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var klinik = await _context.Klinikler
            .Include(k => k.Hizmetler)
            .Include(k => k.VeterinerHekimler)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (klinik == null) return NotFound();

        if (klinik.Hizmetler.Any() || klinik.VeterinerHekimler.Any())
        {
            TempData["Hata"] = "Bu kliniğe bağlı hizmetler veya veteriner hekimler bulunduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.Klinikler.Remove(klinik);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Klinik silindi.";
        return RedirectToAction(nameof(Index));
    }
}
