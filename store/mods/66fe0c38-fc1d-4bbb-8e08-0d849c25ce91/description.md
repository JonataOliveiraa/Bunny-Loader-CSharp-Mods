# AlchemistNPC Lite (0.5.7, C#)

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

### 0.5.6 (mobile usability polish)
- **World Warper / Modified World Warper**: fully implemented map-tap teleport. While the item is in inventory, open the full-screen map and **tap** a location to teleport. Works naturally on mobile (primary touch). Consumes the normal version; upgraded version is permanent. Boss check and short cooldown included.
- Tooltips rewritten for mobile: clear primary-use vs Hold-Down / secondary-use instructions for biome teleport potions, World Warper, and Simulation Control Unit.
- Added feedback messages for successful teleports and boss-blocked attempts.

### 0.5.0
- **Shop parity audit** 
- Added **Alchemist Charm Tier 1–4**, **Luck Charm**, **Luck Charm T2**, **Global Teleporter**, **Global Teleporter Up**, and **World Control Unit** (day/night + rain/sandstorm toggle). Inventory flags live on `AlchemistPlayer`.
- Ported standalone potions (first + second batch): Fortitude, Sunshine, Titan Skin, Traps, Greater Dangersense, Ninja, Blurring, Invincibility, Dopamine, Nature Blessing, Bewitching, Excavation (power toggle), Ultima Cake (station combo).
- Excavation 3×3 dig effect deferred to GlobalItem phase; buff + power toggle already work.
- **Journey Mode Research** support on all new items.
- Added **summoning items**: Alchemist/Brewer/Jeweler/Operator(APMC)/Architect/Musician/Tinkerer Horcruxes, Single-Use Cellphone (Traveling Merchant), Horrifying Skull (Dungeon Guardian), Informating Note.
- **Architect multi-shop** confirmed complete: all 10 shops with cycling via TownNPCBase; stock counts align with the 2025.10 source.
- **Operator extras**: world flags for Ice Golem and Sand Elemental; Frost Core and Ancient Battle Armor Material unlock after those mini-bosses. Expert bag gates already per-boss.
- **Global systems (core)**: `AlchemistGlobalItem` — Excavation 3×3 dig, Alchemist Charm potion duration/non-consume, Luck Charm reforges.
- **Shop wiring**: Brewer standalone potions; Operator Utility shop; Jeweler Horrifying Skull; Alchemist free Charm Tier 1 gift.
- **Placeables**: PreHMPenny, HMCraftPound, SpecCraftPoint, MateriaTransmutator, MateriaTransmutatorMK2 + matching tiles/AdjTiles.
- **GlobalTiles** liquid/alchemy adjacency; **StarPrice** config for Fallen Star / Recall / Wormhole / Silt / Fossil values; NPC spawn toggles in ModConfiguration.
- **Stock polish**: expanded Architect AdvFurn stations.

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

Differences from the full original: no remaining custom items (notes, world warpers, single-use cellphone, etc.) and no other-mod integrations. Operator and Tinkerer use ranged attacks without showing a weapon sprite. Sprites for the new 0.5.0 Misc items are still placeholders.