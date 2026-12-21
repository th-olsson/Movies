using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// A protected endpoint that requires a valid JWT.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiVersion("1.0")]
    [ApiVersion("2.0")]
    [Authorize]
    [Produces("application/json")]
    public class SecureDataController : ControllerBase
    {
        /// <summary>
        /// Returns a greeting to the logged-in user.
        /// </summary>
        /// <response code="200">The token is valid.</response>
        /// <response code="401">The token is missing, invalid or expired.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult GetSecureData()
        {
            // The name claim from the token
            var userName = User.Identity?.Name;

            return Ok(new { Message = $"Congratulations {userName}, you have reached a protected endpoint!" });
        }
    }
}
