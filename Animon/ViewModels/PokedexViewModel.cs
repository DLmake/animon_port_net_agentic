using System.Collections.ObjectModel;
using Animon.Data;
using Animon.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class PokedexViewModel : BaseViewModel {
    readonly SpeciesRepository _species;
    readonly SightingRepository _sightings;
    List<SpeciesEntry> _all = new();
    public PokedexViewModel(SpeciesRepository species, SightingRepository sightings) {
        _species = species; _sightings = sightings;
    }
    [ObservableProperty] ObservableCollection<SpeciesEntry> filteredSpecies = new();
    [ObservableProperty] string searchText = "";
    [ObservableProperty] string selectedCategory = "";
    public List<string> Categories { get; } = ["", "mammal","bird","reptile","amphibian","insect","arachnid","plant","fungi","fish"];
    partial void OnSearchTextChanged(string value) => ApplyFilter();
    partial void OnSelectedCategoryChanged(string value) => ApplyFilter();
    [RelayCommand] async Task Load() {
        IsBusy = true;
        try {
            var allSpecies = await _species.GetAllAsync();
            var caughtIds = await _sightings.GetCaughtSpeciesIdsAsync();
            var caughtSet = caughtIds.ToHashSet();
            _all = allSpecies.Select(sp => new SpeciesEntry(sp, caughtSet.Contains(sp.Id))).ToList();
            ApplyFilter();
        } finally { IsBusy = false; }
    }
    [RelayCommand] void SelectCategory(string cat) => SelectedCategory = cat;
    [RelayCommand] async Task ViewSpecies(SpeciesEntry? entry) {
        if (entry?.Species != null)
            await Shell.Current.GoToAsync($"species-detail?id={entry.Species.Id}");
    }
    void ApplyFilter() {
        var filtered = _all.AsEnumerable();
        if (!string.IsNullOrEmpty(SearchText))
            filtered = filtered.Where(e => e.Species.CommonName.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrEmpty(SelectedCategory))
            filtered = filtered.Where(e => e.Species.Category == SelectedCategory);
        FilteredSpecies = new ObservableCollection<SpeciesEntry>(filtered);
    }
}
