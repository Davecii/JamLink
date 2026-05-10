namespace JamLink.Maui.Dtos;

public record CreateEventRequest(
    Guid OrganizerId,
    Guid VenueId,
    Guid SessionTypeId,
    string Title,
    string Description,
    string Genre,
    int MaxParticipants,
    DateTime StartTime,
    DateTime EndTime);
