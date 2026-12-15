using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Contracts
{
    public interface IGenreService
    {
        Task<PagedResult<GenreDto>> GetGenresAsync(PagingParameters parameters);
    }
}