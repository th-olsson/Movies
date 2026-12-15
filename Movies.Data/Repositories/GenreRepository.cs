using Microsoft.EntityFrameworkCore;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;
using Movies.Core.Paging;
using Movies.Data.Extensions;

namespace Movies.Data.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieApiContext _context;

        public GenreRepository(MovieApiContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<Genre>> GetAllAsync(PagingParameters parameters) =>
            await _context.Genre
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToPagedResultAsync(parameters);

        public async Task<List<Genre>> GetByIdsAsync(IEnumerable<int> ids) =>
            await _context.Genre
                .Where(g => ids.Contains(g.Id))
                .ToListAsync();
    }
}