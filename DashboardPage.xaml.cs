using Journal.Data;

namespace Journal;

public partial class DashboardPage : TabbedPage
{
    private readonly JournalDatabase _database;

    public DashboardPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        // Add tabs
        Children.Add(new JournalListPage(_database) { Title = "Journal" });
        Children.Add(new CalendarPage(_database) { Title = "Calendar" });
        Children.Add(new AnalyticsPage(_database) { Title = "Analytics" });
        Children.Add(new SettingsPage() { Title = "Settings" });
    }
}
