using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto registerDto);
        Task<TokenDto> LoginAsync(LoginDto loginDto);
    }
}