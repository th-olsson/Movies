using Microsoft.AspNetCore.Mvc;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;

namespace Movies.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public GenresController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Genres
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenreDto>>> GetGenres()
        {
            var genres = await _unitOfWork.Genres.GetAllAsync();

            var genreDtos = genres.Select(g => new GenreDto
            {
                Id = g.Id,
                Name = g.Name
            });

            return Ok(genreDtos);
        }
    }
}
