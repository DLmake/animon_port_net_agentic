# BuildQA Agent
Branch: feature/buildqa | Status: DONE

## Completed
- AndroidManifest.xml: added CAMERA, READ_MEDIA_IMAGES, ACCESS_FINE/COARSE_LOCATION, READ_EXTERNAL_STORAGE
- Merged main (all 3 feature branches) into feature/buildqa
- Fixed CS0104: `Image` ambiguous reference in DatabaseContext.cs → `Animon.Models.Image`
- Fixed CS compilation error: SettingsViewModel `_db.InitAsync()` → `InitializeAsync()`
- Fixed bool-invert binding: added `IsNotBusy` to BaseViewModel, `IsNotCaught` to SpeciesDetailViewModel
- Fixed MapPage.xaml WebView `IsVisible` to use `{Binding IsNotBusy}`
- Fixed SpeciesDetailPage.xaml NOT CAUGHT section to use `{Binding IsNotCaught}`
- Fixed CS8619 nullability warning in SpeciesRepository.GetByIdAsync
- Fixed SettingsViewModel.ClearData to also drop Images table
- Fixed SettingsPage label "Claude API Key" → "iNaturalist API Key"

## C# Compilation Result
0 errors, 1 warning (CS0618: PickPhotoAsync obsolete — still functional)

## Feature Checklist
- [x] 7 screens: 5 Shell tabs + 2 detail routes registered
- [x] SQLite models: Species, Sighting, Image (correct fields)
- [x] Seed data: 10 species + 3 sightings
- [x] iNaturalist API key via Preferences["inat_api_key"] + SettingsPage
- [x] Photo: MediaPicker in PhotoService
- [x] GPS: LocationService.GetLocationAsync
- [x] Press Start 2P font in MauiProgram.cs
- [x] Retro color palette in Colors.xaml
- [x] Map: Leaflet HTML in MapViewModel, WebView in MapPage

## Known Gaps / Manual Actions Required
1. **Android 37 SDK platform not installed** — `dotnet build -f net11.0-android` fails with XA5207.
   Fix: run `dotnet build Animon/Animon.csproj -t:InstallAndroidDependencies -f net11.0-android "-p:AndroidSdkDirectory=$HOME/Library/Android/sdk" -p:AcceptAndroidSDKLicenses=true`
2. DashboardPage.xaml and PokedexPage.xaml are stub XAML (UI agent did not fill these in); ViewModels are complete.
3. CS0618 warning: `MediaPicker.PickPhotoAsync` is obsolete; functionally fine until MAUI deprecates it.
