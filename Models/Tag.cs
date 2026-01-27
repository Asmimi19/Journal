using SQLite;

namespace Journal.Models;

public class Tag
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string Name { get; set; } = string.Empty;

    // Category: optional
    public string Category { get; set; } = "Custom"; // Prebuilt tags can have category like Work, Health, Travel
}