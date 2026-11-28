# MyCharMod — Agent Instructions

## Project

- Slay the Spire 2 character mod.
- Project root: `E:\st2mod\MyCharMod`.
- GitHub: `https://github.com/miku-la/st2` (branch `main`).
- Character class: `MyCharModCode/Character/MyCharMod.cs`.
- Character must remain a **concrete** class (`public class MyCharMod`), not `abstract`.

## Toolchain

- .NET SDK 9/10. Current machine uses .NET 10.
- BaseLib `3.4.8+`, installed from the Steam Workshop.
- PCK generation: `BSchneppe.StS2.PckPacker` `0.1.1`.
- MegaDot is only a fallback for assets PckPacker cannot handle
  (`.tscn`, `.gdshader`, `.gdscript`).
- Game path: `D:\SteamLibrary\steamapps\common\Slay the Spire 2`.
- Local paths live in `Directory.Build.props` (ignored by Git).

## Build and publish

```powershell
cd E:\st2mod\MyCharMod
dotnet build .\MyCharMod.csproj -c Release
dotnet publish .\MyCharMod.csproj -c Release
```

- `dotnet publish` is the normal command for a playable/test build.
- Output goes to `<game>\mods\MyCharMod\` and `dist\`.
- `dist\`, `bin\`, `obj\`, `.godot\`, `Directory.Build.props` are ignored by Git.

## Rules

- Do not modify the game installation except the `mods\MyCharMod\` folder.
- Do not commit `sts2.dll`, `BaseLib.dll`, extracted base-game assets, `bin/`,
  `dist/`, or `.godot/`.
- Do not add card/relic mechanics or redesign content unless explicitly asked.
- Keep existing user changes; inspect `git status` before editing.
- Localization files live in `MyCharMod/localization/eng/*.json`.
- Character localization keys use the `MYCHARMOD-MY_CHAR_MOD.` prefix.

## Communication

- Explain in Chinese; keep code identifiers and file names in English.
- Before a long task, read `PROJECT_STATE.md` and the relevant `docs/` file.
- After a milestone, update `PROJECT_STATE.md` and `CHANGELOG.md`.
