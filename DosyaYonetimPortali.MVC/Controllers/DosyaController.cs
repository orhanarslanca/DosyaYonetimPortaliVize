using DosyaYonetimPortali.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text.Json;

namespace DosyaYonetimPortali.MVC.Controllers
{
    public class DosyaController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DosyaController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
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

            var response = await client.GetAsync("/api/Dosya/benimDosyalarim");
            var dosyalar = new List<JsonElement>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                dosyalar = JsonSerializer.Deserialize<List<JsonElement>>(json);
            }

            ViewBag.Dosyalar = dosyalar;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Yukle()
        {
            if (!SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Login", "Auth");

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync("/api/Kategori");
            var kategoriler = new List<JsonElement>();

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                kategoriler = JsonSerializer.Deserialize<List<JsonElement>>(json);
            }

            ViewBag.Kategoriler = kategoriler;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Yukle(IFormFile dosya, int kategoriId)
        {
            if (!SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Login", "Auth");

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            using var form = new MultipartFormDataContent();
            using var fileStream = dosya.OpenReadStream();
            var fileContent = new StreamContent(fileStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(dosya.ContentType);
            form.Add(fileContent, "dosya", dosya.FileName);
            form.Add(new StringContent(kategoriId.ToString()), "kategoriId");

            var response = await client.PostAsync("/api/Dosya/yukle", form);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Hata = "Dosya yükleme başarısız!";
                return View();
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Indir(int id)
        {
            if (!SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Login", "Auth");

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await client.GetAsync($"/api/Dosya/indir/{id}");

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            var fileName = response.Content.Headers.ContentDisposition?.FileName ?? "dosya";

            return File(fileBytes, "application/octet-stream", fileName);
        }

        [HttpPost]
        public async Task<IActionResult> Sil(int id)
        {
            if (!SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Login", "Auth");

            var client = _httpClientFactory.CreateClient("API");
            var token = SessionHelper.GetToken(_httpContextAccessor);
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            await client.DeleteAsync($"/api/Dosya/{id}");

            return RedirectToAction("Index");
        }
    }
}