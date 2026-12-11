using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Klinik> Klinikler => Set<Klinik>();
    public DbSet<Hizmet> Hizmetler => Set<Hizmet>();
    public DbSet<VeterinerHekim> VeterinerHekimler => Set<VeterinerHekim>();
    public DbSet<VeterinerHizmet> VeterinerHizmetler => Set<VeterinerHizmet>();
    public DbSet<EvcilHayvan> EvcilHayvanlar => Set<EvcilHayvan>();
    public DbSet<AsiKaydi> AsiKayitlari => Set<AsiKaydi>();
    public DbSet<Randevu> Randevular => Set<Randevu>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<VeterinerHizmet>()
            .HasKey(vh => new { vh.VeterinerHekimId, vh.HizmetId });

        builder.Entity<VeterinerHizmet>()
            .HasOne(vh => vh.VeterinerHekim)
            .WithMany(v => v.VeterinerHizmetler)
            .HasForeignKey(vh => vh.VeterinerHekimId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<VeterinerHizmet>()
            .HasOne(vh => vh.Hizmet)
            .WithMany(h => h.VeterinerHizmetler)
            .HasForeignKey(vh => vh.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Randevu>()
            .HasOne(r => r.EvcilHayvan)
            .WithMany(e => e.Randevular)
            .HasForeignKey(r => r.EvcilHayvanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Randevu>()
            .HasOne(r => r.VeterinerHekim)
            .WithMany(v => v.Randevular)
            .HasForeignKey(r => r.VeterinerHekimId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Randevu>()
            .HasOne(r => r.Hizmet)
            .WithMany(h => h.Randevular)
            .HasForeignKey(r => r.HizmetId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
