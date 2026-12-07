using Animon.Models;
namespace Animon.Data;
public class SpeciesRepository {
    readonly DatabaseContext _db;
    public SpeciesRepository(DatabaseContext db) => _db = db;
    public Task<List<Species>> GetAllAsync() => _db.Connection.Table<Species>().ToListAsync();
    public Task<Species?> GetByIdAsync(int id) => _db.Connection.Table<Species>().Where(s => s.Id == id).FirstOrDefaultAsync();
    public Task<List<Species>> GetByCategoryAsync(string category) => _db.Connection.Table<Species>().Where(s => s.Category == category).ToListAsync();
    public Task<int> InsertAsync(Species s) => _db.Connection.InsertAsync(s);
    public Task<int> UpdateAsync(Species s) => _db.Connection.UpdateAsync(s);
    public async Task IncrementSightingsAsync(int id) {
        var sp = await GetByIdAsync(id);
        if (sp != null) { sp.TotalSightings++; await _db.Connection.UpdateAsync(sp); }
    }
}
