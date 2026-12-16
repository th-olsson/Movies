using Microsoft.EntityFrameworkCore;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;
using Movies.Core.Paging;
using Movies.Data.Extensions;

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

        public async Task<PagedResult<Movie>> GetAllAsync(
            MovieQueryParameters parameters, bool trackChanges = false, bool includeGenres = false)
        {
            var query = Query(trackChanges);

            // Only v2 needs the genres, so v1 avoids the extra join
            if (includeGenres)
                query = query.Include(m => m.Genres);

            if (!string.IsNullOrWhiteSpace(parameters.Genre))
                query = query.Where(m => m.Genres.Any(g => g.Name == parameters.Genre));

            if (parameters.Year.HasValue)
                query = query.Where(m => m.Year == parameters.Year);

            if (!string.IsNullOrWhiteSpace(parameters.Actor))
                query = query.Where(m => m.Actors.Any(a => a.Name == parameters.Actor));

            return await query
                .OrderBy(m => m.Id)
                .ToPagedResultAsync(parameters);
        }

        public async Task<Movie?> GetAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges).FirstOrDefaultAsync(m => m.Id == id);

        public async Task<Movie?> GetWithGenresAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges)
                .Include(m => m.Genres)
                .FirstOrDefaultAsync(m => m.Id == id);

        public async Task<Movie?> GetWithActorsAndGenresAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges)
                .Include(m => m.Actors)
                .Include(m => m.Genres)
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

        public async Task<bool> TitleExistsAsync(string title, int? excludeId = null) =>
            await _context.Movie.AnyAsync(m =>
                m.Title == title && (excludeId == null || m.Id != excludeId));

        public void Add(Movie movie) => _context.Movie.Add(movie);
        public void Update(Movie movie) => _context.Movie.Update(movie);
        public void Remove(Movie movie) => _context.Movie.Remove(movie);
    }
}