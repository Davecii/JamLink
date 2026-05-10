using JamLink.Maui.ViewModels;

namespace JamLink.Maui.Views;

public partial class AdminDashboardPage : ContentPage
{
    private readonly AdminDashboardViewModel viewModel;

    public AdminDashboardPage()
        : this(AppServices.GetRequiredService<AdminDashboardViewModel>())
    {
    }

    public AdminDashboardPage(AdminDashboardViewModel viewModel)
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
