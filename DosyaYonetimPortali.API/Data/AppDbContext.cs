using DosyaYonetimPortali.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortali.API.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Dosya> Dosyalar { get; set; }
        public DbSet<Kategori> Kategoriler { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Dosya>()
                .HasOne(d => d.AppUser)
                .WithMany(u => u.Dosyalar)
                .HasForeignKey(d => d.AppUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Dosya>()
                .HasOne(d => d.Kategori)
                .WithMany(k => k.Dosyalar)
                .HasForeignKey(d => d.KategoriId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}