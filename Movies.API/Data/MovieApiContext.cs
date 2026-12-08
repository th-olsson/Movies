using Microsoft.EntityFrameworkCore;

public class MovieApiContext(DbContextOptions<MovieApiContext> options) : DbContext(options)
{
    public DbSet<Movies.API.Models.Movie> Movie { get; set; } = default!;
    public DbSet<Movies.API.Models.Actor> Actor { get; set; } = default!;
    public DbSet<Movies.API.Models.Review> Review { get; set; } = default!;
    public DbSet<Movies.API.Models.Genre> Genre { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Movies.API.Models.Genre>().HasData(
            new Movies.API.Models.Genre { Id = 1, Name = "Drama" },
            new Movies.API.Models.Genre { Id = 2, Name = "Crime" },
            new Movies.API.Models.Genre { Id = 3, Name = "Action" },
            new Movies.API.Models.Genre { Id = 4, Name = "Sci-Fi" },
            new Movies.API.Models.Genre { Id = 5, Name = "Thriller" },
            new Movies.API.Models.Genre { Id = 6, Name = "Comedy" },
            new Movies.API.Models.Genre { Id = 7, Name = "Adventure" }
        );
    }
}
