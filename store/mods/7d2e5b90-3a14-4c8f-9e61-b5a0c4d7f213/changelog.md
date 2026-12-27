## 1.3.1

- Fixed the target indicator glow being invisible: the glow color had zero alpha, so the **Indicator Glow** slider now visibly changes the arrows.
- Projectiles fired with no enemy in range now keep looking (a few checks per second) and lock on when an enemy enters range, instead of never aiming.
- Soft Homing is much lighter: each projectile caches its target and re-scans every 8 ticks, staggered between projectiles, with at most 4 line-of-sight checks per scan.
- Targeting now only picks real enemies: town NPCs, friendly NPCs, critters (with **Ignore Critters** on) and non-targetable segments are skipped using the game's own flags instead of a health guess.
- The target indicator clears when its target dies, becomes invalid, or has not been targeted for a few seconds.
- Redirects now sync in multiplayer (`netUpdate`), throttled during Soft Homing.
- Full Brazilian Portuguese translation, including the configuration options, the priority/class choices and the ON/OFF text.
- Fixed the configuration labels not loading (the localization file had an extra wrapper level).
- The package ships the C# source; there is no compiled DLL inside.
- Corrected the Line of Sight text: it applies to projectiles that collide with tiles.
- Credits aligned: created by SWEFT (credited as Rayan in the license); this update is fixed and published by Mantovani with the author's permission.

## 1.3.0

- Added a 3-arrow orbiting green target indicator with adjustable glow intensity (`Indicator Glow`, 0–100).
- Added **Weapon Class Filter** (`All`, `Ranged Only`, `Magic Only`, `Melee Only`).
- Added **Ignore Target Dummy** option (enabled by default).
- Added a subtle **Toggle Sound** when switching Aimbot ON or OFF.
- Improved **Lead Target** prediction accuracy (still **OFF** by default for balanced gameplay).
- Aimbot now always starts **OFF** whenever you enter a world.
- Fixed decimal display overlap on `Turn Speed` and `Indicator Glow` sliders by using clean whole numbers.

## 1.2.0

Added Mod Configuration menu (Range, Target Priority, Line of Sight, Target Prediction, Ignore Critters, Soft Homing, Turn Speed, and Floating Combat Text).

## 1.1.5

The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first. (Superseded: since 1.3.1 the package ships the C# source again.)

## 1.1.4

Added the in-game touch button setup guide.
