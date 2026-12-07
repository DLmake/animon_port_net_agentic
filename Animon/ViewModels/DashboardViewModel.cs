using System.Collections.ObjectModel;
using Animon.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class DashboardViewModel : BaseViewModel {
    readonly SightingRepository _sightings;
    readonly SpeciesRepository _species;
    public DashboardViewModel(SightingRepository sightings, SpeciesRepository species) {
        _sightings = sightings; _species = species;
    }
    [ObservableProperty] ObservableCollection<SightingEntry> sightings = new();
    [ObservableProperty] bool isEmpty;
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
        } finally { IsBusy = false; }
    }
    [RelayCommand] async Task ViewSighting(SightingEntry? entry) {
        if (entry?.Sighting != null)
            await Shell.Current.GoToAsync($"sighting-detail?id={entry.Sighting.Id}");
    }
}
