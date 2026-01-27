using SQLite;

namespace Journal.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public DateTime EntryDate { get; set; }

    public string Title { get; set; }

    public string Content { get; set; } // Markdown text

    public string PrimaryMood { get; set; }

    public string SecondaryMood1 { get; set; }

    public string SecondaryMood2 { get; set; }

    public string Category { get; set; }

    public int WordCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}