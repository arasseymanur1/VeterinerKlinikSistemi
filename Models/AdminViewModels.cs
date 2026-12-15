using System.ComponentModel.DataAnnotations;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Models;

public class VeterinerFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad Soyad alanı zorunludur.")]
    [StringLength(100)]
    [Display(Name = "Ad Soyad")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Uzmanlık alanı zorunludur.")]
    [StringLength(150)]
    [Display(Name = "Uzmanlık Alanı")]
    public string UzmanlikAlani { get; set; } = string.Empty;

    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "Sistem Giriş E-postası (İsteğe Bağlı)")]
    public string? Email { get; set; }

    [StringLength(100, MinimumLength = 3, ErrorMessage = "Şifre en az 3 karakter olmalıdır.")]
    [DataType(DataType.Password)]
    [Display(Name = "Giriş Şifresi (Yeni Hesap İçin)")]
    public string? Sifre { get; set; }

    [Required(ErrorMessage = "Mesai başlangıç saati zorunludur.")]
    [Display(Name = "Mesai Başlangıç")]
    public TimeSpan MesaiBaslangic { get; set; } = new TimeSpan(9, 0, 0);

    [Required(ErrorMessage = "Mesai bitiş saati zorunludur.")]
    [Display(Name = "Mesai Bitiş")]
    public TimeSpan MesaiBitis { get; set; } = new TimeSpan(17, 0, 0);

    [Required(ErrorMessage = "Çalışma günleri zorunludur.")]
    [StringLength(50)]
    [Display(Name = "Çalışma Günleri (1:Pzt ... 7:Paz)")]
    public string CalismaGunleri { get; set; } = "1,2,3,4,5";

    [Required(ErrorMessage = "Klinik seçimi zorunludur.")]
    [Display(Name = "Klinik")]
    public int KlinikId { get; set; }

    [Display(Name = "Verebildiği Hizmetler")]
    public List<int> SeciliHizmetIds { get; set; } = new();

    public List<Hizmet> TumHizmetler { get; set; } = new();
}
