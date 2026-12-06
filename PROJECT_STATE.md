# Project State

Last updated: 2026-12-05

## Repository

- GitHub: `https://github.com/miku-la/st2`
- Branch: `main`
- Git identity for this repo: `miku-la <361916887+miku-la@users.noreply.github.com>`
- Public repository is code-only; local Chrono Ark art is ignored.

## Current status

- The project builds and publishes successfully with .NET 10.
- BaseLib NuGet is pinned to **3.4.8** to match the installed Workshop BaseLib.
- `MyCharMod.json` declares BaseLib `min_version` 3.4.8.
- The character class is concrete and uses `PlaceholderCharacterModel`.
- Starting deck: 4 `MyCharModStrike`, 4 `MyCharModDefend`,
  `LucyDisplacementStrike`, and `LucyAcceleration`.
- Starting relic: `LucyNecklace` ("露西的项链"), using the Chrono Ark necklace icon.
- Orobas upgrade: `LucyNecklaceUpgraded` ("露西的项链+") gives 3 random draw-pile cards Displacement 1; it is offered through a Touch of Orobas patch.
- Build/publish pass; the game loads MyCharMod and the card library renders all
  new cards without localization formatting errors.
- User confirmed in combat that Displacement, hover tips, and the new
  Health Limit/Temporary HP behavior work.
- Latest feature commit: `6e5abd6`; the public `main` branch is synchronized
  with GitHub.
- Private test package:
  `C:\Users\ASUS\Desktop\MyCharMod_测试包_2026-12-05.zip`.

## Toolchain

- .NET SDK: 10.0.404
- BaseLib: 3.4.8 (NuGet + installed Workshop version)
- PckPacker: 0.1.1
- Game: `D:\SteamLibrary\steamapps\common\Slay the Spire 2`
- MegaDot fallback path is stored in local `Directory.Build.props` only.

## Lucy cards

- Card source: `MyCharModCode/Cards/LucyWhiteCards.cs`
- Base class: `MyCharModCode/Cards/LucyCard.cs`
- Two starter uniques:
  - `LucyDisplacementStrike` (时差攻击)
  - `LucyAcceleration` (加速)
- 20 white cards:
  - 抽牌, 紧急装备, 暗影短剑, 突袭, 央求, 处决,
    大祭司的遗产, 深思熟虑, 暗黑十字, 战术准备,
    守护者的证书, 冰冻飞镖, 热身, 恶魔猎人,
    草莓味药丸, 星之手, 狂战士之血, 燃烧的羽毛,
    白月刀, 滚开！
- Custom tags: `LucyTags.Weapon`, `LucyTags.Armor`.
- Custom keyword: `LucyKeywords.Displacement1` / `Displacement2` with a saved
  per-card amount; card text displays “位移1” / “位移2”.
- Powers: `DisplacementPower`, `ArmedPower`, `HealthLimitPower`,
  `TemporaryHpPower`, `TemporaryHpProtectionPower`.

### Implemented behavior

- A card with the Displacement keyword enters the player’s Displacement state
  after its own effect completes through the sealed `LucyCard.OnPlay` wrapper.
- `MyCharModStrike` and `MyCharModDefend` now inherit `LucyCard`; this was the
  actual reason a keyword granted to a basic Strike/Defend did nothing.
- `DisplacementPower` skips the first AfterCardPlayed event (the card that
  granted it) and is consumed by the next card.
- White Moon Sword doubles the cost reduction from Displacement.
- Dark Cross uses a `PerDisplacement` dynamic variable (2, upgraded to 3)
  instead of hardcoding the upgraded value in its card text.
- 大祭司的遗产 only offers draw-pile cards without Displacement.
- Health Limit converts to Temporary HP on unblocked damage. The newly created
  Temporary HP is **not** cleared by the same hit.
- LucyNecklace retries at the first player turn if the draw pile was empty
  during `BeforeCombatStart`.
- `LucyDraw` does not consume Displacement.
- Cards now show sidebar hover tips for Weapon, Armor, Armed, Health Limit,
  Temporary HP, and Displacement (位移1/位移2).
- In-combat visuals use a static `character_lucy_battle.png` scaled to 120×342.
- Card portraits use the correct 250×190 hand-card size (500×380 big) and fully cover the frame; Weapon cards use black backing and other cards use pink backing. The card frame tint is pink.
- Character presentation:
  - display name: 露西 / Lucy;
  - description uses the official “预言少女” passive text;
  - character-select background: full-screen `smile.jpg` overlay displayed with
    `KeepAspectCentered` so the whole image is visible;
  - rest-site background: Chrono Ark forest art with the Chrono Ark bonfire,
    installed through a postfix on `NRestSiteRoom._Ready`;
  - character-select button icon: official `Lucy.png`, composed to 600×900;
  - avatar: official Lucy dialogue-face head (`F_Lucy_0`), 128×128;
  - starting relic icon: Chrono Ark Lucy necklace icon;
  - shop merchant: Lucy full-body portrait replaces the standard merchant character (local-only);
  - buff icons: transparent icons for Displacement, Armed, Health Limit,
    Temporary HP, Overacceleration, Fishing, Anger/Armed Lock, Copy, Scale
    Armor, Messiah Prototype, Miracle Prism Staff, Blood Mist, Prophecy Form,
    Strategize, Battle Standard, Auto Charge, Small Camera, Break Limit,
    Administrator Power, Ink Barrier, Late Response, Reflect Damage, and
    Temporary HP Protection;
  - all character UI art is local-only and ignored by Git.

