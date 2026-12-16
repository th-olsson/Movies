using Movies.Core.Entities;
using Movies.Core.Paging;

namespace Movies.Core.DomainContracts
{
    public interface IMovieRepository
    {
        Task<PagedResult<Movie>> GetAllAsync(MovieQueryParameters parameters, bool trackChanges = false, bool includeGenres = false);
        Task<Movie?> GetAsync(int id, bool trackChanges = false);
        Task<Movie?> GetWithGenresAsync(int id, bool trackChanges = false);
        Task<Movie?> GetWithActorsAndGenresAsync(int id, bool trackChanges = false);
        Task<Movie?> GetWithDetailsAsync(int id, bool trackChanges = false);
        Task<bool> AnyAsync(int id);
        Task<bool> TitleExistsAsync(string title, int? excludeId = null);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}