using SQLite;

namespace Journal.Models;

public class Tag
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique]
    public string Name { get; set; } = "";

    public string Category { get; set; } = "Custom";
}