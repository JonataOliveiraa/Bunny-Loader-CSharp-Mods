#Changelog

## 1.0.0
- First version: browser with filters, "How to make", "Used in" and "Made here" tabs, touch button, `/recipe` command.

## 1.1.0
- A search box next to the filters: tap it, type with the phone's keyboard, the list filters as you type.

## 1.1.1
- Holding and dragging over the grid shows the name of whichever item is under the finger.

## 1.2.0
- Item stats (damage, speed, defense, tool power, value...) above the recipes in the detail view.

## 1.3.0
- New tab "Dropped by": the enemies that drop the item, with the chance, amount and conditions (read from the Bestiary).

## 1.4.0
- Tap an enemy in "Dropped by" to see everything it drops; tap an item there to open it; Back returns.

## 1.4.1
- Rewritten in **C#** (Bunny Loader 0.4.0 and later no longer run JavaScript mods).
- New screen: one panel with the item list on the left and the recipes on the right. The search box, the filters and the four tabs
  are always in view, so there is no browser/detail switch any more.
- Ingredients you do not have enough of are shown in red, counted from your inventory.
- The search box uses the viewer's own keyboard.
- Config sliders are whole numbers (percent).



## 1.5.0
- The menu can be resized: hold and drag the dotted corner at the bottom right. Hold and drag the title to move it. The size is kept until the game closes.
- In a small menu the filter chips wrap onto more rows and "Fix HUD" is left out to make room.
- The Modded filter has its own section: a bar under the chips with < and > to step through the mods, and a button that opens the list of every mod (with its item count). Only that mod's items are shown.

## 1.5.1
- Fix attempt: the game's controls staying invisible after closing the viewer.
- The dark background now moves and resizes with the menu.

## 1.5.2
- Dragging the title bar moves the menu, even from full screen (it shrinks to make room).
- "Fix HUD" is now "Reset HUD", at the bottom of the menu and shown at every size. It closes the viewer, restores the HUD and resets the menu's size and place.

## 1.5.3
- The search box opens the phone's keyboard. The viewer's own keyboard remains as a fallback.

## 1.5.4
- Controls staying invisible after closing: the touch controls are no longer switched off as an interface layer (they are just not drawn while the viewer is up), and every close makes the game rebuild its interface layers.
