using SQLite;
using Journal.Models;

namespace Journal.Data;
public class JournalDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public JournalDatabase(string dbPath)
    {
        _database = new SQLiteAsyncConnection(dbPath);
        _database.CreateTableAsync<JournalEntry>().Wait();
        _database.CreateTableAsync<Tag>().Wait();
        _database.CreateTableAsync<JournalEntryTag>().Wait();

        SeedPrebuiltTags(); // add default tags
    }

    private async void SeedPrebuiltTags()
    {
        var prebuilt = new string[]
        {
            "Work","Career","Studies","Family","Friends","Relationships","Health","Fitness",
            "Personal Growth","Self-care","Hobbies","Travel","Nature","Finance","Spirituality",
            "Birthday","Holiday","Vacation","Celebration","Exercise","Reading","Writing",
            "Cooking","Meditation","Yoga","Music","Shopping","Parenting","Projects","Planning","Reflection"
        };

        foreach (var tagName in prebuilt)
        {
            var existing = await _database.Table<Tag>()
                .Where(t => t.Name == tagName)
                .FirstOrDefaultAsync();

            if (existing == null)
            {
                await _database.InsertAsync(new Tag { Name = tagName, Category = "Prebuilt" });
            }
        }
    }

    // ============================
    // JournalEntry Methods (existing)
    // ============================
    public Task<JournalEntry> GetEntryByDateAsync(DateTime date)
        => _database.Table<JournalEntry>()
                    .Where(e => e.EntryDate == date.Date)
                    .FirstOrDefaultAsync();

    public async Task SaveEntryAsync(JournalEntry entry)
    {
        if (entry.Id == 0)
            await _database.InsertAsync(entry);
        else
            await _database.UpdateAsync(entry);
    }

    public Task DeleteEntryAsync(JournalEntry entry)
        => _database.DeleteAsync(entry);

    // ============================
    // Tag Methods
    // ============================
    public Task<List<Tag>> GetAllTagsAsync()
        => _database.Table<Tag>().OrderBy(t => t.Name).ToListAsync();

    public async Task<Tag> AddCustomTagAsync(string tagName)
    {
        var existing = await _database.Table<Tag>()
            .Where(t => t.Name == tagName)
            .FirstOrDefaultAsync();

        if (existing != null)
            return existing;

        var tag = new Tag { Name = tagName, Category = "Custom" };
        await _database.InsertAsync(tag);
        return tag;
    }

    // ============================
    // Linking JournalEntry <-> Tag
    // ============================
    public async Task AssignTagsToEntryAsync(JournalEntry entry, List<Tag> tags)
    {
        // Remove old links
        await _database.Table<JournalEntryTag>()
            .Where(jt => jt.JournalEntryId == entry.Id)
            .DeleteAsync();

        // Add new links
        foreach (var tag in tags)
        {
            await _database.InsertAsync(new JournalEntryTag
            {
                JournalEntryId = entry.Id,
                TagId = tag.Id
            });
        }
    }

    public async Task<List<Tag>> GetTagsForEntryAsync(JournalEntry entry)
    {
        var links = await _database.Table<JournalEntryTag>()
            .Where(jt => jt.JournalEntryId == entry.Id)
            .ToListAsync();

        var tags = new List<Tag>();
        foreach (var link in links)
        {
            var tag = await _database.Table<Tag>()
                .Where(t => t.Id == link.TagId)
                .FirstOrDefaultAsync();
            if (tag != null) tags.Add(tag);
        }
        return tags;
    }
}
