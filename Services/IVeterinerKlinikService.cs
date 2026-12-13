using VeterinerKlinikSistemi.DTOs;

namespace VeterinerKlinikSistemi.Services;

public interface IVeterinerKlinikService
{
    Task<List<VeterinerDto>> TumVeterinerleriGetirAsync(string? uzmanlik = null);
    Task<IslemSonucu<List<UygunSaatDto>>> UygunHekimVeSaatleriGetirAsync(int hizmetId, DateTime tarih);
    Task<IslemSonucu<AsiTakvimiOzetDto>> AsiTakvimiGetirAsync(int? evcilHayvanId, string? hayvanAdi, string? sahipId = null, bool tumYetki = false);
    Task<List<HizmetRaporDto>> HizmetCiroRaporuGetirAsync();
    Task<IslemSonucu<RandevuSonucDto>> RandevuOlusturAsync(RandevuOlusturDto dto, string? talepEdenUserId = null, bool tumYetki = false);
    Task<List<RandevuSonucDto>> RandevulariGetirAsync(string? sahipId = null, int? veterinerHekimId = null);
}
