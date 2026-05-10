using System.Collections.ObjectModel;
using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

public class AdminDashboardViewModel : BaseViewModel
{
    private readonly IEventService eventService;

    public AdminDashboardViewModel(IEventService eventService)
    {
        this.eventService = eventService;
        Title = "Admin";
        Events = [];
        Venues = [];
        SessionTypes = [];
        LoadCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<EventDto> Events { get; }
    public ObservableCollection<VenueDto> Venues { get; }
    public ObservableCollection<SessionTypeDto> SessionTypes { get; }
    public ICommand LoadCommand { get; }

    public Task LoadAsync()
    {
        return RunBusyAsync(async () =>
        {
            Events.Clear();
            Venues.Clear();
            SessionTypes.Clear();

            foreach (var jamEvent in await eventService.GetOpenEventsAsync())
            {
                Events.Add(jamEvent);
            }

            foreach (var venue in await eventService.GetVenuesAsync())
            {
                Venues.Add(venue);
            }

            foreach (var sessionType in await eventService.GetSessionTypesAsync())
            {
                SessionTypes.Add(sessionType);
            }
        });
    }
}
