using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Dtos;

public record ParticipationDto(
    Guid Id,
    Guid EventId,
    Guid UserId,
    string EventTitle,
    string UserDisplayName,
    string Motivation,
    ParticipationStatus Status,
    DateTime CreatedAt);
