using Moq;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Core.Exceptions;
using Movies.Services;

namespace Movies.Services.Tests
{
    public class MovieServiceTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly Mock<IMovieRepository> _movies = new();
        private readonly Mock<IGenreRepository> _genres = new();

        // System under test
        private readonly MovieService _sut;

        public MovieServiceTests()
        {
            _unitOfWork.Setup(u => u.Movies).Returns(_movies.Object);
            _unitOfWork.Setup(u => u.Genres).Returns(_genres.Object);

            _sut = new MovieService(_unitOfWork.Object);
        }

        [Fact]
        public async Task GetMovieAsync_UnknownId_ThrowsNotFoundException()
        {
            // Arrange
            _movies.Setup(r => r.GetAsync(99, It.IsAny<bool>()))
                .ReturnsAsync((Movie?)null);

            // Act & Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _sut.GetMovieAsync(99));
        }

        [Fact]
        public async Task CreateMovieAsync_TitleAlreadyExists_ThrowsConflictException()
        {
            // Arrange
            _movies.Setup(r => r.TitleExistsAsync("Inception", It.IsAny<int?>()))
                .ReturnsAsync(true);

            var dto = new MovieCreateDto
            {
                Title = "Inception",
                Year = 2010,
                Duration = 148,
                GenreIds = [1]
            };

            // Act & Assert
            await Assert.ThrowsAsync<ConflictException>(() => _sut.CreateMovieAsync(dto));

            // Nothing should be saved
            _unitOfWork.Verify(u => u.CompleteAsync(), Times.Never);
        }

        [Fact]
        public async Task CreateMovieAsync_UnknownGenreId_ThrowsBadRequestException()
        {
            // Arrange
            _movies.Setup(r => r.TitleExistsAsync(It.IsAny<string>(), It.IsAny<int?>()))
                .ReturnsAsync(false);

            // Only genre 1 exists, genre 99 does not
            _genres.Setup(r => r.GetByIdsAsync(It.IsAny<IEnumerable<int>>()))
                .ReturnsAsync(new List<Genre> { new() { Id = 1, Name = "Drama" } });

            var dto = new MovieCreateDto
            {
                Title = "New Movie",
                Year = 2024,
                Duration = 120,
                GenreIds = [1, 99]
            };

            // Act
            var exception = await Assert.ThrowsAsync<BadRequestException>(
                () => _sut.CreateMovieAsync(dto));

            // Assert
            Assert.Contains("99", exception.Message);
            _unitOfWork.Verify(u => u.CompleteAsync(), Times.Never);
        }
    }
}