using Microsoft.AspNetCore.Identity;
using Movies.Core.Constants;
using Movies.Core.Entities;

namespace Movies.Data.Seed
{
    public static class IdentitySeeder
    {
        // Creates the roles that don't exist yet. Safe to run on every startup.
        public static async Task SeedRolesAsync(RoleManager<ApplicationRole> roleManager)
        {
            foreach (var roleName in Roles.All)
            {
                if (await roleManager.RoleExistsAsync(roleName))
                    continue;

                var result = await roleManager.CreateAsync(new ApplicationRole(roleName));
                EnsureSucceeded(result, $"Creating role '{roleName}'");
            }
        }

        // Creates the admin user if it doesn't exist and makes sure it has the Admin role
        public static async Task SeedAdminAsync(
            UserManager<ApplicationUser> userManager, string email, string password)
        {
            var admin = await userManager.FindByEmailAsync(email);

            if (admin is null)
            {
                admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "Admin User",
                    EmailConfirmed = true
                };

                // Identity hashes the password, it is never stored in plain text
                var createResult = await userManager.CreateAsync(admin, password);
                EnsureSucceeded(createResult, "Creating the admin user");
            }

            if (!await userManager.IsInRoleAsync(admin, Roles.Admin))
            {
                var roleResult = await userManager.AddToRoleAsync(admin, Roles.Admin);
                EnsureSucceeded(roleResult, "Adding the admin user to the Admin role");
            }
        }

        private static void EnsureSucceeded(IdentityResult result, string action)
        {
            if (!result.Succeeded)
                throw new InvalidOperationException(
                    $"{action} failed: {string.Join(" ", result.Errors.Select(e => e.Description))}");
        }
    }
}