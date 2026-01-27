using Journal.Data;
using Journal.Models;

namespace Journal;

public partial class DashboardPage : TabbedPage
{
    private readonly JournalDatabase _database;
    private DateTime _selectedDate = DateTime.Today;

    public DashboardPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        DatePickerControl.Date = DateTime.Today;
        Appearing += async (s, e) => await LoadEntriesAsync();
    }

    private async Task LoadEntriesAsync()
    {
        var entries = await _database.GetAllEntriesAsync();

        foreach (var entry in entries)
        {
            var tagIds = await _database.GetTagIdsForEntryAsync(entry.Id);
            var tags = await _database.GetTagsByIdsAsync(tagIds);
            entry.TagList = tags != null && tags.Any() ? string.Join(", ", tags.Select(t => t.Name)) : "";
        }

        EntriesCollectionView.ItemsSource = entries.OrderByDescending(e => e.EntryDate);
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;

        int entryId = (int)button.CommandParameter;
        var entry = (await _database.GetAllEntriesAsync()).FirstOrDefault(en => en.Id == entryId);

        if (entry != null)
            await Navigation.PushAsync(new EditJournalPage(_database, entry));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;

        int entryId = (int)button.CommandParameter;
        var entry = (await _database.GetAllEntriesAsync()).FirstOrDefault(en => en.Id == entryId);
        if (entry == null) return;

        bool confirm = await DisplayAlert("Delete Entry", "Are you sure you want to delete this journal?", "Yes", "No");
        if (confirm)
        {
            await _database.DeleteEntryAsync(entry);
            await LoadEntriesAsync();
        }
    }

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        _selectedDate = e.NewDate ?? DateTime.Today;
    }

    private async void OnGoToJournalClicked(object sender, EventArgs e)
    {
        if (_selectedDate > DateTime.Today)
        {
            await DisplayAlert("Future Date", "You cannot add a journal for a future date.", "OK");
            return;
        }

        var entry = await _database.GetEntryByDateAsync(_selectedDate);
        await Navigation.PushAsync(new EditJournalPage(_database, entry));
    }
}
