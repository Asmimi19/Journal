using Journal.Data;
using Journal.Models;

namespace Journal;

public partial class JournalListPage : ContentPage
{
    private readonly JournalDatabase _database;
    private List<JournalEntry> _allEntries = new();
    private DateTime? _selectedDate = DateTime.Today;

    private const int PageSize = 10;
    private int _currentPage = 0;
    private bool _isLoading = false;

    public JournalListPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        Appearing += async (_, _) =>
        {
            await LoadTagsAsync();
            await LoadEntriesAsync();
        };
    }

    private async Task LoadEntriesAsync(bool reset = true)
    {
        if (_isLoading) return;
        _isLoading = true;

        if (reset)
        {
            _currentPage = 0;
            _allEntries.Clear();
        }

        var all = await _database.GetAllEntriesAsync();

        var page = all
            .OrderByDescending(e => e.EntryDate)
            .Skip(_currentPage * PageSize)
            .Take(PageSize)
            .ToList();

        foreach (var entry in page)
        {
            var tagIds = await _database.GetTagIdsForEntryAsync(entry.Id);
            var tags = await _database.GetTagsByIdsAsync(tagIds);
            entry.TagList = tags.Any() ? string.Join(", ", tags.Select(t => t.Name)) : "";
            _allEntries.Add(entry);
        }

        _currentPage++;
        ApplyFilters();

        _isLoading = false;
    }

    private async void OnSearchTextChanged(object sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private async void OnFilterChanged(object sender, EventArgs e)
    {
        ApplyFilters();
    }

    private void ApplyFilters()
    {
        if (_allEntries == null) return;

        var filtered = _allEntries.AsEnumerable();

        var searchText = SearchBarControl.Text?.ToLower();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            filtered = filtered.Where(e =>
                e.Title.ToLower().Contains(searchText) ||
                e.Content.ToLower().Contains(searchText));
        }

        if (TagPicker.SelectedIndex > 0)
        {
            var selectedTag = TagPicker.SelectedItem.ToString();
            filtered = filtered.Where(e => e.TagList.Contains(selectedTag));
        }

        EntriesCollectionView.ItemsSource =
            filtered.OrderByDescending(e => e.EntryDate).ToList();
    }

    private async void OnEditClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        var entryId = (int)btn.CommandParameter;

        var entry = _allEntries.FirstOrDefault(e => e.Id == entryId);
        if (entry != null)
            await Navigation.PushAsync(new EditJournalPage(_database, entry));
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn) return;
        var entryId = (int)btn.CommandParameter;

        var entry = _allEntries.FirstOrDefault(e => e.Id == entryId);
        if (entry == null) return;

        bool confirm = await DisplayAlert(
            "Delete",
            "Delete this journal entry?",
            "Yes",
            "No");

        if (!confirm) return;

        await _database.DeleteEntryAsync(entry);
        await LoadEntriesAsync();
        ApplyFilters();
    }

    private async Task LoadTagsAsync()
    {
        var tags = await _database.GetAllTagsAsync();
        TagPicker.Items.Clear();
        TagPicker.Items.Add("All");

        foreach (var tag in tags)
            TagPicker.Items.Add(tag.Name);

        TagPicker.SelectedIndex = 0;
    }
}
