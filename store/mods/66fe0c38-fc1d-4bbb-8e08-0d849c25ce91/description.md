# AlchemistNPC Lite (0.4.8, C#)

Personal-use port of **AlchemistNPC Lite** (Gregg/VVV101, Max and others, tModLoader) for Bunny Loader. Rewritten in C# for Bunny Loader v0.5.13-beta / Terraria Mobile 1.4.5.8.6 (build 301720).

Eight town NPCs that sell vanilla items and utility potions. When an NPC has more than two shops, the second chat button cycles them.

- **Alchemist** (after Eye of Cthulhu): potions, materials, plants, and **biome/structure teleport potions**.
- **Brewer** (after Eye of Cthulhu): effect potions.
- **Jeweler** (after Eye of Cthulhu): gems, rings, life crystals, and an arena shop.
- **Young Brewer** (Hardmode, while Brewer and Alchemist live in the world): flasks and **combination potions**.
- **Operator** (after Eater of Worlds / Brain of Cthulhu): boss materials and, in Expert+, treasure bags.
- **Architect** (once 3 town NPCs exist): 10 shops of blocks, furniture, and lights.
- **Musician** (after Skeletron): music boxes.
- **Tinkerer** (after Eye of Cthulhu): accessories, plus ones unlocked by **Paper Tubes**.

## Changelog

### 0.4.8
- Added **Beach Teleport Potion** (sold by the Alchemist after Eater of Worlds or Brain of Cthulhu; warps to the left beach, or the right beach when holding Down / right-clicking).
- Fixed **Dungeon Teleport Potion** landing on Sky Ponds above the Dungeon instead of the Dungeon entrance.
- Fixed **Temple Teleport Potion** missing the Lihzahrd Altar and warping far from the Jungle Temple.
- Fixed **Ocean Teleport Potion** getting stuck on the left world border and **Jungle Teleport Potion** warping to deep underground jungle flora near the Underworld.
- Added/restored alternate destinations (hold Down or right-click while drinking) for **Beach**, **Jungle** (Underground Jungle living mahogany leaves), **Ocean** (rightmost coral), and **Underworld** (rightmost Obsidian Tower).
- Updated Alchemist teleport potion shop prices and progression gates, including Brain of Cthulhu (`BossFlags.BrainDowned`) unlock support.
- Optimized tile scans, added per-tick destination caching while holding potions, and removed per-frame buff immunity array allocations to prevent FPS drops on mobile.

### 0.4.7
- Added **Builder**, **VanTank**, **Fishing**, and **Universal** combination potions and sprite fixes.

### 0.4.1
- Mech treasure bags unlock after their own boss (not only after all three).
- War Table in the Jeweler arena shop after Old One’s Army tier 1.
- Manifest and description in English.

### 0.4.0
- Initial C# combination potions (**Battle**, **Warrior**, **Ranger**, **Mage**, **Summoner**, and **Explorer**): one potion, one buff slot.
- Initial C# biome/structure teleport potions and **Paper Tubes I–III** boss drops unlocking accessories in the Tinkerer’s third shop.

Differences from the full original: no remaining custom items (notes, world warpers, single-use cellphone, etc.) and no other-mod integrations. Operator and Tinkerer use ranged attacks without showing a weapon sprite.