## Blue cards (2026-12-01)

- Implemented all 36 numbered blue cards:
  - 1 信仰法杖, 2 重振旗鼓, 3 贝斯拉德, 4 集中生智,
    5 烈火重生, 6 荒野的旋律, 7 集中一击, 8 自然之冠,
    9 注入魔法, 10 鳞甲, 11 盾牌破坏者, 12 双管散弹枪,
    13 放风筝, 14 圣剑卡尔萨迦, 15 墨水保护罩, 16 乘胜追击,
    17 超加速, 18 战术改变, 19 运筹帷幄, 20 钓鱼,
    21 复仇者, 22 野营, 23 咔擦！, 24 迟来的应对,
    25 提议, 26 天使之环, 27 天使之剑, 28 复制,
    29 荆棘王冠, 30 可能性, 31 超加速（能力）,
    32 弥赛亚刀锋原型, 33 特工的眼镜, 34 冲浪,
    35 堆沙堡, 36 拾取.
- Added the Unfinished Phantom Sword token.
- Added trigger/ability powers for entry-based, turn-based, and
  health-limit-based effects.
- Blue-card upgrade values use dynamic variables; card text no longer hardcodes
  “升级后 X” parentheticals. Upgrades actually change the relevant values.
- Build/publish pass with 0 warnings and 0 errors; MyCharMod loads without
  startup errors.


## Lucy reference material

- Local-only: `reference/lucy/` (ignored by Git).
- 102 skill entries, icons, character art, and catalog files.
- Document:
  `C:\Users\ASUS\Desktop\超时空方舟_露西技能整理.docx`
- Assets are copyright Chrono Ark and are not committed.

## Equipment reference material

- Local-only: `reference/equipment/` (ignored by Git).
- 104 purple/orange equipment records:
  - 64 Unique (紫色/英雄)
  - 40 Legendary (橙色/传说)
- 103 icons; catalog JSON/CSV and generation scripts.
- Document:
  `C:\Users\ASUS\Desktop\·\action\lucy\超时空方舟_紫色以上装备整理.docx`

## Distribution / copyright

- All Chrono Ark art, including the Lucy card art and battle portrait, is
  local-only and listed in `.gitignore`.
- GitHub contains code, localization, and safe placeholder assets only.
- Do not upload the current local `.pck` to the Workshop as-is; rebuild a clean
  public package after replacing third-party art.
- See `docs/DISTRIBUTION.md`.

## Known issues

- Lucy's health-bar widening is implemented through the bounds layout patch, but the user reported no visible change / a position shift before the latest revision; it still needs an in-game visual check.
- No buff icons are currently missing.

- `AliceDefectCard.PortraitPatch.TryReplacePortrait` throws
  `ObjectDisposedException` from `NCard.UpdateVisuals` / `NCardGrid.InitGrid`.
  This aborts card-grid layout and makes cards appear stacked in the top-left.
  It is an AliceDefectCard compatibility bug; disable/update that mod and retest.
- `AliceDefectCard` / `regentCardsAnimeRework` may log “font entry not matched”
  for custom cards; cosmetic only.
- RitsuLib and dependent mods caused a `FreeCardPower` startup failure on the
  0.114 beta; keep them disabled until fixed.
- `dist/` is a convenience copy; the game loads from `mods/MyCharMod/`.


## Gold / ancient cards (2026-12-04)

- Implemented all 25 gold cards:
  - 战旗, 愤怒, 奇迹棱镜棒, 预言形态, 重现, 突破极限,
    加速魔法阵, 被遗忘的王之剑, 小型相机, 被遗忘的王的斗篷,
    被遗忘的王的铠甲, 豪赌客, 耍赖, 防晒霜, 狐狸珠,
    自动蓄力, 血色迷雾, 最后一击, 总攻, 黑色荆棘铠甲,
    混乱打击, 黄金黑桃A, 暗金黑桃A, 重复利用, 梭哈.
- Implemented both ancient cards:
  - 深呼吸, 管理员的力量.
- 管理员的力量 uses the game's choose-a-card screen (Knowledge Demon style) with “抽 2 张牌” / “回复 1 点能量” option cards.
- Build/publish pass with 0 warnings and 0 errors; Mod loads normally.
- Fixed Displacement keywords on status/non-Lucy cards through
  `DisplacementKeywordTriggerPower`, applied by the starter relic; its counter
  and trigger powers are hidden from the status bar.
