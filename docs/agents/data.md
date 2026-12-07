# Data Agent
Branch: feature/data | Status: PENDING

## Current task
—

## Done (last 3)
—

## Next
- Create Models/Species.cs, Sighting.cs, Image.cs
- Create Data/DatabaseContext.cs (SQLite-net-pcl, WAL mode)
- Create Data/SpeciesRepository.cs, SightingRepository.cs
- Seed 10 species + 3 sightings in DatabaseContext.SeedAsync()
- Register DB as singleton in MauiProgram.cs

## Blockers / decisions
- Photos stored as files in FileSystem.AppDataDirectory/photos/
- Keep only file path in SQLite (no blob)
- See docs/FEATURES.md for full model fields and seed species list
