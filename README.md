# Animon

A Pokédex for real wildlife, as an Android app. You photograph an animal, plant or insect, AI identifies it through [iNaturalist](https://www.inaturalist.org), and it joins your collection. Built with .NET MAUI and a team of Claude agents.

**[Download the app (animon.apk, version 1.1)](https://github.com/DLmake/animon_port_net_agentic/raw/apk-download/animon.apk)** · **[Mid-project milestone report (PDF)](docs/report/Animon_milestone.pdf)**

<p>
  <img src="docs/screenshots/home.jpg" width="240" alt="Home screen with achievements and recent catches">
  <img src="docs/screenshots/pokedex.jpg" width="240" alt="Pokédex grid of species">
  <img src="docs/screenshots/map.jpg" width="240" alt="Pixel-art world map with Poké Ball pins">
</p>

## Install

You need an Android phone with Android 7.0 or newer (64-bit ARM).

1. Open the download link above on the phone.
2. Open the downloaded `animon.apk`. If Android asks, allow your browser to install unknown apps.
3. Start **Animon**. It comes with 10 species and 3 sample sightings, so there is something to look at right away.

The APK is signed with a development key, so Android may warn that the developer is unknown.

## Set up identification

Identifying a photo needs a free iNaturalist account.

1. Sign in at iNaturalist, then open <https://www.inaturalist.org/users/api_token>.
2. Copy the whole line shown on that page.
3. In the app, tap the **profile picture** (top left) to open Settings.
4. Paste it into **API KEY** and tap **SAVE KEY**.

The key expires after about 24 hours, so get a fresh one before trying the app.

## Use the app

| Control | What it does |
| --- | --- |
| **L / R** on the D-pad, or swipe | Move between screens: Settings, Capture, Home, Pokédex, Map |
| **U / D** on the D-pad | Scroll the screen, or pan the map |
| Green button (bottom) | Return to Home |
| Profile picture (top left) | Open Settings |

To catch something:

1. Go to **Capture** (press **L** once from Home).
2. Tap **CAMERA** to take a photo, or **UPLOAD** to pick one.
3. Tap **IDENTIFY SPECIES**.
4. Add a note if you like, then tap **SAVE SIGHTING**.

The catch then appears on **Home**, in the **Pokédex** with your photo, and as a pin on the **Map**. The map needs an internet connection; your collection is stored on the phone.

## Build from source

The source on `main` is still version 1.0, where photo identification fails. **To try the app, install the APK above.**

With the .NET 11 SDK and an Android emulator or phone connected:

```bash
dotnet workload install maui-android
```

```bash
dotnet build Animon/Animon.csproj -f net11.0-android -t:Run -p:EmbedAssembliesIntoApk=true -p:AndroidFastDeployment=false
```

## Repository

| Path | Contents |
| --- | --- |
| `Animon/` | The app |
| `docs/ORCHESTRATOR.md` | The plan the agents worked from |
| `docs/FEATURES.md` | The feature list |
| `docs/agents/` | One status file for each agent |
| `docs/report/` | The milestone report |

## Milestone report

![Cover](docs/report/page-1.png)
![What has been done](docs/report/page-2.png)
![The agentic workflow](docs/report/page-3.png)
![How the agents communicated](docs/report/page-4.png)
![What we will continue to do](docs/report/page-5.png)
