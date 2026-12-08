using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;
using System.Diagnostics;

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

        // GET: api/Actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
        {
            var actors = await _serviceManager.ActorService.GetActorsAsync();

            return Ok(actors);
        }

        // GET: api/Actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _serviceManager.ActorService.GetActorAsync(id);

            if (actor == null) return NotFound();

            return Ok(actor);
        }

        // PUT: api/Actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto updateDto)
        {
            var updated = await _serviceManager.ActorService.UpdateActorAsync(id, updateDto);

            if (!updated) return NotFound();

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
            var result = await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

            return result switch
            {
                AddActorToMovieResult.NotFound => NotFound(),
                AddActorToMovieResult.AlreadyAdded => Conflict("Actor is already associated with the movie."),
                AddActorToMovieResult.Success => NoContent(),
                _ => throw new UnreachableException("Unexpected result from AddActorToMovieAsync")
            };
        }

        // DELETE: api/Actors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            var deleted = await _serviceManager.ActorService.DeleteActorAsync(id);

            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}