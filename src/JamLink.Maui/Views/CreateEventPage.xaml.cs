using JamLink.Maui.ViewModels;

namespace JamLink.Maui.Views;

public partial class CreateEventPage : ContentPage
{
    private readonly CreateEventViewModel viewModel;

    public CreateEventPage()
        : this(AppServices.GetRequiredService<CreateEventViewModel>())
    {
    }

    public CreateEventPage(CreateEventViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        this.viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await viewModel.LoadAsync();
    }
}
