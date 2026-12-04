# Recipe Viewer

Pick any item and see **how it is made** and **everything it can make**, like the recipe browsers on PC.

*C# port of the original Recipe Viewer by VowTz, with a new screen.*

## Opening it

- **The button:** in *Settings > Controls* (the layout editor), add the **Recipe Viewer** button to the screen. One tap opens the
  viewer on the item in your hand.
- **The chat:** `/recipe` opens it. `/recipe iron bar` searches, and opens the item when one name matches.
  `/recipe close`, `/recipe back`, `/recipe made` and `/recipe uses` do what they say.

## The screen

One panel, two columns.

- **Resize and move:** hold and drag the dotted corner at the bottom right to resize the menu, and hold and drag the title to move it.
- **Modded section:** pick the Modded filter and a bar appears under the icons. Use `<` and `>` to step through the mods, or tap the
  middle button to open the list of every mod with its item count. Only that mod's items are shown.

- **Left:** a search box, large filter icons (All, Inventory, Weapons, Tools, Armor, Accessories, Consumables, Blocks, Materials,
  Vanity, Modded) and the list of every item in the game, mod items included. Drag the list to scroll, or hold the **slider**
  at its right edge and move it up and down. Tap an item to open it.
- **Right:** the item you picked, with four tabs: **Make**, **Used in** (also recipes that accept it as "any wood" and
  the like), **Dropped by** (the enemies that drop it, with chance, amount and conditions;
  tap an enemy to see everything it drops) and **Info** (description, stats, and where the shops sell it).
- Every recipe shows its ingredients, its crafting station and its conditions. Ingredients you do not have enough of are red,
  counted from your inventory.
- **Tap anything** inside a recipe, an ingredient, the result or a station, to jump to that item. **< Back** returns.
- **Reset HUD** (bottom of the menu): closes the viewer, puts the game's own buttons and bars back, and resets the menu's
  size and place.

## The keyboard

Tap the search box to type with your phone's keyboard. If the phone's keyboard cannot be opened, the viewer's own on-screen
keyboard appears instead, and the points below are about that one.

- **Move it:** hold the strip at its top and drag.
- **Resize it:** the **-** and **+** buttons in that strip make it smaller or bigger (60% to 160%). It remembers its place and
  size until the game is closed.
- While it is open, the item list and the detail area shrink to the part it does not cover, so nothing is drawn over its keys.

The first time you open it, it reads every recipe in a few seconds (a progress bar shows); after that it is instant. The enemy drops
are read afterwards, in the background.

## Options

*Mod Configuration*: open on the item in your hand, show item ids, size, and a left/right and up/down shift if the panel is not
centered on your screen.
