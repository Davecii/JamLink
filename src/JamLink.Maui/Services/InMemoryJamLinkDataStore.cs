using JamLink.Maui.Models;
using JamLink.Maui.Models.Enums;

namespace JamLink.Maui.Services;

public class InMemoryJamLinkDataStore
{
    public List<User> Users { get; } = [];
    public List<Event> Events { get; } = [];
    public List<Venue> Venues { get; } = [];
    public List<SessionType> SessionTypes { get; } = [];
    public List<Participation> Participations { get; } = [];

    public InMemoryJamLinkDataStore()
    {
        Seed();
    }

    private void Seed()
    {
        var admin = new User
        {
            Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
            DisplayName = "Admin Demo",
            Email = "admin@jamlink.local",
            Password = "Password123!",
            Instrument = "Piano",
            Bio = "Demo administrator account.",
            Role = UserRole.Admin
        };

        var organizer = new User
        {
            Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
            DisplayName = "Maya Organizer",
            Email = "maya@jamlink.local",
            Password = "Password123!",
            Instrument = "Guitar",
            Bio = "Arranges campus jam sessions.",
            Role = UserRole.Organizer
        };

        var student = new User
        {
            Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
            DisplayName = "Leo Student",
            Email = "leo@jamlink.local",
            Password = "Password123!",
            Instrument = "Bass",
            Bio = "Looking for funk and jazz projects.",
            Role = UserRole.Student
        };

        Users.AddRange([admin, organizer, student]);

        var studioA = new Venue
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Campus Studio A",
            Address = "Music Building, Room 204",
            Capacity = 8,
            HasRecordingEquipment = true
        };

        var rehearsalRoom = new Venue
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Name = "Rehearsal Room B",
            Address = "Student Union Basement",
            Capacity = 12,
            HasRecordingEquipment = false
        };

        Venues.AddRange([studioA, rehearsalRoom]);

        var jamSession = new SessionType
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Jam Session",
            Description = "Informal collaborative playing around a genre or theme."
        };

        var studioSession = new SessionType
        {
            Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
            Name = "Studio Session",
            Description = "Structured recording session with a focused outcome."
        };

        var songwriting = new SessionType
        {
            Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
            Name = "Songwriting Session",
            Description = "Collaborative writing, arranging and feedback."
        };

        SessionTypes.AddRange([jamSession, studioSession, songwriting]);

        Events.Add(new Event
        {
            Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
            OrganizerId = organizer.Id,
            VenueId = studioA.Id,
            SessionTypeId = jamSession.Id,
            Title = "Friday Jazz Lab",
            Description = "A relaxed jazz session for players who want to practice standards and improvisation.",
            Genre = "Jazz",
            MaxParticipants = 6,
            StartTime = DateTime.Today.AddDays(5).AddHours(18),
            EndTime = DateTime.Today.AddDays(5).AddHours(20),
            Status = EventStatus.Open
        });
    }
}
