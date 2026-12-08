using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Data;

namespace Movies.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActorsController : ControllerBase
    {
        private readonly MovieApiContext _context;
        public ActorsController(MovieApiContext context)
        {
            _context = context;
        }

        // GET: api/Actors
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDto>>> GetActors()
        {
            var actors = await _context.Actor
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                })
                .ToListAsync();

            return Ok(actors);
        }

        // GET: api/Actors/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActorDto>> GetActor(int id)
        {
            var actor = await _context.Actor
                .Where(a => a.Id == id)
                .Select(a => new ActorDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    BirthYear = a.BirthYear
                })
                .FirstOrDefaultAsync();

            if (actor == null) return NotFound();

            return Ok(actor);
        }

        // PUT: api/Actors/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActor(int id, ActorUpdateDto updateDto)
        {
            var actor = await _context.Actor.FindAsync(id);

            if (actor == null) return NotFound();

            actor.Name = updateDto.Name;
            actor.BirthYear = updateDto.BirthYear;

            await _context.SaveChangesAsync();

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

            _context.Actor.Add(actor);
            await _context.SaveChangesAsync();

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
            var movie = await _context.Movie.Include(m => m.Actors).FirstOrDefaultAsync(m => m.Id == movieId);
            var actor = await _context.Actor.FindAsync(actorId);

            if (movie == null || actor == null) return NotFound();
            if (movie.Actors.Any(a => a.Id == actorId)) return Conflict("Actor is already associated with the movie.");

            movie.Actors.Add(actor);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Actors/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActor(int id)
        {
            var actor = await _context.Actor.FindAsync(id);

            if (actor == null) return NotFound();

            _context.Actor.Remove(actor);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
