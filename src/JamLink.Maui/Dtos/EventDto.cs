using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Dtos;

public record EventDto(
    Guid Id,
    string Title,
    string Description,
    string Genre,
    int MaxParticipants,
    DateTime StartTime,
    DateTime EndTime,
    EventStatus Status,
    UserDto Organizer,
    VenueDto Venue,
    SessionTypeDto SessionType,
    int ApprovedParticipantCount);
