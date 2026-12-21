using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.Constants;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// Manage actors and their roles in movies.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Produces("application/json")]
    public class ActorsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ActorsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        /// <summary>
        /// Gets a paged list of actors.
        /// </summary>
        /// <param name="parameters">Paging options.</param>
        /// <response code="200">Returns the actors and paging metadata.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
            [FromQuery] PagingParameters parameters)
        {
            var actors = await _serviceManager.ActorService.GetActorsAsync(parameters);

            return Ok(actors);
        }

        /// <summary>
        /// Gets an actor by id.
        /// </summary>
        /// <param name="id">The id of the actor.</param>
        /// <response code="200">Returns the actor.</response>
        /// <response code="404">The actor was not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _serviceManager.ActorService.GetActorAsync(id);

            return Ok(actor);
        }

        /// <summary>
        /// Updates an actor.
        /// </summary>
        /// <param name="id">The id of the actor.</param>
        /// <param name="updateDto">The new values.</param>
        /// <response code="204">The actor was updated.</response>
        /// <response code="400">The request is invalid.</response>
        /// <response code="404">The actor was not found.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpPut("{id}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto updateDto)
        {
            await _serviceManager.ActorService.UpdateActorAsync(id, updateDto);

            return NoContent();
        }

        /// <summary>
        /// Creates a new actor.
        /// </summary>
        /// <param name="createDto">The actor to create.</param>
        /// <response code="201">The actor was created.</response>
        /// <response code="400">The request is invalid.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpPost]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createDto)
        {
            var actor = await _serviceManager.ActorService.CreateActorAsync(createDto);

            // Pass the version explicitly so the Location header points to the same API version
            return CreatedAtAction(nameof(GetActor), new { id = actor.Id, version = RouteData.Values["version"] }, actor);
        }

        /// <summary>
        /// Adds an actor to a movie.
        /// </summary>
        /// <param name="movieId">The id of the movie.</param>
        /// <param name="actorId">The id of the actor.</param>
        /// <remarks>
        /// A documentary can have at most 10 actors.
        /// </remarks>
        /// <response code="204">The actor was added to the movie.</response>
        /// <response code="404">The movie or the actor was not found.</response>
        /// <response code="409">The actor is already in the movie, or the documentary already has the maximum number of actors.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpPost("/api/v{version:apiVersion}/Movies/{movieId}/Actors/{actorId}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

            return NoContent();
        }

        /// <summary>
        /// Deletes an actor.
        /// </summary>
        /// <param name="id">The id of the actor.</param>
        /// <response code="204">The actor was deleted.</response>
        /// <response code="404">The actor was not found.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteActor(int id)
        {
            await _serviceManager.ActorService.DeleteActorAsync(id);

            return NoContent();
        }
    }
}