using SQLite;
using Animon.Models;
namespace Animon.Data;
public class SpeciesRepository {
    readonly SQLiteAsyncConnection _db;
    public SpeciesRepository(DatabaseContext ctx) => _db = ctx.Connection;
    public Task<List<Species>> GetAllAsync() => _db.Table<Species>().ToListAsync();
    public async Task<Species?> GetByIdAsync(int id) => await _db.Table<Species>().Where(s => s.Id == id).FirstOrDefaultAsync();
    public Task<List<Species>> GetByCategoryAsync(string cat) => _db.Table<Species>().Where(s => s.Category == cat).ToListAsync();
    public Task<List<Species>> SearchAsync(string q) => _db.Table<Species>().Where(s => s.CommonName.Contains(q) || (s.ScientificName != null && s.ScientificName.Contains(q))).ToListAsync();
    public Task<int> InsertAsync(Species s) => _db.InsertAsync(s);
    public async Task IncrementSightingsAsync(int id) {
        var s = await GetByIdAsync(id);
        if (s is not null) { s.TotalSightings++; await _db.UpdateAsync(s); }
    }
}