- Fixed 混乱打击 artwork to use the official `LucyC_6_0` art.
- 弥赛亚刀锋原型 now generates a sword immediately on play and at each turn
  start; the token now inherits `LucyCard`.
- 突破极限 is a permanent Power card; after it is played, every turn its first Displacement-described card protects Temporary HP for that turn.
- 自动蓄力 is a Skill (not a Power); its replay effect is a hidden one-turn
  power that removes itself at end of turn.
- 自动蓄力 replays every card type, including Power/ability cards, by creating
  fresh copies through `CombatState.CreateCard` (not reusing the played card
  reference).
- Fixed canonical-card cloning (`CreateCloneForPlayer` on `ModelDb.Card<T>()`)
  by using the game's combat/run `CreateCard` factory; this is the actual cause
  of the missing sword and the stuck hand/combat turn.
- The previous mutable-clone attempt produced an uninitialized card and a
  NullReferenceException; it has been replaced by `CreateCard`.

## End-of-day status (2026-12-05)

- All 25 gold cards and both ancient cards are implemented.
- 弥赛亚刀锋原型 was fixed by using the game's own
  `CombatState.CreateCard` factory instead of cloning canonical cards. The
  latest log shows the generated `MYCHARMOD-LUCY_UNFINISHED_PHANTOM_SWORD`
  being played repeatedly, with no CanonicalModelException or NullReference.
- 混乱打击 now uses official art and `{CalculatedDamage:diff()}`; the internal
  Displacement counter/trigger powers are hidden.
- Build/publish pass with 0 warnings and 0 errors.
- Latest commit: `2067393`.
- Test package:
  `C:\Users\ASUS\Desktop\MyCharMod_测试包_2026-12-05.zip`.

### Evening session additions (2026-12-05)

- Regenerated all 84 card portraits from the design references at the correct
  250×190/500×380 sizes with full-bleed crop; Weapon cards use black backing,
  other cards use pink, and 管理员的力量 keeps its original ratio on white.
- Replaced the shop merchant with Lucy's full-body portrait.
- Changed the starter relic to 露西的项链 with the Chrono Ark necklace icon.
- Fixed 复制 (keyword-only trigger, remembered before keyword consumption),
  自动蓄力 (replay copies gain Exhaust), 集中一击 (counts entries, not layers),
  and 奇迹棱镜棒 (player-only damage bonus).
- Added Knowledge-Demon-style choose-a-card options for 管理员的力量 and made
  its trigger include keyword-only cards.
- Added gold/bold highlighting for custom terms and context-sensitive hover
  tips; corrected hover-tip bold font size to the normal 22px.
- 自动蓄力 is a Skill; 突破极限 is a persistent Power.
- Latest commit: `6e5abd6`.
- Test package:
  `C:\Users\ASUS\Desktop\MyCharMod_测试包_2026-12-05.zip`.

## End-of-day status (2026-12-01)

- All 36 numbered blue cards are implemented, plus the Unfinished Phantom Sword
  token and their trigger/ability powers.
- Blue-card upgrade values are dynamic; no “升级后 X” text is hardcoded in the
  card descriptions.
- Character presentation is Lucy:
  - name 露西 / Lucy;
  - official 预言少女 description;
  - `R.jpg` character-select background with `KeepAspectCentered`;
  - Q-style Lucy avatar;
  - Gambler's Watch starting-relic icon;
  - Chrono Ark forest + bonfire rest-site background.
- Build/publish pass with 0 warnings and 0 errors; MyCharMod loads normally.
- Latest feature/background commits: `70c6376`, `88234f9`.
- Test package:
  `C:\Users\ASUS\Desktop\MyCharMod_测试包_2026-12-05.zip`.

## Next steps

1. Test the new gold/ancient cards in combat, especially:
   - 自动蓄力 replay order;
   - 血色迷雾 + 混乱打击 counters;
   - 黄金/暗金黑桃A free-play lock;
   - 重复利用 return/cost stacking;
   - 梭哈 first-card restriction;
   - 管理员的力量 two-button popup.
2. Test in combat:
   - starting relic adds Displacement 1 to a draw-pile card;
   - playing that card enters Displacement;
   - next card cost is reduced and state is consumed;
   - `LucyDraw` does not consume the state;
   - Armed, Health Limit, and Temporary HP behave as specified.
3. Test the static battle portrait’s scale/position.

5. Finish the full combat/save/reload test.
6. Replace local third-party art before any public release.

## How to use this file

At the start of a session, read:

```text
E:\st2mod\MyCharMod\AGENTS.md
E:\st2mod\MyCharMod\PROJECT_STATE.md
```

At the end of a session, update this file and `CHANGELOG.md`, then commit/push.









