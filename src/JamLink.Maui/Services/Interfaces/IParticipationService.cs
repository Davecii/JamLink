using JamLink.Maui.Dtos;

namespace JamLink.Maui.Services.Interfaces;

public interface IParticipationService
{
    Task<ParticipationDto> ApplyAsync(Guid eventId, Guid userId, string motivation);
    Task<ParticipationDto> ApproveAsync(Guid participationId);
    Task<ParticipationDto> RejectAsync(Guid participationId);
    Task<IReadOnlyList<ParticipationDto>> GetParticipationsForEventAsync(Guid eventId);
    Task<IReadOnlyList<ParticipationDto>> GetParticipationsForUserAsync(Guid userId);
}
