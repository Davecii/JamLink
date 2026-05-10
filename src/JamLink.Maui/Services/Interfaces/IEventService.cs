using JamLink.Maui.Dtos;

namespace JamLink.Maui.Services.Interfaces;

public interface IEventService
{
    Task<IReadOnlyList<EventDto>> GetOpenEventsAsync();
    Task<IReadOnlyList<EventDto>> GetEventsByOrganizerAsync(Guid organizerId);
    Task<EventDto?> GetEventByIdAsync(Guid eventId);
    Task<EventDto> CreateEventAsync(CreateEventRequest request);
    Task<IReadOnlyList<VenueDto>> GetVenuesAsync();
    Task<IReadOnlyList<SessionTypeDto>> GetSessionTypesAsync();
}
