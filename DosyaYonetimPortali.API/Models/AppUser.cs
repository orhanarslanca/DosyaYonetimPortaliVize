using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace DosyaYonetimPortali.API.Models
{
    public class AppUser : IdentityUser
    {
        public string AdSoyad { get; set; }
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;
        public List<Dosya> Dosyalar { get; set; } = new List<Dosya>();
    }
}