using Animon.Data;
using Animon.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class SightingDetailViewModel : BaseViewModel {
    readonly SightingRepository _sightings;
    readonly SpeciesRepository _species;
    public SightingDetailViewModel(SightingRepository sightings, SpeciesRepository species) {
        _sightings = sightings; _species = species;
    }
    [ObservableProperty] Sighting? sighting;
    [ObservableProperty] Species? species;
    public string GpsDisplay => Sighting?.Lat.HasValue == true
        ? $"{Sighting.Lat:F4}, {Sighting.Lng:F4}"
        : "Unknown";
    [RelayCommand] async Task Load(int id) {
        IsBusy = true;
        try {
            Sighting = (await _sightings.GetAllAsync()).FirstOrDefault(s => s.Id == id);
            if (Sighting != null) Species = await _species.GetByIdAsync(Sighting.SpeciesId);
            OnPropertyChanged(nameof(GpsDisplay));
        } finally { IsBusy = false; }
    }
    [RelayCommand] async Task Delete() {
        if (Sighting == null) return;
        await _sightings.DeleteAsync(Sighting.Id);
        await Shell.Current.GoToAsync("//dashboard");
    }
    [RelayCommand] async Task ViewSpecies() {
        if (Species != null)
            await Shell.Current.GoToAsync($"species-detail?id={Species.Id}");
    }
    [RelayCommand] async Task Back() => await Shell.Current.GoToAsync("..");
}
