using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Contracts
{
    public interface IMovieService
    {
        Task<PagedResult<MovieDto>> GetMoviesAsync(MovieQueryParameters parameters);
        Task<MovieDto> GetMovieAsync(int id);
        Task<MovieDetailDto> GetMovieDetailsAsync(int id);
        Task<MoviePatchDto> GetMovieForPatchAsync(int id);
        Task<MovieDto> CreateMovieAsync(MovieCreateDto createDto);
        Task UpdateMovieAsync(int id, MovieUpdateDto updateDto);
        Task PatchMovieAsync(int id, MoviePatchDto patchDto);
        Task DeleteMovieAsync(int id);
    }
}