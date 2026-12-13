namespace VeterinerKlinikSistemi.DTOs;

public class VeterinerDto
{
    public int Id { get; set; }
    public string AdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string MesaiBaslangic { get; set; } = string.Empty;
    public string MesaiBitis { get; set; } = string.Empty;
    public string CalismaGunleri { get; set; } = string.Empty;
    public string KlinikAdi { get; set; } = string.Empty;
    public List<string> VerebildigiHizmetler { get; set; } = new();
}

public class UygunSaatDto
{
    public int VeterinerHekimId { get; set; }
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string UzmanlikAlani { get; set; } = string.Empty;
    public string Tarih { get; set; } = string.Empty;
    public List<string> UygunSaatler { get; set; } = new();
}

public class AsiKaydiDto
{
    public int Id { get; set; }
    public string AsiAdi { get; set; } = string.Empty;
    public DateTime YapildigiTarih { get; set; }
    public DateTime? SonrakiDozTarihi { get; set; }
    public string Durum { get; set; } = string.Empty;
}

public class AsiTakvimiOzetDto
{
    public int EvcilHayvanId { get; set; }
    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Irk { get; set; } = string.Empty;
    public List<AsiKaydiDto> GecmisAsilar { get; set; } = new();
    public List<AsiKaydiDto> YaklasanAsilar { get; set; } = new();
}

public class HizmetRaporDto
{
    public int HizmetId { get; set; }
    public string HizmetAdi { get; set; } = string.Empty;
    public int ToplamRandevuSayisi { get; set; }
    public int OnayliVeyaTamamlananSayisi { get; set; }
    public int BekleyenSayisi { get; set; }
    public decimal ToplamCiro { get; set; }
}

public class RandevuOlusturDto
{
    public int EvcilHayvanId { get; set; }
    public int VeterinerHekimId { get; set; }
    public int HizmetId { get; set; }
    public DateTime RandevuTarihi { get; set; }
}

public class RandevuSonucDto
{
    public int Id { get; set; }
    public string EvcilHayvanAdi { get; set; } = string.Empty;
    public string VeterinerAdSoyad { get; set; } = string.Empty;
    public string HizmetAdi { get; set; } = string.Empty;
    public DateTime RandevuTarihi { get; set; }
    public int SureDakika { get; set; }
    public decimal Ucret { get; set; }
    public string Durum { get; set; } = string.Empty;
    public string? MuayeneNotu { get; set; }
}

public class IslemSonucu<T>
{
    public bool Basarili { get; set; }
    public string Mesaj { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public T? Veri { get; set; }

    public static IslemSonucu<T> Tamam(T veri, string mesaj = "İşlem başarılı.", int statusCode = 200) =>
        new() { Basarili = true, Mesaj = mesaj, StatusCode = statusCode, Veri = veri };

    public static IslemSonucu<T> Hata(string mesaj, int statusCode = 400) =>
        new() { Basarili = false, Mesaj = mesaj, StatusCode = statusCode };
}
