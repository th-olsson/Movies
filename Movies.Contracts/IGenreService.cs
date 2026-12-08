using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IGenreService
    {
        Task<IEnumerable<GenreDto>> GetGenresAsync();
    }
}