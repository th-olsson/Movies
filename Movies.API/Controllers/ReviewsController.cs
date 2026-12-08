using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Data;

namespace Movies.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly MovieApiContext _context;
        public ReviewsController(MovieApiContext context)
        {
            _context = context;
        }

        // GET: api/Movies/5/Reviews
        [HttpGet("/api/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int movieId)
        {
            var movieExists = await _context.Movie.AnyAsync(m => m.Id == movieId);

            if (!movieExists) return NotFound();

            var reviews = await _context.Review
                .Where(r => r.MovieId == movieId)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                })
                .ToListAsync();

            return Ok(reviews);
        }

        // GET: api/Review/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _context.Review
                .Where(r => r.Id == id)
                .Select(r => new ReviewDto
                {
                    Id = r.Id,
                    ReviewerName = r.ReviewerName,
                    Comment = r.Comment,
                    Rating = r.Rating
                })
                .FirstOrDefaultAsync();

            if (review == null) return NotFound();

            return Ok(review);
        }

        // POST: api/Movies/5/Reviews
        [HttpPost("/api/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(ReviewCreateDto createDto, int movieId)
        {
            var movieExists = await _context.Movie.AnyAsync(m => m.Id == movieId);  

            if (!movieExists) return NotFound();

            var review = new Review
            {
                ReviewerName = createDto.ReviewerName,
                Comment = createDto.Comment,
                Rating = createDto.Rating,
                MovieId = movieId
            };

            _context.Review.Add(review);
            await _context.SaveChangesAsync();

            var reviewDto = new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            };

            return CreatedAtAction(nameof(GetReview), new { id = review.Id }, reviewDto);
        }

        // DELETE: api/Reviews/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var review = await _context.Review.FindAsync(id);

            if (review == null) return NotFound();

            _context.Review.Remove(review);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
