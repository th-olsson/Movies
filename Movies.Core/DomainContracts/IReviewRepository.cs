using Movies.Core.Entities;
using Movies.Core.Paging;

namespace Movies.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<PagedResult<Review>> GetByMovieIdAsync(int movieId, PagingParameters parameters, bool trackChanges = false);
        Task<Review?> GetAsync(int id, bool trackChanges = false);
        Task<int> CountByMovieIdAsync(int movieId);
        void Add(Review review);
        void Remove(Review review);
    }
}