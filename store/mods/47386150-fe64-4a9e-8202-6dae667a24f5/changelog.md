## 2.18.1
- Settings: removed the "?" tooltips and grouped the options into Look, Talking, Speech bubble and Voice. The four skins now have proper names in the Skin list.
- New: a sound plays when she appears (settings: Spawn sound and Spawn sound volume).
- The description now says Kasane Teto is from UTAU.
- Fix: "Pearto" and "Hairy Fruit" only show when the Pearto pictures are on (Teto textures switched on).

## 2.18.0
- New skin: Pearto (setting: Skin). Teto as a pear. The pet, the buff and the item all change: the buff is "Pearto" ("pear") and the Birdie Rattle becomes "Hairy Fruit".
- Pearto shows a green "!" next to her only while she talks or reacts.
- Sprites for Pearto by Gameplay.

## 2.17.0
- One "Skin" setting now holds all three looks: Birdteto (default), Teto and Maid. It replaces "Pet picture" and "Maid skin".
- Skins change right away when you save the settings. No need to re-enter the world.
- The sky bakery and the Baker are removed. New worlds get the normal sky island again.
- Tetos Baguette is silent when used, so swapping from another pet (like Chester) no longer replays the eating sound.
- Faster: skin pictures are loaded once and cached, reactions no longer allocate every tick, biome checks run about 6 times a second, and the extra item and projectile hooks only run for the Birdie Rattle and the pet.

## 2.16.0
- Birdteto and Teto are back: new setting "Pet picture" (Birdteto = the first picture, which is what you have now and the default; Teto = the newer picture).
- Fix: using Tetos Baguette no longer repeats the eating sound. Holding the button does not use it again, and using it while Teto is already out does nothing.

## 2.15.1
- Credits: Gameplay (sprites) and Gerhman (mod). Dark Nugget and Claude removed.

## 2.15.0
- Main Teto (the Bread personality) now has 800 lines of dialogue, up from 200. The other personalities are unchanged.

## 2.14.1
- The skin setting is now a simple on/off switch, "Maid skin" (no Classic choice).

## 2.14.0
- New skin: Maid (setting: Maid skin, off by default). Changes the pet and the buff icon.
- New setting: Size (50% to 300%), changes right away, and the speech bubble follows her head.
- Gerhman added to the credits.

## 2.13.1
- Fixed a compile error in the sky bakery code.

# 2.13.0
- New NPC: the Baker. He stands at the counter of the sky bakery, never moves, can't be hurt and doesn't show on the map. Tap him to talk and trade: he sells Tetos Baguette (50 silver), Hay, Apple, Coconut, Cooked Fish and Mushroom. He is placed again whenever you come near the bakery, also in bakeries built by earlier versions.

# 2.12.1
- Fix: 2.12.0 did not compile (an item stack size needed a cast), so the mod stayed off. It loads again.

# 2.12.0
- The sky bakery is built in existing worlds too. The first time you enter a world that doesn't have it, it is built once in a free spot of sky near the spawn (it looks outward from the spawn and only uses a block of sky with no tiles, walls or liquid, so it never lands on an existing structure) and a chat message says how far from the spawn it is. New setting: Sky bakery in existing worlds (on by default). Single player only.

# 2.11.0
- The sky bakery now follows your reference pictures: a wide white cloud island with pink-tree grass on top, and a two-story wooden shop with a gray roof and chimney, a stair of platforms up to the second floor, a counter, a furnace, torches and two chests (Hay and a Tetos Baguette each). Still only in new worlds.

# 2.10.0
- In new worlds, the sky island with a lake is replaced by a floating bakery: a grass island with a wooden shop, counter, furnace, torches and two chests with Hay and a Tetos Baguette each. Existing worlds are not changed, so create a new world to see it.

# 2.9.0
- When you die, Teto stays where it happened until she has finished her line about it. New setting: Stay where you died (on by default).

# 2.8.0
- New personality: Birdbrain, a lovable airhead who forgets what she was saying (200 idle lines and 800 reactive lines).
- Every personality now has 1,000 lines: 200 idle lines plus 800 reactive lines (400 more reactive lines each for Bread, Playful and Tsundere).

