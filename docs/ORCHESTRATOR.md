# ANIMON MAUI — Orchestrator

**Repo:** git@github.com:DLmake/animon_port_net_agentic.git  
**Local:** /Users/davidlango/Agentic_coding  
**Target:** Android only (net11.0-android), SQLite local storage, offline demo

## Retro Palette
| Hex | Use |
|-----|-----|
| #0f1923 | Background (dark navy) |
| #fb2e01 | Primary accent (red) |
| #6fcb9f | Success / uncommon green |
| #ffe28a | Warning / rare gold |
| #fffeb3 | Light highlight |
| #666547 | Muted olive (borders, secondary text) |

## Agent Branches
| Agent | Branch | Status file |
|-------|--------|-------------|
| Analyst | feature/analyst | docs/agents/analyst.md |
| Data | feature/data | docs/agents/data.md |
| Logic | feature/logic | docs/agents/logic.md |
| UI | feature/ui | docs/agents/ui.md |
| BuildQA | feature/buildqa | docs/agents/buildqa.md |

## Merge Order
1. feature/data → main (foundation)
2. feature/logic → main (needs Data)
3. feature/ui → main (needs Logic)
4. feature/buildqa → main (final check)

## Project Structure
```
Animon/
  Models/          — C# POCOs (Species, Sighting, Image, AppSettings)
  Data/            — DatabaseContext.cs, repositories
  Services/        — INaturalistService, PhotoService, LocationService, SettingsService
  ViewModels/      — MVVM ViewModels (CommunityToolkit.Mvvm)
  Views/           — XAML pages
  Converters/      — Value converters for XAML
  Platforms/Android/ — AndroidManifest.xml, permissions
  Resources/Fonts/ — PressStart2P-Regular.ttf
docs/agents/       — Agent status files (written by each agent)
docs/ORCHESTRATOR.md
docs/FEATURES.md   — Written by Analyst, source of truth for all agents
```
