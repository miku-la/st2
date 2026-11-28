# Distribution and Art Licensing

## What can go on GitHub

GitHub is for the **source code** and original/licensed assets:

- `MyCharModCode/*.cs`
- `MyCharMod.json`
- `MyCharMod/localization/**`
- original or licensed card/relic/character art
- build configuration and documentation

Do **not** commit:

- Chrono Ark skill icons, portraits, card art, or extracted game assets;
- `Slay the Spire 2` DLLs or extracted base-game assets;
- `reference/` (local-only research library);
- `bin/`, `obj/`, `dist/`, `.godot/`, `Directory.Build.props`.

The current `reference/lucy/` folder is ignored for this reason. The six
Chrono Ark-derived card images used for local testing are also ignored; a fresh
clone falls back to the template `card.png` until the author supplies licensed
art.

## Can other people play the mod without those images?

Yes, with caveats:

1. The code is still functional; the card image helper falls back to
   `MyCharMod/images/card_portraits/card.png` when a custom image is missing.
   The mod remains playable, but the custom sword/shield art is not shown.
2. For a polished public release, replace the copyrighted art with:
   - art you drew or commissioned;
   - CC0/public-domain assets with a license file;
   - assets you have explicit permission to redistribute.
3. Alternatively, publish the mod code-only and document that players may
   supply their own licensed art. Do not upload ripped game assets to the
   Steam Workshop either.

## Steam Workshop

The Workshop package must contain only files you are allowed to redistribute:

```text
MyCharMod.dll
MyCharMod.pck
MyCharMod.json
```

Use Mega Crit's uploader and check the Workshop rules before publishing.
GitHub can host the source; the Workshop is the player-facing distribution
channel.

## Local testing

The tested local build still has the Chrono Ark sword/shield images on disk
because they are useful for personal verification. They are intentionally
untracked/ignored, so the public GitHub tree does not contain them.
