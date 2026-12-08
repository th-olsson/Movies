using Microsoft.EntityFrameworkCore;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;

namespace Movies.Data.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieApiContext _context;

        public MovieRepository(MovieApiContext context)
        {
            _context = context;
        }

        private IQueryable<Movie> Query(bool trackChanges) =>
            trackChanges ? _context.Movie : _context.Movie.AsNoTracking();

        public async Task<IEnumerable<Movie>> GetAllAsync(
            string? genre = null,
            int? year = null,
            string? actor = null,
            bool trackChanges = false)
        {
            var query = Query(trackChanges);

            if (!string.IsNullOrWhiteSpace(genre))
                query = query.Where(m => m.Genres.Any(g => g.Name == genre));

            if (year.HasValue)
                query = query.Where(m => m.Year == year);

            if (!string.IsNullOrWhiteSpace(actor))
                query = query.Where(m => m.Actors.Any(a => a.Name == actor));

            return await query.ToListAsync();
        }

        public async Task<Movie?> GetAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges).FirstOrDefaultAsync(m => m.Id == id);

        public async Task<Movie?> GetWithActorsAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges)
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<Movie?> GetWithDetailsAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges)
            .Include(m => m.MovieDetails)
            .Include(m => m.Reviews)
            .Include(m => m.Actors)
            .Include(m => m.Genres)
            .AsSplitQuery()
            .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<bool> AnyAsync(int id) =>
            await _context.Movie.AnyAsync(m => m.Id == id);

        public void Add(Movie movie) => _context.Movie.Add(movie);
        public void Update(Movie movie) => _context.Movie.Update(movie);
        public void Remove(Movie movie) => _context.Movie.Remove(movie);
    }
}