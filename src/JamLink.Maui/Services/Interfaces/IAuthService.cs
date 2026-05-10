using JamLink.Maui.Dtos;

namespace JamLink.Maui.Services.Interfaces;

public interface IAuthService
{
    Task<UserDto> RegisterAsync(RegisterRequest request);
    Task<UserDto> LoginAsync(LoginRequest request);
    Task LogoutAsync();
}
