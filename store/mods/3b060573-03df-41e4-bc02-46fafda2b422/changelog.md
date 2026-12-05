# Changelog

## 1.1.0

• Textures: fixed the visual bug where pipes were drawn as solid magenta rectangles. Tile textures are now loaded when the mod starts and kept in memory.

• Full chests: fixed items being sent to full chests and disappearing. The mod now uses only the 40 visible chest slots, confirms what was actually stored, and, when a chest is full, continues along the pipe to the next destination.

• Inlet: items that were already collected and have a stack of zero are no longer processed repeatedly.

• Outlet: items are no longer lost when the world reaches its item or NPC limit.

• Automatic disposal: when every destination chest is full, extractors now discard the item that has nowhere to go, preventing the source chest from clogging.

• Faster destination search through the pipes, with fewer memory allocations.

• Extractors run a single search per item type on each pulse and skip empty slots.

• The Outlet limits NPC spawning to 20 per pulse, avoiding freezes with large stacks.

## 1.0.0

• Mod Release