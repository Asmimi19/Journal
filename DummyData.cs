using Journal.Models;
using System;
using System.Collections.Generic;

public static class DummyData
{
    public static List<JournalEntry> GetDummyEntries()
    {
        return new List<JournalEntry>
        {
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-9),
                Title = "Morning Jog",
                Content = "Went for a morning jog in the park. Felt energized.",
                PrimaryMood = "Happy",
                TagList = "Fitness,Health",
                WordCount = 12,
                CreatedAt = DateTime.Now.AddDays(-9),
                UpdatedAt = DateTime.Now.AddDays(-9)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-8),
                Title = "Work Stress",
                Content = "Had a stressful day at work with deadlines.",
                PrimaryMood = "Sad",
                TagList = "Work,Stress",
                WordCount = 10,
                CreatedAt = DateTime.Now.AddDays(-8),
                UpdatedAt = DateTime.Now.AddDays(-8)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-7),
                Title = "Coffee with Friends",
                Content = "Met friends at a cafe and had fun chatting.",
                PrimaryMood = "Happy",
                TagList = "Friends,Leisure",
                WordCount = 11,
                CreatedAt = DateTime.Now.AddDays(-7),
                UpdatedAt = DateTime.Now.AddDays(-7)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-6),
                Title = "Reading Time",
                Content = "Finished reading a great book about personal growth.",
                PrimaryMood = "Content",
                TagList = "Personal Growth,Reading",
                WordCount = 10,
                CreatedAt = DateTime.Now.AddDays(-6),
                UpdatedAt = DateTime.Now.AddDays(-6)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-5),
                Title = "Office Presentation",
                Content = "Gave a presentation at work. Felt nervous but did well.",
                PrimaryMood = "Anxious",
                TagList = "Work,Career",
                WordCount = 12,
                CreatedAt = DateTime.Now.AddDays(-5),
                UpdatedAt = DateTime.Now.AddDays(-5)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-4),
                Title = "Yoga Session",
                Content = "Attended evening yoga session. Feeling relaxed.",
                PrimaryMood = "Calm",
                TagList = "Health,Yoga",
                WordCount = 10,
                CreatedAt = DateTime.Now.AddDays(-4),
                UpdatedAt = DateTime.Now.AddDays(-4)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-3),
                Title = "Movie Night",
                Content = "Watched a movie with family. Lots of laughter.",
                PrimaryMood = "Happy",
                TagList = "Family,Leisure",
                WordCount = 9,
                CreatedAt = DateTime.Now.AddDays(-3),
                UpdatedAt = DateTime.Now.AddDays(-3)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-2),
                Title = "Gym Workout",
                Content = "Intense workout at the gym. Feeling strong.",
                PrimaryMood = "Energetic",
                TagList = "Fitness,Health",
                WordCount = 8,
                CreatedAt = DateTime.Now.AddDays(-2),
                UpdatedAt = DateTime.Now.AddDays(-2)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today.AddDays(-1),
                Title = "Cooking Experiment",
                Content = "Tried a new recipe. It turned out great!",
                PrimaryMood = "Happy",
                TagList = "Cooking,Hobbies",
                WordCount = 10,
                CreatedAt = DateTime.Now.AddDays(-1),
                UpdatedAt = DateTime.Now.AddDays(-1)
            },
            new JournalEntry
            {
                EntryDate = DateTime.Today,
                Title = "Relaxing Evening",
                Content = "Spent the evening meditating and reflecting on the week.",
                PrimaryMood = "Calm",
                TagList = "Meditation,Reflection",
                WordCount = 11,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            },
        };
    }
}
