using SQLite;
using Animon.Models;
namespace Animon.Data;
public class SightingRepository {
    readonly SQLiteAsyncConnection _db;
    public SightingRepository(DatabaseContext ctx) => _db = ctx.Connection;
    public Task<List<Sighting>> GetAllAsync() => _db.Table<Sighting>().OrderByDescending(s => s.SightedAt).ToListAsync();
    public Task<List<Sighting>> GetBySpeciesIdAsync(int speciesId) => _db.Table<Sighting>().Where(s => s.SpeciesId == speciesId).ToListAsync();
    public Task<int> InsertAsync(Sighting s) => _db.InsertAsync(s);
    public Task DeleteAsync(int id) => _db.DeleteAsync<Sighting>(id);
    public async Task<List<int>> GetCaughtSpeciesIdsAsync() {
        var sightings = await _db.Table<Sighting>().ToListAsync();
        return sightings.Select(s => s.SpeciesId).Distinct().ToList();
    }
    public async Task<(int total, int animals, int insects, int plants, int legendary)> GetStatsAsync() {
        var allSightings = await GetAllAsync();
        var allSpecies = await _db.Table<Species>().ToListAsync();
        var dict = allSpecies.ToDictionary(sp => sp.Id);
        return (
            total: allSightings.Count,
            animals: allSightings.Count(s => dict.TryGetValue(s.SpeciesId, out var sp) && (sp.Category == "mammal" || sp.Category == "bird")),
            insects: allSightings.Count(s => dict.TryGetValue(s.SpeciesId, out var sp) && sp.Category == "insect"),
            plants: allSightings.Count(s => dict.TryGetValue(s.SpeciesId, out var sp) && sp.Category == "plant"),
            legendary: allSightings.Count(s => dict.TryGetValue(s.SpeciesId, out var sp) && sp.Rarity == "legendary")
        );
    }
}
