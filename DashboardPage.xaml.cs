using Journal.Data;
using Journal.Models;

namespace Journal;

public partial class DashboardPage : ContentPage
{
    private readonly JournalDatabase _database;
    private List<JournalEntry> _entries;

    public DashboardPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadEntries();
    }

    private async Task LoadEntries()
    {
        _entries = await _database.GetAllEntriesAsync();

        // For each entry, load tags as comma-separated string
        foreach (var entry in _entries)
        {
            var tags = await _database.GetTagsForEntryAsync(entry);
            entry.TagList = string.Join(", ", tags.Select(t => t.Name));
        }

        JournalListView.ItemsSource = _entries.OrderByDescending(e => e.EntryDate).ToList();
    }

    private async void OnAddNewEntryClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new EditJournalPage(_database, null));
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is JournalEntry entry)
        {
            await Navigation.PushAsync(new EditJournalPage(_database, entry));
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.BindingContext is JournalEntry entry)
        {
            bool confirm = await DisplayAlert("Delete Entry",
                $"Are you sure you want to delete '{entry.Title}'?",
                "Yes", "No");

            if (confirm)
            {
                await _database.DeleteEntryAsync(entry);
                await LoadEntries();
            }
        }
    }

    private void OnEntrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is JournalEntry entry)
        {
            // Navigate to edit
            Navigation.PushAsync(new EditJournalPage(_database, entry));
        }
    }
}
