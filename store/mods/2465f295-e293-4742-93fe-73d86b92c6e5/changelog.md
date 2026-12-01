## 2.0.3

The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## 2.0.1

Iku's party line reads BirthdayParty.PartyIsUp through the typed Bunny Loader API instead of by name.

## 2.0.0

Ported from JavaScript to C# on 2026-11-06, with the same pets, numbers, dialogue, drops and recipes. Pets, buffs and items bind to each other at compile time instead of by name. Differences: BirthdayParty has no C# proxy, so Iku's party line reads its PartyIsUp by name (if that ever fails, she never mentions a party); Journey research counts use Item.ResearchUnlockCount instead of writing the game's table directly.
