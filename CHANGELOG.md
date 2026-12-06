# Changelog

## Unreleased

- Initial `MyCharMod` character scaffold.
- Added English character and Architect localization placeholders.
- Added custom `MyCharModStrike` / `MyCharModDefend` cards with a 4/4 starting deck.
- Added Chinese and English card localization.
- Added local Chrono Ark basic attack/protect art for personal testing.
- Verified game launch, character run start, and custom card icon loading.
- Added PCK packing through `BSchneppe.StS2.PckPacker`.
- Added local `dist/` output for inspection and upload.
- Added testing, publishing, and distribution/copyright notes.
- Removed third-party card art from the public Git history; it remains local-only.
- Added a 104-item purple/orange equipment reference catalog and review document.
- Added Lucy's two starter uniques and 20 white cards.
- Added Displacement, Armed, Health Limit, and Temporary HP mechanics.
- Added Lucy's Pocket Watch starter relic.
- Pinned BaseLib to 3.4.8 for the installed Workshop version.
- Fixed Displacement keyword cards not entering the Displacement state.
- White Moon Sword now doubles Displacement cost reduction.
- High Priest's Legacy only targets cards without Displacement.
- Health Limit now clears same-hit Temporary HP unless Burning Feather protects it.
- Added a static Lucy battle portrait and starting-relic retry logic.
- Displacement is resolved by a sealed `LucyCard.OnPlay` wrapper instead of a
  card hook, and the battle portrait is scaled to 120×342.
- Displacement keywords now display “位移1” / “位移2”; the state skips the
  granting card’s first AfterCardPlayed event.
- Basic Strike/Defend now inherit `LucyCard`, so keywords granted to them also
  enter Displacement.
- Documented the AliceDefectCard card-grid `ObjectDisposedException` conflict.
- Added sidebar hover tips for Weapon, Armor, Armed, Health Limit, and
  Temporary HP.
- Health Limit no longer clears the Temporary HP created by the same hit.
- Dark Cross now displays its per-Displacement damage via a dynamic variable;
  the upgraded card shows 3 without a hardcoded parenthetical.
- Added a Displacement hover tip to keyword cards and cards that mention the
  Displacement state.
- Added 26 blue cards, three blue ability powers, and the Unfinished Phantom
  Sword token.
- Completed the remaining 10 blue cards, including trigger/ability effects and
  the 29 荆棘王冠 entry; all 36 numbered blue cards are implemented.
- Converted blue-card upgrade values to dynamic variables so upgrades change
  the actual numbers without hardcoded “升级后 X” text.
- Renamed the character to 露西/Lucy, replaced the character description with
  the official 预言少女 passive text, and updated the selection art, Q-style
  avatar, and starting-relic pocket-watch icon.
- Added a full-screen Lucy character-select background overlay without shipping
  a .tscn scene.
- Replaced the character-select background with the requested `R.jpg` art and
  added a Chrono Ark forest/bonfire rest-site background.
- Switched the R.jpg background to `KeepAspectCentered` and a sharpened
  1280×720 texture so the full image is visible instead of being cropped.
- Replaced the character-select background with the full-resolution `smile.jpg`.
- Closed out the 2026-12-01 session: all 36 blue cards and Lucy presentation
  assets are implemented and the test package is refreshed.
- Added 15 gold cards, the gold ability powers, and the ancient card 深呼吸.
- Added 5 more gold cards including 自动蓄力, 血色迷雾, 最后一击, 总攻,
  and 黑色荆棘铠甲.
- Finished the remaining gold cards: 混乱打击, 黄金黑桃A, 暗金黑桃A,
  重复利用, 梭哈.
- Added ancient card 管理员的力量 with a two-button draw/energy popup.
- Fixed Displacement keywords on status and other non-Lucy cards so they enter
  the Displacement state after being played.
- Replaced 混乱打击's incorrect casino art with the official `LucyC_6_0` art,
  hid the internal Displacement counter/trigger powers, and fixed 弥赛亚刀锋原型
  to generate a sword immediately and use a playable LucyCard token.
- Fixed the actual Messiah failure: canonical `ModelDb.Card<T>()` instances
  are now created through the game's `CombatState.CreateCard` factory instead
  of cloned directly, so the generated sword no longer throws
  `CanonicalModelException` / `NullReferenceException` and combat no longer
  freezes.
- Confirmed Displacement, hover tips, and Temporary HP behavior in combat.
- Published a private test package at
  `C:\Users\ASUS\Desktop\MyCharMod_测试包_2026-12-05.zip`.
- All 25 gold cards and both ancient cards are now implemented.
- Confirmed the Messiah fix in the game log: generated phantom swords are
  played normally, with no canonical/null exceptions.
