using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Data;
using VeterinerKlinikSistemi.DTOs;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Services;

public class VeterinerKlinikService : IVeterinerKlinikService
{
    private readonly ApplicationDbContext _context;

    public VeterinerKlinikService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VeterinerDto>> TumVeterinerleriGetirAsync(string? uzmanlik = null)
    {
        var sorgu = _context.VeterinerHekimler
            .Include(v => v.Klinik)
            .Include(v => v.VeterinerHizmetler)
                .ThenInclude(vh => vh.Hizmet)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(uzmanlik))
        {
            var aranan = uzmanlik.Trim().ToLower();
            sorgu = sorgu.Where(v => v.UzmanlikAlani.ToLower().Contains(aranan));
        }

        return await sorgu
            .OrderBy(v => v.AdSoyad)
            .Select(v => new VeterinerDto
            {
                Id = v.Id,
                AdSoyad = v.AdSoyad,
                UzmanlikAlani = v.UzmanlikAlani,
                MesaiBaslangic = v.MesaiBaslangic.ToString(@"hh\:mm"),
                MesaiBitis = v.MesaiBitis.ToString(@"hh\:mm"),
                CalismaGunleri = v.CalismaGunleri,
                KlinikAdi = v.Klinik != null ? v.Klinik.Ad : string.Empty,
                VerebildigiHizmetler = v.VeterinerHizmetler
                    .Where(vh => vh.Hizmet != null)
                    .Select(vh => vh.Hizmet!.Ad)
                    .ToList()
            })
            .ToListAsync();
    }

    public async Task<IslemSonucu<List<UygunSaatDto>>> UygunHekimVeSaatleriGetirAsync(int hizmetId, DateTime tarih)
    {
        if (tarih.Date < DateTime.Today)
            return IslemSonucu<List<UygunSaatDto>>.Hata("Geçmiş bir tarih için uygun saat sorgulanamaz.", 400);

        var hizmet = await _context.Hizmetler.FindAsync(hizmetId);
        if (hizmet == null)
            return IslemSonucu<List<UygunSaatDto>>.Hata("Belirtilen hizmet bulunamadı.", 404);

        int gunKodu = (int)tarih.DayOfWeek; // Pazar=0, Pazartesi=1 ... Cumartesi=6

        var hekimler = await _context.VeterinerHekimler
            .Where(v => v.VeterinerHizmetler.Any(vh => vh.HizmetId == hizmetId))
            .Include(v => v.Randevular.Where(r =>
                r.RandevuTarihi.Date == tarih.Date &&
                r.Durum != RandevuDurumu.Reddedildi))
            .ToListAsync();

        var sonucListesi = new List<UygunSaatDto>();
        var hizmetSuresi = TimeSpan.FromMinutes(hizmet.SureDakika);
        var aralik = TimeSpan.FromMinutes(30);

        foreach (var hekim in hekimler)
        {
            var calismaGunleri = hekim.CalismaGunleri
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(g => g == "7" ? 0 : (int.TryParse(g, out var d) ? d : -1))
                .ToList();

            if (!calismaGunleri.Contains(gunKodu))
                continue;

            var uygunSaatler = new List<string>();
            for (var saat = hekim.MesaiBaslangic; saat + hizmetSuresi <= hekim.MesaiBitis; saat += aralik)
            {
                var adayBaslangic = tarih.Date.Add(saat);
                var adayBitis = adayBaslangic.Add(hizmetSuresi);

                if (adayBaslangic <= DateTime.Now)
                    continue;

                bool cakismaVar = hekim.Randevular.Any(r =>
                {
                    var mevcutBaslangic = r.RandevuTarihi;
                    var mevcutBitis = r.RandevuTarihi.AddMinutes(r.SureDakika);
                    return adayBaslangic < mevcutBitis && adayBitis > mevcutBaslangic;
                });

                if (!cakismaVar)
                    uygunSaatler.Add(saat.ToString(@"hh\:mm"));
            }

            if (uygunSaatler.Count > 0)
            {
                sonucListesi.Add(new UygunSaatDto
                {
                    VeterinerHekimId = hekim.Id,
                    VeterinerAdSoyad = hekim.AdSoyad,
                    UzmanlikAlani = hekim.UzmanlikAlani,
                    Tarih = tarih.ToString("yyyy-MM-dd"),
                    UygunSaatler = uygunSaatler
                });
            }
        }

        return IslemSonucu<List<UygunSaatDto>>.Tamam(sonucListesi);
    }

    public async Task<IslemSonucu<AsiTakvimiOzetDto>> AsiTakvimiGetirAsync(
        int? evcilHayvanId,
        string? hayvanAdi,
        string? sahipId = null,
        bool tumYetki = false)
    {
        var sorgu = _context.EvcilHayvanlar
            .Include(e => e.AsiKayitlari)
            .AsQueryable();

        if (!tumYetki && !string.IsNullOrWhiteSpace(sahipId))
            sorgu = sorgu.Where(e => e.SahipId == sahipId);

        EvcilHayvan? hayvan = null;
        if (evcilHayvanId.HasValue)
        {
            hayvan = await sorgu.FirstOrDefaultAsync(e => e.Id == evcilHayvanId.Value);
        }
        else if (!string.IsNullOrWhiteSpace(hayvanAdi))
        {
            var arananAd = hayvanAdi.Trim().ToLower();
            hayvan = await sorgu.FirstOrDefaultAsync(e => e.Ad.ToLower() == arananAd);
        }
        else
        {
            return IslemSonucu<AsiTakvimiOzetDto>.Hata("Evcil hayvan ID veya adı belirtilmelidir.", 400);
        }

        if (hayvan == null)
            return IslemSonucu<AsiTakvimiOzetDto>.Hata("Evcil hayvan bulunamadı veya bu kayda erişim yetkiniz yok.", 404);

        var bugun = DateTime.Today;

        var gecmisAsilar = hayvan.AsiKayitlari
            .OrderByDescending(a => a.YapildigiTarih)
            .Select(a => new AsiKaydiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                Durum = "Uygulandı"
            })
            .ToList();

        var yaklasanAsilar = hayvan.AsiKayitlari
            .Where(a => a.SonrakiDozTarihi.HasValue && a.SonrakiDozTarihi.Value.Date >= bugun)
            .OrderBy(a => a.SonrakiDozTarihi)
            .Select(a => new AsiKaydiDto
            {
                Id = a.Id,
                AsiAdi = a.AsiAdi,
                YapildigiTarih = a.YapildigiTarih,
                SonrakiDozTarihi = a.SonrakiDozTarihi,
                Durum = (a.SonrakiDozTarihi!.Value.Date - bugun).TotalDays <= 14 ? "Yaklaşıyor (14 gün içinde)" : "Planlandı"
            })
            .ToList();

        var ozet = new AsiTakvimiOzetDto
        {
            EvcilHayvanId = hayvan.Id,
            EvcilHayvanAdi = hayvan.Ad,
            Tur = hayvan.Tur,
            Irk = hayvan.Irk,
            GecmisAsilar = gecmisAsilar,
            YaklasanAsilar = yaklasanAsilar
        };

        return IslemSonucu<AsiTakvimiOzetDto>.Tamam(ozet);
    }

    public async Task<List<HizmetRaporDto>> HizmetCiroRaporuGetirAsync()
    {
        return await _context.Hizmetler
            .Select(h => new HizmetRaporDto
            {
                HizmetId = h.Id,
                HizmetAdi = h.Ad,
                ToplamRandevuSayisi = h.Randevular.Count(),
                OnayliVeyaTamamlananSayisi = h.Randevular.Count(r =>
                    r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi),
                BekleyenSayisi = h.Randevular.Count(r => r.Durum == RandevuDurumu.Bekliyor),
                ToplamCiro = h.Randevular
                    .Where(r => r.Durum == RandevuDurumu.Onaylandi || r.Durum == RandevuDurumu.Tamamlandi)
                    .Sum(r => (decimal?)r.Ucret) ?? 0m
            })
            .OrderByDescending(r => r.ToplamCiro)
            .ToListAsync();
    }

    public async Task<IslemSonucu<RandevuSonucDto>> RandevuOlusturAsync(
        RandevuOlusturDto dto,
        string? talepEdenUserId = null,
        bool tumYetki = false)
    {
        if (dto.RandevuTarihi <= DateTime.Now)
            return IslemSonucu<RandevuSonucDto>.Hata("Geçmiş bir tarih veya saate randevu oluşturulamaz.", 400);

        var hayvan = await _context.EvcilHayvanlar.FindAsync(dto.EvcilHayvanId);
        if (hayvan == null)
            return IslemSonucu<RandevuSonucDto>.Hata("Seçilen evcil hayvan bulunamadı.", 404);

        if (!tumYetki && !string.IsNullOrWhiteSpace(talepEdenUserId) && hayvan.SahipId != talepEdenUserId)
            return IslemSonucu<RandevuSonucDto>.Hata("Yalnızca kendi evcil hayvanınız için randevu oluşturabilirsiniz.", 403);

        var hizmet = await _context.Hizmetler.FindAsync(dto.HizmetId);
        if (hizmet == null)
            return IslemSonucu<RandevuSonucDto>.Hata("Seçilen hizmet bulunamadı.", 404);

        var hekim = await _context.VeterinerHekimler
            .Include(v => v.VeterinerHizmetler)
            .FirstOrDefaultAsync(v => v.Id == dto.VeterinerHekimId);

        if (hekim == null)
            return IslemSonucu<RandevuSonucDto>.Hata("Seçilen veteriner hekim bulunamadı.", 404);

        if (!hekim.VeterinerHizmetler.Any(vh => vh.HizmetId == dto.HizmetId))
            return IslemSonucu<RandevuSonucDto>.Hata($"{hekim.AdSoyad} seçilen '{hizmet.Ad}' hizmetini vermemektedir.", 400);

        int gunKodu = (int)dto.RandevuTarihi.DayOfWeek;
        var calismaGunleri = hekim.CalismaGunleri
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(g => g == "7" ? 0 : (int.TryParse(g, out var d) ? d : -1))
            .ToList();

        if (!calismaGunleri.Contains(gunKodu))
            return IslemSonucu<RandevuSonucDto>.Hata($"{hekim.AdSoyad} seçilen günde çalışmamaktadır.", 400);

        var baslangicSaati = dto.RandevuTarihi.TimeOfDay;
        var bitisSaati = baslangicSaati.Add(TimeSpan.FromMinutes(hizmet.SureDakika));

        if (baslangicSaati < hekim.MesaiBaslangic || bitisSaati > hekim.MesaiBitis)
        {
            return IslemSonucu<RandevuSonucDto>.Hata(
                $"Randevu saati hekimin mesai saatleri ({hekim.MesaiBaslangic:hh\\:mm} - {hekim.MesaiBitis:hh\\:mm}) dışında kalmaktadır.",
                400);
        }

        var yeniBaslangic = dto.RandevuTarihi;
        var yeniBitis = dto.RandevuTarihi.AddMinutes(hizmet.SureDakika);

        var ayniGunRandevular = await _context.Randevular
            .Where(r => r.VeterinerHekimId == dto.VeterinerHekimId &&
                        r.RandevuTarihi.Date == dto.RandevuTarihi.Date &&
                        r.Durum != RandevuDurumu.Reddedildi)
            .ToListAsync();

        var cakisanRandevu = ayniGunRandevular.FirstOrDefault(r =>
        {
            var mevcutBaslangic = r.RandevuTarihi;
            var mevcutBitis = r.RandevuTarihi.AddMinutes(r.SureDakika);
            return yeniBaslangic < mevcutBitis && yeniBitis > mevcutBaslangic;
        });

        if (cakisanRandevu != null)
        {
            var cakismaBitis = cakisanRandevu.RandevuTarihi.AddMinutes(cakisanRandevu.SureDakika);
            return IslemSonucu<RandevuSonucDto>.Hata(
                $"Çakışma tespit edildi: {hekim.AdSoyad} için {cakisanRandevu.RandevuTarihi:HH:mm} - {cakismaBitis:HH:mm} aralığında başka bir randevu mevcut.",
                400);
        }

        var yeniRandevu = new Randevu
        {
            EvcilHayvanId = dto.EvcilHayvanId,
            VeterinerHekimId = dto.VeterinerHekimId,
            HizmetId = dto.HizmetId,
            RandevuTarihi = dto.RandevuTarihi,
            SureDakika = hizmet.SureDakika,
            Ucret = hizmet.Ucret,
            Durum = RandevuDurumu.Bekliyor,
            OlusturulmaTarihi = DateTime.Now
        };

        _context.Randevular.Add(yeniRandevu);
        await _context.SaveChangesAsync();

        var sonucDto = new RandevuSonucDto
        {
            Id = yeniRandevu.Id,
            EvcilHayvanAdi = hayvan.Ad,
            VeterinerAdSoyad = hekim.AdSoyad,
            HizmetAdi = hizmet.Ad,
            RandevuTarihi = yeniRandevu.RandevuTarihi,
            SureDakika = yeniRandevu.SureDakika,
            Ucret = yeniRandevu.Ucret,
            Durum = yeniRandevu.Durum.ToString()
        };

        return IslemSonucu<RandevuSonucDto>.Tamam(sonucDto, "Randevu 'Bekliyor' durumunda oluşturuldu.", 201);
    }

    public async Task<List<RandevuSonucDto>> RandevulariGetirAsync(string? sahipId = null, int? veterinerHekimId = null)
    {
        var sorgu = _context.Randevular
            .Include(r => r.EvcilHayvan)
            .Include(r => r.VeterinerHekim)
            .Include(r => r.Hizmet)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(sahipId))
            sorgu = sorgu.Where(r => r.EvcilHayvan != null && r.EvcilHayvan.SahipId == sahipId);

        if (veterinerHekimId.HasValue)
            sorgu = sorgu.Where(r => r.VeterinerHekimId == veterinerHekimId.Value);

        return await sorgu
            .OrderByDescending(r => r.RandevuTarihi)
            .Select(r => new RandevuSonucDto
            {
                Id = r.Id,
                EvcilHayvanAdi = r.EvcilHayvan != null ? r.EvcilHayvan.Ad : string.Empty,
                VeterinerAdSoyad = r.VeterinerHekim != null ? r.VeterinerHekim.AdSoyad : string.Empty,
                HizmetAdi = r.Hizmet != null ? r.Hizmet.Ad : string.Empty,
                RandevuTarihi = r.RandevuTarihi,
                SureDakika = r.SureDakika,
                Ucret = r.Ucret,
                Durum = r.Durum.ToString(),
                MuayeneNotu = r.MuayeneNotu
            })
            .ToListAsync();
    }
}
