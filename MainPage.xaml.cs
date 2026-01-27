using Journal.Models;
using Journal.Data;
using Markdig;

namespace Journal;

public partial class MainPage : ContentPage
{
    private readonly JournalDatabase _database;
    private JournalEntry _todayEntry;

    // Mood categories
    private readonly string[] Positive = { "Happy", "Excited", "Relaxed", "Grateful", "Confident" };
    private readonly string[] Neutral = { "Calm", "Thoughtful", "Curious", "Nostalgic", "Bored" };
    private readonly string[] Negative = { "Sad", "Angry", "Stressed", "Lonely", "Anxious" };

    public MainPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        // Load today's entry if exists
        LoadTodayEntry();

        // Initialize mood pickers
        var allMoods = Positive.Concat(Neutral).Concat(Negative).ToList();
        PrimaryMoodPicker.ItemsSource = allMoods;
        SecondaryMoodPicker1.ItemsSource = allMoods;
        SecondaryMoodPicker2.ItemsSource = allMoods;

        // Markdown live preview
        ContentEditor.TextChanged += OnMarkdownChanged;
    }

    private async void LoadTodayEntry()
    {
        var today = DateTime.Today;
        _todayEntry = await _database.GetEntryByDateAsync(today);

        if (_todayEntry != null)
        {
            TitleEntry.Text = _todayEntry.Title;
            ContentEditor.Text = _todayEntry.Content;
            PrimaryMoodPicker.SelectedItem = _todayEntry.PrimaryMood;
            SecondaryMoodPicker1.SelectedItem = _todayEntry.SecondaryMood1;
            SecondaryMoodPicker2.SelectedItem = _todayEntry.SecondaryMood2;
        }
    }

    private void OnMarkdownChanged(object sender, TextChangedEventArgs e)
    {
        var markdown = e.NewTextValue ?? string.Empty;
        var html = Markdown.ToHtml(markdown);
        MarkdownPreview.Text = html;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Validate primary mood
        if (PrimaryMoodPicker.SelectedItem == null)
        {
            await DisplayAlert("Missing Mood", "Please select your primary mood.", "OK");
            return;
        }

        var contentText = ContentEditor.Text ?? string.Empty;

        if (_todayEntry == null)
        {
            _todayEntry = new JournalEntry
            {
                EntryDate = DateTime.Today,
                CreatedAt = DateTime.Now
            };
        }

        _todayEntry.Title = TitleEntry.Text;
        _todayEntry.Content = contentText;
        _todayEntry.PrimaryMood = PrimaryMoodPicker.SelectedItem.ToString();
        _todayEntry.SecondaryMood1 = SecondaryMoodPicker1.SelectedItem?.ToString();
        _todayEntry.SecondaryMood2 = SecondaryMoodPicker2.SelectedItem?.ToString();
        _todayEntry.WordCount = contentText.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
        _todayEntry.UpdatedAt = DateTime.Now;

        await _database.SaveEntryAsync(_todayEntry);

        await DisplayAlert("Saved", "Today's journal entry has been saved.", "OK");
    }
    private List<Tag> _allTags = new List<Tag>();
    private List<Tag> _selectedTags = new List<Tag>();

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
                    if (_selectedTags.Contains(t)) _selectedTags.Remove(t);
                }
            };

            var row = new HorizontalStackLayout
            {
                Spacing = 5,
                Children = { checkBox, label }
            };

            TagsContainer.Children.Add(row);
        }

        // If editing existing entry, preselect
        if (_todayEntry != null)
        {
            var entryTags = await _database.GetTagsForEntryAsync(_todayEntry);
            foreach (var child in TagsContainer.Children)
            {
                if (child is HorizontalStackLayout h && h.Children[0] is CheckBox cb)
                {
                    var tag = cb.BindingContext as Tag;
                    if (entryTags.Any(t => t.Id == tag.Id))
                    {
                        cb.IsChecked = true;
                    }
                }
            }
        }
    }

// Add custom tag button
    private async void OnAddCustomTagClicked(object sender, EventArgs e)
    {
        var text = CustomTagEntry.Text?.Trim();
        if (string.IsNullOrWhiteSpace(text)) return;

        var tag = await _database.AddCustomTagAsync(text);
        _selectedTags.Add(tag);

        CustomTagEntry.Text = string.Empty;
        LoadTags();
    }

}
