using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Core.Exceptions;
using Movies.Core.Paging;
using Movies.Core.Rules;

namespace Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MovieService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<MovieDto>> GetMoviesAsync(MovieQueryParameters parameters)
        {
            var movies = await _unitOfWork.Movies.GetAllAsync(parameters);

            return movies.Map(m => ToDto(m));
        }

        public async Task<MovieDto> GetMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id)
                ?? throw new NotFoundException(nameof(Movie), id);

            return ToDto(movie);
        }

        public async Task<MovieDetailDto> GetMovieDetailsAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetWithDetailsAsync(id)
                ?? throw new NotFoundException(nameof(Movie), id);

            return new MovieDetailDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration,
                Synopsis = movie.MovieDetails?.Synopsis,
                Language = movie.MovieDetails?.Language,
                Budget = movie.MovieDetails?.Budget,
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
            if (await _unitOfWork.Movies.TitleExistsAsync(createDto.Title))
                throw new ConflictException($"A movie with the title '{createDto.Title}' already exists.");

            var genreIds = createDto.GenreIds.Distinct().ToList();
            var genres = await _unitOfWork.Genres.GetByIdsAsync(genreIds);

            var missingIds = genreIds.Except(genres.Select(g => g.Id)).ToList();
            if (missingIds.Count > 0)
                throw new BadRequestException(
                    $"Genre(s) with id {string.Join(", ", missingIds)} do not exist.");

            var isDocumentary = genres.Any(g => g.Name == MovieRules.DocumentaryGenre);
            if (isDocumentary && createDto.Budget > MovieRules.MaxDocumentaryBudget)
                throw new BadRequestException(
                    $"A documentary cannot have a budget over {MovieRules.MaxDocumentaryBudget}.");

            var movie = new Movie
            {
                Title = createDto.Title,
                Year = createDto.Year,
                Duration = createDto.Duration,
                Genres = genres,
                MovieDetails = CreateDetails(createDto)
            };

            _unitOfWork.Movies.Add(movie);
            await _unitOfWork.CompleteAsync();

            return ToDto(movie);
        }

        public async Task UpdateMovieAsync(int id, MovieUpdateDto updateDto)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id, trackChanges: true)
                ?? throw new NotFoundException(nameof(Movie), id);

            if (await _unitOfWork.Movies.TitleExistsAsync(updateDto.Title, id))
                throw new ConflictException($"A movie with the title '{updateDto.Title}' already exists.");

            movie.Title = updateDto.Title;
            movie.Year = updateDto.Year;
            movie.Duration = updateDto.Duration;

            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteMovieAsync(int id)
        {
            var movie = await _unitOfWork.Movies.GetAsync(id, trackChanges: true)
                ?? throw new NotFoundException(nameof(Movie), id);

            _unitOfWork.Movies.Remove(movie);
            await _unitOfWork.CompleteAsync();
        }

        // Creates details only if the client sent at least one of the fields
        private static MovieDetails? CreateDetails(MovieCreateDto dto)
        {
            if (dto.Synopsis == null && dto.Language == null && dto.Budget == null)
                return null;

            return new MovieDetails
            {
                Synopsis = dto.Synopsis ?? string.Empty,
                Language = dto.Language ?? string.Empty,
                Budget = dto.Budget ?? 0
            };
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