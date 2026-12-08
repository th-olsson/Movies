using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;

namespace Movies.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReviewService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ReviewDto>?> GetReviewsAsync(int movieId)
        {
            var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

            if (!movieExists) return null;

            var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId);

            return reviews.Select(r => ToDto(r));
        }

        public async Task<ReviewDto?> GetReviewAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id);

            return review == null ? null : ToDto(review);
        }

        public async Task<ReviewDto?> CreateReviewAsync(int movieId, ReviewCreateDto createDto)
        {
            var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

            if (!movieExists) return null;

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

        public async Task<bool> DeleteReviewAsync(int id)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id, trackChanges: true);

            if (review == null) return false;

            _unitOfWork.Reviews.Remove(review);
            await _unitOfWork.CompleteAsync();

            return true;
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