using JamLink.Maui.Dtos;
using JamLink.Maui.Services;

namespace JamLink.Tests;

public class ParticipationServiceTests
{
    [Fact]
    public async Task ApplyAsync_Throws_WhenUserAppliesTwiceToSameEvent()
    {
        var store = new InMemoryJamLinkDataStore();
        var service = new ParticipationService(store);
        var jamEvent = store.Events[0];
        var student = store.Users[2];

        await service.ApplyAsync(jamEvent.Id, student.Id, "First application.");

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.ApplyAsync(jamEvent.Id, student.Id, "Second application."));
    }

    [Fact]
    public async Task ApproveAsync_Throws_WhenApprovedParticipantsExceedMaxParticipants()
    {
        var store = new InMemoryJamLinkDataStore();
        var eventService = new EventService(store);
        var participationService = new ParticipationService(store);

        var request = new CreateEventRequest(
            store.Users[1].Id,
            store.Venues[1].Id,
            store.SessionTypes[0].Id,
            "Small writing circle",
            "Only one participant can be approved.",
            "Indie",
            1,
            DateTime.Today.AddDays(10).AddHours(17),
            DateTime.Today.AddDays(10).AddHours(19));

        var jamEvent = await eventService.CreateEventAsync(request);
        var first = await participationService.ApplyAsync(jamEvent.Id, store.Users[0].Id, "I can help with keys.");
        var second = await participationService.ApplyAsync(jamEvent.Id, store.Users[2].Id, "I can play bass.");

        await participationService.ApproveAsync(first.Id);

        await Assert.ThrowsAsync<InvalidOperationException>(() => participationService.ApproveAsync(second.Id));
    }
}
