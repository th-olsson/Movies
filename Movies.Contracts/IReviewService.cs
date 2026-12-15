using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Contracts
{
    public interface IReviewService
    {
        Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters parameters);
        Task<ReviewDto> GetReviewAsync(int id);
        Task<ReviewDto> CreateReviewAsync(int movieId, ReviewCreateDto createDto);
        Task DeleteReviewAsync(int id);
    }
}