using Microsoft.EntityFrameworkCore;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;
using Movies.Core.Paging;
using Movies.Data.Extensions;

namespace Movies.Data.Repositories
{
    public class ActorRepository : IActorRepository
    {
        private readonly MovieApiContext _context;

        public ActorRepository(MovieApiContext context)
        {
            _context = context;
        }

        private IQueryable<Actor> Query(bool trackChanges) =>
            trackChanges ? _context.Actor : _context.Actor.AsNoTracking();

        public async Task<PagedResult<Actor>> GetAllAsync(PagingParameters parameters, bool trackChanges = false) =>
            await Query(trackChanges)
                .OrderBy(a => a.Id)
                .ToPagedResultAsync(parameters);

        public async Task<Actor?> GetAsync(int id, bool trackChanges = false) =>
            await Query(trackChanges).FirstOrDefaultAsync(a => a.Id == id);

        public async Task<bool> AnyAsync(int id) =>
            await _context.Actor.AnyAsync(a => a.Id == id);

        public void Add(Actor actor) => _context.Actor.Add(actor);
        public void Update(Actor actor) => _context.Actor.Update(actor);
        public void Remove(Actor actor) => _context.Actor.Remove(actor);
    }
}