# MyCharMod

A character mod for **Slay the Spire 2**, built on top of
[BaseLib](https://github.com/Alchyr/BaseLib-StS2) and the
[ModTemplate-StS2](https://github.com/Alchyr/ModTemplate-StS2) character template.

> Status: early scaffold. The project builds and publishes, but the character
> has not been fully tested in-game yet.

## Requirements

| Tool | Version / note |
|---|---|
| Slay the Spire 2 | Steam, App ID `2868840` |
| BaseLib | `3.4.8+`, installed from the Steam Workshop |
| .NET SDK | 9.0 or 10.0 |
| MegaDot | Only needed as a fallback for `.tscn` / shader assets |

The PCK is normally produced by
[BSchneppe.StS2.PckPacker](https://www.nuget.org/packages/BSchneppe.StS2.PckPacker),
so MegaDot is **not required** for the current PNG + JSON assets.

## Build

1. Install the BaseLib Workshop item and make sure it is enabled in-game.
2. Copy the local-path template:

   ```powershell
   Copy-Item .\Directory.Build.props.example .\Directory.Build.props
   ```

3. Edit `Directory.Build.props` and set `Sts2Path` and, if you use the
   Godot fallback, `GodotPath`.
4. Build:

   ```powershell
   dotnet build .\MyCharMod.csproj -c Release
   ```

5. Publish to the game's `mods` folder and to `dist/`:

   ```powershell
   dotnet publish .\MyCharMod.csproj -c Release
   ```

Outputs:

```text
dist\
  MyCharMod.dll
  MyCharMod.pck
  MyCharMod.json

<Slay the Spire 2>\mods\MyCharMod\
  MyCharMod.dll
  MyCharMod.pck
  MyCharMod.json
```

`dist/`, `bin/`, `obj/`, `.godot/`, and the local `Directory.Build.props` are
ignored by Git.

## Test in game

See [docs/TESTING.md](docs/TESTING.md).

## Publishing

See [docs/PUBLISHING.md](docs/PUBLISHING.md).

## Project layout

```text
MyCharModCode/                 C# source
MyCharMod/                     images, localization, assets
  localization/eng/*.json      English localization tables
  images/                      character, card, relic, potion images
MyCharMod.json                 mod manifest
MyCharMod.csproj               build + PCK packing
export_presets.cfg             Godot export preset (fallback)
project.godot                  Godot project
Directory.Build.props.example  local path template
docs/                          testing and publishing notes
screenshots/                   gameplay screenshots
.github/                       GitHub issue templates
```

## Lucy reference assets

`reference/lucy/` is a **local-only** research library for the Lucy character
design. It contains `catalog.json`, the skill icons, and character/passive
art, and is ignored by Git because the images belong to Chrono Ark / its
rights holders. See `reference/lucy/README.md` for the layout and data sources.

## Art and distribution

The Chrono Ark reference images and the local test card art are **not**
redistributed. `reference/` and the six Chrono Ark-derived card images are
ignored by Git; a fresh clone falls back to the template card art until
licensed replacement art is supplied.

See [docs/DISTRIBUTION.md](docs/DISTRIBUTION.md) for what may be uploaded to
GitHub and the Steam Workshop.

## Notes

- Do not commit `sts2.dll`, `BaseLib.dll`, or extracted base-game assets.
- `Directory.Build.props` is machine-specific and intentionally ignored.
- If you add `.tscn`, `.gdshader`, or `.gdscript` files, PckPacker will skip
  packing and the build will fall back to MegaDot. At that point the Godot
  `sts2` assembly-scanning issue needs to be handled separately.

## Credits

- Character template and BaseLib: Alchyr and contributors.
- PCK packing: BSchneppe/StS2PckPacker.
- Slay the Spire 2: Mega Crit.
