using System.Windows.Input;
using JamLink.Maui.Dtos;
using JamLink.Maui.Models.Enums;
using JamLink.Maui.Services.Interfaces;

namespace JamLink.Maui.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly IAuthService authService;
    private string displayName = string.Empty;
    private string email = string.Empty;
    private string password = string.Empty;
    private string instrument = string.Empty;
    private string bio = string.Empty;

    public RegisterViewModel(IAuthService authService)
    {
        this.authService = authService;
        Title = "Create account";
        RegisterCommand = new Command(async () => await RegisterAsync());
    }

    public string DisplayName { get => displayName; set => SetProperty(ref displayName, value); }
    public string Email { get => email; set => SetProperty(ref email, value); }
    public string Password { get => password; set => SetProperty(ref password, value); }
    public string Instrument { get => instrument; set => SetProperty(ref instrument, value); }
    public string Bio { get => bio; set => SetProperty(ref bio, value); }
    public ICommand RegisterCommand { get; }

    private Task RegisterAsync()
    {
        return RunBusyAsync(async () =>
        {
            var request = new RegisterRequest(DisplayName, Email, Password, Instrument, Bio, UserRole.Student);
            await authService.RegisterAsync(request);
            await Shell.Current.GoToAsync($"//{nameof(Views.HomePage)}");
        });
    }
}
