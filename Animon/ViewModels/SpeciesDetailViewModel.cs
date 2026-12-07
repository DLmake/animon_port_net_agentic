using Animon.Data;
using Animon.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class SpeciesDetailViewModel : BaseViewModel {
    readonly SpeciesRepository _species;
    readonly SightingRepository _sightings;
    public SpeciesDetailViewModel(SpeciesRepository species, SightingRepository sightings) {
        _species = species; _sightings = sightings;
    }
    [ObservableProperty] Species? species;
    [ObservableProperty] bool isCaught;
    public bool IsNotCaught => !IsCaught;
    partial void OnIsCaughtChanged(bool value) => OnPropertyChanged(nameof(IsNotCaught));
    public string RarityDisplay => Species?.Rarity?.ToUpper() switch {
        "UNCOMMON" => "★★ UNCOMMON",
        "RARE" => "★★★ RARE",
        "EPIC" => "★★★★ EPIC",
        "LEGENDARY" => "★★★★★ LEGENDARY",
        _ => "★ COMMON"
    };
    [RelayCommand] async Task Load(int id) {
        IsBusy = true;
        try {
            Species = await _species.GetByIdAsync(id);
            var caughtIds = await _sightings.GetCaughtSpeciesIdsAsync();
            IsCaught = caughtIds.Contains(id);
            OnPropertyChanged(nameof(RarityDisplay));
        } finally { IsBusy = false; }
    }
    [RelayCommand] async Task Capture() =>
        await Shell.Current.GoToAsync("//capture");
}
