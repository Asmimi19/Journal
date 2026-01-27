using Journal.Data;

namespace Journal;

public partial class App : Application
{
    public App(JournalDatabase database)
    {
        InitializeComponent();

        // Launch DashboardPage inside NavigationPage
        MainPage = new NavigationPage(new DashboardPage(database));
    }
}