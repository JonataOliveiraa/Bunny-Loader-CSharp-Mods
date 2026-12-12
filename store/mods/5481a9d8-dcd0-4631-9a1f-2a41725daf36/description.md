# Juicy!

Juicy! makes Terraria feel more alive. It adds small animations and effects everywhere, so hits feel punchy, the inventory feels smooth, and the world looks a bit warmer.

**Purely visual.** No new items, no balance changes. You only need it on your side, so it works on any server, even if nobody else has it.

Original mod by **bodywasher**: [Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3854326851). Bunny Loader port by **mantovani**.

## What changes

- **Combat:** enemies flash and squash when hit, strong hits freeze for a moment, killed enemies break into pieces, blood stains, health bars leave a trail
- **Weapons:** swords, spears, pickaxes and bows get proper swing animations, guns recoil and drop shells
- **Player:** running sway, breathing, jump and landing squash, dash motion, a cloak that sways as you move
- **Inventory:** slots pop in, items bounce when picked up, the item on your cursor swings around
- **World:** doors, chests and furniture animate, blocks pop in and crack, trees shake, grass moves when someone walks through it
- **Light:** soft sun rays, haze and glow that change with the time of day

## Settings

Every effect has its own switch in the mod config, plus an overall intensity slider (in %). Defaults are tuned for mobile — light Quality Low and a gib limit of 150 — and can be raised in the config if your phone handles it. Don't like something? Just turn it off.

## Notes

Mobile adaptation: the world light approximates the PC tile-mask rays with screen-brightness god rays (the phone has no render targets), gibs are sliced on a grid instead of following the sprite outline, and a couple of PC-only details (dig sound pitch variance, trunk draw offset) have no mobile equivalent. Everything else follows the original.
