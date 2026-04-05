using DosyaYonetimPortali.MVC.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace DosyaYonetimPortali.MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthController(IHttpClientFactory httpClientFactory, IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string password)
        {
            var client = _httpClientFactory.CreateClient("API");

            var loginData = new { email, password };
            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/Auth/login", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Hata = "Email veya şifre hatalı!";
                return View();
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<JsonElement>(jsonResponse);

            var token = result.GetProperty("token").GetString();
            var role = result.GetProperty("role").GetString();
            var adSoyad = result.GetProperty("adSoyad").GetString();

            SessionHelper.SetToken(_httpContextAccessor, token);
            SessionHelper.SetRole(_httpContextAccessor, role);
            SessionHelper.SetAdSoyad(_httpContextAccessor, adSoyad);

            if (role == "Admin")
                return RedirectToAction("Index", "Home", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            if (SessionHelper.IsLoggedIn(_httpContextAccessor))
                return RedirectToAction("Index", "Home");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(string adSoyad, string email, string password)
        {
            var client = _httpClientFactory.CreateClient("API");

            var registerData = new { adSoyad, email, password };
            var json = JsonSerializer.Serialize(registerData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("/api/Auth/register", content);

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Hata = "Kayıt işlemi başarısız!";
                return View();
            }

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            SessionHelper.ClearSession(_httpContextAccessor);
            return RedirectToAction("Login");
        }
    }
}