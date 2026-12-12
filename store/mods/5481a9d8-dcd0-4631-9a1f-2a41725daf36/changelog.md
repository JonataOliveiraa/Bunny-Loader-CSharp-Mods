# Changelog

## 1.0.0

First Bunny Loader release of Juicy! by bodywasher, ported to Terraria Mobile.

- Combat juice: hit flash and squash, hitstop on strong hits, enemies breaking into pieces, blood stains, health bar trails
- Weapon animations: sword/spear/pickaxe/bow swings, gun recoil with ejected shells and muzzle flash
- Player motion: running sway, breathing, jump/landing squash, dash motion, swaying cloak
- Inventory life: slots pop in, items bounce when picked up, cursor item swings, hearts shake, tooltips fade
- Living world: doors, chests and furniture animate, blocks pop in and crack, trees shake, grass moves as things pass through it
- World light: soft sun rays, haze, glow and color grading that follow the time of day
- Every effect has its own switch in the mod config, plus an overall intensity slider; defaults are tuned for mobile (light Quality Low, gib limit 150) and can be raised in the config

Mobile adaptations: the world light approximates the PC tile-mask rays with screen-brightness god rays at reduced resolution (the phone has no render targets), so rays have no block/tree shadows. Gibs are sliced on a grid instead of following the sprite outline. A couple of PC-only details (dig sound pitch variance, trunk draw offset) have no mobile equivalent. Everything else follows the original.

Translations: English, Português (BR), Español, Русский, 简体中文.
