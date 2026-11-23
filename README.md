# Little Witch in the Woods Assistant

[简体中文](README.zh-CN.md) · [Latest release](https://github.com/jeanmuss/little-witch-in-the-woods-grab-items/releases/latest)

WitchGrab is an unofficial in-game assistant for Windows Steam build **26607892** (App ID 1594940). Load a save and press **F10**.

- Browse and search items, current task requirements, favorite NPC gifts and fish preferred by cats. Left-click adds one item and right-click adds ten if the full quantity fits. Selected quest and manual-brewing items are view-only. Entries with missing localization placeholders are filtered from the catalog.
- Set movement speed to **1×, 1.5× or 2×** for walking, running and broom riding.
- Set game speed to **1×, 2× or 8×** after completing the prologue. Acceleration returns to normal during dialogue, pauses or area transitions. Hover over Game speed to see the warning about missing quest assets and story triggers during loading.
- Enable Easy Fishing to skip button mashing after hooking a fish. The game handles the catch normally.
- View local save progress and read-only Steam account totals for rare creatures, witch stations, candy deliveries and Ritorings.

## Screenshots

These gameplay screenshots show the catalog and progress views. They were captured before the 1.0.0 title update.

![Item catalog](docs/screenshots/item-catalog.jpg)

![Achievement progress](docs/screenshots/achievement-progress.jpg)

![Fish catalog in English](docs/screenshots/fish-catalog-en.jpg)

## Install or update

1. Close the game. Restore an older installation using its original backups before updating. The installer expects clean files from build **26607892**.
2. Extract **WitchGrab-v1.0.0-Steam-26607892.zip** from Releases. Download [Mono.Cecil 0.11.4](https://www.nuget.org/packages/Mono.Cecil/0.11.4) and extract its `lib/netstandard2.0/Mono.Cecil.dll`.
3. Run this in PowerShell 7 with your actual paths. Use a terminal with write access to the game folder.

```powershell
./install.ps1 -GameDir 'D:/SteamLibrary/steamapps/common/Little Witch in the Woods' -CecilPath 'D:/Tools/Mono.Cecil.dll'
```

The installer verifies the original file hashes, creates backups and prints their location. To uninstall, close the game and run the same script with `-GameDir` and `-RestoreBackup '<backup directory>'`. Steam updates may replace patched files.

Download the named Release ZIP for installation. GitHub's source archives contain the source and patch scripts.
