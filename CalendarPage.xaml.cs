using Journal.Data;
using Journal.Models;

namespace Journal;

public partial class CalendarPage : ContentPage
{
    private readonly JournalDatabase _database;
    private DateTime _selectedDate = DateTime.Today;

    public CalendarPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        // Nullable to non-null conversion
        _selectedDate = DatePickerControl.Date ?? DateTime.Today;
        DatePickerControl.Date = _selectedDate;
    }

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        // Explicit conversion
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