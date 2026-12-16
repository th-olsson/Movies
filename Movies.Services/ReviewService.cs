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
        private const int MaxReviews = 10;
        private const int MaxReviewsForOldMovies = 5;
        private const int OldMovieAgeInYears = 20;

        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public ReviewService(IUnitOfWork unitOfWork, TimeProvider timeProvider)
        {
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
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
            var movie = await _unitOfWork.Movies.GetAsync(movieId)
                ?? throw new NotFoundException(nameof(Movie), movieId);

            // TimeProvider instead of DateTime.UtcNow makes the rule testable
            var movieAge = _timeProvider.GetUtcNow().Year - movie.Year;
            var maxReviews = movieAge > OldMovieAgeInYears ? MaxReviewsForOldMovies : MaxReviews;

            var reviewCount = await _unitOfWork.Reviews.CountByMovieIdAsync(movieId);
            if (reviewCount >= maxReviews)
                throw new ConflictException(
                    $"Movie with id {movieId} already has the maximum of {maxReviews} reviews.");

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