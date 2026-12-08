using Movies.Core.Entities;

namespace Movies.Core.DomainContracts
{
    public interface IActorRepository
    {
        Task<IEnumerable<Actor>> GetAllAsync(bool trackChanges = false);
        Task<Actor?> GetAsync(int id, bool trackChanges = false);
        Task<bool> AnyAsync(int id);
        void Add(Actor actor);
        void Update(Actor actor);
        void Remove(Actor actor);
    }
}