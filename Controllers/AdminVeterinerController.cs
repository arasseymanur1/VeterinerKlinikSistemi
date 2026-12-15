using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminVeterinerController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public AdminVeterinerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var hekimler = await _context.VeterinerHekimler
            .Include(v => v.Klinik)
            .Include(v => v.User)
            .Include(v => v.VeterinerHizmetler)
                .ThenInclude(vh => vh.Hizmet)
            .OrderBy(v => v.AdSoyad)
            .ToListAsync();
        return View(hekimler);
    }

    public async Task<IActionResult> Create()
    {
        ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad");
        var vm = new VeterinerFormViewModel
        {
            TumHizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VeterinerFormViewModel vm)
    {
        if (vm.MesaiBitis <= vm.MesaiBaslangic)
            ModelState.AddModelError(nameof(vm.MesaiBitis), "Mesai bitiş saati başlangıç saatinden sonra olmalıdır.");

        if (!ModelState.IsValid)
        {
            ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", vm.KlinikId);
            vm.TumHizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
            return View(vm);
        }

        string? userId = null;
        if (!string.IsNullOrWhiteSpace(vm.Email))
        {
            var existingUser = await _userManager.FindByEmailAsync(vm.Email);
            if (existingUser != null)
            {
                userId = existingUser.Id;
                if (!await _userManager.IsInRoleAsync(existingUser, "Veteriner"))
                    await _userManager.AddToRoleAsync(existingUser, "Veteriner");
            }
            else
            {
                var yeniUser = new ApplicationUser
                {
                    UserName = vm.Email,
                    Email = vm.Email,
                    AdSoyad = vm.AdSoyad,
                    EmailConfirmed = true
                };
                var sifre = string.IsNullOrWhiteSpace(vm.Sifre) ? "sau" : vm.Sifre;
                var createResult = await _userManager.CreateAsync(yeniUser, sifre);
                if (!createResult.Succeeded)
                {
                    foreach (var err in createResult.Errors)
                        ModelState.AddModelError(string.Empty, err.Description);

                    ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", vm.KlinikId);
                    vm.TumHizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
                    return View(vm);
                }

                await _userManager.AddToRoleAsync(yeniUser, "Veteriner");
                userId = yeniUser.Id;
            }
        }

        var hekim = new VeterinerHekim
        {
            AdSoyad = vm.AdSoyad,
            UzmanlikAlani = vm.UzmanlikAlani,
            MesaiBaslangic = vm.MesaiBaslangic,
            MesaiBitis = vm.MesaiBitis,
            CalismaGunleri = vm.CalismaGunleri,
            KlinikId = vm.KlinikId,
            UserId = userId
        };

        _context.VeterinerHekimler.Add(hekim);
        await _context.SaveChangesAsync();

        foreach (var hizmetId in vm.SeciliHizmetIds.Distinct())
        {
            _context.VeterinerHizmetler.Add(new VeterinerHizmet
            {
                VeterinerHekimId = hekim.Id,
                HizmetId = hizmetId
            });
        }
        await _context.SaveChangesAsync();

        TempData["Basari"] = "Veteriner hekim başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var hekim = await _context.VeterinerHekimler
            .Include(v => v.User)
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (hekim == null) return NotFound();

        ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", hekim.KlinikId);

        var vm = new VeterinerFormViewModel
        {
            Id = hekim.Id,
            AdSoyad = hekim.AdSoyad,
            UzmanlikAlani = hekim.UzmanlikAlani,
            Email = hekim.User?.Email,
            MesaiBaslangic = hekim.MesaiBaslangic,
            MesaiBitis = hekim.MesaiBitis,
            CalismaGunleri = hekim.CalismaGunleri,
            KlinikId = hekim.KlinikId,
            SeciliHizmetIds = hekim.VeterinerHizmetler.Select(vh => vh.HizmetId).ToList(),
            TumHizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync()
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VeterinerFormViewModel vm)
    {
        if (id != vm.Id) return BadRequest();

        if (vm.MesaiBitis <= vm.MesaiBaslangic)
            ModelState.AddModelError(nameof(vm.MesaiBitis), "Mesai bitiş saati başlangıç saatinden sonra olmalıdır.");

        if (!ModelState.IsValid)
        {
            ViewBag.Klinikler = new SelectList(await _context.Klinikler.ToListAsync(), "Id", "Ad", vm.KlinikId);
            vm.TumHizmetler = await _context.Hizmetler.OrderBy(h => h.Ad).ToListAsync();
            return View(vm);
        }

        var hekim = await _context.VeterinerHekimler
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (hekim == null) return NotFound();

        hekim.AdSoyad = vm.AdSoyad;
        hekim.UzmanlikAlani = vm.UzmanlikAlani;
        hekim.MesaiBaslangic = vm.MesaiBaslangic;
        hekim.MesaiBitis = vm.MesaiBitis;
        hekim.CalismaGunleri = vm.CalismaGunleri;
        hekim.KlinikId = vm.KlinikId;

        _context.VeterinerHizmetler.RemoveRange(hekim.VeterinerHizmetler);
        foreach (var hizmetId in vm.SeciliHizmetIds.Distinct())
        {
            _context.VeterinerHizmetler.Add(new VeterinerHizmet
            {
                VeterinerHekimId = hekim.Id,
                HizmetId = hizmetId
            });
        }

        await _context.SaveChangesAsync();
        TempData["Basari"] = "Veteriner hekim bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var hekim = await _context.VeterinerHekimler
            .Include(v => v.Klinik)
            .FirstOrDefaultAsync(v => v.Id == id);
        if (hekim == null) return NotFound();
        return View(hekim);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var hekim = await _context.VeterinerHekimler
            .Include(v => v.Randevular)
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (hekim == null) return NotFound();

        if (hekim.Randevular.Any())
        {
            TempData["Hata"] = "Bu hekime ait randevu kayıtları bulunduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.VeterinerHizmetler.RemoveRange(hekim.VeterinerHizmetler);
        _context.VeterinerHekimler.Remove(hekim);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Veteriner hekim silindi.";
        return RedirectToAction(nameof(Index));
    }
}
