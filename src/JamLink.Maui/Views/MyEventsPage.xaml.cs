using JamLink.Maui.ViewModels;

namespace JamLink.Maui.Views;

public partial class MyEventsPage : ContentPage
{
    private readonly MyEventsViewModel viewModel;

    public MyEventsPage()
        : this(AppServices.GetRequiredService<MyEventsViewModel>())
    {
    }

    public MyEventsPage(MyEventsViewModel viewModel)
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
