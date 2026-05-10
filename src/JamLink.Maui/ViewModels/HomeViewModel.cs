using System.Collections.ObjectModel;
using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IEventService eventService;
    private readonly IUserContextService userContextService;
    private EventDto? selectedEvent;

    public HomeViewModel(IEventService eventService, IUserContextService userContextService)
    {
        this.eventService = eventService;
        this.userContextService = userContextService;
        Title = "Discover";
        Events = [];
        LoadCommand = new Command(async () => await LoadAsync());
        CreateEventCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Views.CreateEventPage)));
        MyEventsCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Views.MyEventsPage)));
        AdminCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Views.AdminDashboardPage)));
    }

    public ObservableCollection<EventDto> Events { get; }
    public string WelcomeText => userContextService.CurrentUser is null ? "Welcome to JamLink" : $"Welcome, {userContextService.CurrentUser.DisplayName}";
    public ICommand LoadCommand { get; }
    public ICommand CreateEventCommand { get; }
    public ICommand MyEventsCommand { get; }
    public ICommand AdminCommand { get; }

    public EventDto? SelectedEvent
    {
        get => selectedEvent;
        set
        {
            if (SetProperty(ref selectedEvent, value) && value is not null)
            {
                _ = Shell.Current.GoToAsync($"{nameof(Views.EventDetailsPage)}?EventId={value.Id}");
                SelectedEvent = null;
            }
        }
    }

    public Task LoadAsync()
    {
        return RunBusyAsync(async () =>
        {
            Events.Clear();
            var events = await eventService.GetOpenEventsAsync();

            foreach (var jamEvent in events)
            {
                Events.Add(jamEvent);
            }

            OnPropertyChanged(nameof(WelcomeText));
        });
    }
}
