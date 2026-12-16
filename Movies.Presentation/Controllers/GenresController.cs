using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Presentation.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    public class GenresController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public GenresController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/v1/Genres?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResult<GenreDto>>> GetGenres(
            [FromQuery] PagingParameters parameters)
        {
            var genres = await _serviceManager.GenreService.GetGenresAsync(parameters);

            return Ok(genres);
        }
    }
}