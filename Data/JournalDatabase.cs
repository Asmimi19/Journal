using Journal.Models;
using SQLite;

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

        Console.WriteLine($"DB PATH: {dbPath}");
        SeedPrebuiltTags();
    }

    private async void SeedPrebuiltTags()
    {
        string[] prebuilt = {
            "Work","Career","Studies","Family","Friends","Relationships","Health","Fitness",
            "Personal Growth","Self-care","Hobbies","Travel","Nature","Finance","Spirituality",
            "Birthday","Holiday","Vacation","Celebration","Exercise","Reading","Writing",
            "Cooking","Meditation","Yoga","Music","Shopping","Parenting","Projects","Planning","Reflection"
        };

        foreach (var name in prebuilt)
        {
            var exists = await _database.Table<Tag>().Where(t => t.Name == name).FirstOrDefaultAsync();
            if (exists == null)
                await _database.InsertAsync(new Tag { Name = name, Category = "Prebuilt" });
        }
    }

    public Task<List<JournalEntry>> GetAllEntriesAsync() => _database.Table<JournalEntry>().ToListAsync();

    public Task<JournalEntry> GetEntryByDateAsync(DateTime date)
        => _database.Table<JournalEntry>().Where(e => e.EntryDate == date.Date).FirstOrDefaultAsync();

    public async Task SaveEntryAsync(JournalEntry entry)
    {
        if (entry.Id == 0) await _database.InsertAsync(entry);
        else await _database.UpdateAsync(entry);
    }

    public Task DeleteEntryAsync(JournalEntry entry) => _database.DeleteAsync(entry);

    public Task<List<Tag>> GetAllTagsAsync() => _database.Table<Tag>().OrderBy(t => t.Name).ToListAsync();

    public async Task<Tag> AddCustomTagAsync(string tagName)
    {
        var existing = await _database.Table<Tag>().Where(t => t.Name == tagName).FirstOrDefaultAsync();
        if (existing != null) return existing;
        var tag = new Tag { Name = tagName, Category = "Custom" };
        await _database.InsertAsync(tag);
        return tag;
    }

    public async Task AssignTagsToEntryAsync(JournalEntry entry, List<Tag> tags)
    {
        await _database.Table<JournalEntryTag>().Where(jt => jt.JournalEntryId == entry.Id).DeleteAsync();
        foreach (var tag in tags)
            await _database.InsertAsync(new JournalEntryTag { JournalEntryId = entry.Id, TagId = tag.Id });
    }

    public async Task<List<Tag>> GetTagsForEntryAsync(JournalEntry entry)
    {
        var links = await _database.Table<JournalEntryTag>().Where(jt => jt.JournalEntryId == entry.Id).ToListAsync();
        return links.Select(jt => _database.Table<Tag>().Where(t => t.Id == jt.TagId).FirstOrDefaultAsync().Result)
                    .Where(t => t != null).ToList()!;
    }

    public async Task<List<int>> GetTagIdsForEntryAsync(int journalEntryId)
    {
        var links = await _database.Table<JournalEntryTag>()
                                   .Where(jt => jt.JournalEntryId == journalEntryId)
                                   .ToListAsync();
        return links.Select(jt => jt.TagId).ToList();
    }

    public Task<List<Tag>> GetTagsByIdsAsync(List<int> ids)
    {
        if (ids == null || !ids.Any()) return Task.FromResult(new List<Tag>());
        return _database.Table<Tag>().Where(t => ids.Contains(t.Id)).ToListAsync();
    }



    public async Task<List<JournalEntry>> SearchEntriesAsync(
    string searchText,
    int? tagId = null)
    {
        var entries = await _database.Table<JournalEntry>().ToListAsync();

        // Filter by text
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            searchText = searchText.ToLower();
            entries = entries.Where(e =>
                e.Title.ToLower().Contains(searchText) ||
                e.Content.ToLower().Contains(searchText)
            ).ToList();
        }

        // Filter by tag
        if (tagId.HasValue)
        {
            var links = await _database
                .Table<JournalEntryTag>()
                .Where(jt => jt.TagId == tagId.Value)
                .ToListAsync();

            var entryIds = links.Select(l => l.JournalEntryId).ToHashSet();
            entries = entries.Where(e => entryIds.Contains(e.Id)).ToList();
        }

        return entries.OrderByDescending(e => e.EntryDate).ToList();
    }


    public async Task DeleteAllDataAsync()
    {
        // Order matters because of relationships
        await _database.DeleteAllAsync<JournalEntryTag>();
        await _database.DeleteAllAsync<JournalEntry>();
        await _database.DeleteAllAsync<Tag>();
        await _database.DeleteAllAsync<UserPin>();
    }

}
