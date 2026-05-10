using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Dtos;

public record RegisterRequest(string DisplayName, string Email, string Password, string Instrument, string Bio, UserRole Role);
