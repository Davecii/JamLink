using Microsoft.Extensions.DependencyInjection;

namespace JamLink.Maui;

public static class AppServices
{
    public static T GetRequiredService<T>() where T : notnull
    {
        var services = IPlatformApplication.Current?.Services
            ?? throw new InvalidOperationException("The MAUI service provider is not available yet.");

        return services.GetRequiredService<T>();
    }
}
