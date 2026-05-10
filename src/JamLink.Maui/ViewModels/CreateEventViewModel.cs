using System.Collections.ObjectModel;
using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

public class CreateEventViewModel : BaseViewModel
{
    private readonly IEventService eventService;
    private readonly IAiTextService aiTextService;
    private readonly IUserContextService userContextService;
    private VenueDto? selectedVenue;
    private SessionTypeDto? selectedSessionType;
    private string titleText = string.Empty;
    private string description = string.Empty;
    private string genre = "Jazz";
    private int maxParticipants = 5;
    private DateTime startDate = DateTime.Today.AddDays(1);
    private TimeSpan startTime = new(18, 0, 0);
    private DateTime endDate = DateTime.Today.AddDays(1);
    private TimeSpan endTime = new(20, 0, 0);
    private string titleSuggestions = string.Empty;

    public CreateEventViewModel(IEventService eventService, IAiTextService aiTextService, IUserContextService userContextService)
    {
        this.eventService = eventService;
        this.aiTextService = aiTextService;
        this.userContextService = userContextService;
        Title = "Create event";
        Venues = [];
        SessionTypes = [];
        LoadCommand = new Command(async () => await LoadAsync());
        SaveCommand = new Command(async () => await SaveAsync());
        GenerateDescriptionCommand = new Command(async () => await GenerateDescriptionAsync());
        SuggestTitlesCommand = new Command(async () => await SuggestTitlesAsync());
    }

    public ObservableCollection<VenueDto> Venues { get; }
    public ObservableCollection<SessionTypeDto> SessionTypes { get; }
    public VenueDto? SelectedVenue { get => selectedVenue; set => SetProperty(ref selectedVenue, value); }
    public SessionTypeDto? SelectedSessionType { get => selectedSessionType; set => SetProperty(ref selectedSessionType, value); }
    public string TitleText { get => titleText; set => SetProperty(ref titleText, value); }
    public string Description { get => description; set => SetProperty(ref description, value); }
    public string Genre { get => genre; set => SetProperty(ref genre, value); }
    public int MaxParticipants { get => maxParticipants; set => SetProperty(ref maxParticipants, value); }
    public DateTime StartDate { get => startDate; set => SetProperty(ref startDate, value); }
    public TimeSpan StartTime { get => startTime; set => SetProperty(ref startTime, value); }
    public DateTime EndDate { get => endDate; set => SetProperty(ref endDate, value); }
    public TimeSpan EndTime { get => endTime; set => SetProperty(ref endTime, value); }
    public string TitleSuggestions { get => titleSuggestions; set => SetProperty(ref titleSuggestions, value); }
    public ICommand LoadCommand { get; }
    public ICommand SaveCommand { get; }
    public ICommand GenerateDescriptionCommand { get; }
    public ICommand SuggestTitlesCommand { get; }

    public Task LoadAsync()
    {
        return RunBusyAsync(async () =>
        {
            Venues.Clear();
            SessionTypes.Clear();

            foreach (var venue in await eventService.GetVenuesAsync())
            {
                Venues.Add(venue);
            }

            foreach (var sessionType in await eventService.GetSessionTypesAsync())
            {
                SessionTypes.Add(sessionType);
            }

            SelectedVenue ??= Venues.FirstOrDefault();
            SelectedSessionType ??= SessionTypes.FirstOrDefault();
        });
    }

    private Task SaveAsync()
    {
        return RunBusyAsync(async () =>
        {
            if (SelectedVenue is null || SelectedSessionType is null || userContextService.CurrentUser is null)
            {
                throw new InvalidOperationException("Select a venue and session type before saving.");
            }

            var request = new CreateEventRequest(
                userContextService.CurrentUser.Id,
                SelectedVenue.Id,
                SelectedSessionType.Id,
                TitleText,
                Description,
                Genre,
                MaxParticipants,
                StartDate.Date + StartTime,
                EndDate.Date + EndTime);

            await eventService.CreateEventAsync(request);
            await Shell.Current.GoToAsync("..");
        });
    }

    private Task GenerateDescriptionAsync()
    {
        return RunBusyAsync(async () =>
        {
            Description = await aiTextService.GenerateDescriptionAsync(CreateDraft());
        });
    }

    private Task SuggestTitlesAsync()
    {
        return RunBusyAsync(async () =>
        {
            var titles = await aiTextService.SuggestTitlesAsync(CreateDraft());
            TitleSuggestions = string.Join(Environment.NewLine, titles);
            TitleText = titles.FirstOrDefault() ?? TitleText;
        });
    }

    private EventDraftDto CreateDraft()
    {
        return new EventDraftDto(
            SelectedSessionType?.Name ?? string.Empty,
            Genre,
            SelectedVenue?.Name ?? string.Empty,
            StartDate.Date + StartTime,
            EndDate.Date + EndTime);
    }
}
