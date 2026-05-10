using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Models;

public class Event
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganizerId { get; set; }
    public Guid VenueId { get; set; }
    public Guid SessionTypeId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int MaxParticipants { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public EventStatus Status { get; set; } = EventStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
