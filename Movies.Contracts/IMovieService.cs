using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieDto>> GetMoviesAsync(string? genre, int? year, string? actor);
        Task<MovieDto?> GetMovieAsync(int id);
        Task<MovieDetailDto?> GetMovieDetailsAsync(int id);
        Task<MovieDto> CreateMovieAsync(MovieCreateDto createDto);
        Task<bool> UpdateMovieAsync(int id, MovieUpdateDto updateDto);
        Task<bool> DeleteMovieAsync(int id);
    }
}