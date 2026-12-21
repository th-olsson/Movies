using Movies.Core.DTOs;

namespace Movies.Contracts
{
    public interface IAuthService
    {
        TokenDto Login(LoginDto loginDto);
    }
}
