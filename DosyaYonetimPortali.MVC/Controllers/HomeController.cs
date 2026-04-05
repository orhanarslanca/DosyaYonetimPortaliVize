using DosyaYonetimPortali.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace DosyaYonetimPortali.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HomeController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> Index()
        {
            if (!SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Login", "Auth");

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
            ViewBag.Role = SessionHelper.GetRole(_httpContextAccessor);

            return View();
        }
    }
}