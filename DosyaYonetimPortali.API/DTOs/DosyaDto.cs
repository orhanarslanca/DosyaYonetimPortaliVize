namespace DosyaYonetimPortali.API.DTOs
{
    public class DosyaDto
    {
        public int Id { get; set; }
        public string DosyaAdi { get; set; }
        public string OrijinalAd { get; set; }
        public string DosyaTipi { get; set; }
        public long DosyaBoyutu { get; set; }
        public DateTime YuklemeTarihi { get; set; }
        public string KategoriAd { get; set; }
        public string YukleyenKullanici { get; set; }
    }
}