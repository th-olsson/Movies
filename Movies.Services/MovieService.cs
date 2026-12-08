using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;

namespace Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor)
        {
            var movies = await _unitOfWork.Movies.GetAllAsync(genre, year, actor);

            return movies.Select(m => ToDto(m));
        }

        public async Task<MovieDto?> GetMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id);

            return movie == null ? null : ToDto(movie);
        }

        public async Task<MovieDetailDto?> GetMovieDetailsAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetWithDetailsAsync(id);

            if (movie == null) return null;

            return new MovieDetailDto
            {
                // Film data
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                // Movie details
                Synopsis = movie.MovieDetails?.Synopsis,
                Language = movie.MovieDetails?.Language,
                Budget = movie.MovieDetails?.Budget,
                // Relationships
                Reviews = [.. movie.Reviews.Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Rating = r.Rating,
                    Comment = r.Comment
                })],
                Actors = [.. movie.Actors.Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                })],
                Genres = [.. movie.Genres.Select(g => g.Name)]
            };
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateDto createDto)
        {
            var movie = new Movie
            {
                Title = createDto.Title,
                Year = createDto.Year,
                Duration = createDto.Duration
            };

            _unitOfWork.Movies.Add(movie);
            await _unitOfWork.CompleteAsync();

            return ToDto(movie);
        }

        public async Task<bool> UpdateMovieAsync(int id, MovieUpdateDto updateDto)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id, trackChanges: true);

            if (movie == null) return false;

            movie.Title = updateDto.Title;
            movie.Year = updateDto.Year;
            movie.Duration = updateDto.Duration;

            await _unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id, trackChanges: true);

            if (movie == null) return false;

            _unitOfWork.Movies.Remove(movie);
            await _unitOfWork.CompleteAsync();

            return true;
        }

        private static MovieDto ToDto(Movie movie) => new()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Duration = movie.Duration
        };
    }
}