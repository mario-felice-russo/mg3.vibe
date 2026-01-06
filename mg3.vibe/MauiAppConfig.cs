using Microsoft.Extensions.Logging;

namespace mg3.vibe;

public static class MauiAppConfig
{
    public static MauiAppBuilder ConfigureMauiApp(this MauiAppBuilder builder)
    {
        builder
            .UseSharedMauiApp()
            .ConfigureServices()
            .ConfigureLogging();

        return builder;
    }

    private static MauiAppBuilder ConfigureServices(this MauiAppBuilder builder)
    {
        // Aggiungi i servizi qui
        // builder.Services.AddSingleton<IMyService, MyService>();

        return builder;
    }

    private static MauiAppBuilder ConfigureLogging(this MauiAppBuilder builder)
    {
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder;
    }
}
