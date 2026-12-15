using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ActorsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/Actors?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<PagedResult<ActorDto>>> GetActors(
            [FromQuery] PagingParameters parameters)
        {
            var actors = await _serviceManager.ActorService.GetActorsAsync(parameters);

            return Ok(actors);
        }

        // GET: api/Actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _serviceManager.ActorService.GetActorAsync(id);

            return Ok(actor);
        }

        // PUT: api/Actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto updateDto)
        {
            await _serviceManager.ActorService.UpdateActorAsync(id, updateDto);

            return NoContent();
        }

        // POST: api/Actors
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createDto)
        {
            var actor = await _serviceManager.ActorService.CreateActorAsync(createDto);

            return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actor);
        }

        // POST: api/Movies/5/Actors/3
        [HttpPost("/api/Movies/{movieId}/Actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

            return NoContent();
        }

        // DELETE: api/Actors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            await _serviceManager.ActorService.DeleteActorAsync(id);

            return NoContent();
        }
    }
}