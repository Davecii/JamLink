using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Models;

public class Participation
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid UserId { get; set; }
    public string Motivation { get; set; } = string.Empty;
    public ParticipationStatus Status { get; set; } = ParticipationStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
