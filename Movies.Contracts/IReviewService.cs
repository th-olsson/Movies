using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>?> GetReviewsAsync(int movieId);
        Task<ReviewDto?> GetReviewAsync(int id);
        Task<ReviewDto?> CreateReviewAsync(int movieId, ReviewCreateDto createDto);
        Task<bool> DeleteReviewAsync(int id);
    }
}