using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinikSistemi.Models;

namespace VeterinerKlinikSistemi.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

        await context.Database.MigrateAsync();

        string[] roller = { "Admin", "Veteriner", "Uye" };
        foreach (var rol in roller)
        {
            if (!await roleManager.RoleExistsAsync(rol))
            {
                await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }

        // 1. Admin Hesabı (Ödev gereksinimi: ogrencinumarasi@sakarya.edu.tr / sau)
        const string adminEmail = "b241200071@sakarya.edu.tr";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                AdSoyad = "Şeymanur Aras (Admin)",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(adminUser, "sau");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }

        // 2. Varsayılan Klinik, Hizmetler ve Veteriner Hekimler
        if (!await context.Klinikler.AnyAsync())
        {
            var klinik = new Klinik
            {
                Ad = "Serdivan Merkez Veteriner Kliniği",
                Adres = "Arabacıalanı Mah. Mehmet Akif Ersoy Cad. No:42 Serdivan / Sakarya",
                Telefon = "0264 555 01 01",
                AcilisSaati = new TimeSpan(9, 0, 0),
                KapanisSaati = new TimeSpan(18, 0, 0)
            };
            context.Klinikler.Add(klinik);
            await context.SaveChangesAsync();

            var muayene = new Hizmet { Ad = "Genel Muayene", Aciklama = "Kapsamlı fiziksel muayene ve sağlık kontrolü", SureDakika = 20, Ucret = 500, KlinikId = klinik.Id };
            var asi = new Hizmet { Ad = "Aşı Uygulaması", Aciklama = "Rutin karma, kuduz ve parazit aşıları", SureDakika = 15, Ucret = 400, KlinikId = klinik.Id };
            var dis = new Hizmet { Ad = "Diş Temizliği", Aciklama = "Ultrasonik tartar temizliği ve ağız bakımı", SureDakika = 45, Ucret = 1200, KlinikId = klinik.Id };
            var bakim = new Hizmet { Ad = "Tıraş ve Bakım", Aciklama = "Hijyenik tüy kesimi, tırnak ve kulak bakımı", SureDakika = 60, Ucret = 750, KlinikId = klinik.Id };

            context.Hizmetler.AddRange(muayene, asi, dis, bakim);
            await context.SaveChangesAsync();

            // Örnek Veteriner 1
            const string vet1Email = "ahmet.yilmaz@sakarya.edu.tr";
            var vet1User = new ApplicationUser { UserName = vet1Email, Email = vet1Email, AdSoyad = "Vet. Hek. Ahmet Yılmaz", EmailConfirmed = true };
            if ((await userManager.CreateAsync(vet1User, "sau")).Succeeded)
            {
                await userManager.AddToRoleAsync(vet1User, "Veteriner");
                var vet1 = new VeterinerHekim
                {
                    AdSoyad = "Vet. Hek. Ahmet Yılmaz",
                    UzmanlikAlani = "Küçük Hayvan ve İç Hastalıkları",
                    MesaiBaslangic = new TimeSpan(9, 0, 0),
                    MesaiBitis = new TimeSpan(17, 0, 0),
                    CalismaGunleri = "1,2,3,4,5",
                    KlinikId = klinik.Id,
                    UserId = vet1User.Id
                };
                context.VeterinerHekimler.Add(vet1);
                await context.SaveChangesAsync();

                context.VeterinerHizmetler.AddRange(
                    new VeterinerHizmet { VeterinerHekimId = vet1.Id, HizmetId = muayene.Id },
                    new VeterinerHizmet { VeterinerHekimId = vet1.Id, HizmetId = asi.Id }
                );
            }

            // Örnek Veteriner 2
            const string vet2Email = "elif.kaya@sakarya.edu.tr";
            var vet2User = new ApplicationUser { UserName = vet2Email, Email = vet2Email, AdSoyad = "Vet. Hek. Elif Kaya", EmailConfirmed = true };
            if ((await userManager.CreateAsync(vet2User, "sau")).Succeeded)
            {
                await userManager.AddToRoleAsync(vet2User, "Veteriner");
                var vet2 = new VeterinerHekim
                {
                    AdSoyad = "Vet. Hek. Elif Kaya",
                    UzmanlikAlani = "Cerrahi ve Diş Sağlığı",
                    MesaiBaslangic = new TimeSpan(10, 0, 0),
                    MesaiBitis = new TimeSpan(18, 0, 0),
                    CalismaGunleri = "1,2,3,4,5,6",
                    KlinikId = klinik.Id,
                    UserId = vet2User.Id
                };
                context.VeterinerHekimler.Add(vet2);
                await context.SaveChangesAsync();

                context.VeterinerHizmetler.AddRange(
                    new VeterinerHizmet { VeterinerHekimId = vet2.Id, HizmetId = muayene.Id },
                    new VeterinerHizmet { VeterinerHekimId = vet2.Id, HizmetId = dis.Id },
                    new VeterinerHizmet { VeterinerHekimId = vet2.Id, HizmetId = bakim.Id }
                );
            }

            await context.SaveChangesAsync();
        }
    }
}
