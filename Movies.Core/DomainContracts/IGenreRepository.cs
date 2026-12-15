using Movies.Core.Entities;
using Movies.Core.Paging;

namespace Movies.Core.DomainContracts
{
    public interface IGenreRepository
    {
        Task<PagedResult<Genre>> GetAllAsync(PagingParameters parameters);
    }
}