using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminHizmetController : Controller
{
    private readonly ApplicationDbContext _context;

    public AdminHizmetController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var hizmetler = await _context.Hizmetler
            .Include(h => h.Klinik)
            .OrderBy(h => h.Ad)
            .ToListAsync();
        return View(hizmetler);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad");
        return View(new Hizmet { SureDakika = 30, Ucret = 500 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Hizmet hizmet)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", hizmet.KlinikId);
            return View(hizmet);
        }

        _context.Hizmetler.Add(hizmet);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Hizmet başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);
        if (hizmet == null) return NotFound();

        ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", hizmet.KlinikId);
        return View(hizmet);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Hizmet hizmet)
    {
        if (id != hizmet.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", hizmet.KlinikId);
            return View(hizmet);
        }

        _context.Update(hizmet);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Hizmet güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var hizmet = await _context.Hizmetler
            .Include(h => h.Klinik)
            .FirstOrDefaultAsync(h => h.Id == id);
        if (hizmet == null) return NotFound();
        return View(hizmet);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hizmet = await _context.Hizmetler
            .Include(h => h.Randevular)
            .Include(h => h.VeterinerHizmetler)
            .FirstOrDefaultAsync(h => h.Id == id);

        if (hizmet == null) return NotFound();

        if (hizmet.Randevular.Any())
        {
            TempData["Hata"] = "Bu hizmete ait geçmiş veya aktif randevular bulunduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.VeterinerHizmetler.RemoveRange(hizmet.VeterinerHizmetler);
        _context.Hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Hizmet silindi.";
        return RedirectToAction(nameof(Index));
    }
}
