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

        public async Task<IEnumerable<Movie>> GetAllAsync(bool trackChanges = false) =>
            await Query(trackChanges).ToListAsync();

        public async Task<Movie?> GetAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges).FirstOrDefaultAsync(m => m.Id == id);

        public async Task<Movie?> GetWithActorsAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges)
            .Include(m => m.Actors)
            .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<bool> AnyAsync(int id) =>
            await _context.Movie.AnyAsync(m => m.Id == id);

        public void Add(Movie movie) => _context.Movie.Add(movie);
        public void Update(Movie movie) => _context.Movie.Update(movie);
        public void Remove(Movie movie) => _context.Movie.Remove(movie);
    }
}