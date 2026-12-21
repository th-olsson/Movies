using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// Log in to get a JWT for the protected endpoints.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersionNeutral]
    [AllowAnonymous]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly IServiceManager _serviceManager;
        public AuthController(IServiceManager serviceManager)
        {
            _serviceManager = serviceManager;
        }

        /// <summary>
        /// Logs in and returns a JWT.
        /// </summary>
        /// <param name="loginDto">The username and password.</param>
        /// <remarks>
        /// Send the token in the Authorization header as `Bearer {token}`. In Scalar, paste it under Authentication.
        /// </remarks>
        /// <response code="200">Returns the token and when it expires.</response>
        /// <response code="400">The request is invalid.</response>
        /// <response code="401">The username or password is wrong.</response>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public ActionResult<TokenDto> Login(LoginDto loginDto)
        {
            var token = _serviceManager.AuthService.Login(loginDto);

            return Ok(token);
        }
    }
}
