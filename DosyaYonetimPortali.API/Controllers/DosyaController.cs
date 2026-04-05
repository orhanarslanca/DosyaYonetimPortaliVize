using DosyaYonetimPortali.API.Data;
using DosyaYonetimPortali.API.DTOs;
using DosyaYonetimPortali.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DosyaYonetimPortali.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DosyaController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public DosyaController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public class DosyaYukleModel
        {
            public IFormFile Dosya { get; set; }
            public int KategoriId { get; set; }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var dosyalar = await _context.Dosyalar
                .Include(d => d.Kategori)
                .Include(d => d.AppUser)
                .Where(d => d.AktifMi)
                .Select(d => new DosyaDto
                {
                    Id = d.Id,
                    DosyaAdi = d.DosyaAdi,
                    OrijinalAd = d.OrijinalAd,
                    DosyaTipi = d.DosyaTipi,
                    DosyaBoyutu = d.DosyaBoyutu,
                    YuklemeTarihi = d.YuklemeTarihi,
                    KategoriAd = d.Kategori.Ad,
                    YukleyenKullanici = d.AppUser.AdSoyad
                }).ToListAsync();

            return Ok(dosyalar);
        }

        [HttpGet("benimDosyalarim")]
        public async Task<IActionResult> GetMyFiles()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var dosyalar = await _context.Dosyalar
                .Include(d => d.Kategori)
                .Include(d => d.AppUser)
                .Where(d => d.AppUserId == userId && d.AktifMi)
                .Select(d => new DosyaDto
                {
                    Id = d.Id,
                    DosyaAdi = d.DosyaAdi,
                    OrijinalAd = d.OrijinalAd,
                    DosyaTipi = d.DosyaTipi,
                    DosyaBoyutu = d.DosyaBoyutu,
                    YuklemeTarihi = d.YuklemeTarihi,
                    KategoriAd = d.Kategori.Ad,
                    YukleyenKullanici = d.AppUser.AdSoyad
                }).ToListAsync();

            return Ok(dosyalar);
        }

        [HttpPost("yukle")]
        public async Task<IActionResult> Upload([FromForm] DosyaYukleModel model)
        {
            var dosya = model.Dosya;
            var kategoriId = model.KategoriId;

            if (dosya == null || dosya.Length == 0)
                return BadRequest(new { message = "Dosya seçilmedi!" });

            var izinliTipler = new[] { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".jpg", ".jpeg", ".png", ".zip", ".txt" };
            var uzanti = Path.GetExtension(dosya.FileName).ToLower();

            if (!izinliTipler.Contains(uzanti))
                return BadRequest(new { message = "Bu dosya tipi desteklenmiyor!" });

            if (dosya.Length > 50 * 1024 * 1024)
                return BadRequest(new { message = "Dosya boyutu 50MB'dan büyük olamaz!" });

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var yeniAd = Guid.NewGuid().ToString() + uzanti;
            var klasorYolu = Path.Combine(_environment.WebRootPath, "uploads");

            if (!Directory.Exists(klasorYolu))
                Directory.CreateDirectory(klasorYolu);

            var dosyaYolu = Path.Combine(klasorYolu, yeniAd);

            using (var stream = new FileStream(dosyaYolu, FileMode.Create))
            {
                await dosya.CopyToAsync(stream);
            }

            var yeniDosya = new Dosya
            {
                DosyaAdi = yeniAd,
                OrijinalAd = dosya.FileName,
                DosyaYolu = "/uploads/" + yeniAd,
                DosyaTipi = uzanti,
                DosyaBoyutu = dosya.Length,
                AppUserId = userId,
                KategoriId = kategoriId
            };

            _context.Dosyalar.Add(yeniDosya);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Dosya yüklendi!", dosyaId = yeniDosya.Id });
        }

        [HttpGet("indir/{id}")]
        public async Task<IActionResult> Download(int id)
        {
            var dosya = await _context.Dosyalar.FindAsync(id);

            if (dosya == null || !dosya.AktifMi)
                return NotFound(new { message = "Dosya bulunamadı!" });

            var dosyaYolu = Path.Combine(_environment.WebRootPath, "uploads", dosya.DosyaAdi);

            if (!System.IO.File.Exists(dosyaYolu))
                return NotFound(new { message = "Dosya sunucuda bulunamadı!" });

            var fileBytes = await System.IO.File.ReadAllBytesAsync(dosyaYolu);
            return File(fileBytes, "application/octet-stream", dosya.OrijinalAd);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var dosya = await _context.Dosyalar.FindAsync(id);

            if (dosya == null)
                return NotFound(new { message = "Dosya bulunamadı!" });

            var roller = User.FindAll(ClaimTypes.Role).Select(r => r.Value);

            if (dosya.AppUserId != userId && !roller.Contains("Admin"))
                return Forbid();

            dosya.AktifMi = false;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Dosya silindi!" });
        }
    }
}