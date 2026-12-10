namespace VeterinerKlinikSistemi.Models;

public class VeterinerHizmet
{
    public int VeterinerHekimId { get; set; }
    public VeterinerHekim? VeterinerHekim { get; set; }

    public int HizmetId { get; set; }
    public Hizmet? Hizmet { get; set; }
}
