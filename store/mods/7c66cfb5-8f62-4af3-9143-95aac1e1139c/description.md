# Starting Class

Choose your class while creating your character: **Melee, Ranged, Magic or Summoner**. The class decides your starting items, and your character can only use weapons of that class. After entering Hardmode / Defeat the Wall of Flesh you can pick a **second class** too.

## How to use

1. On the character creation screen, tap the **Class** button under Difficulty.
2. Pick a class from the list. The panel shows its description and starting items (tap an item slot to see its name).
3. Tap **Back** and finish creating your character.

The class can't be changed after the character is created, so choose carefully.

## Second class

After entering Hardmode / the Wall of Flesh is defeated, a button appears in the inventory under the Armor / Equipment buttons. Tap it, pick a class, then tap **Confirm**. From then on you can use the weapons of both classes, for example Magic and Summoner. The second class can't be changed either. You can unlock it earlier with the **Second Class Without Hardmode** config option.

## Classes

| Class | Starting items |
|---|---|
| ![](Common/UI/Emblem_0.png) **Melee** | Wooden Sword, Copper Pickaxe, Copper Axe, Wood Helmet, Wood Breastplate, Wood Greaves |
| ![](Common/UI/Emblem_1.png) **Ranged** | Wooden Bow, 100 Wooden Arrows, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_2.png) **Magic** | Wand of Sparking, 10 Lesser Mana Potions, 2 Mana Crystals, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_3.png) **Summoner** | Cobweb Whip, Baby Bird Staff, Copper Pickaxe, Copper Axe |

## Class weapon lock

Your character can only use weapons of its class (or classes). A Melee character can't fire a bow, cast spells or use summon staffs, and so on. Pickaxes, axes, hammers and other tools work as usual. The lock can be turned off in the Mod Configuration.

## Sub classes

Under the main classes there is a Sub Class list. Each one is a main class with a weapon filter:

| Sub class | Weapons | Starting items |
|---|---|---|
| ![](Common/UI/Emblem_4.png) **Thrower** | throwing weapons only | 100 Shuriken, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_5.png) **True Melee** | swords only, projectiles removed | Copper Broadsword, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_6.png) **Yoyo** | yoyos only | Wooden Yoyo, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_7.png) **Spear** | spears only | Spear, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_8.png) **Bow** | bows only | Copper Bow, 100 Wooden Arrows, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_9.png) **Gun** | guns only | Flintlock Pistol, 100 Musket Balls, Copper Pickaxe, Copper Axe |
| ![](Common/UI/Emblem_10.png) **Sentry** | sentry staffs only | Flameburst Staff, 30 Etherian Crystals, Copper Pickaxe, Copper Axe |


## Mod Configuration

- **Weapon Class Lock**: on or off
- **Second Class**: on or off
- **Second Class Without Hardmode**: unlock the second class right away
- **Sentry Class Extra Slots**: flat extra sentries for the Sentry class
- **Etherian Crystal Drop Chance**: chance for enemies to drop Etherian Crystals as a Sentry (1 = always, 5 = 1 in 5)
- **Sub Classes Lock**: a sub class can only use its own weapon type (on by default)
- **Starting items**: 8 slots per class, each with an item ID slider and a stack slider. Set the ID to 0 for an empty slot. Modded items work with their item ID.
- **Custom Class 1-8**: show or hide custom classes (1-7 are Thrower and the sub classes)
- Tap the **?** next to an option to see what it does

By default a sub class can only use its own weapon type. Turn off **Sub Classes Lock** in the Mod Configuration to let it use every weapon of its main class.

## Custom classes

Add your own classes, with modded items too:

- **In the mod:** open `subclasses.cs` and add an `AddClass(...)` line. Thrower is included as an example.
- **From another mod:** `Mod.Call("AddClass", name, description, damageType, new int[] { itemId, stack, ... })`, called in `PostSetupContent`.
- **Emblem:** put `Emblem_<number>.png` in `Common/UI/` (the first custom class uses `Emblem_4.png`).

> [!NOTE]
> - The class replaces the vanilla starter kit (Copper Shortsword, Pickaxe and Axe).
> - Works with every difficulty: Classic, Medium-core, Hardcore and Journey. A Medium-core character that respawns after death gets the normal kit, not a new class loadout.
> - Only affects newly created characters. Characters made before the weapon lock existed can use any weapon, and have no second class button.