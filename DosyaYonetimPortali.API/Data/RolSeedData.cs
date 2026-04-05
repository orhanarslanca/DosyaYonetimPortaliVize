using DosyaYonetimPortali.API.Models;
using Microsoft.AspNetCore.Identity;

namespace DosyaYonetimPortali.API.Data
{
    public static class RolSeedData
    {
        public static async Task RolleriOlustur(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager = null)
        {
            string[] roller = { "Admin", "User" };

            foreach (var rol in roller)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }
    }
}