using Movies.Core.Entities;

namespace Movies.Core.DomainContracts
{
    public interface IGenreRepository
    {
        Task<IEnumerable<Genre>> GetAllAsync();
    }
}