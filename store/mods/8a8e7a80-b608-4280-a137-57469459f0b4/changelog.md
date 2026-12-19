## 2.1.0

- New config: minimum potion stack needed for the buff, from 10 to 50 (default 30). Changes apply immediately.
- Faster Piggy Bank check: no allocations per frame, item lookup through a flat table, and the player's active buffs are read once per check instead of once per wanted buff.
- Removed the log line on load.
- Ships the C# sources as separate files again.

## 2.0.2

The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## 2.0.0

Ported from JavaScript to C#, with the same behavior. Added the standard MIT text, because the original only declared MIT in its manifest.
