using Microsoft.AspNetCore.Identity;
using Movies.Core.Entities;
using Movies.Data.Seed;

namespace Movies.API.Extensions
{
    public static class IdentitySeedExtensions
    {
        public static async Task SeedIdentityAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // The roles are needed in every environment, e.g. new users get the User role
            await IdentitySeeder.SeedRolesAsync(roleManager);

            // Admin credentials come from User Secrets (or environment variables), never from source code
            var email = app.Configuration["AdminUser:Email"];
            var password = app.Configuration["AdminUser:Password"];

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                app.Logger.LogWarning("AdminUser:Email or AdminUser:Password is missing. No admin user was seeded.");
                return;
            }

            await IdentitySeeder.SeedAdminAsync(userManager, email, password);
        }
    }
}