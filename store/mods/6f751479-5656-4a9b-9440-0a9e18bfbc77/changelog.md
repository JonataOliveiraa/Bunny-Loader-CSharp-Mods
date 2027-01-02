## 1.4.84 (2027-01-02)

### Multiplayer
- New "Share storage" option in Mod Configuration, visible to the host and on by default. Changing it requires a reload.
- When off, each player has their own storage contents and full capacity. The shared contents are kept and return when the option is turned on again.
- While off, Storage Units cannot be broken, and cores, upgrades and disabling units are unavailable.
- All players need this same version.

## 1.4.83 (2026-12-27)

### Performance
- Fixed FPS drops caused by the automatic backup scanning the whole world every 3 minutes. The backup now uses the known unit positions; the full scan runs after entering the world and every 10 minutes, a few blocks per frame.
- The fill crystal on Storage Units is now recounted twice per second instead of every frame.
- All players need this same version.

## 1.4.82 (2026-12-26)

### Fixes
- The Storage Crafting Heart now accepts alternative ingredients from recipe groups, such as Lead Bar instead of Iron Bar.
- The Storage Heart "Stack" button is now called "Quick Stack".
- The Storage Heart filter button and its menu were replaced by a row of small filter icons, so choosing a filter no longer presses the button underneath it.
- Hold or slide your finger over the filter icons to see their names without selecting them.
- The item slots in the Storage Heart are a bit smaller. The same number of items is shown.
- The boss items filter now also shows the vanilla boss summoning items.
- New "Recently added" filter ("?") in the Storage Heart.
- The crafting station slots in the Storage Crafting Heart are smaller.

### Interface
- The Storage Crafting Heart buttons (Crafting, sort, Reset, close, clear search and mod filter) now have the same black pixel outline as the Storage Heart buttons.
- New pixel-style buttons to show only craftable recipes or all recipes.
- The Storage Heart and Storage Crafting Heart windows now have a single resize handle, in the bottom-right corner.
- Both windows can now also be moved by dragging their bottom edge.

### Multiplayer
- Large Storage Units are now sent in several parts, so other players no longer see them empty.
- Much less data is sent when units are synced, and a unit missing on the host is now recreated.
- All players need this same version.

## 1.4.81 (2026-12-23)

### Crafting
- The Bewitching Table can now be placed in a crafting station slot. You get its extra minion when you open the Storage Crafting Heart or place the table.

### Fixes
- One tap on the amount buttons (+1, +10, +100, -1, -10, -100) now counts only once. Tapping an ingredient or going back to the previous recipe also counts once.
- Bombs and other consumable throwables held on the cursor can no longer be thrown while a Magic Storage window is open.
- A Storage Unit holding items from a disabled mod can no longer be broken.
- The Storage Extractor and Storage Unit Wand no longer show [diag] messages in the chat.
- Fixed the name of the Crimtane Storage Core.
- The automatic backup is now recovered if the game closed while the backup file was being replaced.

## 1.4.80 (2026-12-22)

### Multiplayer
- Storage Cores can now be extracted and put back in multiplayer.
- Emergency backup: if the connection drops while a core is being extracted, it is sent again the next time you join the world.
- A core only leaves your inventory after the host confirms it was put back.

### Interface
- The Storage Heart search bar now looks like the Storage Crafting Heart one.
- The Storage Heart search accepts @ModName, like the crafting search.

### Description
- Added the features, crafting recipes, storage upgrades, capacity table, and tools and stations.
