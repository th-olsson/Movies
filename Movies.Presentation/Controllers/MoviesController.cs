using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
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
    public class MoviesController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public MoviesController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/v1/Movies
        [HttpGet]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
            [FromQuery] MovieQueryParameters parameters)
        {
            var movies = await _serviceManager.MovieService.GetMoviesAsync(parameters);

            return Ok(movies);
        }

        // GET: api/v2/Movies
        [HttpGet]
        [MapToApiVersion("2.0")]
        public async Task<ActionResult<PagedResult<MovieV2Dto>>> GetMoviesV2(
            [FromQuery] MovieQueryParameters parameters)
        {
            var movies = await _serviceManager.MovieService.GetMoviesV2Async(parameters);

            return Ok(movies);
        }

        // GET: api/v1/Movies/5
        [HttpGet("{id}")]
        [MapToApiVersion("1.0")]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await _serviceManager.MovieService.GetMovieAsync(id);

            return Ok(movie);
        }

        // GET: api/v2/Movies/5
        [HttpGet("{id}")]
        [MapToApiVersion("2.0")]
        public async Task<ActionResult<MovieV2Dto>> GetMovieV2(int id)
        {
            var movie = await _serviceManager.MovieService.GetMovieV2Async(id);

            return Ok(movie);
        }

        // GET: api/v1/Movies/5/details
        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            var movieDetails = await _serviceManager.MovieService.GetMovieDetailsAsync(id);

            return Ok(movieDetails);
        }

        // PUT: api/v1/Movies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateDto)
        {
            await _serviceManager.MovieService.UpdateMovieAsync(id, updateDto);

            return NoContent();
        }

        // PATCH: api/v1/Movies/5
        [HttpPatch("{id}")]
        [Consumes("application/json-patch+json")]
        public async Task<IActionResult> PatchMovie(
            int id,
            [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
        {
            if (patchDocument is null)
                return BadRequest();

            var patchDto = await _serviceManager.MovieService.GetMovieForPatchAsync(id);

            // Invalid operations (e.g. a path that does not exist) end up in ModelState
            patchDocument.ApplyTo(patchDto, error =>
                ModelState.AddModelError(string.Empty, error.ErrorMessage));

            // Validate the patched result against the DTO's data annotations
            TryValidateModel(patchDto);

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            await _serviceManager.MovieService.PatchMovieAsync(id, patchDto);

            return NoContent();
        }

        // POST: api/v1/Movies
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto createDto)
        {
            var movie = await _serviceManager.MovieService.CreateMovieAsync(createDto);

            // Pass the version explicitly so the Location header points to the same API version
            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id, version = RouteData.Values["version"] }, movie);
        }

        // DELETE: api/v1/Movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            await _serviceManager.MovieService.DeleteMovieAsync(id);

            return NoContent();
        }
    }
}