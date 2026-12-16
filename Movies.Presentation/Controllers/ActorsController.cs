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
    public class ActorsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ActorsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/v1/Actors?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
            [FromQuery] PagingParameters parameters)
        {
            var actors = await _serviceManager.ActorService.GetActorsAsync(parameters);

            return Ok(actors);
        }

        // GET: api/v1/Actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _serviceManager.ActorService.GetActorAsync(id);

            return Ok(actor);
        }

        // PUT: api/v1/Actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto updateDto)
        {
            await _serviceManager.ActorService.UpdateActorAsync(id, updateDto);

            return NoContent();
        }

        // POST: api/v1/Actors
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createDto)
        {
            var actor = await _serviceManager.ActorService.CreateActorAsync(createDto);

            // Pass the version explicitly so the Location header points to the same API version
            return CreatedAtAction(nameof(GetActor), new { id = actor.Id, version = RouteData.Values["version"] }, actor);
        }

        // POST: api/v1/Movies/5/Actors/3
        [HttpPost("/api/v{version:apiVersion}/Movies/{movieId}/Actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

            return NoContent();
        }

        // DELETE: api/v1/Actors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            await _serviceManager.ActorService.DeleteActorAsync(id);

            return NoContent();
        }
    }
}