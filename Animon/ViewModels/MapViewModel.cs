using Animon.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class MapViewModel : BaseViewModel {
    readonly SightingRepository _sightings;
    readonly SpeciesRepository _species;
    public MapViewModel(SightingRepository sightings, SpeciesRepository species) {
        _sightings = sightings; _species = species;
    }
    [ObservableProperty] string mapHtml = "";
    [RelayCommand] async Task Load() {
        IsBusy = true;
        try {
            var allSightings = await _sightings.GetAllAsync();
            var allSpecies = await _species.GetAllAsync();
            var dict = allSpecies.ToDictionary(sp => sp.Id);
            MapHtml = BuildMapHtml(allSightings.Select(s => (s, dict.TryGetValue(s.SpeciesId, out var sp) ? sp : null)).ToList());
        } finally { IsBusy = false; }
    }
    static string RarityColor(string? r) => r switch {
        "uncommon" => "#6fcb9f", "rare" => "#93c5fd", "epic" => "#c084fc",
        "legendary" => "#ffe28a", "extinct" => "#fca5a5", _ => "#94a3b8"
    };
    string BuildMapHtml(List<(Animon.Models.Sighting s, Animon.Models.Species? sp)> pins) {
        var markers = string.Join("\n", pins.Where(p => p.s.Lat.HasValue && p.s.Lng.HasValue).Select(p => {
            var color = RarityColor(p.sp?.Rarity);
            var name = (p.sp?.CommonName ?? "Unknown").Replace("'", "\\'");
            var rarity = (p.sp?.Rarity ?? "").ToUpper();
            return $"L.circleMarker([{p.s.Lat!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)},{p.s.Lng!.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)}],{{radius:9,color:'#fff',fillColor:'{color}',fillOpacity:0.9,weight:2}}).bindPopup('<b style=\"font-family:monospace\">{name}</b><br><span style=\"color:{color}\">{rarity}</span>').addTo(map);";
        }));
        return @$"<!DOCTYPE html><html><head><meta name=""viewport"" content=""width=device-width,initial-scale=1""><link rel=""stylesheet"" href=""https://unpkg.com/leaflet@1.9.4/dist/leaflet.css""/><style>body{{margin:0;background:#0f1923}}#map{{height:100vh;width:100vw}}</style></head><body><div id=""map""></div><script src=""https://unpkg.com/leaflet@1.9.4/dist/leaflet.js""></script><script>var map=L.map('map').setView([20,0],2);L.tileLayer('https://{{s}}.tile.openstreetmap.org/{{z}}/{{x}}/{{y}}.png',{{attribution:'© OSM'}}).addTo(map);{markers}</script></body></html>";
    }
}
