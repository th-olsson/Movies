using Movies.Core.Entities;
using Movies.Core.Paging;

namespace Movies.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<PagedResult<Actor>> GetAllAsync(PagingParameters parameters, bool trackChanges = false);
        Task<Actor?> GetAsync(int id, bool trackChanges = false);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);
    }
}