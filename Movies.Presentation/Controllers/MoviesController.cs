using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Movies.Contracts;
using Movies.Core.Constants;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// Manage movies, including their details and genres.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Produces("application/json")]
    public class MoviesController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(IServiceManager serviceManager, ILogger<MoviesController> logger)
        {
            _serviceManager = serviceManager;
            _logger = logger;
        }

        /// <summary>
        /// Gets a paged list of movies, optionally filtered by genre, year or actor.
        /// </summary>
        /// <param name="parameters">Paging and filter options.</param>
        /// <response code="200">Returns the movies and paging metadata.</response>
        [HttpGet]
        [MapToApiVersion("1.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<MovieDto>>> GetMovies(
            [FromQuery] MovieQueryParameters parameters)
        {
            _logger.LogDebug(
                "Getting movies: page {Page}, page size {PageSize}, genre {Genre}, year {Year}, actor {Actor}",
                parameters.Page, parameters.PageSize, parameters.Genre, parameters.Year, parameters.Actor);

            var movies = await _serviceManager.MovieService.GetMoviesAsync(parameters);

            _logger.LogDebug("Returning {Count} of {TotalItems} movies", movies.Data.Count(), movies.Meta.TotalItems);

            return Ok(movies);
        }

        /// <summary>
        /// Gets a paged list of movies with their genres (v2).
        /// </summary>
        /// <param name="parameters">Paging and filter options.</param>
        /// <remarks>
        /// Breaking change from v1: `duration` is renamed to `durationInMinutes`, and `genres` is included.
        /// </remarks>
        /// <response code="200">Returns the movies and paging metadata.</response>
        [HttpGet]
        [MapToApiVersion("2.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<MovieV2Dto>>> GetMoviesV2(
            [FromQuery] MovieQueryParameters parameters)
        {
            _logger.LogDebug(
                "Getting movies (v2): page {Page}, page size {PageSize}, genre {Genre}, year {Year}, actor {Actor}",
                parameters.Page, parameters.PageSize, parameters.Genre, parameters.Year, parameters.Actor);

            var movies = await _serviceManager.MovieService.GetMoviesV2Async(parameters);

            _logger.LogDebug("Returning {Count} of {TotalItems} movies (v2)", movies.Data.Count(), movies.Meta.TotalItems);

            return Ok(movies);
        }

        /// <summary>
        /// Gets a movie by id.
        /// </summary>
        /// <param name="id">The id of the movie.</param>
        /// <response code="200">Returns the movie.</response>
        /// <response code="404">The movie was not found.</response>
        [HttpGet("{id}")]
        [MapToApiVersion("1.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            _logger.LogDebug("Getting movie {MovieId}", id);

            var movie = await _serviceManager.MovieService.GetMovieAsync(id);

            return Ok(movie);
        }

        /// <summary>
        /// Gets a movie by id, including its genres (v2).
        /// </summary>
        /// <param name="id">The id of the movie.</param>
        /// <remarks>
        /// Breaking change from v1: `duration` is renamed to `durationInMinutes`, and `genres` is included.
        /// </remarks>
        /// <response code="200">Returns the movie.</response>
        /// <response code="404">The movie was not found.</response>
        [HttpGet("{id}")]
        [MapToApiVersion("2.0")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieV2Dto>> GetMovieV2(int id)
        {
            _logger.LogDebug("Getting movie {MovieId} (v2)", id);

            var movie = await _serviceManager.MovieService.GetMovieV2Async(id);

            return Ok(movie);
        }

        /// <summary>
        /// Gets a movie with its details, reviews, actors and genres.
        /// </summary>
        /// <param name="id">The id of the movie.</param>
        /// <response code="200">Returns the movie with all related data.</response>
        /// <response code="404">The movie was not found.</response>
        [HttpGet("{id}/details")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            _logger.LogDebug("Getting details for movie {MovieId}", id);

            var movieDetails = await _serviceManager.MovieService.GetMovieDetailsAsync(id);

            return Ok(movieDetails);
        }

        /// <summary>
        /// Replaces the title, year and duration of a movie.
        /// </summary>
        /// <param name="id">The id of the movie.</param>
        /// <param name="updateDto">The new values.</param>
        /// <response code="204">The movie was updated.</response>
        /// <response code="400">The request is invalid.</response>
        /// <response code="404">The movie was not found.</response>
        /// <response code="409">Another movie already has this title.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpPut("{id}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateDto)
        {
            _logger.LogDebug("Updating movie {MovieId}", id);

            await _serviceManager.MovieService.UpdateMovieAsync(id, updateDto);

            return NoContent();
        }

        /// <summary>
        /// Partially updates a movie and its details.
        /// </summary>
        /// <param name="id">The id of the movie.</param>
        /// <param name="patchDocument">The JSON Patch operations to apply.</param>
        /// <remarks>
        /// Uses JSON Patch (RFC 6902). Both the movie and its details can be updated in the same request.
        ///
        /// Example request body:
        ///
        /// ```json
        /// [
        ///   { "op": "replace", "path": "/title", "value": "Inception (Director's Cut)" },
        ///   { "op": "replace", "path": "/details/budget", "value": 170000000 }
        /// ]
        /// ```
        ///
        /// If the movie has no details yet, use `"op": "add"` with `"path": "/details"` and a complete details object.
        /// </remarks>
        /// <response code="204">The movie was updated.</response>
        /// <response code="400">The patch document or the result is invalid, or a business rule was broken.</response>
        /// <response code="404">The movie was not found.</response>
        /// <response code="409">Another movie already has this title.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpPatch("{id}")]
        [Authorize(Roles = Roles.Admin)]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PatchMovie(
            int id,
            [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
        {
            if (patchDocument is null)
                return BadRequest();

            _logger.LogDebug("Patching movie {MovieId} with {OperationCount} operation(s)",
                id, patchDocument.Operations.Count);

            var patchDto = await _serviceManager.MovieService.GetMovieForPatchAsync(id);

            // Invalid operations (e.g. a path that does not exist) end up in ModelState
            patchDocument.ApplyTo(patchDto, error =>
                ModelState.AddModelError(string.Empty, error.ErrorMessage));

            // Validate the patched result against the DTO's data annotations
            TryValidateModel(patchDto);

            if (!ModelState.IsValid)
            {
                _logger.LogDebug("Patch for movie {MovieId} is invalid with {ErrorCount} error(s)",
                    id, ModelState.ErrorCount);

                return ValidationProblem(ModelState);
            }

            await _serviceManager.MovieService.PatchMovieAsync(id, patchDto);

            return NoContent();
        }

        /// <summary>
        /// Creates a new movie.
        /// </summary>
        /// <param name="createDto">The movie to create, with genre ids and optional details.</param>
        /// <remarks>
        /// A documentary cannot have a budget over 1 000 000.
        /// </remarks>
        /// <response code="201">The movie was created.</response>
        /// <response code="400">The request is invalid, a genre does not exist or a business rule was broken.</response>
        /// <response code="409">A movie with this title already exists.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto createDto)
        {
            _logger.LogDebug("Creating movie {Title}", createDto.Title);

            var movie = await _serviceManager.MovieService.CreateMovieAsync(createDto);

            _logger.LogDebug("Created movie {MovieId}", movie.Id);

            // Pass the version explicitly so the Location header points to the same API version
            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id, version = RouteData.Values["version"] }, movie);
        }

        /// <summary>
        /// Deletes a movie.
        /// </summary>
        /// <param name="id">The id of the movie.</param>
        /// <response code="204">The movie was deleted.</response>
        /// <response code="404">The movie was not found.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            _logger.LogDebug("Deleting movie {MovieId}", id);

            await _serviceManager.MovieService.DeleteMovieAsync(id);

            return NoContent();
        }
    }
}