# Logic Agent
Branch: feature/logic | Status: DONE

## Current task
—

## Done (last 5)
- Services: SettingsService, INaturalistService, PhotoService, LocationService, IdentificationResult
- ViewModels: BaseViewModel, DashboardViewModel, PokedexViewModel, CaptureViewModel, SpeciesDetailViewModel, SightingDetailViewModel, MapViewModel, SettingsViewModel + SightingEntry/SpeciesEntry records
- AppShell: 5-tab navigation (dashboard, pokedex, capture, map, settings) + 2 detail routes
- Views: 7 stub XAML pages with code-behind + IQueryAttributable for detail pages
- MauiProgram: DI registrations for all data, services, VMs, pages

## Notes for other agents
- SettingsService stores iNaturalist API key under "inat_api_key" via Preferences
- INaturalistService calls https://api.inaturalist.org/v1/computervision/score_image
- CaptureViewModel: TakePhotoCommand, PickPhotoCommand, IdentifyCommand, SaveCommand, RetakeCommand; CanIdentify is a computed bool
- SettingsViewModel: SaveApiKeyCommand (not SaveCommand), ClearDataCommand, ApiKeyStatus/Color, StorageInfo
- SightingDetailViewModel: GpsDisplay, ViewSpeciesCommand, BackCommand
- SpeciesDetailViewModel: RarityDisplay, CaptureCommand
- Model stubs in Models/ and Data/ — data agent's real versions on feature/data will override these on merge
- Shell routes: //dashboard, //pokedex, //capture, //map, //settings; detail routes: sighting-detail?id=N, species-detail?id=N

## Blockers / decisions
—
