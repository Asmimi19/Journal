using Journal.Data;
using Microsoft.Extensions.Logging;

namespace Journal;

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

        // Database
        string dbPath = Path.Combine(
            FileSystem.AppDataDirectory,
            "journal.db"
        );

        builder.Services.AddSingleton(
            s => new JournalDatabase(dbPath)
        );

        // Pages
        builder.Services.AddSingleton<MainPage>();

        builder.Logging.AddDebug();

        return builder.Build();
    }
}