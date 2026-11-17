# Little Witch in the Woods — WitchGrab

[简体中文](README.zh-CN.md) · [Latest release](https://github.com/jeanmuss/little-witch-in-the-woods-grab-items/releases/latest)

An unofficial Windows Steam mod for build **26607892** (app 1594940). After loading a save, press **F10** to open or close the item catalog. Left-click adds 1 item and right-click adds 10, subject to available inventory capacity. Browse current task items, NPC favorites and fish preferences. The panel also offers player movement at 1×, 1.5× or 2× and a separate 2× game time toggle.

## Install

1. Close the game. Start with the unmodified Steam build above. If replacing an older WitchGrab install, restore its original files first.
2. Extract **WitchGrab-v0.1.8-Steam-26607892.zip** from Releases. Obtain **Mono.Cecil 0.11.4** from [NuGet](https://www.nuget.org/packages/Mono.Cecil/0.11.4) and extract `lib/netstandard2.0/Mono.Cecil.dll`.
3. In PowerShell 7, run the command below with your paths. If Steam is under Program Files, run the terminal with permission to write there.

```powershell
./install.ps1 -GameDir 'D:/SteamLibrary/steamapps/common/Little Witch in the Woods' -CecilPath 'D:/Tools/Mono.Cecil.dll'
```

The installer checks the original file hashes and prints the backup directory. To uninstall, close the game and run the same script with `-GameDir` and `-RestoreBackup '<backup directory>'`. Steam updates may replace the patched files. Keep a save backup before taking unique or story items.

GitHub's automatic source archives do not contain the compiled mod.
