# Logic Agent
Branch: feature/logic | Status: PENDING

## Current task
—

## Done (last 3)
—

## Next
- Services/INaturalistService.cs — POST photo to Vision API, parse result, use API key from Preferences
- Services/PhotoService.cs — MediaPicker + copy to AppDataDirectory/photos/
- Services/LocationService.cs — Geolocation.GetLocationAsync()
- Services/SettingsService.cs — read/write INaturalistApiKey via Preferences
- ViewModels: DashboardViewModel, CaptureViewModel, PokedexViewModel, SpeciesDetailViewModel, SightingDetailViewModel, MapViewModel, SettingsViewModel
- Navigation: Shell-based routing, register routes in AppShell.xaml

## Blockers / decisions
- iNaturalist Vision API endpoint: https://api.inaturalist.org/v1/computervision/score_image
- API key stored in Preferences["inat_api_key"] — read in INaturalistService
- CommunityToolkit.Mvvm: use [ObservableProperty] and [RelayCommand]
- Depends on Data agent completing DatabaseContext + repositories first
- See docs/FEATURES.md for all screens and business logic
