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
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ReviewsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        // GET: api/v1/Movies/5/Reviews?page=1&pageSize=10
        [HttpGet("/api/v{version:apiVersion}/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(
            int movieId, [FromQuery] PagingParameters parameters)
        {
            var reviews = await _serviceManager.ReviewService.GetReviewsAsync(movieId, parameters);

            return Ok(reviews);
        }

        // GET: api/v1/Reviews/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _serviceManager.ReviewService.GetReviewAsync(id);

            return Ok(review);
        }

        // POST: api/v1/Movies/5/Reviews
        [HttpPost("/api/v{version:apiVersion}/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(ReviewCreateDto createDto, int movieId)
        {
            var review = await _serviceManager.ReviewService.CreateReviewAsync(movieId, createDto);

            // Pass the version explicitly so the Location header points to the same API version
            return CreatedAtAction(nameof(GetReview), new { id = review.Id, version = RouteData.Values["version"] }, review);
        }

        // DELETE: api/v1/Reviews/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReview(int id)
        {
            await _serviceManager.ReviewService.DeleteReviewAsync(id);

            return NoContent();
        }
    }
}