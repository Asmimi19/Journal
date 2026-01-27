using Journal.Data;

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
                fonts.AddFont("OpenSans-SemiBold.ttf", "OpenSansSemiBold");
            });

        // Database path in AppDataDirectory (safe, no spaces issue)
        string dbPath = Path.Combine(FileSystem.AppDataDirectory, "journal.db");
        builder.Services.AddSingleton(new JournalDatabase(dbPath));

        return builder.Build();
    }
}