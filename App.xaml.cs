using Journal.Data;

namespace Journal;

public partial class App : Application
{
    public App(JournalDatabase database)
    {
        InitializeComponent();

        // Force DB initialization
        _ = database;

        MainPage = new AppShell();
    }
}