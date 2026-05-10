using JamLink.Maui.Services;
using JamLink.Maui.Services.Interfaces;
using JamLink.Maui.ViewModels;
using JamLink.Maui.Views;
using Microsoft.Extensions.Logging;

namespace JamLink.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<InMemoryJamLinkDataStore>();
        builder.Services.AddSingleton<IUserContextService, UserContextService>();
        builder.Services.AddSingleton<IAuthService, AuthService>();
        builder.Services.AddSingleton<IEventService, EventService>();
        builder.Services.AddSingleton<IParticipationService, ParticipationService>();
        builder.Services.AddSingleton<IAiTextService, MockAiTextService>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<EventDetailsViewModel>();
        builder.Services.AddTransient<CreateEventViewModel>();
        builder.Services.AddTransient<MyEventsViewModel>();
        builder.Services.AddTransient<AdminDashboardViewModel>();

        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<EventDetailsPage>();
        builder.Services.AddTransient<CreateEventPage>();
        builder.Services.AddTransient<MyEventsPage>();
        builder.Services.AddTransient<AdminDashboardPage>();

        return builder.Build();
    }
}
