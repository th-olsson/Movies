using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;

namespace Movies.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public MoviesController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/Movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovies(
            [FromQuery] string? genre,
            [FromQuery] int? year,
            [FromQuery] string? actor)
        {
            var movies = await _serviceManager.MovieService.GetMoviesAsync(genre, year, actor);

            return Ok(movies);
        }

        // GET: api/Movies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await _serviceManager.MovieService.GetMovieAsync(id);

            if (movie == null) return NotFound();

            return Ok(movie);
        }

        // GET: api/Movies/5/details
        [HttpGet("{id}/details")]
        public async Task<ActionResult<MovieDetailDto>> GetMovieDetails(int id)
        {
            var movieDetails = await _serviceManager.MovieService.GetMovieDetailsAsync(id);

            if (movieDetails == null) return NotFound();

            return Ok(movieDetails);
        }

        // PUT: api/Movies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateDto)
        {
            var updated = await _serviceManager.MovieService.UpdateMovieAsync(id, updateDto);

            if (!updated) return NotFound();

            return NoContent();
        }

        // POST: api/Movies
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto createDto)
        {
            var movie = await _serviceManager.MovieService.CreateMovieAsync(createDto);

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
        }

        // DELETE: api/Movies/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var deleted = await _serviceManager.MovieService.DeleteMovieAsync(id);

            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
