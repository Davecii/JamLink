using JamLink.Maui.Dtos;
using JamLink.Maui.Models;
using JamLink.Maui.Models.Enums;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.Services;

public class ParticipationService(InMemoryJamLinkDataStore dataStore) : IParticipationService
{
    public Task<ParticipationDto> ApplyAsync(Guid eventId, Guid userId, string motivation)
    {
        var jamEvent = dataStore.Events.FirstOrDefault(candidate => candidate.Id == eventId)
            ?? throw new InvalidOperationException("Event does not exist.");

        if (dataStore.Users.All(user => user.Id != userId))
        {
            throw new InvalidOperationException("User does not exist.");
        }

        if (jamEvent.Status is EventStatus.Cancelled or EventStatus.Completed)
        {
            throw new InvalidOperationException("Applications are closed for this event.");
        }

        var alreadyApplied = dataStore.Participations.Any(participation =>
            participation.EventId == eventId &&
            participation.UserId == userId &&
            participation.Status != ParticipationStatus.Cancelled);

        if (alreadyApplied)
        {
            throw new InvalidOperationException("A user cannot apply to the same event more than once.");
        }

        var participation = new Participation
        {
            EventId = eventId,
            UserId = userId,
            Motivation = motivation.Trim(),
            Status = ParticipationStatus.Pending
        };

        dataStore.Participations.Add(participation);

        return Task.FromResult(MapParticipation(participation));
    }

    public Task<ParticipationDto> ApproveAsync(Guid participationId)
    {
        var participation = dataStore.Participations.FirstOrDefault(candidate => candidate.Id == participationId)
            ?? throw new InvalidOperationException("Participation does not exist.");

        var jamEvent = dataStore.Events.First(candidate => candidate.Id == participation.EventId);
        var approvedCount = dataStore.Participations.Count(candidate =>
            candidate.EventId == participation.EventId &&
            candidate.Status == ParticipationStatus.Approved);

        if (participation.Status != ParticipationStatus.Approved && approvedCount >= jamEvent.MaxParticipants)
        {
            throw new InvalidOperationException("Approved participants must not exceed MaxParticipants.");
        }

        participation.Status = ParticipationStatus.Approved;

        if (approvedCount + 1 >= jamEvent.MaxParticipants)
        {
            jamEvent.Status = EventStatus.Full;
        }

        return Task.FromResult(MapParticipation(participation));
    }

    public Task<ParticipationDto> RejectAsync(Guid participationId)
    {
        var participation = dataStore.Participations.FirstOrDefault(candidate => candidate.Id == participationId)
            ?? throw new InvalidOperationException("Participation does not exist.");

        participation.Status = ParticipationStatus.Rejected;
        return Task.FromResult(MapParticipation(participation));
    }

    public Task<IReadOnlyList<ParticipationDto>> GetParticipationsForEventAsync(Guid eventId)
    {
        var participations = dataStore.Participations
            .Where(participation => participation.EventId == eventId)
            .OrderByDescending(participation => participation.CreatedAt)
            .Select(MapParticipation)
            .ToList();

        return Task.FromResult<IReadOnlyList<ParticipationDto>>(participations);
    }

    public Task<IReadOnlyList<ParticipationDto>> GetParticipationsForUserAsync(Guid userId)
    {
        var participations = dataStore.Participations
            .Where(participation => participation.UserId == userId)
            .OrderByDescending(participation => participation.CreatedAt)
            .Select(MapParticipation)
            .ToList();

        return Task.FromResult<IReadOnlyList<ParticipationDto>>(participations);
    }

    private ParticipationDto MapParticipation(Participation participation)
    {
        var jamEvent = dataStore.Events.First(candidate => candidate.Id == participation.EventId);
        var user = dataStore.Users.First(candidate => candidate.Id == participation.UserId);

        return new ParticipationDto(
            participation.Id,
            participation.EventId,
            participation.UserId,
            jamEvent.Title,
            user.DisplayName,
            participation.Motivation,
            participation.Status,
            participation.CreatedAt);
    }
}
