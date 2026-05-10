using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Dtos;

public record UserDto(Guid Id, string DisplayName, string Email, string Instrument, string Bio, UserRole Role);
