using Microsoft.EntityFrameworkCore;
using Movies.Core.DomainContracts;
using Movies.Core.Entities;

namespace Movies.Data.Repositories
{
    public class GenreRepository : IGenreRepository
    {
        private readonly MovieApiContext _context;

        public GenreRepository(MovieApiContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Genre>> GetAllAsync() =>
            await _context.Genre
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToListAsync();
    }
}