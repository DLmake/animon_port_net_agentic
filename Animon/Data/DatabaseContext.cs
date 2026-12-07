using SQLite;
using Animon.Models;
namespace Animon.Data;
public class DatabaseContext {
    public SQLiteAsyncConnection Connection { get; }
    public DatabaseContext() {
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "animon.db3");
        Connection = new SQLiteAsyncConnection(dbPath);
    }
    public async Task InitAsync() {
        await Connection.CreateTableAsync<Species>();
        await Connection.CreateTableAsync<Sighting>();
    }
}
