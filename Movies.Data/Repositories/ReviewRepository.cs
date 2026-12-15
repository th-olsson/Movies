using Microsoft.EntityFrameworkCore;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;
using Movies.Core.Paging;
using Movies.Data.Extensions;

namespace Movies.Data.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        private readonly MovieApiContext _context;

        public ReviewRepository(MovieApiContext context)
        {
            _context = context;
        }

        private IQueryable<Review> Query(bool trackChanges) =>
            trackChanges ? _context.Review : _context.Review.AsNoTracking();

        public async Task<PagedResult<Review>> GetByMovieIdAsync(int movieId, PagingParameters parameters, bool trackChanges = false) =>
            await Query(trackChanges)
                .Where(r => r.MovieId == movieId)
                .OrderBy(r => r.Id)
                .ToPagedResultAsync(parameters);

        public async Task<Review?> GetAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges).FirstOrDefaultAsync(r => r.Id == id);

        public async Task<int> CountByMovieIdAsync(int movieId) =>
            await _context.Review.CountAsync(r => r.MovieId == movieId);

        public void Add(Review review) => _context.Review.Add(review);
        public void Remove(Review review) => _context.Review.Remove(review);
    }
}