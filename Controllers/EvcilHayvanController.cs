using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Uye")]
public class EvcilHayvanController : Controller
{
    private readonly ApplicationDbContext _context;

    public EvcilHayvanController(ApplicationDbContext context)
    {
        _context = context;
    }

    private string GetUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

    private void NormalizeKilo(EvcilHayvan model)
    {
        var rawKilo = Request.Form[nameof(EvcilHayvan.Kilo)].ToString();
        if (!string.IsNullOrWhiteSpace(rawKilo))
        {
            var normalized = rawKilo.Replace(',', '.');
            if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedKilo))
            {
                model.Kilo = parsedKilo;
                ModelState.Remove(nameof(EvcilHayvan.Kilo));
                if (parsedKilo < 0.05 || parsedKilo > 500)
                {
                    ModelState.AddModelError(nameof(EvcilHayvan.Kilo), "Geçerli bir kilo giriniz (0.05 - 500 kg).");
                }
            }
        }
    }

    public async Task<IActionResult> Index()
    {
        var userId = GetUserId();
        var hayvanlar = await _context.EvcilHayvanlar
            .Where(e => e.SahipId == userId)
            .Include(e => e.AsiKayitlari)
            .Include(e => e.Randevular)
            .OrderBy(e => e.Ad)
            .ToListAsync();

        return View(hayvanlar);
    }

    public async Task<IActionResult> Details(int id)
    {
        var userId = GetUserId();
        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .Include(e => e.Randevular)
                .ThenInclude(r => r.Hizmet)
            .Include(e => e.Randevular)
                .ThenInclude(r => r.VeterinerHekim)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan == null)
            return Forbid();

        return View(hayvan);
    }

    public IActionResult Create()
    {
        return View(new EvcilHayvan
        {
            DogumTarihi = DateTime.Today.AddYears(-1),
            Kilo = 4.5
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Ad,Tur,Irk,DogumTarihi,Kilo,FotografYolu")] EvcilHayvan hayvan)
    {
        var userId = GetUserId();
        hayvan.SahipId = userId;

        ModelState.Remove(nameof(hayvan.SahipId));
        ModelState.Remove(nameof(hayvan.Sahip));
        NormalizeKilo(hayvan);

        if (hayvan.DogumTarihi.Date > DateTime.Today)
            ModelState.AddModelError(nameof(hayvan.DogumTarihi), "Doğum tarihi bugünden ileri bir tarih olamaz.");

        if (!ModelState.IsValid)
            return View(hayvan);

        _context.EvcilHayvanlar.Add(hayvan);
        await _context.SaveChangesAsync();
        TempData["Basari"] = $"{hayvan.Ad} başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var userId = GetUserId();
        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan == null)
            return Forbid();

        return View(hayvan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Tur,Irk,DogumTarihi,Kilo,FotografYolu")] EvcilHayvan formModel)
    {
        if (id != formModel.Id)
            return BadRequest();

        var userId = GetUserId();
        var mevcut = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (mevcut == null)
            return Forbid();

        ModelState.Remove(nameof(formModel.SahipId));
        ModelState.Remove(nameof(formModel.Sahip));
        NormalizeKilo(formModel);

        if (formModel.DogumTarihi.Date > DateTime.Today)
            ModelState.AddModelError(nameof(formModel.DogumTarihi), "Doğum tarihi bugünden ileri bir tarih olamaz.");

        if (!ModelState.IsValid)
            return View(formModel);

        mevcut.Ad = formModel.Ad;
        mevcut.Tur = formModel.Tur;
        mevcut.Irk = formModel.Irk;
        mevcut.DogumTarihi = formModel.DogumTarihi;
        mevcut.Kilo = formModel.Kilo;
        mevcut.FotografYolu = formModel.FotografYolu;

        await _context.SaveChangesAsync();
        TempData["Basari"] = "Evcil hayvan bilgileri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan == null)
            return Forbid();

        return View(hayvan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var userId = GetUserId();
        var hayvan = await _context.EvcilHayvanlar
            .Include(e => e.Randevular)
            .Include(e => e.AsiKayitlari)
            .FirstOrDefaultAsync(e => e.Id == id && e.SahipId == userId);

        if (hayvan == null)
            return Forbid();

        if (hayvan.Randevular.Any())
        {
            TempData["Hata"] = "Bu evcil hayvana ait randevu kayıtları bulunduğu için silinemez.";
            return RedirectToAction(nameof(Index));
        }

        _context.AsiKayitlari.RemoveRange(hayvan.AsiKayitlari);
        _context.EvcilHayvanlar.Remove(hayvan);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Evcil hayvan kaydı silindi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiEkle(int evcilHayvanId, string asiAdi, DateTime yapildigiTarih, DateTime? sonrakiDozTarihi)
    {
        var userId = GetUserId();
        var hayvan = await _context.EvcilHayvanlar
            .FirstOrDefaultAsync(e => e.Id == evcilHayvanId && e.SahipId == userId);

        if (hayvan == null)
            return Forbid();

        if (string.IsNullOrWhiteSpace(asiAdi))
        {
            TempData["Hata"] = "Aşı adı boş bırakılamaz.";
            return RedirectToAction(nameof(Details), new { id = evcilHayvanId });
        }

        if (sonrakiDozTarihi.HasValue && sonrakiDozTarihi.Value.Date <= yapildigiTarih.Date)
        {
            TempData["Hata"] = "Sonraki doz tarihi, yapıldığı tarihten ileri bir tarih olmalıdır.";
            return RedirectToAction(nameof(Details), new { id = evcilHayvanId });
        }

        var asi = new AsiKaydi
        {
            EvcilHayvanId = evcilHayvanId,
            AsiAdi = asiAdi.Trim(),
            YapildigiTarih = yapildigiTarih,
            SonrakiDozTarihi = sonrakiDozTarihi
        };

        _context.AsiKayitlari.Add(asi);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Aşı kaydı eklendi.";
        return RedirectToAction(nameof(Details), new { id = evcilHayvanId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiSil(int id)
    {
        var userId = GetUserId();
        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == userId);

        if (asi == null)
            return Forbid();

        int hayvanId = asi.EvcilHayvanId;
        _context.AsiKayitlari.Remove(asi);
        await _context.SaveChangesAsync();
        TempData["Basari"] = "Aşı kaydı silindi.";
        return RedirectToAction(nameof(Details), new { id = hayvanId });
    }
    public async Task<IActionResult> AsiDuzenle(int id)
    {
        var userId = GetUserId();
        var asi = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == userId);

        if (asi == null)
            return Forbid();

        return View(asi);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AsiDuzenle(int id, [Bind("Id,EvcilHayvanId,AsiAdi,YapildigiTarih,SonrakiDozTarihi")] AsiKaydi formModel)
    {
        if (id != formModel.Id)
            return BadRequest();

        var userId = GetUserId();
        var mevcut = await _context.AsiKayitlari
            .Include(a => a.EvcilHayvan)
            .FirstOrDefaultAsync(a => a.Id == id && a.EvcilHayvan != null && a.EvcilHayvan.SahipId == userId);

        if (mevcut == null)
            return Forbid();

        if (formModel.SonrakiDozTarihi.HasValue && formModel.SonrakiDozTarihi.Value.Date <= formModel.YapildigiTarih.Date)
            ModelState.AddModelError(nameof(formModel.SonrakiDozTarihi), "Sonraki doz tarihi, yapıldığı tarihten ileri bir tarih olmalıdır.");

        if (!ModelState.IsValid)
        {
            formModel.EvcilHayvan = mevcut.EvcilHayvan;
            return View(formModel);
        }

        mevcut.AsiAdi = formModel.AsiAdi.Trim();
        mevcut.YapildigiTarih = formModel.YapildigiTarih;
        mevcut.SonrakiDozTarihi = formModel.SonrakiDozTarihi;

        await _context.SaveChangesAsync();
        TempData["Basari"] = "Aşı kaydı güncellendi.";
        return RedirectToAction(nameof(Details), new { id = mevcut.EvcilHayvanId });
    }
}