using Animon.Models;
namespace Animon.Data;
public class SightingRepository {
    readonly DatabaseContext _db;
    public SightingRepository(DatabaseContext db) => _db = db;
    public Task<List<Sighting>> GetAllAsync() => _db.Connection.Table<Sighting>().OrderByDescending(s => s.SightedAt).ToListAsync();
    public Task<List<Sighting>> GetBySpeciesIdAsync(int speciesId) => _db.Connection.Table<Sighting>().Where(s => s.SpeciesId == speciesId).ToListAsync();
    public Task<int> InsertAsync(Sighting s) => _db.Connection.InsertAsync(s);
    public Task<int> DeleteAsync(int id) => _db.Connection.DeleteAsync<Sighting>(id);
    public async Task<List<int>> GetCaughtSpeciesIdsAsync() {
        var all = await _db.Connection.Table<Sighting>().ToListAsync();
        return all.Select(s => s.SpeciesId).Distinct().ToList();
    }
    public async Task<(int total, int animals, int insects, int plants, int legendary)> GetStatsAsync() {
        var sightings = await GetAllAsync();
        var speciesIds = sightings.Select(s => s.SpeciesId).Distinct().ToList();
        return (speciesIds.Count, 0, 0, 0, 0);
    }
}
