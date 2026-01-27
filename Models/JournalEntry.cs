using SQLite;

namespace Journal.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime EntryDate { get; set; }
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string PrimaryMood { get; set; } = "";
    public string? SecondaryMood1 { get; set; }
    public string? SecondaryMood2 { get; set; }
    public int WordCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    [Ignore]
    public string TagList { get; set; } = "";
}