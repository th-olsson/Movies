using Microsoft.AspNetCore.Mvc;
using Movies.Core.DomainContracts;
using Movies.Core.DTOs;
using Movies.Core.Entities;

namespace Movies.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        public ReviewsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Movies/5/Reviews
        [HttpGet("/api/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviews(int movieId)
        {
            var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

            if (!movieExists) return NotFound();

            var reviews = await _unitOfWork.Reviews.GetByMovieIdAsync(movieId);

            var reviewDtos = reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            });

            return Ok(reviewDtos);
        }

        // GET: api/Reviews/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _unitOfWork.Reviews.GetAsync(id);

            if (review == null) return NotFound();

            var reviewDto = new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            };

            return Ok(reviewDto);
        }

        // POST: api/Movies/5/Reviews
        [HttpPost("/api/Movies/{movieId}/Reviews")]
        public async Task<ActionResult<ReviewDto>> PostReview(ReviewCreateDto createDto, int movieId)
        {
            var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

            if (!movieExists) return NotFound();

            var review = new Review
            {
                ReviewerName = createDto.ReviewerName,
                Comment = createDto.Comment,
                Rating = createDto.Rating,
                MovieId = movieId
            };

            _unitOfWork.Reviews.Add(review);
            await _unitOfWork.CompleteAsync();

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
            var review = await _unitOfWork.Reviews.GetAsync(id, trackChanges: true);

            if (review == null) return NotFound();

            _unitOfWork.Reviews.Remove(review);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }
    }
}
