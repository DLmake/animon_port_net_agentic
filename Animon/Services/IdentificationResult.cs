namespace Animon.Services;
public class IdentificationResult {
    public int? SpeciesId { get; set; }
    public string CommonName { get; set; } = "";
    public string ScientificName { get; set; } = "";
    public string Category { get; set; } = "";
    public string Rarity { get; set; } = "common";
    public double Confidence { get; set; }
    public string? AiProviderId { get; set; }
}
