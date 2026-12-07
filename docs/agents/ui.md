# UI Agent
Branch: feature/ui | Status: DONE

## What was built
- `Resources/Fonts/PressStart2P-Regular.ttf` — pixel font downloaded from Google Fonts
- `Resources/Styles/Colors.xaml` — full retro palette (bg, primary, success, gold, border, rarity colors)
- `Resources/Styles/Styles.xaml` — RetroButton, RetroButtonSecondary, RetroButtonDanger, RetroLabel, RetroHeading, RetroEntry, RetroCard, Shell styles
- `Converters/RarityColorConverter.cs` — rarity string → Color
- `Converters/CategoryEmojiConverter.cs` — category string → emoji
- `Converters/ConfidenceToPercentConverter.cs` — double → "XX%"
- `Converters/NullToBoolConverter.cs` — null/empty → bool (invertable via parameter)
- `Converters/HtmlSourceConverter.cs` — string → HtmlWebViewSource
- `App.xaml` — xmlns:converters + all 5 converters registered as app-level resources
- `MauiProgram.cs` — PressStart2P font registered
- `Views/DashboardPage.xaml` — stats grid (5 cols), empty state, 2-col sightings CollectionView
- `Views/PokedexPage.xaml` — search bar, horizontal category filter, 3-col species grid
- `Views/CapturePage.xaml` — photo preview zone, camera/gallery buttons, identify flow, result card
- `Views/SpeciesDetailPage.xaml` — hero image, taxonomy table, caught/uncaught status badge
- `Views/SightingDetailPage.xaml` — sighting photo, catch data table, action buttons
- `Views/MapPage.xaml` — WebView with HtmlSourceConverter + activity indicator
- `Views/SettingsPage.xaml` — API key entry/save, about section, clear data

## Key decisions
- NullToBoolConverter with ConverterParameter="invert" handles show/hide toggling
- All page-level bindings use {Binding ...} — ViewModels are the Logic agent's concern
- Converters registered at App.xaml level so all pages use {StaticResource ...} without per-page xmlns
- Pokedex active-category button color handled by Logic agent ViewModel (SelectCategoryCommand)
- IsCaught opacity on Pokedex grid: Logic agent ViewModel exposes IsCaught as double (1.0/0.4)
