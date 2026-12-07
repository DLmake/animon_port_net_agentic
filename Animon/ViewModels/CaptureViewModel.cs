using Animon.Data;
using Animon.Models;
using Animon.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Animon.ViewModels;
public partial class CaptureViewModel : BaseViewModel {
    readonly PhotoService _photo;
    readonly INaturalistService _inat;
    readonly LocationService _location;
    readonly SightingRepository _sightings;
    readonly SpeciesRepository _speciesRepo;
    double? _lat, _lng;
    public CaptureViewModel(PhotoService photo, INaturalistService inat, LocationService location, SightingRepository sightings, SpeciesRepository speciesRepo) {
        _photo = photo; _inat = inat; _location = location; _sightings = sightings; _speciesRepo = speciesRepo;
    }
    [ObservableProperty] string? photoPath;
    [ObservableProperty] IdentificationResult? identified;
    [ObservableProperty] bool isIdentifying;
    public bool CanIdentify => PhotoPath != null && Identified == null && !IsIdentifying;
    partial void OnPhotoPathChanged(string? value) => OnPropertyChanged(nameof(CanIdentify));
    partial void OnIdentifiedChanged(IdentificationResult? value) => OnPropertyChanged(nameof(CanIdentify));
    partial void OnIsIdentifyingChanged(bool value) => OnPropertyChanged(nameof(CanIdentify));
    [ObservableProperty] string notes = "";
    [ObservableProperty] string locationStatus = "";
    [RelayCommand] async Task TakePhoto() {
        var path = await _photo.CapturePhotoAsync();
        if (path != null) { PhotoPath = path; await TryGetLocationAsync(); }
    }
    [RelayCommand] async Task PickPhoto() {
        var path = await _photo.PickPhotoAsync();
        if (path != null) { PhotoPath = path; await TryGetLocationAsync(); }
    }
    [RelayCommand] async Task Identify() {
        if (PhotoPath == null) return;
        IsIdentifying = true;
        try { Identified = await _inat.ScoreImageAsync(PhotoPath, _lat, _lng); }
        catch (Exception ex) { Identified = new IdentificationResult { CommonName = ex.Message }; }
        finally { IsIdentifying = false; }
    }
    [RelayCommand] async Task Save() {
        if (PhotoPath == null || Identified == null) return;
        IsBusy = true;
        try {
            int speciesId = 0;
            if (Identified.AiProviderId != null) {
                var allSpecies = await _speciesRepo.GetAllAsync();
                var match = allSpecies.FirstOrDefault(s => s.AiProviderId == Identified.AiProviderId);
                speciesId = match?.Id ?? 0;
            }
            var sighting = new Sighting {
                SpeciesId = speciesId, ImagePath = PhotoPath,
                Lat = _lat, Lng = _lng, SightedAt = DateTime.Now,
                Notes = Notes, AiConfidence = Identified.Confidence
            };
            await _sightings.InsertAsync(sighting);
            Retake();
            await Shell.Current.GoToAsync("//dashboard");
        } finally { IsBusy = false; }
    }
    [RelayCommand] void Retake() {
        PhotoPath = null; Identified = null; Notes = ""; LocationStatus = ""; _lat = null; _lng = null;
    }
    async Task TryGetLocationAsync() {
        LocationStatus = "Getting location...";
        var loc = await _location.GetLocationAsync();
        if (loc.HasValue) {
            _lat = loc.Value.lat; _lng = loc.Value.lng;
            LocationStatus = $"{_lat:F4}, {_lng:F4}";
        } else { LocationStatus = "Location unavailable"; }
    }
}
