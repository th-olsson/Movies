using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Movies.Core.Entities;

namespace Movies.Data
{
    public class MovieApiContext(DbContextOptions<MovieApiContext> options)
        : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
    {
        public DbSet<Movie> Movie { get; set; } = default!;
        public DbSet<Actor> Actor { get; set; } = default!;
        public DbSet<Review> Review { get; set; } = default!;
        public DbSet<Genre> Genre { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Identity configures its tables (keys, indexes) here, so this must run first
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Movie>()
                .Property(m => m.Title)
                .HasMaxLength(200);

            modelBuilder.Entity<Movie>()
                .HasIndex(m => m.Title)
                .IsUnique();

            modelBuilder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Drama" },
                new Genre { Id = 2, Name = "Crime" },
                new Genre { Id = 3, Name = "Action" },
                new Genre { Id = 4, Name = "Sci-Fi" },
                new Genre { Id = 5, Name = "Thriller" },
                new Genre { Id = 6, Name = "Comedy" },
                new Genre { Id = 7, Name = "Adventure" },
                new Genre { Id = 8, Name = "Documentary" }
            );
        }
    }
}