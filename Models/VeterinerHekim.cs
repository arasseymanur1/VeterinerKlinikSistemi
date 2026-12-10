using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinikSistemi.Models;

public class VeterinerHekim
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Veteriner hekim adı soyadı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Mesai Başlangıç")]
    public TimeSpan MesaiBaslangic { get; set; } = new TimeSpan(9, 0, 0);

    [Required]
    [Display(Name = "Mesai Bitiş")]
    public TimeSpan MesaiBitis { get; set; } = new TimeSpan(17, 0, 0);

    [Required]
    [StringLength(50)]
    [Display(Name = "Çalışma Günleri")]
    public string CalismaGunleri { get; set; } = "1,2,3,4,5";

    [Display(Name = "Klinik")]
    public int KlinikId { get; set; }
    public Klinik? Klinik { get; set; }

    public string? UserId { get; set; }
    public ApplicationUser? User { get; set; }

    public ICollection<VeterinerHizmet> VeterinerHizmetler { get; set; } = new List<VeterinerHizmet>();
    public ICollection<Randevu> Randevular { get; set; } = new List<Randevu>();
}
