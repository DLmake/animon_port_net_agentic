# Data Agent
Branch: feature/data | Status: DONE

## Current task
Complete — all data layer files written, committed, and pushed.

## Done (last 3)
- Created Models/Species.cs, Sighting.cs, Image.cs with SQLite attributes
- Created Data/DatabaseContext.cs (async init, seed 10 species + 3 sightings), SpeciesRepository.cs, SightingRepository.cs
- Updated MauiProgram.cs: registered DatabaseContext, SpeciesRepository, SightingRepository as singletons; calls InitializeAsync on startup

## Next
—

## Blockers / decisions
- Photos go in FileSystem.AppDataDirectory/photos/ — only path in SQLite
- DB file is FileSystem.AppDataDirectory/animon.db3
- InitializeAsync is called synchronously via GetAwaiter().GetResult() at app startup (before MAUI shell loads)
