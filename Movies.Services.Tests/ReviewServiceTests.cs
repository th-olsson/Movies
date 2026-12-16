using Microsoft.Extensions.Time.Testing;
using Moq;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Core.Exceptions;
using Movies.Services;

namespace Movies.Services.Tests
{
    public class ReviewServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<IMovieRepository> _movies = new();
        private readonly Mock<IReviewRepository> _reviews = new();

        // The tests always run "in 2026", regardless of the real date
        private readonly FakeTimeProvider _timeProvider =
            new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

        // System under test
        private readonly ReviewService _sut;

        private readonly ReviewCreateDto _createDto = new()
        {
            ReviewerName = "Anna",
            Comment = "Great movie!",
            Rating = 5
        };

        public ReviewServiceTests()
        {
            _unitOfWork.Setup(u => u.Movies).Returns(_movies.Object);
            _unitOfWork.Setup(u => u.Reviews).Returns(_reviews.Object);

            _sut = new ReviewService(_unitOfWork.Object, _timeProvider);
        }

        [Fact]
        public async Task CreateReviewAsync_OldMovieWithFiveReviews_ThrowsConflictException()
        {
            // Arrange: 26 years old => max 5 reviews
            SetupMovie(year: 2000, reviewCount: 5);

            // Act
            var exception = await Assert.ThrowsAsync<ConflictException>(
                () => _sut.CreateReviewAsync(1, _createDto));

            // Assert
            Assert.Contains("maximum of 5", exception.Message);
            _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        }

        [Fact]
        public async Task CreateReviewAsync_NewMovieWithFiveReviews_AddsReview()
        {
            // Arrange: 6 years old => max 10 reviews
            SetupMovie(year: 2020, reviewCount: 5);

            // Act
            var result = await _sut.CreateReviewAsync(1, _createDto);

            // Assert
            Assert.Equal("Anna", result.ReviewerName);
            _reviews.Verify(r => r.Add(It.IsAny<Review>()), Times.Once);
            _unitOfWork.Verify(u => u.CompleteAsync(), Times.Once);
        }

        private void SetupMovie(int year, int reviewCount)
        {
            var movie = new Movie { Id = 1, Title = "Test Movie", Year = year, Duration = 120 };

            _movies.Setup(r => r.GetAsync(1, It.IsAny<bool>())).ReturnsAsync(movie);
            _reviews.Setup(r => r.CountByMovieIdAsync(1)).ReturnsAsync(reviewCount);
        }
    }
}