using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Data;

namespace Movies.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly MovieApiContext _context;
        public MoviesController(MovieApiContext context)
        {
            _context = context;
        }

        // GET: api/Movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies([FromQuery] string? genre, [FromQuery] int? year, [FromQuery] string? actor)
        {
            var query = _context.Movie.AsQueryable();
            
            if (!string.IsNullOrEmpty(genre))
            {
                query = query.Where(m => m.Genres.Any(g => g.Name == genre));
            }

            if (year.HasValue)
            {
                query = query.Where(m => m.Year == year.Value);
            }

            if (!string.IsNullOrEmpty(actor))
            {
                query = query.Where(m => m.Actors.Any(a => a.Name == actor));
            }

            var movies = await query
                .Select(m => new MovieDto
                {
                    Id = m.Id,
                    Title = m.Title,
                    Year = m.Year,
                    Duration = m.Duration
                })
                .ToListAsync();

            return Ok(movies);
        }

        // GET: api/Movies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await _context.Movie
              .Where(m => m.Id == id)
              .Select(m => new MovieDto
              {
                  Id = m.Id,
                  Title = m.Title,
                  Year = m.Year,
                  Duration = m.Duration
              })
              .FirstOrDefaultAsync();

            if (movie == null) return NotFound();

            return Ok(movie);
        }

        // GET: api/Movies/5/details
        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            var movie = await _context.Movie
              .Where(m => m.Id == id)
              .Select(m => new MovieDetailDto
              {
                  // Film data
                  Id = m.Id,
                  Title = m.Title,
                  Year = m.Year,
                  Duration = m.Duration,
                  // Movie details
                  Synopsis = m.MovieDetails != null ? m.MovieDetails.Synopsis : null,
                  Language = m.MovieDetails != null ? m.MovieDetails.Language : null,
                  Budget = m.MovieDetails != null ? m.MovieDetails.Budget : null,
                  // Relationships
                  Reviews = m.Reviews.Select(r => new ReviewDto
                  {
                      Id = r.Id,
                      ReviewerName = r.ReviewerName,
                      Rating = r.Rating,
                      Comment = r.Comment
                  }).ToList(),
                  Actors = m.Actors.Select(a => new ActorDto
                  {
                      Id = a.Id,
                      Name = a.Name,
                      BirthYear = a.BirthYear
                  }).ToList(),
                  Genres = m.Genres.Select(g => g.Name).ToList()
              })
              .FirstOrDefaultAsync();

            if (movie == null) return NotFound();

            return Ok(movie);
        }

        // PUT: api/Movies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateDto)
        {
            var movie = await _context.Movie.FindAsync(id);

            if (movie == null) return NotFound();

            movie.Title = updateDto.Title;
            movie.Year = updateDto.Year;
            movie.Duration = updateDto.Duration;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Movies
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto createDto)
        {
            var movie = new Movie
            {
                Title = createDto.Title,
                Year = createDto.Year,
                Duration = createDto.Duration
            };

            _context.Movie.Add(movie);
            await _context.SaveChangesAsync();

            var movieDto = new MovieDto
            {
                Id = movie.Id,
                Title = movie.Title,
                Year = movie.Year,
                Duration = movie.Duration
            };

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movieDto);
        }

        // DELETE: api/Movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movie.FindAsync(id);

            if (movie == null) return NotFound();

            _context.Movie.Remove(movie);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
