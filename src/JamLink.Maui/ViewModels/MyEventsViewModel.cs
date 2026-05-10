using System.Collections.ObjectModel;
using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

public class MyEventsViewModel : BaseViewModel
{
    private readonly IEventService eventService;
    private readonly IParticipationService participationService;
    private readonly IUserContextService userContextService;

    public MyEventsViewModel(IEventService eventService, IParticipationService participationService, IUserContextService userContextService)
    {
        this.eventService = eventService;
        this.participationService = participationService;
        this.userContextService = userContextService;
        Title = "My events";
        OrganizedEvents = [];
        Applications = [];
        LoadCommand = new Command(async () => await LoadAsync());
    }

    public ObservableCollection<EventDto> OrganizedEvents { get; }
    public ObservableCollection<ParticipationDto> Applications { get; }
    public ICommand LoadCommand { get; }

    public Task LoadAsync()
    {
        return RunBusyAsync(async () =>
        {
            if (userContextService.CurrentUser is null)
            {
                return;
            }

            OrganizedEvents.Clear();
            Applications.Clear();

            foreach (var jamEvent in await eventService.GetEventsByOrganizerAsync(userContextService.CurrentUser.Id))
            {
                OrganizedEvents.Add(jamEvent);
            }

            foreach (var participation in await participationService.GetParticipationsForUserAsync(userContextService.CurrentUser.Id))
            {
                Applications.Add(participation);
            }
        });
    }
}