- Fixed 混乱打击's `{CalculatedDamage}` localization selector.
- Changed 自动蓄力 from a Power card to a Skill card; its replay effect now
  lasts only for the turn it was played.
- 自动蓄力 now replays Power/ability cards too, using fresh cards created
  through `CombatState.CreateCard`.
- Corrected the card portraits for 自动蓄力, 小型相机, 最后一击, and 总攻 to
  their designed reference icons.
- Replaced the shop merchant character with Lucy's full-body portrait.
- Changed the starting relic from 露西的怀表 to 露西的项链, using the Chrono Ark
  necklace icon with a transparent background.
- Changed 突破极限 to a Power card that keeps triggering every turn after it is played.
- Filled the card art to the full card window, using black backing for Weapon
  cards and pink backing for other cards; changed the card frame tint to pink.
- Restored 管理员的力量 to its original portrait proportions on a white
  background.
- Changed 管理员的力量's choice prompt to the game's choose-a-card screen
  (same mechanism as Knowledge Demon), with two selectable option cards.
- Fixed 管理员的力量 so cards that only carry a Displacement keyword also
  trigger; the keyword is remembered before `LucyCard` consumes it.
- Changed 重复利用 to return the played card to the hand instead of creating a
  duplicate, matching 储君's 粒子墙 behavior.
- Widened Lucy's in-combat HP bar by 45% to compensate for her narrower battle
  portrait.
- Audited all 84 card portraits against the design references and regenerated
  them at the correct card sizes/full-bleed crop; fixed the remaining mismatched
  art (notably 血色迷雾).
- Fixed 奇迹棱镜棒 so its +50% damage only applies to Lucy's own
  Displacement-keyword cards, not enemy attacks.
- Fixed 复制 to remember the Displacement keyword before it is consumed and to
  copy only cards with the actual keyword, not cards that merely mention
  Displacement in their text.
- Auto Charge's replay copies now gain Exhaust, so they no longer duplicate
  cards into the discard pile.
- 集中一击 now counts Displacement entries this turn instead of layers.
- Highlighted special terms (Displacement, Armed, Health Limit, Temporary HP,
  Weapon, Armor) in gold/bold in card and power descriptions.
- Added context-sensitive hover tips for 武装, 体力极限, 临时体力, and
  临时体力保护 based on the card text, including previously uncovered cards.
- Fixed highlighted hover-tip terms shrinking because the hover-tip label's
  bold font size is smaller; they now use the normal 22px size while staying
  gold and bold.
- Restricted 奇迹棱镜棒's damage bonus to actual `LucyCard` sources so enemy
  attacks can no longer receive it.
- Corrected the prism damage hook to return a 1.5× multiplier instead of a
  multiplied damage value, which was causing runaway damage; non-qualifying
  damage now returns 1× instead of the damage amount, matching 磨砺.
- 被遗忘的王之剑 now counts Weapon/Armor cards in the player deck, not only
  the hand, and displays its current attack count in parentheses.
- Fixed the Kings Sword description variable so it shows the numeric attack
  count instead of `Damage:diff()`. 

- Added attack-count parentheses to 集中一击, 恶魔猎人, 双管散弹枪, and
  贝斯拉德.
- Added Orobas's upgraded starter relic 露西的项链+, which gives 3 random
  draw-pile cards Displacement 1 at combat start; its icon is the most ornate
  official Lucy necklace variant.
- 集中一击 now reads a per-turn global Displacement-entry counter, including
  entries that happened before the card was drawn.
- Hid the Unfinished Phantom Sword and 管理员的力量 choice cards from the card
  library and generic card/potion generation.
- Replaced the Displacement, Armed, Health Limit, and Temporary HP buff icons
  with transparent versions of the supplied desktop icons.
- Added transparent buff icons for Overacceleration, Fishing, Anger, Copy,
  Scale Armor, Messiah Prototype, Miracle Prism Staff, Blood Mist, Prophecy
  Form, Strategize, Battle Standard, and Auto Charge.
- Added transparent buff icons for Small Camera, Break Limit, and Administrator
  Power. Still missing custom icons: Ink Barrier, Late Response, Reflect
  Damage, and a custom Temporary HP Protection icon.
- Completed the buff icon set with transparent Ink Barrier, Late Response,
  Reflect Damage, and Temporary HP Protection icons.

- Closed the 2026-12-05 session. All card portraits were audited, the merchant and starter relic were updated, copy/auto-charge/focused-strike/prism bugs were fixed, and special terms were highlighted with complete hover tips. The health-bar widening still needs an in-game visual check.

## Release format

Use semantic versions in `MyCharMod.json`, for example:

```text
v0.1.0
v0.1.1
v0.2.0
```





