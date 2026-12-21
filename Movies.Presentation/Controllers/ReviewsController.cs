using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.Constants;
using Movies.Core.DTOs;
using Movies.Core.Paging;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// Manage reviews of movies.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Produces("application/json")]
    public class ReviewsController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public ReviewsController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        /// <summary>
        /// Gets a paged list of reviews for a movie.
        /// </summary>
        /// <param name="movieId">The id of the movie.</param>
        /// <param name="parameters">Paging options.</param>
        /// <response code="200">Returns the reviews and paging metadata.</response>
        /// <response code="404">The movie was not found.</response>
        [HttpGet("/api/v{version:apiVersion}/Movies/{movieId}/Reviews")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PagedResult<ReviewDto>>> GetReviews(
            int movieId, [FromQuery] PagingParameters parameters)
        {
            var reviews = await _serviceManager.ReviewService.GetReviewsAsync(movieId, parameters);

            return Ok(reviews);
        }

        /// <summary>
        /// Gets a review by id.
        /// </summary>
        /// <param name="id">The id of the review.</param>
        /// <response code="200">Returns the review.</response>
        /// <response code="404">The review was not found.</response>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ReviewDto>> GetReview(int id)
        {
            var review = await _serviceManager.ReviewService.GetReviewAsync(id);

            return Ok(review);
        }

        /// <summary>
        /// Creates a review for a movie.
        /// </summary>
        /// <param name="createDto">The review to create.</param>
        /// <param name="movieId">The id of the movie.</param>
        /// <remarks>
        /// A movie can have at most 10 reviews, or 5 if it is more than 20 years old.
        /// </remarks>
        /// <response code="201">The review was created.</response>
        /// <response code="400">The request is invalid.</response>
        /// <response code="404">The movie was not found.</response>
        /// <response code="409">The movie already has the maximum number of reviews.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        [HttpPost("/api/v{version:apiVersion}/Movies/{movieId}/Reviews")]
        [Authorize]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<ReviewDto>> PostReview(ReviewCreateDto createDto, int movieId)
        {
            var review = await _serviceManager.ReviewService.CreateReviewAsync(movieId, createDto);

            // Pass the version explicitly so the Location header points to the same API version
            return CreatedAtAction(nameof(GetReview), new { id = review.Id, version = RouteData.Values["version"] }, review);
        }

        /// <summary>
        /// Deletes a review.
        /// </summary>
        /// <param name="id">The id of the review.</param>
        /// <response code="204">The review was deleted.</response>
        /// <response code="404">The review was not found.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        /// <response code="403">The user is not an admin.</response>
        [HttpDelete("{id}")]
        [Authorize(Roles = Roles.Admin)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> DeleteReview(int id)
        {
            await _serviceManager.ReviewService.DeleteReviewAsync(id);

            return NoContent();
        }
    }
}