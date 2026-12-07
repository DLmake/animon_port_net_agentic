using SQLite;
namespace Animon.Models;
[Table("Species")]
public class Species {
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string CommonName { get; set; } = "";
    public string ScientificName { get; set; } = "";
    public string Category { get; set; } = "";
    public string? Kingdom { get; set; }
    public string? Family { get; set; }
    public string? Genus { get; set; }
    public string? Description { get; set; }
    public string Rarity { get; set; } = "common";
    public string? Habitat { get; set; }
    public string? ReferenceImagePath { get; set; }
    public string? AiProviderId { get; set; }
    public int TotalSightings { get; set; }
}
