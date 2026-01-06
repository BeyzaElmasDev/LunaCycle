using SQLite;

namespace LunaCycle;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;

    async Task Init()
    {
        if (_database is not null) return;

        
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "LunaCycleData.db3");

        _database = new SQLiteAsyncConnection(dbPath);
        await _database.CreateTableAsync<CycleLog>();
    }

    public async Task SaveLogAsync(CycleLog log)
    {
        await Init();
        await _database.InsertAsync(log);
    }

    public async Task<List<CycleLog>> GetLogsAsync()
    {
        await Init();
        return await _database.Table<CycleLog>().OrderByDescending(x => x.Date).ToListAsync();
    }
}