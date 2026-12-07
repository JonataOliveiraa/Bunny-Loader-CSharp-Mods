# Update
## 1.5.0
- Added Barrel support
- accessories and potions inside barrels work like the Piggy Bank
- Multiplayer support for dressers and barrels
- clients ask the server for the dressers/barrels contents (a client can't see them otherwise)
- works on a dedicated server, on a phone host and on joining clients
- Armor pieces in dressers and barrels count for the stored set bonus
- Vanity-only items no longer count as accessories
## 1.4.1
- Fixed compile error (CS1612) that kept the mod from loading in 1.4.0

## 1.4.0
- Stored armor set bonus
- head, chest and legs of the same set in your inventory or storages give the set bonus
- can be mixed with armor pieces you are wearing
- only the set bonus works, not the defense of loose pieces
- does nothing if you already wear a set bonus

## 1.3.0
- Fixed defense accessories, prefixes and mod accessories
- stored accessories now go through the same steps as equipped ones (prefix, defense, equip effects, function)
- stored info accessories (watch, radar, etc.) work too
- Fixed crash with some summoner accessories (not confirmed, needs in-game test)
- accessories the game doesn't let you equip together no longer work together (two wings, two shields, etc.)
- an item that errors is skipped alone instead of turning the whole mod off
- Fixed multiplayer
- effects run once per frame and also apply to other players
- Added Dresser support
- accessories and potions inside dressers in the world work like the Piggy Bank
- Fixed potion sickness cleanup that edited a copy

## 1.2.0
- Buff potions in the inventory and storages give the buff without being consumed

## 1.1.2
- Mod rewritten in C# (it was JavaScript), same behavior
- Fixed potion sickness going to thousands of hours with the Philosopher's Stone outside the equipment slot
