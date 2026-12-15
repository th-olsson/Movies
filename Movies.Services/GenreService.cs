using Movies.Contracts;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Services
{
    public class GenreService : IGenreService
    {
        private readonly IUnitOfWork _unitOfWork;

        public GenreService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<GenreDto>> GetGenresAsync(PagingParameters parameters)
        {
            var genres = await _unitOfWork.Genres.GetAllAsync(parameters);

            return genres.Map(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name
            });
        }
    }
}