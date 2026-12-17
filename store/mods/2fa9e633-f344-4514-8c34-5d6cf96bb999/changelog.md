# Changelog

## 1.0.2 (2026-12-15)

- Harvester chests (Tree, Cactus, GemCorn, Plant and Fish) now actually deposit what they collect: the deposit code was writing into a copy of the chest slot, so trees and cacti were harvested but the chest stayed empty
- Tree Harvester replants the sapling again, GemCorn Harvester replants the gem sapling, and Cactus Harvester leaves a cactus base behind to regrow

## 1.0.1 (2026-12-12)

Stability fixes. A native crash while saving the map (reported with this mod and Juicy! together) was traced to an old world carrying many kept map cells from mods that are no longer loaded (in the loader's map-save path), not to either mod: in a clean world, saving works normally with both together. The fixes below close real paths found while investigating it.

- Item panels (Arena Platform Builder and the other builder/tool panels) no longer close instantly in non-English languages: the panel now checks the held item's internal name instead of its localized display name
- Harvester chests already placed in a world get their chest name normalized on load, not only when placed
- House Enabler tiles no longer change the smart-cursor setting of a vanilla tile

## 1.0.0 (2026-12-11)

First public release of the Bunny Loader port, published with permission from the original authors (Luiafk, miningcrack, Brutaliaa).

- Full LuiAFK Reborn feature set adapted for touch: touch buttons for item panels, drag-to-move panels, two-tap box selection, drill mode button
- Translucent placement preview (ghost tiles) for all autobuilders
- Translations: Português (BR), Español, Русский, alongside the original English
- Fixes from on-device testing: recipe groups, NPC shops, harvesters, persistence of settings between sessions, save stability
