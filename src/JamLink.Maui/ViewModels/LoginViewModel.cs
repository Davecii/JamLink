using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IAuthService authService;
    private string email = "leo@jamlink.local";
    private string password = "Password123!";

    public LoginViewModel(IAuthService authService)
    {
        this.authService = authService;
        Title = "Sign in";
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync(nameof(Views.RegisterPage)));
    }

    public string Email
    {
        get => email;
        set => SetProperty(ref email, value);
    }

    public string Password
    {
        get => password;
        set => SetProperty(ref password, value);
    }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    private Task LoginAsync()
    {
        return RunBusyAsync(async () =>
        {
            await authService.LoginAsync(new LoginRequest(Email, Password));
            await Shell.Current.GoToAsync($"//{nameof(Views.HomePage)}");
        });
    }
}
