# Starting Class

Choose your class while creating your character: **Melee, Ranged, Magic or Summoner**. The class decides your starting items, and your character can only use weapons of that class. After the Wall of Flesh you can pick a **second class** too.

## How to use

1. On the character creation screen, tap the **Class** button under Difficulty.
2. Pick a class from the list. The panel shows its description and starting items (tap an item slot to see its name).
3. Tap **Back** and finish creating your character.

The class can't be changed after the character is created, so choose carefully.

## Second class

After entering Hardmode / the Wall of Flesh is defeated, a button appears in the inventory under the Armor / Equipment buttons. Tap it, pick a class, then tap **Confirm**. From then on you can use the weapons of both classes, for example Magic and Summoner. The second class can't be changed either. You can unlock it earlier with the **Second Class Without Wall of Flesh** config option.

## Classes

| Class | Starting items |
|---|---|
| **Melee** | Wooden Sword, Copper Pickaxe, Copper Axe, Wood Helmet, Wood Breastplate, Wood Greaves |
| **Ranged** | Wooden Bow, 100 Wooden Arrows, Copper Pickaxe, Copper Axe |
| **Magic** | Wand of Sparking, 10 Lesser Mana Potions, 2 Mana Crystals, Copper Pickaxe, Copper Axe |
| **Summoner** | Cobweb Whip, Baby Bird Staff, Copper Pickaxe, Copper Axe |

## Class weapon lock

Your character can only use weapons of its class (or classes). A Melee character can't fire a bow, cast spells or use summon staffs, and so on. Pickaxes, axes, hammers and other tools work as usual. The lock can be turned off in the Mod Configuration.

## Mod Configuration

- **Weapon Class Lock**: on or off
- **Second Class Without Hardmode**: unlock the second class right away
- **Starting items**: 8 slots per class, each with an item ID slider and a stack slider. Set the ID to 0 for an empty slot. Modded items work with their item ID.
- **Custom Class 1-8**: show or hide custom classes
- Tap the **?** next to an option to see what it does

## Custom classes

Add your own classes, with modded items too:

- **In the mod:** open `customclasses.cs` and add an `AddClass(...)` line. An example (Thrower, off by default) is included.
- **From another mod:** `Mod.Call("AddClass", name, description, damageType, new int[] { itemId, stack, ... })`, called in `PostSetupContent`.
- **Emblem:** put `Emblem_<number>.png` in `Common/UI/` (the first custom class uses `Emblem_4.png`).

> [!NOTE]
> - The class replaces the vanilla starter kit (Copper Shortsword, Pickaxe and Axe).
> - Works with every difficulty: Classic, Medium-core, Hardcore and Journey. A Medium-core character that respawns after death gets the normal kit, not a new class loadout.
> - Only affects newly created characters. Characters made before the weapon lock existed can use any weapon, and have no second class button.