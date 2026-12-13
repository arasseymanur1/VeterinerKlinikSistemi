using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinikSistemi.DTOs;
using VeterinerKlinikSistemi.Services;

namespace VeterinerKlinikSistemi.Controllers.Api;

[ApiController]
[Route("api/klinik")]
public class KlinikApiController : ControllerBase
{
    private readonly IVeterinerKlinikService _klinikService;

    public KlinikApiController(IVeterinerKlinikService klinikService)
    {
        _klinikService = klinikService;
    }

    // GET: api/klinik/veterinerler?uzmanlik=Cerrahi
    [HttpGet("veterinerler")]
    public async Task<ActionResult<List<VeterinerDto>>> GetVeterinerler([FromQuery] string? uzmanlik = null)
    {
        var liste = await _klinikService.TumVeterinerleriGetirAsync(uzmanlik);
        return Ok(liste);
    }

    // GET: api/klinik/uygun-saatler?hizmetId=1&tarih=2026-12-16
    [HttpGet("uygun-saatler")]
    public async Task<IActionResult> GetUygunSaatler([FromQuery] int hizmetId, [FromQuery] DateTime? tarih)
    {
        if (hizmetId <= 0 || !tarih.HasValue)
            return BadRequest(new { mesaj = "Geçerli bir hizmetId ve tarih parametresi zorunludur." });

        var sonuc = await _klinikService.UygunHekimVeSaatleriGetirAsync(hizmetId, tarih.Value);
        if (!sonuc.Basarili)
            return StatusCode(sonuc.StatusCode, new { mesaj = sonuc.Mesaj });

        return Ok(sonuc.Veri);
    }

    // GET: api/klinik/asi-takvimi/1
    [HttpGet("asi-takvimi/{hayvanId:int}")]
    public async Task<IActionResult> GetAsiTakvimi(int hayvanId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        bool tumYetki = User.IsInRole("Admin") || User.IsInRole("Veteriner") || string.IsNullOrEmpty(userId);

        var sonuc = await _klinikService.AsiTakvimiGetirAsync(hayvanId, null, userId, tumYetki);
        if (!sonuc.Basarili)
            return StatusCode(sonuc.StatusCode, new { mesaj = sonuc.Mesaj });

        return Ok(sonuc.Veri);
    }

    // GET: api/klinik/rapor/hizmet-ciro
    [HttpGet("rapor/hizmet-ciro")]
    public async Task<ActionResult<List<HizmetRaporDto>>> GetHizmetCiroRaporu()
    {
        var rapor = await _klinikService.HizmetCiroRaporuGetirAsync();
        return Ok(rapor);
    }

    // POST: api/klinik/randevu
    [Authorize]
    [HttpPost("randevu")]
    public async Task<IActionResult> PostRandevu([FromBody] RandevuOlusturDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        bool tumYetki = User.IsInRole("Admin");

        var sonuc = await _klinikService.RandevuOlusturAsync(dto, userId, tumYetki);
        if (!sonuc.Basarili)
            return StatusCode(sonuc.StatusCode, new { mesaj = sonuc.Mesaj });

        return StatusCode(201, sonuc.Veri);
    }
}
