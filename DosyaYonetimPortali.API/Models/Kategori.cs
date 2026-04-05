using System.Security.Cryptography;

namespace DosyaYonetimPortali.API.Models
{
    public class Kategori
    {
        public int Id { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public List<Dosya> Dosyalar { get; set; } = new List<Dosya>();
    }
}