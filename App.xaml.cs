using Journal.Data;
using Journal.Models;

namespace Journal;

public partial class App : Application
{
    public static JournalDatabase Database { get; private set; }

    public App()
    {
        InitializeComponent();

        string dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "journal.db");

        Database = new JournalDatabase(dbPath);
        SeedDummyEntries(Database);
        SetStartPage();
    }

    private async void SetStartPage()
    {
        if (await PinService.HasPinAsync())
            MainPage = new NavigationPage(new LoginPage());
        else
            MainPage = new NavigationPage(new CreatePinPage());
    }
    private async void SeedDummyEntries(JournalDatabase database)
    {
        var existing = await database.GetAllEntriesAsync();
        if (existing.Any()) return;

        var entries = DummyData.GetDummyEntries();

        foreach (var entry in entries)
        {
            await database.SaveEntryAsync(entry);

            if (!string.IsNullOrWhiteSpace(entry.TagList))
            {
                var tags = entry.TagList.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                var tagObjects = new List<Tag>();
                foreach (var tag in tags)
                {
                    var t = await database.AddCustomTagAsync(tag);
                    tagObjects.Add(t);
                }
                await database.AssignTagsToEntryAsync(entry, tagObjects);
            }
        }
    }
}
