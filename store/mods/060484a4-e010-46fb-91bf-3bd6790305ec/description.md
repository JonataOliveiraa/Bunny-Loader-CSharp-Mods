# Nova and TDMC Subworld Library API

The shared dimension library that **Nova Remnant**, **DMC Tales** and **Tales of Devil May Cry** run on. Turn it on, and those mods can open their own worlds: the Bone Serpent, the Qliphoth arena, Makai.

## What it does
- **The `SubworldAPI` contract (v3).** Mods ask for a dimension (`RegisterNative`, `EnterNative`, `Return`, `Current`, `IsTransitioning`, `LastError`, ...) and this mod builds it with Bunny Loader's built-in `ModSubworld`. Each registered dimension gets its own saved map, so it is there when you come back.
- **Starting layout.** A dimension can arrive empty or with a list of tile rectangles (the arena floors and landing pads), at the size the mod asked for (small, medium or large), with natural spawns off if requested.
- **A toolkit for new dimensions** (for modders): a world-gen builder (hills, caves, islands, ore, arenas, text-art stamps), portals that need no tiles, key items, boss arenas that spawn the boss and lock the fight in, sky and music settings, and flags that follow you between worlds.

## Notes
- Dimensions are single-player for now (the mods that use it check this too). In multiplayer only the host can open a dimension.
- This mod has no items of its own. If it is off, Nova Remnant and the DMC mods are turned off by the loader, because they list it as a requirement.
