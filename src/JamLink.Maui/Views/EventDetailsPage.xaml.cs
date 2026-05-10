using JamLink.Maui.ViewModels;

namespace JamLink.Maui.Views;

public partial class EventDetailsPage : ContentPage
{
    public EventDetailsPage()
        : this(AppServices.GetRequiredService<EventDetailsViewModel>())
    {
    }

    public EventDetailsPage(EventDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
