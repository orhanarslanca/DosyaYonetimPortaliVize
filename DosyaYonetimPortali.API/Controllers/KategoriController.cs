using DosyaYonetimPortali.API.Data;
using DosyaYonetimPortali.API.DTOs;
using DosyaYonetimPortali.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DosyaYonetimPortali.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoriController : ControllerBase
    {
        private readonly AppDbContext _context;

        public KategoriController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var kategoriler = await _context.Kategoriler
                .Select(k => new KategoriDto
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Aciklama = k.Aciklama
                }).ToListAsync();

            return Ok(kategoriler);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);

            if (kategori == null)
                return NotFound(new { message = "Kategori bulunamadı!" });

            return Ok(new KategoriDto
            {
                Id = kategori.Id,
                Ad = kategori.Ad,
                Aciklama = kategori.Aciklama
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(KategoriDto dto)
        {
            var kategori = new Kategori
            {
                Ad = dto.Ad,
                Aciklama = dto.Aciklama
            };

            _context.Kategoriler.Add(kategori);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Kategori oluşturuldu!", id = kategori.Id });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, KategoriDto dto)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);

            if (kategori == null)
                return NotFound(new { message = "Kategori bulunamadı!" });

            kategori.Ad = dto.Ad;
            kategori.Aciklama = dto.Aciklama;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Kategori güncellendi!" });
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var kategori = await _context.Kategoriler.FindAsync(id);

            if (kategori == null)
                return NotFound(new { message = "Kategori bulunamadı!" });

            _context.Kategoriler.Remove(kategori);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Kategori silindi!" });
        }
    }
}