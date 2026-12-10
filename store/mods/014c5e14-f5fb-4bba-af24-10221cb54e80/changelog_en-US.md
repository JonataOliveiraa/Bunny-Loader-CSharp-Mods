## 1.0.9 - 2026-12-10

- New "Reduced effects" option that actually works: turns off Bloom, distortion, cosmic effects, and the heaviest effects on both the boss and weapon sides (previously it only turned off the boss side). Enable it in Settings → Mods → MEACWeapons → Config → "MEAC Boss Performance" → "Reduced effects", or type `/meacfx low` in chat
- Major performance optimization: skies now draw in a single batch, a visual-effect object pool, and reduced peak effects in the Cursed Hammer & Crimson Axe fight — the fight that used to drop to 2 fps now runs much better
- Fixed the Legendary Sunfury's sun ball being invisible (it now shows correctly)
- Fixed the black squares on True Night's Edge (normal attack and skill)
- Fixed black squares on True Night's Edge and improved Vampire Knives visibility
- The Xihe Summon now warns when it can't be used (explaining how to unlock her) instead of failing silently, and its item tooltip has been filled in; the same applies to the Sword Boss and Hammer & Axe summoners
- Fixed NullReference errors in the Crimson Axe & Cursed Hammer fight
- Several effect textures now have real transparency (fewer black squares overall)

## 1.0.8 - 2026-11-30

- Fixed an error on newer Bunny-Loader builds where static NPC initialization treated vanilla textures as mod files on disk

## 1.0.7 - 2026-11-11

- Possibly fixed the bug where the Brain of Cthulhu's main body was invisible
- More optimizations... (see mod settings)

## 1.0.6 - 2026-11-09

- Possibly fixed the bug where the Eye of Cthulhu's main body was invisible
- Completed English (`en-US`) and Brazilian Portuguese (`pt-BR`) localization, mainly covering mod settings
- Reduced Boss projectile performance overhead
- Added Boss-related performance settings

## 1.0.4 - 2026-11-08

- Fixed Retinazer's warning lines, regular lasers, and finisher giant laser firing off-center when scaled down (Celebrationmk10 seed)
- Fixed some known bugs
- Removed Him

## 1.0.1 - 2026-11-08

- Mobile port released~
