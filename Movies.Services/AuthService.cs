using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Movies.Contracts;
using Movies.Core.DTOs;
using Movies.Core.Exceptions;
using Movies.Core.Settings;

namespace Movies.Services
{
    public class AuthService : IAuthService
    {
        // Hardcoded demo user from the lab. Replace with ASP.NET Core Identity for real users.
        private const string DemoUserName = "admin";
        private const string DemoPassword = "hemligt";
        private const string DemoRole = "Admin";

        private readonly JwtSettings _settings;
        private readonly TimeProvider _timeProvider;

        public AuthService(JwtSettings settings, TimeProvider timeProvider)
        {
            _settings = settings;
            _timeProvider = timeProvider;
        }

        public TokenDto Login(LoginDto loginDto)
        {
            if (loginDto.UserName != DemoUserName || loginDto.Password != DemoPassword)
                throw new UnauthorizedException("Invalid username or password.");

            // Only non-secret data in the claims: the payload can be read by anyone with the token
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, loginDto.UserName),
                new(ClaimTypes.Role, DemoRole)
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiresAt = _timeProvider.GetUtcNow().AddMinutes(_settings.ExpiresInMinutes).UtcDateTime;

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                expires: expiresAt,
                signingCredentials: credentials);

            return new TokenDto
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAt = expiresAt
            };
        }
    }
}
