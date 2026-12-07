using SQLite;
namespace Animon.Models;
[Table("Images")]
public class Image {
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public int SightingId { get; set; }
    public string FilePath { get; set; } = "";
    public string? FileHash { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public long FileSizeBytes { get; set; }
}
