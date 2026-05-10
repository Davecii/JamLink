using JamLink.Maui.ViewModels;

namespace JamLink.Maui.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
        : this(AppServices.GetRequiredService<RegisterViewModel>())
    {
    }

    public RegisterPage(RegisterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
