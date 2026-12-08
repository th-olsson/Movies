using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;

namespace Movies.Services
{
    public class GenreService : IGenreService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GenreService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<GenreDto>> GetGenresAsync()
        {
            var genres = await _unitOfWork.Genres.GetAllAsync();

            return genres.Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name
            });
        }
    }
}