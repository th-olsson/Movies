using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Movies.Contracts;
using Movies.Core.DTOs;

namespace Movies.Presentation.Controllers
{
    /// <summary>
    /// Register a user and log in to get a JWT for the protected endpoints.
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
        /// Registers a new user with the User role.
        /// </summary>
        /// <param name="registerDto">The email, password and optional full name.</param>
        /// <response code="201">The user was created. Log in to get a token.</response>
        /// <response code="400">The request is invalid or the password is too weak.</response>
        /// <response code="409">A user with this email already exists.</response>
        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            await _serviceManager.AuthService.RegisterAsync(registerDto);

            return StatusCode(StatusCodes.Status201Created);
        }

        /// <summary>
        /// Logs in and returns a JWT.
        /// </summary>
        /// <param name="loginDto">The email and password.</param>
        /// <remarks>
        /// Send the token in the Authorization header as `Bearer {token}`. In Scalar, paste it under Authentication.
        /// </remarks>
        /// <response code="200">Returns the token and when it expires.</response>
        /// <response code="400">The request is invalid.</response>
        /// <response code="401">The email or password is wrong.</response>
        [HttpPost("login")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<TokenDto>> Login(LoginDto loginDto)
        {
            var token = await _serviceManager.AuthService.LoginAsync(loginDto);

            return Ok(token);
        }
    }
}