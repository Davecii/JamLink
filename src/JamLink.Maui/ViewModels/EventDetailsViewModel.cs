using System.Collections.ObjectModel;
using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

[QueryProperty(nameof(EventId), nameof(EventId))]
public class EventDetailsViewModel : BaseViewModel
{
    private readonly IEventService eventService;
    private readonly IParticipationService participationService;
    private readonly IUserContextService userContextService;
    private string eventId = string.Empty;
    private EventDto? selectedEvent;
    private string motivation = "I would like to join and contribute.";

    public EventDetailsViewModel(IEventService eventService, IParticipationService participationService, IUserContextService userContextService)
    {
        this.eventService = eventService;
        this.participationService = participationService;
        this.userContextService = userContextService;
        Title = "Event details";
        Participations = [];
        LoadCommand = new Command(async () => await LoadAsync());
        ApplyCommand = new Command(async () => await ApplyAsync());
    }

    public string EventId
    {
        get => eventId;
        set
        {
            if (SetProperty(ref eventId, value))
            {
                _ = LoadAsync();
            }
        }
    }

    public EventDto? SelectedEvent { get => selectedEvent; set => SetProperty(ref selectedEvent, value); }
    public string Motivation { get => motivation; set => SetProperty(ref motivation, value); }
    public ObservableCollection<ParticipationDto> Participations { get; }
    public ICommand LoadCommand { get; }
    public ICommand ApplyCommand { get; }

    public Task LoadAsync()
    {
        return RunBusyAsync(async () =>
        {
            if (!Guid.TryParse(EventId, out var id))
            {
                return;
            }

            SelectedEvent = await eventService.GetEventByIdAsync(id);
            Participations.Clear();

            foreach (var participation in await participationService.GetParticipationsForEventAsync(id))
            {
                Participations.Add(participation);
            }
        });
    }

    private Task ApplyAsync()
    {
        return RunBusyAsync(async () =>
        {
            if (SelectedEvent is null || userContextService.CurrentUser is null)
            {
                throw new InvalidOperationException("Sign in before applying.");
            }

            await participationService.ApplyAsync(SelectedEvent.Id, userContextService.CurrentUser.Id, Motivation);
            await LoadAsync();
        });
    }
}
