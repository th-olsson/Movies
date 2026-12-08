using Microsoft.EntityFrameworkCore;

namespace Movies.Data
{
    public class MovieApiContext(DbContextOptions<MovieApiContext> options) : DbContext(options)
    {
        public DbSet<Movies.Core.Entities.Movie> Movie { get; set; } = default!;
        public DbSet<Movies.Core.Entities.Actor> Actor { get; set; } = default!;
        public DbSet<Movies.Core.Entities.Review> Review { get; set; } = default!;
        public DbSet<Movies.Core.Entities.Genre> Genre { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movies.Core.Entities.Genre>().HasData(
                new Movies.Core.Entities.Genre { Id = 1, Name = "Drama" },
                new Movies.Core.Entities.Genre { Id = 2, Name = "Crime" },
                new Movies.Core.Entities.Genre { Id = 3, Name = "Action" },
                new Movies.Core.Entities.Genre { Id = 4, Name = "Sci-Fi" },
                new Movies.Core.Entities.Genre { Id = 5, Name = "Thriller" },
                new Movies.Core.Entities.Genre { Id = 6, Name = "Comedy" },
                new Movies.Core.Entities.Genre { Id = 7, Name = "Adventure" }
            );
        }
    }
}

