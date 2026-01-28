using Journal.Data;
using Journal.Models;

namespace Journal;

public partial class CalendarPage : ContentPage
{
    private readonly JournalDatabase _database;

    private DateTime? _selectedDate = DateTime.Today;

    public CalendarPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        DatePickerControl.DateSelected += (s, e) => _selectedDate = e.NewDate;
    }

    private async void OnGoToJournalClicked(object sender, EventArgs e)
    {
        if (_selectedDate == null) return;

        if (_selectedDate.Value.Date > DateTime.Today)
        {
            await DisplayAlert("Future Date", "You cannot add a journal for a future date.", "OK");
            return;
        }

        var entry = await _database.GetEntryByDateAsync(_selectedDate.Value.Date);
        await Navigation.PushAsync(new EditJournalPage(_database, entry));
    }
}
