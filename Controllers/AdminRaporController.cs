using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers;

[Authorize(Roles = "Admin")]
public class AdminRaporController : Controller
{
    private readonly IVeterinerKlinikService _klinikService;

    public AdminRaporController(IVeterinerKlinikService klinikService)
    {
        _klinikService = klinikService;
    }

    public async Task<IActionResult> Index()
    {
        var rapor = await _klinikService.HizmetCiroRaporuGetirAsync();
        return View(rapor);
    }
}
