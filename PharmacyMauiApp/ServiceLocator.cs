using Microsoft.Extensions.DependencyInjection;

namespace PharmacyMauiApp;

public static class ServiceLocator
{
    public static T GetService<T>() => Current.GetService<T>();

    public static IServiceProvider Current
    {
        get
        {
#if WINDOWS10_0_19041_0_OR_GREATER
            return MauiWinUIApplication.Current.Services;
#elif ANDROID
            return MauiApplication.Current.Services;
#elif IOS || MACCATALYST
            // В MAUI используется IPlatformApplication, а не MauiUIApplicationDelegate
            return ((IPlatformApplication)Microsoft.Maui.Controls.Application.Current).Services;
#else
            return null;
#endif
        }
    }
}