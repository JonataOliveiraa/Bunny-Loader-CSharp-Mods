# Changelog

## v2.3.1

- Added the config option Enable Second Class to turn the second class feature on or off

## v2.3.0

- Added custom classes: other mods can add classes with Mod.Call("AddClass", name, description, damageType, items)
- Added customclasses.cs for adding your own classes directly inside the mod
- Custom classes can use modded items and their own emblem (Common/UI/Emblem_<number>.png)
- Added a **second class**: after entering hardmode / defeat the Wall of Flesh, a button under the Armor / Equipment buttons in the inventory opens a window to pick a second class
- You can use the weapons of both classes
- Added the config option Second Class Without Hardmode to unlock it right away
- Starting items in the config are now 8 slots per class, each with an item ID slider and a stack slider (works with modded item IDs)
- Added ? tooltips that explain every config option
- Added on/off switches for custom classes (Custom Class 1-8)
- A class that is switched off no longer shows up in the class menu
- Added a Mod Config option for the Weapon Class Lock
- Fixed the Class button covering the Difficulty dropdown on the character creation screen
- Thrower, the example custom class, is off by default

## v2.2.0
- Added a Mod Configuration screen
- **Weapon Class Lock** can now be turned on or off
- Each class's default starting items can be switched on or off individually
- Each class can get 2 extra starting items, picked from a dropdown, with an adjustable amount
- The class menu preview shows the items with your config applied
- Config changes apply to newly created characters
- Fix charscter can't use pick/axe/hammer

## v2.1.0
- The class is now chosen on the character creation screen with a **Class** button under Difficulty, instead of a panel after entering the world
- New selection menu in the New Beginnings style: class list on the left, description and starting items on the right
- Added a class weapon lock: weapons of the other three classes can't be used
- The chosen class is saved with the character
- Fixed the menu not reacting to taps
- Fixed starting items not being given when entering the world

## v2.0.0
- Ported to Bunny Loader (C#)
- Class selection with Melee, Ranged, Magic and Summoner loadouts