using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// Read the available genres.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Produces("application/json")]
    public class GenresController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public GenresController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        /// <summary>
        /// Gets a paged list of genres, sorted by name.
        /// </summary>
        /// <param name="parameters">Paging options.</param>
        /// <response code="200">Returns the genres and paging metadata.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<GenreDto>>> GetGenres(
            [FromQuery] PagingParameters parameters)
        {
            var genres = await _serviceManager.GenreService.GetGenresAsync(parameters);

            return Ok(genres);
        }
    }
}