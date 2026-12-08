using Movies.Core.Entities;

namespace Movies.Core.DomainContracts
{
    public interface IMovieRepository
    {
        Task<IEnumerable<Movie>> GetAllAsync(
            string? genre = null,
            int? year = null,
            string? actor = null,
            bool trackChanges = false);
        Task<Movie?> GetAsync(int id, bool trackChanges = false);
        Task<Movie?> GetWithActorsAsync(int id, bool trackChanges = false);
        Task<Movie?> GetWithDetailsAsync(int id, bool trackChanges = false);
        Task<bool> AnyAsync(int id);
        void Add(Movie movie);
        void Update(Movie movie);
        void Remove(Movie movie);
    }
}