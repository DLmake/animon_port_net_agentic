using SQLite;
namespace Animon.Models;
[Table("Sightings")]
public class Sighting {
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int SpeciesId { get; set; }
    public string? ImagePath { get; set; }
    public double? Lat { get; set; }
    public double? Lng { get; set; }
    public double? Altitude { get; set; }
    public string? LocationName { get; set; }
    public string? CountryCode { get; set; }
    public DateTime SightedAt { get; set; }
    public string? Notes { get; set; }
    public double? AiConfidence { get; set; }
    public bool IsFirstSighting { get; set; }
}
