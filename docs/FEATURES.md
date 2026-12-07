# FEATURES — Analyst Output
> Source of truth. All agents build from this list.

## Screens / Pages
1. **WelcomePage** — landing, ANIMON hero, feature cards (Capture/Collect/Explore), no auth required
2. **DashboardPage** — "My Collection" grid of caught sightings; stats bar (Total/Animals/Insects/Plants/Legendary)
3. **CapturePage** — photo picker + camera; GPS location; iNaturalist AI identify; notes; save sighting
4. **PokedexPage** — full species grid; search by name; filter by category tabs; caught/uncaught visual state
5. **SpeciesDetailPage** — species info (taxonomy, description, rarity, sighting count, caught badge)
6. **SightingDetailPage** — single sighting detail (user photo, GPS, date, AI confidence, notes, delete)
7. **MapPage** — colored pins on map for each sighting location (lat/lng); rarity-colored markers
8. **SettingsPage** — iNaturalist API key input (stored in Preferences); (no login needed in demo)

## Data Models
### Species
- Id, CommonName, ScientificName, Category (mammal/bird/reptile/amphibian/insect/arachnid/plant/fungi/fish)
- Kingdom, Family, Genus, Description
- Rarity (common/uncommon/rare/epic/legendary/extinct)
- Habitat, ReferenceImagePath, AiProviderId, TotalSightings

### Sighting
- Id, SpeciesId, ImagePath (file on disk), Lat, Lng, Altitude
- LocationName, CountryCode, SightedAt (DateTime)
- Notes, AiConfidence (0.0–1.0), IsFirstSighting (bool)

### Image (kept simple — path only, no blob)
- Id, SightingId, FilePath (absolute path in app data folder), FileHash, Width, Height, FileSizeBytes

### AppSettings (Preferences-based, not SQLite)
- INaturalistApiKey (string)

## Features / Business Logic
- **Identify**: POST photo to iNaturalist Vision API → returns species match + confidence
- **Catch system**: "caught" = has at least one Sighting for that Species
- **Rarity colors**: common=#94a3b8, uncommon=#6fcb9f, rare=#93c5fd, epic=#c084fc, legendary=#ffe28a, extinct=#fca5a5
- **Category icons**: pixel-art PNG per category stored in Resources/Images/
- **Offline**: all data in SQLite; API call optional (needs key in settings)
- **Photo storage**: camera/gallery → copy to app data folder → store path in SQLite
- **GPS**: use device GPS at capture time; store lat/lng with sighting
- **Stats**: count sightings by category; count legendaries

## Seed Data (10 species, 3 sightings for testing)
Species: European Robin (bird/uncommon), Red Fox (mammal/common), Common Ladybird (insect/common),
         Blue Morpho Butterfly (insect/rare), Great White Shark (fish/legendary),
         Common Oak (plant/common), White-tailed Eagle (bird/epic),
         Common Toad (amphibian/uncommon), Fly Agaric (fungi/uncommon), European Hedgehog (mammal/common)

## Retro Style Rules
- Font: "Press Start 2P" (pixel font) for all headings and labels
- System/body font for descriptions and long text
- Dark background #0f1923, primary accent #fb2e01
- NES-CSS-style bordered containers (thick pixel borders)
- Category icon images: pixelated, 56×56 or 80×80 dp
