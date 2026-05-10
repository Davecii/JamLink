using JamLink.Maui.Dtos;
using JamLink.Maui.Models;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.Services;

public class AuthService(InMemoryJamLinkDataStore dataStore, IUserContextService userContextService) : IAuthService
{
    public Task<UserDto> RegisterAsync(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.DisplayName))
        {
            throw new ArgumentException("Display name is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ArgumentException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || request.Password.Length < 6)
        {
            throw new ArgumentException("Password must be at least 6 characters.");
        }

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (dataStore.Users.Any(user => user.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var user = new User
        {
            DisplayName = request.DisplayName.Trim(),
            Email = normalizedEmail,
            Password = request.Password,
            Instrument = request.Instrument.Trim(),
            Bio = request.Bio.Trim(),
            Role = request.Role
        };

        dataStore.Users.Add(user);

        var dto = MapUser(user);
        userContextService.SetCurrentUser(dto);

        return Task.FromResult(dto);
    }

    public Task<UserDto> LoginAsync(LoginRequest request)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = dataStore.Users.FirstOrDefault(candidate =>
            candidate.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
            candidate.Password == request.Password);

        if (user is null)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        var dto = MapUser(user);
        userContextService.SetCurrentUser(dto);

        return Task.FromResult(dto);
    }

    public Task LogoutAsync()
    {
        userContextService.Clear();
        return Task.CompletedTask;
    }

    private static UserDto MapUser(User user)
    {
        return new UserDto(user.Id, user.DisplayName, user.Email, user.Instrument, user.Bio, user.Role);
    }
}