# 2.7.1
- The Forest reaction now uses the surface height check instead of a forest flag the game may not have.

# 2.7.0
- Teto now reacts to what you do and what happens, with 400 new lines for each personality (1,200 in all). She reacts to low health, being hurt, healing, dying and respawning, standing still, swimming, lava, falling, mounts, day and night, rain, Blood Moon, eclipse, 13 biomes, bosses, invasions, holding Hay or her baguette, potions, chests, fishing, mining, shops, and talking to town NPCs. For 18 town NPCs she has her own opinion.
- New settings: React to what happens (on/off) and Least seconds between reactions. Big moments like dying or a boss can still break in.

# 2.6.1
- Fix: the mod did not compile in 2.6.0 (the Traveling Merchant shop used a wrong name), so it stayed off. It loads again.

# 2.6.0
- The Tetos Baguette recipe now needs a Furnace (still 67 Hay).
- The Traveling Merchant sells Tetos Baguette for 50 silver.

# 2.5.0
- You can craft Tetos Baguette (summons Teto): 67 Hay at a Work Bench.

# 2.4.0
- New Personality setting: Bread (the original 200 lines), Playful (200 new lines, head over heels for you but always teasing) and Tsundere (200 new lines).

# 2.3.0
- The babble is customizable: Babble sound (A or B), Voice pitch (Natural / Higher / Lower), Pitch shift (semitones), Pitch wobble, Pitch change between letters, and Sound every N letters, all under a new Babble heading.
- New Babble lasts setting. Whole bubble (default) types the text out over the whole time the bubble is up, so the babble lasts as long as the bubble. While typing keeps the old behavior (typing speed, then the bubble stays up quietly).

# 2.2.0
- Babble: her speech bubble now types out letter by letter, with a short babble sound for each letter (cut from her voice clip). New settings: Voice pitch (Natural / Higher / Lower) and Typing speed (letters per second, default 15). The single voice clip is gone.
- Stacking bubbles: when she says something new, the older bubble slides up above it and fades out while the new one takes its place (up to 3 at once).

# 2.1.0
- Teto has a voice again, in a simpler form: one short spoken clip plays every time she says a line. New settings: Teto voice (on/off, default on) and Voice volume (%) (default 35).

# 2.0.1
- Removed the voice clips again. Teto is back to written lines in her speech bubble (same as 1.7.0).

# 1.7.0
- 160 more lines for Teto (200 total), in the same voice: bread, singing, her age and drills, teasing, encouragement, pet life, adventure and silliness.
- Removed all Portuguese (pt-BR). The mod is English only now.

# 1.6.0
- New "Speech bubble size" slider (50-200%, default 100) scales the bubble, its outline, tail, padding and text together. en-US and pt-BR.

# 1.5.0
- Teto's lines now appear in a pixel-art speech bubble above her head (black outline, white inside, wrapped text, fades in and out). New "Speech bubble" switch (off = chat line like before) and a "stays (seconds)" slider (2-15, default 6). en-US and pt-BR.

# 1.4.0
- Two new sliders control how often Teto talks: average seconds between lines (5-300, default 60) and minimum seconds between lines (0-120, default 45). They apply right away. en-US and pt-BR.

# 1.3.1
- Fix: the texture swap threw "textures only load on the game thread" because it ran in OnWorldLoad while the mod was still loading. It now runs in PostUpdateEverything on the game thread, retrying for about 10 seconds if needed.

# 1.3.0
- 20 more lines for Teto (40 total). en-US and pt-BR.

# 1.2.0
- Teto has more personality: 12 new lines (20 total) in a consistent cheeky, bread-obsessed voice. en-US and pt-BR.

# 1.1.0
- Teto now talks: every so often she says a line in the chat while she follows you. New "Teto dialogue" switch in the settings. en-US and pt-BR.

# 1.0.2
- The pet buff has its custom description again (same as 1.0.0).

# 1.0.1
- The pet buff keeps the game's own description; only its name changes.

# 1.0.0
- First version: Dark Nugget's Kasane Teto Pet resource pack ported to Bunny Loader as one mod, with the textures inside, switches for textures and text, and en-US and pt-BR localization.
