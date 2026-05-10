using JamLink.Maui.Dtos;

namespace JamLink.Maui.Services.Interfaces;

public interface IUserContextService
{
    UserDto? CurrentUser { get; }
    bool IsSignedIn { get; }
    void SetCurrentUser(UserDto user);
    void Clear();
}
