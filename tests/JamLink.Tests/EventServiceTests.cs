using JamLink.Maui.Dtos;
using JamLink.Maui.Services;

namespace JamLink.Tests;

public class EventServiceTests
{
    [Fact]
    public async Task CreateEventAsync_Throws_WhenEventTimesAreInvalid()
    {
        var store = new InMemoryJamLinkDataStore();
        var service = new EventService(store);
        var startTime = DateTime.Today.AddDays(2).AddHours(20);

        var request = new CreateEventRequest(
            store.Users[1].Id,
            store.Venues[0].Id,
            store.SessionTypes[0].Id,
            "Invalid session",
            "End time is before start time.",
            "Rock",
            4,
            startTime,
            startTime.AddHours(-1));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateEventAsync(request));
    }

    [Fact]
    public async Task CreateEventAsync_Throws_WhenVenueBookingOverlaps()
    {
        var store = new InMemoryJamLinkDataStore();
        var service = new EventService(store);
        var existingEvent = store.Events[0];

        var request = new CreateEventRequest(
            store.Users[1].Id,
            existingEvent.VenueId,
            store.SessionTypes[1].Id,
            "Overlapping studio session",
            "This should conflict with the seeded event.",
            "Soul",
            4,
            existingEvent.StartTime.AddMinutes(30),
            existingEvent.EndTime.AddMinutes(30));

        await Assert.ThrowsAsync<InvalidOperationException>(() => service.CreateEventAsync(request));
    }
}
