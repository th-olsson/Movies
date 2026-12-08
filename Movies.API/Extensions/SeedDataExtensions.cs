using Movies.Data;
using Movies.Data.Seed;

namespace Movies.API.Extensions
{
    public static class SeedDataExtensions
    {
        public static async Task SeedDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MovieApiContext>();

            await DbSeeder.SeedAsync(context);
        }
    }
}