using Journal.Data;
using Journal.Models;
using Markdig;

namespace Journal;

public partial class EditJournalPage : ContentPage
{
    private readonly JournalDatabase _database;
    private JournalEntry _entry;
    private List<Tag> _allTags;
    private List<Tag> _selectedTags = new List<Tag>();

    private readonly string[] Positive = { "Happy","Excited","Relaxed","Grateful","Confident" };
    private readonly string[] Neutral = { "Calm","Thoughtful","Curious","Nostalgic","Bored" };
    private readonly string[] Negative = { "Sad","Angry","Stressed","Lonely","Anxious" };

    public EditJournalPage(JournalDatabase database, JournalEntry entry)
    {
        InitializeComponent();
        _database = database;
        _entry = entry;

        LoadMoods();
        LoadTags();
        LoadEntry();

        ContentEditor.TextChanged += OnMarkdownChanged;
    }

    private void LoadMoods()
    {
        var allMoods = Positive.Concat(Neutral).Concat(Negative).ToList();
        PrimaryMoodPicker.ItemsSource = allMoods;
        SecondaryMoodPicker1.ItemsSource = allMoods;
        SecondaryMoodPicker2.ItemsSource = allMoods;
    }

    private async void LoadTags()
    {
        _allTags = await _database.GetAllTagsAsync();
        TagsContainer.Children.Clear();

        foreach (var tag in _allTags)
        {
            var checkBox = new CheckBox { BindingContext = tag };
            var label = new Label { Text = tag.Name, VerticalOptions = LayoutOptions.Center };
            checkBox.CheckedChanged += (s, e) =>
            {
                var t = (s as CheckBox).BindingContext as Tag;
                if (e.Value)
                {
                    if (!_selectedTags.Contains(t)) _selectedTags.Add(t);
                }
                else
                {
                    _selectedTags.Remove(t);
                }
            };
            var row = new HorizontalStackLayout { Spacing = 5, Children = { checkBox, label } };
            TagsContainer.Children.Add(row);
        }
    }

    private async void LoadEntry()
    {
        if (_entry == null) return;

        TitleEntry.Text = _entry.Title;
        ContentEditor.Text = _entry.Content;
        PrimaryMoodPicker.SelectedItem = _entry.PrimaryMood;
        SecondaryMoodPicker1.SelectedItem = _entry.SecondaryMood1;
        SecondaryMoodPicker2.SelectedItem = _entry.SecondaryMood2;

        // Preselect tags
        var tags = await _database.GetTagsForEntryAsync(_entry);
        _selectedTags = tags;

        foreach (var child in TagsContainer.Children)
        {
            if (child is HorizontalStackLayout h && h.Children[0] is CheckBox cb)
            {
                var tag = cb.BindingContext as Tag;
                if (_selectedTags.Any(t => t.Id == tag.Id))
                    cb.IsChecked = true;
            }
        }
    }

    private void OnMarkdownChanged(object sender, TextChangedEventArgs e)
    {
        var html = Markdown.ToHtml(e.NewTextValue ?? "");
        MarkdownPreview.Text = html;
    }

    private async void OnAddCustomTagClicked(object sender, EventArgs e)
    {
        var text = CustomTagEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        var tag = await _database.AddCustomTagAsync(text);
        if (!_selectedTags.Contains(tag)) _selectedTags.Add(tag);

        CustomTagEntry.Text = "";
        LoadTags();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (PrimaryMoodPicker.SelectedItem == null)
        {
            await DisplayAlert("Error", "Primary mood is required", "OK");
            return;
        }

        if (_entry == null)
        {
            _entry = new JournalEntry { EntryDate = DateTime.Today, CreatedAt = DateTime.Now };
        }

        _entry.Title = TitleEntry.Text;
        _entry.Content = ContentEditor.Text;
        _entry.PrimaryMood = PrimaryMoodPicker.SelectedItem.ToString();
        _entry.SecondaryMood1 = SecondaryMoodPicker1.SelectedItem?.ToString();
        _entry.SecondaryMood2 = SecondaryMoodPicker2.SelectedItem?.ToString();
        _entry.WordCount = (_entry.Content ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        _entry.UpdatedAt = DateTime.Now;

        if (_entry.Id == 0) await _database.SaveEntryAsync(_entry);

        // Save tags
        await _database.AssignTagsToEntryAsync(_entry, _selectedTags);

        await DisplayAlert("Saved", "Journal entry saved successfully", "OK");
        await Navigation.PopAsync();
    }
}
