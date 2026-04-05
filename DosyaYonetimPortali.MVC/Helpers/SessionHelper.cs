namespace DosyaYonetimPortali.MVC.Helpers
{
    public static class SessionHelper
    {
        public static void SetToken(IHttpContextAccessor httpContextAccessor, string token)
        {
            httpContextAccessor.HttpContext.Session.SetString("Token", token);
        }

        public static string GetToken(IHttpContextAccessor httpContextAccessor)
        {
            return httpContextAccessor.HttpContext.Session.GetString("Token");
        }

        public static void SetRole(IHttpContextAccessor httpContextAccessor, string role)
        {
            httpContextAccessor.HttpContext.Session.SetString("Role", role);
        }

        public static string GetRole(IHttpContextAccessor httpContextAccessor)
        {
            return httpContextAccessor.HttpContext.Session.GetString("Role");
        }

        public static void SetAdSoyad(IHttpContextAccessor httpContextAccessor, string adSoyad)
        {
            httpContextAccessor.HttpContext.Session.SetString("AdSoyad", adSoyad);
        }

        public static string GetAdSoyad(IHttpContextAccessor httpContextAccessor)
        {
            return httpContextAccessor.HttpContext.Session.GetString("AdSoyad");
        }

        public static void ClearSession(IHttpContextAccessor httpContextAccessor)
        {
            httpContextAccessor.HttpContext.Session.Clear();
        }

        public static bool IsLoggedIn(IHttpContextAccessor httpContextAccessor)
        {
            return !string.IsNullOrEmpty(httpContextAccessor.HttpContext.Session.GetString("Token"));
        }

        public static bool IsAdmin(IHttpContextAccessor httpContextAccessor)
        {
            return httpContextAccessor.HttpContext.Session.GetString("Role") == "Admin";
        }
    }
}