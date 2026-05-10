using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.Services;

public class UserContextService : IUserContextService
{
    public UserDto? CurrentUser { get; private set; }
    public bool IsSignedIn => CurrentUser is not null;

    public void SetCurrentUser(UserDto user)
    {
        CurrentUser = user;
    }

    public void Clear()
    {
        CurrentUser = null;
    }
}
