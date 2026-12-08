using Movies.Core.Entities;

namespace Movies.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId, bool trackChanges = false);
        Task<Review?> GetAsync(int id, bool trackChanges = false);
        void Add(Review review);
        void Remove(Review review);
    }
}