using JamLink.Maui.ViewModels;

namespace JamLink.Maui.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
        : this(AppServices.GetRequiredService<LoginViewModel>())
    {
    }

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
