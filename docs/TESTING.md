# Testing in Game

## 1. Prepare the build

Close Slay the Spire 2 first. The game can lock `dll`/`pck` files while running.

```powershell
cd E:\st2mod\MyCharMod
dotnet publish .\MyCharMod.csproj -c Release
```

Confirm the game folder contains all three files:

```powershell
Get-ChildItem "D:\SteamLibrary\steamapps\common\Slay the Spire 2\mods\MyCharMod"
```

Expected:

```text
MyCharMod.dll
MyCharMod.pck
MyCharMod.json
```

## 2. Enable the mod

1. Start Slay the Spire 2.
2. Open **Settings → Mod Settings**.
3. Enable **BaseLib**.
4. Enable **MyCharMod**.
5. If the mod name is red or the game reports a load failure, stop and check
   the log (section 5).

## 3. Check the character entry

1. Start a new run.
2. Open the character-select screen.
3. Confirm **MyCharMod** appears.
4. Check the character name, description, portrait, and selection background.
5. Start the run.

The current scaffold intentionally uses placeholder art and placeholder
English localization. It also uses Ironclad starter cards and Burning Blood as
placeholders; those are not final content.

## 4. Basic gameplay smoke test

- Confirm the starting deck and starting relic load.
- Play at least one card and end a turn.
- Open the map and enter one room.
- Save and quit, then reload the run.
- Check that no exception appears when the character is loaded.

## 5. Read the log

STS2 writes its log here:

```text
C:\Users\ASUS\AppData\Roaming\SlayTheSpire2\logs\godot.log
```

Tail the log:

```powershell
Get-Content "$env:APPDATA\SlayTheSpire2\logs\godot.log" -Tail 200
```

Filter for the mod and errors:

```powershell
Select-String `
  -Path "$env:APPDATA\SlayTheSpire2\logs\godot.log" `
  -Pattern "MyCharMod|Exception|ERROR|Failed" |
  Select-Object -Last 80
```

## 6. If something fails

Record:

- the exact message in `godot.log`;
- whether BaseLib and MyCharMod are both enabled;
- the game branch/version and BaseLib version;
- whether the failure happens at mod load, character select, or combat start.

To compare against an unmodded launch, start the game with `-nomods`.

## 7. Common cases

| Symptom | Check |
|---|---|
| Mod name is red | `.dll`/`.pck`/`.json` missing or manifest invalid |
| Character does not appear | character class must be concrete, localization keys must be present |
| Character appears but text is missing | `MyCharMod/localization/eng/characters.json` |
| Images are placeholders | replace files under `MyCharMod/images/` and rebuild |
| Old assets appear after rebuild | close the game and run `dotnet publish` again |
| Crash at combat start | check the log around `MyCharMod` and the last card/relic loaded |
