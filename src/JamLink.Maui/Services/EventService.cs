using JamLink.Maui.Dtos;
using JamLink.Maui.Models;
using JamLink.Maui.Models.Enums;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.Services;

public class EventService(InMemoryJamLinkDataStore dataStore) : IEventService
{
    public Task<IReadOnlyList<EventDto>> GetOpenEventsAsync()
    {
        var events = dataStore.Events
            .Where(jamEvent => jamEvent.Status is EventStatus.Open or EventStatus.Full)
            .OrderBy(jamEvent => jamEvent.StartTime)
            .Select(MapEvent)
            .ToList();

        return Task.FromResult<IReadOnlyList<EventDto>>(events);
    }

    public Task<IReadOnlyList<EventDto>> GetEventsByOrganizerAsync(Guid organizerId)
    {
        var events = dataStore.Events
            .Where(jamEvent => jamEvent.OrganizerId == organizerId)
            .OrderByDescending(jamEvent => jamEvent.StartTime)
            .Select(MapEvent)
            .ToList();

        return Task.FromResult<IReadOnlyList<EventDto>>(events);
    }

    public Task<EventDto?> GetEventByIdAsync(Guid eventId)
    {
        var jamEvent = dataStore.Events.FirstOrDefault(candidate => candidate.Id == eventId);
        return Task.FromResult(jamEvent is null ? null : MapEvent(jamEvent));
    }

    public Task<EventDto> CreateEventAsync(CreateEventRequest request)
    {
        ValidateEventTime(request.StartTime, request.EndTime);

        if (request.MaxParticipants <= 0)
        {
            throw new ArgumentException("Max participants must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title is required.");
        }

        if (dataStore.Users.All(user => user.Id != request.OrganizerId))
        {
            throw new InvalidOperationException("Organizer does not exist.");
        }

        var venue = dataStore.Venues.FirstOrDefault(candidate => candidate.Id == request.VenueId)
            ?? throw new InvalidOperationException("Venue does not exist.");

        if (dataStore.SessionTypes.All(sessionType => sessionType.Id != request.SessionTypeId))
        {
            throw new InvalidOperationException("Session type does not exist.");
        }

        if (request.MaxParticipants > venue.Capacity)
        {
            throw new InvalidOperationException("Max participants cannot exceed the venue capacity.");
        }

        if (IsVenueBooked(request.VenueId, request.StartTime, request.EndTime))
        {
            throw new InvalidOperationException("The venue is already booked for an overlapping event.");
        }

        var jamEvent = new Event
        {
            OrganizerId = request.OrganizerId,
            VenueId = request.VenueId,
            SessionTypeId = request.SessionTypeId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Genre = request.Genre.Trim(),
            MaxParticipants = request.MaxParticipants,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = EventStatus.Open
        };

        dataStore.Events.Add(jamEvent);

        return Task.FromResult(MapEvent(jamEvent));
    }

    public Task<IReadOnlyList<VenueDto>> GetVenuesAsync()
    {
        var venues = dataStore.Venues.Select(MapVenue).ToList();
        return Task.FromResult<IReadOnlyList<VenueDto>>(venues);
    }

    public Task<IReadOnlyList<SessionTypeDto>> GetSessionTypesAsync()
    {
        var sessionTypes = dataStore.SessionTypes.Select(MapSessionType).ToList();
        return Task.FromResult<IReadOnlyList<SessionTypeDto>>(sessionTypes);
    }

    private bool IsVenueBooked(Guid venueId, DateTime startTime, DateTime endTime)
    {
        return dataStore.Events.Any(existing =>
            existing.VenueId == venueId &&
            existing.Status != EventStatus.Cancelled &&
            startTime < existing.EndTime &&
            endTime > existing.StartTime);
    }

    private static void ValidateEventTime(DateTime startTime, DateTime endTime)
    {
        if (startTime >= endTime)
        {
            throw new InvalidOperationException("Event start time must be before end time.");
        }
    }

    private EventDto MapEvent(Event jamEvent)
    {
        var organizer = dataStore.Users.First(user => user.Id == jamEvent.OrganizerId);
        var venue = dataStore.Venues.First(venue => venue.Id == jamEvent.VenueId);
        var sessionType = dataStore.SessionTypes.First(sessionType => sessionType.Id == jamEvent.SessionTypeId);
        var approvedCount = dataStore.Participations.Count(participation =>
            participation.EventId == jamEvent.Id &&
            participation.Status == ParticipationStatus.Approved);

        return new EventDto(
            jamEvent.Id,
            jamEvent.Title,
            jamEvent.Description,
            jamEvent.Genre,
            jamEvent.MaxParticipants,
            jamEvent.StartTime,
            jamEvent.EndTime,
            jamEvent.Status,
            new UserDto(organizer.Id, organizer.DisplayName, organizer.Email, organizer.Instrument, organizer.Bio, organizer.Role),
            MapVenue(venue),
            MapSessionType(sessionType),
            approvedCount);
    }

    private static VenueDto MapVenue(Venue venue)
    {
        return new VenueDto(venue.Id, venue.Name, venue.Address, venue.Capacity, venue.HasRecordingEquipment);
    }

    private static SessionTypeDto MapSessionType(SessionType sessionType)
    {
        return new SessionTypeDto(sessionType.Id, sessionType.Name, sessionType.Description);
    }
}
