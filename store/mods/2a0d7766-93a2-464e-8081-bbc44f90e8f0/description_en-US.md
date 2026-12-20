# Better Mobile · BetterMobileTerraria

Adds a PC-style interface, custom layouts and the Workshop to Terraria on mobile. Aiming, pickup and reforging settings also work with the original interface.

## Better Mobile

![Better Mobile settings](intro/mobile.png)

- Smart Aim predicts where to aim based on enemy movement and weapon trajectories. You can also use mouse lock-on or disable lock-on entirely.
- Cursor Lock keeps attacks and teleport destinations aligned with the cursor even below the default minimum zoom of 0.58×. Toggle it separately for the Zenith, First Fractal, Rod of Discord and Rod of Harmony.
- Filter the Encumbering Stone allowlist by category or search by name. By default, it allows copper, silver, gold and platinum coins in addition to the usual pickups.
- Adjust the reforging cooldown and choose which modifiers count as best. Reforge odds stay the same.
- Adjust friendly projectile opacity and set the particle limit manually or leave it on automatic.

Some utility accessories can stay active in vanity slots. Each has its own toggle.

![Vanity slot effects](intro/vanity.png)

## Interface layout

Choose PC Style or Custom UI under Video → UI Style. Turn both off to restore the original layout.

Custom UI lets you edit the gameplay and inventory layouts separately, including health and mana bars, the minimap, hotbar, inventory slots, tabs and common buttons. Tap to use a control, hold and drag to move it, or tap repeatedly to cycle through overlapping controls.

### PC Style

- The main menu, character creation, character and world selection, multiplayer, loading screens and achievements use the PC layout.
- The HUD shows numbered hotbar slots, health and mana bars, event progress and a boss health bar at the bottom center. Place chat on the left or right.
- The inventory supports quick stacking, stacking similar items, sorting, splitting stacks, favoriting items and renaming chests. The Bestiary, emotes, player list and builder toggles remain available.
- Switch between three loadouts and manage accessories, vanity items, dyes, pets, mounts and NPC housing. Quickly unequip gear, mark it as a favorite or toggle accessory visibility.
- Switch between classic and expanded crafting. Filter recipes by category or name in expanded view. A nearby chests toggle and a panel for claiming banners are also available.
- Updated interfaces for NPC dialogue, shops, the Guide’s recipes, reforging, the Stylist, mannequins and dressers. Shops support repeated purchases and sales, including selling entire stacks. Right-click The Grand Design to open the wiring menu.
- The Journey menu includes research, duplication, time, weather, personal powers, biome spread and difficulty. Browse duplicates by category or search by name. In single-player Journey Mode, you can research all items at once.

## Video, map and camera

![Video settings](intro/video.png)

- Choose Color, White, Retro or Trippy lighting. Adjust control opacity globally or per control, and set UI icon opacity separately.
- Set the minimum zoom from 0.10× to 2.00× on the main menu. Zooming out too far can significantly increase device load.
- Switch between the minimap, overlay and fullscreen map. Change the border, zoom and background opacity. Tap an informational accessory icon beside the minimap to toggle its readout.
- Open the camera from the PC inventory or press F4. Normal capture hides the interface temporarily for a device screenshot. Map capture exports explored areas as PNG files.

## Controls and cursor

Controls → Edit adds a Combo Button that triggers several inputs in order. The same input can appear more than once. With interval mode on, each action waits for the previous one to finish. Keyboard, mouse and controller settings also include mod keybinds.

Adjust the mouse cursor’s size and opacity. The Ruler and Mechanical Ruler follow the cursor. Smart Interaction supports right-click actions for vanilla items and some modded items.

## Saving and multiplayer

Save Game appears at the bottom of the pause menu in single player and for multiplayer hosts. It saves the current world and character without leaving the game.

In multiplayer, select a player by name in View Inventory to inspect their inventory, three loadouts, accessories and permanent upgrades. Supported sessions automatically sync the player’s four personal storage containers, health and mana on request. No separate sharing option is required.

Change teams and toggle PvP in the player list. Drag an item into chat to insert a link with its stack size. Chat drafts are kept while you remain in the same world. `/help` identifies which mod provides each command.

## Built-in language selection

Terraria’s own language settings now list every language available in the base game. No additional language packs are needed.

![Terraria’s built-in language menu](intro/languages.png)

## Workshop

- Search for and download worlds and resource packs by keyword or Workshop ID using the system keyboard or the built-in keyboard. Imported worlds retain an original copy. Worlds from newer versions may not be compatible.
- Enable, disable, reorder or delete resource packs and apply compatible resources in game. Supported content includes textures, UI, fonts, languages, music and sound effects. Language packs can include item icons, stack sizes, colored text and search aliases.
- The mod manager displays illustrated descriptions, authors, licenses and changelogs. Enabling or disabling mods takes effect after restarting BunnyLoader.

## Other changes

- Equipment and buffs can raise maximum mana above 400. The Classic and Fancy styles keep mana stars in a single column above 200 mana.
- Opening the inventory no longer interrupts the Hand Of Creation’s Stress Ball effect while the game is unpaused.
- A reset option on the achievements screen clears achievement progress after a second confirmation.
