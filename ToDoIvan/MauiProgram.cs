using Microsoft.Extensions.Logging;
using ToDoIvan.Services;

namespace ToDoIvan;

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
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<ToDoService>();

        var app = builder.Build();
        App.Services = app.Services;
        return app;
    }
}
