using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class RandevuOlusturFormViewModel
{
    [Required(ErrorMessage = "Evcil hayvan seçimi zorunludur.")]
    [Display(Name = "Evcil Hayvan")]
    public int EvcilHayvanId { get; set; }

    [Required(ErrorMessage = "Hizmet seçimi zorunludur.")]
    [Display(Name = "Hizmet Türü")]
    public int HizmetId { get; set; }

    [Required(ErrorMessage = "Veteriner hekim seçimi zorunludur.")]
    [Display(Name = "Veteriner Hekim")]
    public int VeterinerHekimId { get; set; }

    [Required(ErrorMessage = "Randevu tarihi zorunludur.")]
    [DataType(DataType.Date)]
    [Display(Name = "Randevu Tarihi")]
    public DateTime RandevuTarihi { get; set; } = DateTime.Today.AddDays(1);

    [Required(ErrorMessage = "Randevu saati zorunludur.")]
    [Display(Name = "Randevu Saati (SS:dd)")]
    public string RandevuSaati { get; set; } = "10:00";

    public List<EvcilHayvan> EvcilHayvanlar { get; set; } = new();
    public List<Hizmet> Hizmetler { get; set; } = new();
    public List<VeterinerHekim> Veterinerler { get; set; } = new();
}

public class MuayeneNotuViewModel
{
    public int RandevuId { get; set; }
    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string EvcilHayvanTurIrk { get; set; } = string.Empty;
    public string HizmetAdi { get; set; } = string.Empty;
    public DateTime RandevuTarihi { get; set; }

    [Display(Name = "Muayene Bulguları ve Tedavi Notu")]
    [StringLength(1000, ErrorMessage = "Muayene notu en fazla 1000 karakter olabilir.")]
    public string? MuayeneNotu { get; set; }

    [Display(Name = "Randevu Durumu")]
    public RandevuDurumu Durum { get; set; } = RandevuDurumu.Tamamlandi;

    [Display(Name = "Uygulanan Aşı Adı (İsteğe Bağlı)")]
    [StringLength(100)]
    public string? AsiAdi { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Sonraki Doz Tarihi (İsteğe Bağlı)")]
    public DateTime? SonrakiDozTarihi { get; set; }
}
