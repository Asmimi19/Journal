using Journal.Data;
using Journal.Models;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Journal;

public partial class AnalyticsPage : ContentPage
{
    private readonly JournalDatabase _database;
    private List<JournalEntry> _entries = new();

    public AnalyticsPage(JournalDatabase database)
    {
        InitializeComponent();
        _database = database;

        Appearing += async (_, _) => await LoadAnalyticsAsync();
    }

    private async Task LoadAnalyticsAsync()
    {
        _entries = await _database.GetAllEntriesAsync();

        if (!_entries.Any())
        {
            await DisplayAlert("No Data", "No journal entries available.", "OK");
            return;
        }

        ComputeMostFrequentMood();
        ComputeStreaks();
        ComputeMostUsedTags();
    }

    private void ComputeMostFrequentMood()
    {
        var moodGroups = _entries
            .GroupBy(e => string.IsNullOrWhiteSpace(e.PrimaryMood) ? "Unknown" : e.PrimaryMood)
            .Select(g => new { Mood = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .ToList();

        if (moodGroups.Any())
            MostFrequentMoodLabel.Text = $"{moodGroups.First().Mood} ({moodGroups.First().Count})";
        else
            MostFrequentMoodLabel.Text = "N/A";
    }

    private void ComputeStreaks()
    {
        var dates = _entries.Select(e => e.EntryDate.Date).Distinct().OrderBy(d => d).ToList();
        if (!dates.Any()) return;

        int longest = 0, current = 0;
        DateTime? previous = null;
        foreach (var date in dates)
        {
            if (previous == null || date == previous.Value.AddDays(1)) current++;
            else current = 1;

            if (current > longest) longest = current;
            previous = date;
        }

        int currentStreak = 0;
        if (dates.Last() == DateTime.Today)
        {
            currentStreak = 1;
            for (int i = dates.Count - 2; i >= 0; i--)
            {
                if (dates[i] == dates[i + 1].AddDays(-1)) currentStreak++;
                else break;
            }
        }

        CurrentStreakLabel.Text = $"{currentStreak} 🔥";
        LongestStreakLabel.Text = longest.ToString();

        // Missed days
        var missed = new List<string>();
        for (DateTime d = dates.First(); d <= DateTime.Today; d = d.AddDays(1))
            if (!dates.Contains(d)) missed.Add(d.ToString("dd MMM"));

        MissedDaysLabel.Text = missed.Any() ? string.Join(", ", missed.TakeLast(5)) : "None";
    }

    private void ComputeMostUsedTags()
    {
        var allTags = _entries
            .SelectMany(e => string.IsNullOrWhiteSpace(e.TagList) ? Array.Empty<string>() : e.TagList.Split(',', StringSplitOptions.TrimEntries))
            .ToList();

        if (!allTags.Any())
        {
            MostUsedTagsLabel.Text = "N/A";
            return;
        }

        var tagCounts = allTags
            .GroupBy(t => t)
            .Select(g => new { Tag = g.Key, Count = g.Count() })
            .OrderByDescending(g => g.Count)
            .ToList();

        MostUsedTagsLabel.Text = string.Join(", ", tagCounts.Take(5).Select(t => $"{t.Tag}({t.Count})"));
    }
}
