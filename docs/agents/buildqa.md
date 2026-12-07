# BuildQA Agent
Branch: feature/buildqa | Status: PENDING

## Current task
—

## Done (last 3)
—

## Next
- Platforms/Android/AndroidManifest.xml — CAMERA, READ_MEDIA_IMAGES, ACCESS_FINE_LOCATION, INTERNET
- Platforms/Android/MainActivity.cs — RequestedTheme, permission overrides if needed
- Verify dotnet build -f net11.0-android produces 0 errors
- Check all 8 screens are reachable via Shell navigation
- Verify seed data loads (10 species, 3 sightings visible in Dashboard + Pokedex)
- Test photo capture flow: pick image → identify → save → appears in Dashboard
- Verify API key save/load in Settings page
- Final check against docs/FEATURES.md feature list

## Blockers / decisions
- Build command: dotnet build Animon/Animon.csproj -f net11.0-android
- Run on emulator: dotnet build ... -t:Run (needs AVD set up)
- Depends on UI, Logic, and Data agents completing their branches
