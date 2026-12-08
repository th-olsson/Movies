using Microsoft.AspNetCore.Mvc;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;

namespace Movies.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public ActorsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
        {
            var actors = await _unitOfWork.Actors.GetAllAsync();

            var actorDtos = actors.Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            });

            return Ok(actorDtos);
        }

        // GET: api/Actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id);

            if (actor == null) return NotFound();

            var actorDto = new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };

            return Ok(actorDto);
        }

        // PUT: api/Actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto updateDto)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id, trackChanges: true);

            if (actor == null) return NotFound();

            actor.Name = updateDto.Name;
            actor.BirthYear = updateDto.BirthYear;

            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // POST: api/Actors
        [HttpPost]
        public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createDto)
        {
            var actor = new Actor
            {
                Name = createDto.Name,
                BirthYear = createDto.BirthYear,
            };

            _unitOfWork.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();

            var actorDto = new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };

            return CreatedAtAction(nameof(GetActor), new { id = actor.Id }, actorDto);
        }

        // POST: api/Movies/5/Actors/3
        [HttpPost("/api/Movies/{movieId}/Actors/{actorId}")]
        public async Task<IActionResult> AddActorToMovie(int movieId, int actorId)
        {
            var movie = await _unitOfWork.Movies.GetWithActorsAsync(movieId, trackChanges: true);
            var actor = await _unitOfWork.Actors.GetAsync(actorId, trackChanges: true);

            if (movie == null || actor == null) return NotFound();
            if (movie.Actors.Any(a => a.Id == actorId)) return Conflict("Actor is already associated with the movie.");

            movie.Actors.Add(actor);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/Actors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            var actor = await _unitOfWork.Actors.GetAsync(id, trackChanges: true);

            if (actor == null) return NotFound();

            _unitOfWork.Actors.Remove(actor);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}
