using System.Collections.ObjectModel;
using Animon.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public record Achievement(string Icon, string Name, string Goal, bool Unlocked);
public partial class DashboardViewModel : BaseViewModel {
    readonly SightingRepository _sightings;
    readonly SpeciesRepository _species;
    public DashboardViewModel(SightingRepository sightings, SpeciesRepository species) {
        _sightings = sightings; _species = species;
    }
    [ObservableProperty] ObservableCollection<SightingEntry> sightings = new();
    [ObservableProperty] bool isEmpty;
    [ObservableProperty] List<Achievement> achievements = new();
    [ObservableProperty] int totalCount, animalsCount, insectsCount, plantsCount, legendaryCount;
    [RelayCommand] async Task Load() {
        IsBusy = true;
        try {
            var allSightings = await _sightings.GetAllAsync();
            var allSpecies = await _species.GetAllAsync();
            var dict = allSpecies.ToDictionary(sp => sp.Id);
            var stats = await _sightings.GetStatsAsync();
            TotalCount = stats.total; AnimalsCount = stats.animals;
            InsectsCount = stats.insects; PlantsCount = stats.plants; LegendaryCount = stats.legendary;
            Sightings = new ObservableCollection<SightingEntry>(
                allSightings.Select(s => new SightingEntry(s, dict.TryGetValue(s.SpeciesId, out var sp) ? sp : null)));
            IsEmpty = !Sightings.Any();
            var caught = Sightings.Where(e => e.Species != null).Select(e => e.Species!).DistinctBy(sp => sp.Id).ToList();
            var countries = allSightings.Select(s => s.CountryCode).Where(c => !string.IsNullOrEmpty(c)).Distinct().Count();
            Achievements = [
                new("🏆", "FIRST CATCH", "Catch your first animon", Sightings.Any()),
                new("🎒", "COLLECTOR", "Catch 5 species", caught.Count >= 5),
                new("🔍", "NATURALIST", "Identify 10 species", caught.Count >= 10),
                new("🌍", "EXPLORER", "Sightings in 3 countries", countries >= 3),
                new("🐦", "BIRD WATCHER", "Catch a bird", caught.Any(sp => sp.Category == "bird")),
                new("💎", "RARE FIND", "Catch a rare animon", caught.Any(sp => sp.Rarity is "rare" or "epic" or "legendary")),
                new("👑", "LEGEND", "Catch a legendary", caught.Any(sp => sp.Rarity == "legendary")),
            ];
        } finally { IsBusy = false; }
    }
    public Action<SightingEntry?>? OnViewSighting { get; set; }
    [RelayCommand] void ViewSighting(SightingEntry? entry) => OnViewSighting?.Invoke(entry);
}
