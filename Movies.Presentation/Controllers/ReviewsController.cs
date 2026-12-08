using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;

namespace Movies.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ReviewsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/Movies/5/Reviews
        [HttpGet("/api/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int movieId)
        {
            var reviews = await _serviceManager.ReviewService.GetReviewsAsync(movieId);

            if (reviews == null) return NotFound();

            return Ok(reviews);
        }

        // GET: api/Reviews/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _serviceManager.ReviewService.GetReviewAsync(id);

            if (review == null) return NotFound();

            return Ok(review);
        }

        // POST: api/Movies/5/Reviews
        [HttpPost("/api/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(ReviewCreateDto createDto, int movieId)
        {
            var review = await _serviceManager.ReviewService.CreateReviewAsync(movieId, createDto);

            if (review == null) return NotFound();

            return CreatedAtAction(nameof(GetReview), new { id = review.Id }, review);
        }

        // DELETE: api/Reviews/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            var deleted = await _serviceManager.ReviewService.DeleteReviewAsync(id);

            if (!deleted) return NotFound();

            return NoContent();
        }
    }
}
