using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Core.Exceptions;
using Movies.Core.Paging;

namespace Movies.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<ReviewDto>> GetReviewsAsync(int movieId, PagingParameters parameters)
        {
            await EnsureMovieExistsAsync(movieId);

            var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId, parameters);

            return reviews.Map(r => ToDto(r));
        }

        public async Task<ReviewDto> GetReviewAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id)
                ?? throw new NotFoundException(nameof(Review), id);

            return ToDto(review);
        }

        public async Task<ReviewDto> CreateReviewAsync(int movieId, ReviewCreateDto createDto)
        {
            await EnsureMovieExistsAsync(movieId);

            var review = new Review
            {
                ReviewerName = createDto.ReviewerName,
                Comment = createDto.Comment,
                Rating = createDto.Rating,
                MovieId = movieId
            };

            _unitOfWork.Reviews.Add(review);
            await _unitOfWork.CompleteAsync();

            return ToDto(review);
        }

        public async Task DeleteReviewAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id, trackChanges: true)
                ?? throw new NotFoundException(nameof(Review), id);

            _unitOfWork.Reviews.Remove(review);
            await _unitOfWork.CompleteAsync();
        }

        private async Task EnsureMovieExistsAsync(int movieId)
        {
            if (!await _unitOfWork.Movies.AnyAsync(movieId))
                throw new NotFoundException(nameof(Movie), movieId);
        }

        private static ReviewDto ToDto(Review review) => new()
        {
            Id = review.Id,
            ReviewerName = review.ReviewerName,
            Comment = review.Comment,
            Rating = review.Rating
        };
    }
}