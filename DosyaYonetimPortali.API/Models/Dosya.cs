namespace DosyaYonetimPortali.API.Models
{
    public class Dosya
    {
        public int Id { get; set; }
        public string DosyaAdi { get; set; }
        public string OrijinalAd { get; set; }
        public string DosyaYolu { get; set; }
        public string DosyaTipi { get; set; }
        public long DosyaBoyutu { get; set; }
        public DateTime YuklemeTarihi { get; set; } = DateTime.Now;
        public bool AktifMi { get; set; } = true;

        // İlişkiler
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }

        public int KategoriId { get; set; }
        public Kategori Kategori { get; set; }
    }
}