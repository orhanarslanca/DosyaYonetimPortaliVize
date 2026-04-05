using DosyaYonetimPortali.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace DosyaYonetimPortali.MVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomeController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        private IActionResult AdminKontrol()
        {
            if (!SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Login", "Auth", new { area = "" });

            if (!SessionHelper.IsAdmin(_httpContextAccessor))
                return RedirectToAction("Index", "Home", new { area = "" });

            return null;
        }

        public async Task<IActionResult> Index()
        {
            var kontrol = AdminKontrol();
            if (kontrol != null) return kontrol;

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var dosyalar = new List<JsonElement>();
            var kategoriler = new List<JsonElement>();

            var dosyaResponse = await client.GetAsync("/api/Dosya");
            if (dosyaResponse.IsSuccessStatusCode)
            {
                var json = await dosyaResponse.Content.ReadAsStringAsync();
                dosyalar = JsonSerializer.Deserialize<List<JsonElement>>(json);
            }

            var kategoriResponse = await client.GetAsync("/api/Kategori");
            if (kategoriResponse.IsSuccessStatusCode)
            {
                var json = await kategoriResponse.Content.ReadAsStringAsync();
                kategoriler = JsonSerializer.Deserialize<List<JsonElement>>(json);
            }

            ViewBag.Dosyalar = dosyalar;
            ViewBag.Kategoriler = kategoriler;
            ViewBag.AdSoyad = SessionHelper.GetAdSoyad(_httpContextAccessor);
            ViewBag.ToplamDosya = dosyalar.Count;
            ViewBag.ToplamKategori = kategoriler.Count;

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> KategoriEkle()
        {
            var kontrol = AdminKontrol();
            if (kontrol != null) return kontrol;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> KategoriEkle(string ad, string aciklama)
        {
            var kontrol = AdminKontrol();
            if (kontrol != null) return kontrol;

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var data = new { ad, aciklama };
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/Kategori", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Hata = "Kategori eklenemedi!";
                return View();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> KategoriSil(int id)
        {
            var kontrol = AdminKontrol();
            if (kontrol != null) return kontrol;

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            await client.DeleteAsync($"/api/Kategori/{id}");

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> DosyaSil(int id)
        {
            var kontrol = AdminKontrol();
            if (kontrol != null) return kontrol;

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            await client.DeleteAsync($"/api/Dosya/{id}");

            return RedirectToAction("Index");
        }
    }
}