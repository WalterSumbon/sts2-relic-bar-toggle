# Relic Bar Toggle

Relic Bar Toggle is a small Slay the Spire 2 mod that adds a hotkey for hiding and showing the relic inventory bar.

When a run has many relics, the relic bar can cover a large part of the screen. This mod lets you press `T` to toggle the relic bar without changing gameplay data, relic effects, or save files.

[中文说明](README_cn.md)

## Features

- Press `T` to hide or show the relic bar.
- Uses the game's own `NRelicInventory.AnimHide()` and `AnimShow()` UI methods.
- No BaseLib dependency.
- No `.pck` assets.
- Does not affect gameplay.

## Requirements

- Slay the Spire 2 with mod loading enabled.
- .NET 9 SDK for building from source.

## Installation

1. Download `RelicBarToggle-v0.1.0.zip` from the GitHub release.
2. Extract the `RelicBarToggle` folder into the game's `mods` folder.
3. Restart Slay the Spire 2 and load mods.

On macOS Steam installs, the mod folder is usually:

```text
~/Library/Application Support/Steam/steamapps/common/Slay the Spire 2/SlayTheSpire2.app/Contents/MacOS/mods/
```

The installed layout should be:

```text
mods/
  RelicBarToggle/
    RelicBarToggle.dll
    RelicBarToggle.pdb
    RelicBarToggle.json
```

## Build

```bash
dotnet build RelicBarToggle.csproj -c Release
```

The built DLL is generated under:

```text
.godot/mono/temp/bin/Release/
```

## Notes

The default key is registered as a Godot input action named `relic_bar_toggle`. The current release uses `T` as the built-in default binding and does not provide an in-game settings UI.

## License

MIT
