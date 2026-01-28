using SQLite;

namespace Journal.Models;

public class UserPin
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string HashedPin { get; set; }
}
