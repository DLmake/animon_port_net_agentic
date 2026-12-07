# UI Agent
Branch: feature/ui | Status: PENDING

## Current task
—

## Done (last 3)
—

## Next
- Resources/Fonts/: add PressStart2P-Regular.ttf; register in MauiProgram
- Resources/Styles/Colors.xaml — retro palette (#0f1923, #fb2e01, #6fcb9f, #ffe28a, #fffeb3, #666547)
- Resources/Styles/Styles.xaml — RetroContainer, RetroButton, RetroLabel styles
- Views/WelcomePage.xaml — landing hero, feature cards
- Views/DashboardPage.xaml — stats bar + sighting grid (CollectionView)
- Views/CapturePage.xaml — camera zone, identify button, result card, notes, save
- Views/PokedexPage.xaml — search bar, category filter chips, species grid
- Views/SpeciesDetailPage.xaml — species card, taxonomy table, caught badge
- Views/SightingDetailPage.xaml — sighting photo, catch data table, delete button
- Views/MapPage.xaml — WebView with Leaflet HTML or use MAUI Map control
- Views/SettingsPage.xaml — API key entry field, save button

## Blockers / decisions
- Font: PressStart2P — download from Google Fonts and place in Resources/Fonts/
- Pixel art category icons: create or use SVGs at Resources/Images/ (bird.png, mammal.png, etc.)
- Retro container style: thick border (4dp), dark background, pixel-font label
- Map: use an embedded HTML/Leaflet WebView (simplest offline-compatible approach)
- See docs/FEATURES.md for screen list and retro style rules
