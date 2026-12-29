<p>
  <a href="https://steamcommunity.com/sharedfiles/filedetails/?id=3524716849">
  <img alt="Steam Workshop Link" src="https://img.shields.io/static/v1?label=Steam&message=Workshop&color=blue&logo=steam&link=https://steamcommunity.com/sharedfiles/filedetails/?id=3524716849"/>
  </a>
</p>

[![blazingly fast](https://blazingly.fast/api/badge.svg?repo=keyz182%2FKeyzAllowUtils)](https://blazingly.fast)

# Keyz' Allow Utilities
A utility mod that adds various quality-of-life improvements for managing items and plants across your colony map. This mod focuses on enhancing selection, allow/forbid controls, and plant management features.

## Features

### Selection Tools
A new gizmo (button) appears when selecting items that allows you to:
* Select all similar items visible on your current screen view
* Select all similar items across the entire map

### Allow/Forbid Controls
* Right-click Forbid Gizmo with options to:
  * Toggle allow/forbid status for similar items on screen
  * Toggle allow/forbid status for similar items across the entire map
* Convenient Hotkeys:
  * **Home key** - Allow all items across the map
  * **End key** - Forbid all items across the map
  * If items are selected, the keys change only those items
  * You can change both keys in the game's key bindings, under "Allow Utilites"

### Hauling
* Mark items to **Haul Urgently**
* Hide the Haul+ column in the work tab and keep Haul Urgently on (1.7 only, off by default)
* An alert lists items that no storage accepts, and items marked Haul Urgently that no storage accepts (1.7 only)
* Animals marked for hunting are marked Haul Urgently when they die (1.7 only, on by default)

### Plant Management
Two new gizmos for efficient plant management:

**Harvest Fully Grown**
* Designate only fully mature plants for harvesting on screen
* Designate only fully mature plants for harvesting across the entire map

**Cut Fully Grown**
* Designate only fully mature plants for cutting on screen
* Designate only fully mature plants for cutting across the entire map

**Harvest, Chop wood and Cut plants (1.7 only)**
* Right-click the button on a selected plant to mark all plants of the selected types on screen or on the map
* Right-click Harvest or Chop wood to mark all plants or all trees on the map. This also works in the Architect menu
* Right-click Harvest grown or Chop grown wood in the Architect menu to mark all fully grown plants or trees on the map
* Shift-click the button on a selected plant to pick up the drag tool

"Fully grown" means mature by default. To also mark plants that are nearly grown, lower the growth threshold in the mod settings (for example, 95%).

### Debug Tools
Available in the debug actions menu (requires debug mode):
* Grow plants to maturity in a selected area
* Replant an entire area
* Grow specific plant types in an area
* Clear all items in an area
* Clear all plants in an area

## Configuration
The mod includes settings to customize:
* Maximum number of items that can be selected at once
* Growth threshold for Harvest grown, Chop grown wood and Cut grown (default 100% = mature only)

## Compatibility
This mod primarily adds new functionality without modifying core game systems, making it generally compatible with other mods.

### Multiplayer
Haul Urgently is supported in the [Multiplayer](https://steamcommunity.com/workshop/filedetails/?id=2606448745) mod, including the "on screen" and "on map" bulk options. Other features of this mod have not been tested under Multiplayer and may not stay in sync.

**All players in a session must use the same mod settings.** Several settings (e.g. disabling Haul Urgently, Finish Off, or Harvest/Cut designations) gate simulation-affecting behaviour locally; if players disagree, their clients can diverge.

## Development

### Running Tests

```bash
dotnet test 1.6/Source/KeyzAllowUtilities.Tests/KeyzAllowUtilities.Tests.csproj
```

Tests target `net10.0` so they run natively on macOS and Linux without Mono. The production mod assembly still targets `net48` for RimWorld compatibility.

## Disclaimer
Portions of the materials used to create this content/mod are trademarks and/or copyrighted works of Ludeon Studios Inc. All rights reserved by Ludeon. This content/mod is not official and is not endorsed by Ludeon.

## Links
[![Fork me on GitHub](https://img.shields.io/static/v1?label=KeyzAllowUtilities&message=Fork%20me%20on%20github&color=d2e885&logo=github)](https://github.com/keyz182/KeyzAllowUtilities)

## Credits
* Ludeon Studios for RimWorld
* Marnador for the [RimWorld Font](https://github.com/spdskatr/RWModdingResources/raw/master/RimWordFont.ttf)
* @Null-Fault for language fixes
* @Arzadist for the Russian translation
* @fourging for claimable door fixes
* @ましろ for Lifter patches
* @llunak for gizmo fixes
* @a-certain-existence for select similar overhaul
* @Niruase for the selection tool gizmo icon































Directions for LLMs -> https://toaster.dbyz.uk/
