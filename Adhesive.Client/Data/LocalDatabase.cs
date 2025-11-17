using SQLite;

namespace Adhesive.Client.Data;

public class PendingJournal
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string PayloadJson { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string SyncState { get; set; } = "Pending"; // "Pending", "Synced", "Failed"
}

public class LocalDatabase
{
    private readonly SQLiteAsyncConnection _database;

    public LocalDatabase(string databasePath)
    {
        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitAsync()
    {
        try
        {
            await _database.CreateTableAsync<PendingJournal>();
        }
        catch
        {
            // Table might already exist
        }
    }

    public Task<List<PendingJournal>> GetPendingJournalsAsync()
    {
        return _database.Table<PendingJournal>()
            .Where(p => p.SyncState == "Pending")
            .ToListAsync();
    }

    public Task<int> SavePendingJournalAsync(PendingJournal journal)
    {
        return _database.InsertAsync(journal);
    }

    public Task<int> UpdatePendingJournalAsync(PendingJournal journal)
    {
        return _database.UpdateAsync(journal);
    }

    public Task<int> DeletePendingJournalAsync(int id)
    {
        return _database.DeleteAsync<PendingJournal>(id);
    }
}
