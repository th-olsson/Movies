using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Movies.Contracts;
using Movies.Core.Constants;
using Movies.Core.DTOs;
using Movies.Core.Entities;
using Movies.Core.Exceptions;
using Movies.Core.Settings;

namespace Movies.Services
{
    public class AuthService : IAuthService
    {
        private const string FullNameClaimType = "FullName";

        private readonly UserManager<ApplicationUser> _userManager;
        private readonly JwtSettings _settings;
        private readonly TimeProvider _timeProvider;

        public AuthService(
            UserManager<ApplicationUser> userManager,
            JwtSettings settings,
            TimeProvider timeProvider)
        {
            _userManager = userManager;
            _settings = settings;
            _timeProvider = timeProvider;
        }

        public async Task RegisterAsync(RegisterDto registerDto)
        {
            var user = new ApplicationUser
            {
                UserName = registerDto.Email,
                Email = registerDto.Email,
                FullName = registerDto.FullName
            };

            // Identity validates the password rules and hashes the password
            var createResult = await _userManager.CreateAsync(user, registerDto.Password);
            if (!createResult.Succeeded)
                throw ToException(createResult);

            // New users always get the User role, never Admin
            var roleResult = await _userManager.AddToRoleAsync(user, Roles.User);
            if (!roleResult.Succeeded)
            {
                // Don't leave a user without a role behind
                await _userManager.DeleteAsync(user);
                throw ToException(roleResult);
            }
        }

        public async Task<TokenDto> LoginAsync(LoginDto loginDto)
        {
            var user = await _userManager.FindByEmailAsync(loginDto.Email);

            // Same message for unknown email and wrong password, so the API doesn't reveal which emails exist
            if (user is null || !await _userManager.CheckPasswordAsync(user, loginDto.Password))
                throw new UnauthorizedException("Invalid email or password.");

            var roles = await _userManager.GetRolesAsync(user);

            return CreateToken(user, roles);
        }

        private TokenDto CreateToken(ApplicationUser user, IEnumerable<string> roles)
        {
            // Only non-secret data in the claims: the payload can be read by anyone with the token
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id),
                new(JwtRegisteredClaimNames.Email, user.Email!),
                new(ClaimTypes.Name, user.UserName!)
            };

            if (!string.IsNullOrWhiteSpace(user.FullName))
                claims.Add(new Claim(FullNameClaimType, user.FullName));

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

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

        // Duplicate email => 409, everything else (e.g. weak password) => 400
        private static Exception ToException(IdentityResult result)
        {
            var message = string.Join(" ", result.Errors.Select(e => e.Description));
            var isDuplicate = result.Errors.Any(e =>
                e.Code is nameof(IdentityErrorDescriber.DuplicateEmail)
                       or nameof(IdentityErrorDescriber.DuplicateUserName));

            return isDuplicate
                ? new ConflictException(message)
                : new BadRequestException(message);
        }
    }
}