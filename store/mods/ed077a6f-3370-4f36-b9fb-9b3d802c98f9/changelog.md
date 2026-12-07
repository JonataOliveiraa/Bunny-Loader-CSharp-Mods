## 1.3.6
- Performance with lighting mods: the Yamato's slashes and their dust no longer light the scene one by one. A small system lights at most 6 of them per tick (lag was reported with Lights And Shadows and shaders on, when a swing hit about 50 slimes).

## 1.3.5
- Performance: hit effects now have a per-tick budget, so a swing that hits dozens of enemies at once no longer spawns dozens of dust rings and Judgement follow-up flurries in the same moment (the damage is unchanged). Reported as lag when fighting about 50 slimes.
- Credits: the license and description now say that all music in the mod belongs to Capcom and is not original work.

## 1.3.4
- The Qliphoth sky no longer depends on the subworld library: while you are in the arena the game is told the surface reaches below it, so it draws the Qliphoth sky itself, and the night is held. Both are restored when you return to the overworld.

## 1.3.3
- Fix: the Qliphoth sky/background came back wrong (the cave background showed instead). The map block is now sent once when the fight starts, as in 1.3.1, together with the sky settings, and not repeatedly. The map is still unblocked when you are back in the overworld.

## 1.3.2
- Fix: the minimap and the fullscreen map are now blocked the moment you arrive in the Qliphoth (and kept blocked while you fight), and unblocked as soon as you are back in the overworld. A player hit a draw crash (NullReferenceException in Main.DoDraw) tied to the map inside the subworld.

## 1.3.1
- Fix: compile error in the moves config (this loader has no Label/Tooltip attributes); each move is now a header line.

## 1.3.0
- The Yamato move list is now in the pause menu: Mod Configuration > Yamato moves (the on-screen MOVES button does not take taps on mobile).

## 1.2.2
- MOVES button: more forgiving tap area and click detection; it now writes to the LOG panel when pressed (or if its panel errors), to help track down why it did not open.

## 1.2.0
- New Shin Devil Trigger / Sin Devil Trigger sprites for the player and for Vergil: walking (with the big back wings and the small hip wings), four-frame winged flight, fast slicing poses and the dash. Same height as before.
- Flight now uses the new winged frames; the old separate wing layer is gone.

## 1.1.1
- Fix: boss bar compile error.

## 1.1.0
- New: Vergil's own Devil May Cry style boss bar (slanted blade bar, white damage trail, Judgement Cut tick marks at 70/40/15%, spaced name). The vanilla boss bar is hidden.
- New: after Vergil falls in the Qliphoth you can roam the arena for 10 seconds (with a countdown) before being sent back to the overworld.

## 1.0.10
- Fix: the first Qliphoth trip could stall silently (the dimension is built on the first entry). The game now waits longer, knocks again if no transition starts, and only gives up after a real failure.

## 1.0.9
- Fix: compile error in the reward-drop code (1.0.8).

## 1.0.8
- Vergil's rewards (trophy, relic) won in the Qliphoth now appear at the spawn point where you return, instead of being lost with the dimension.

## 1.0.7
- The scabbard on the hip (and the empty scabbard during swings) now uses the new Yamato sprite.
- Fix: using the Judgement Cut no longer replaces or restarts Vergil's boss theme while he is alive.
- Fix: Vergil's first Judgement Cut always opens the rift to the Qliphoth, whichever HP threshold it came from.

## 1.0.6
- Yamato base damage raised from 260 to 650 to match the end-game fight against Vergil (800k HP in the overworld, 1.1M in the Qliphoth).

## 1.0.5
- Removed the progression system: the Yamato always has full damage (260) and Vergil always uses his end-game stats.

## 1.0.4
- The sword is now simply called the Yamato (item, attacks and scabbard).

## 1.0.3
- Fix: the Yamato recipe had too many ingredients. The six fragments now forge a Reassembled Yamato first (Ancient Manipulator); that item plus the late-game materials makes the Yamato.

## 1.0.2
- Fix: move list compile error (leftover style check).

## 1.0.1
- Fix: the package now has dmctaleslite.cs in its root, so Bunny Loader can import it.

## 1.0.0 - Lite Version
- New standalone edition, forked from the full Tales of DMC and cut down to the Yamato and Vergil.
- The Yamato is now forged from six fragments dropped by King Slime, the Wall of Flesh, the three mechanical bosses, Plantera, the Lunatic Cultist and the Moon Lord. Final craft at an Ancient Manipulator.
- New art: the assembled Yamato and the six fragments.
- Kept: the Yamato and all its moves, the Judgement gauge, Shin Devil Trigger, Vergil boss, his Qliphoth arena, music, cutscenes, summoning amulet and trophies, plus the main menu.
- Removed: Makai, Lisa and the Awakening, Dante, Cerberus, Goliath, Force Edge, Beowulf, Nevan, Ebony and Ivory, World of V and all their items, NPCs and tiles.
