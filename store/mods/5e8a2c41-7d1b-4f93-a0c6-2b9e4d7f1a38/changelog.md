1.3.9.5

- Performance: removed two dead per-tick passes over the whole dust array (Aecor Sword rainbow dust and Golden Katana world-item update). Both called a helper that always returned false, so they never changed anything.
- Performance: the two totem poison-immunity systems no longer scan all NPCs every tick. The scan runs only while a player wears the totem, plus one final pass to restore the NPCs afterwards.
- Performance: debuff dust on enemies now spawns on every second tick only, which halves the dust work in big fights.
- Performance: the Vampire Bullet projectile type is cached instead of looked up on every draw. The inventory icon frame cache is written only when the frame changes.
- Exceptions in panels, bags, hooks and world generation are now written to the log without a blocking error dialog.

1.3.9.4

- Light, Wings and Master accessory slots now accept their items in any game language (they used to match the English item name only).
- Fishing: biome checks now use the fishing player directly (fixes catches in some cases).

1.3.9.3

- Abyssal boss bonus (+10% defense, -10% damage taken) is now applied only once per boss, so it can no longer stack up.

1.3.9.2

- Fixed multiplayer: the Abyssal difficulty is now synced to joining players, so Abyssal effects (post-Plantera curses, halved defense and others) apply to everyone, not only the host.

1.3.9.1

- Fixed Abyssal defense: it is now properly halved (other difficulties are unaffected).
- Updated the guide text on how to get an Abyssal world.

1.3.9.0

- Fully working and complete release.

1.3.8.10

- Fixed a crash (KeyNotFoundException) in the Witch enchantment code when an enemy died while the held item had no enchantment data.

- The mod description now says that Abyssal mode works only in Master mode.

1.3.8.9

- Fixed a crash (NullReferenceException) when ghost arrows (Spirit Arrows, Aurelite Arrow, Possessed Arrow) hit an enemy: the ghost form is now set through the projectile data instead of a cast.

1.3.8.8

- Portable bags (Adventurer's, Leather, Silk, ...) and the Alchemist's Bag were rebuilt: contents are stored as plain data instead of long-lived item objects, which fixes duplicated / vanished items.

 Bags are closed while a chest is open; leftover bags and long runs of identical items from the old dupe bug are removed from bags on load

1.3.8.6

- Bunny Loader port fixes:

 Abyssal mode and the new biomes now exist only in Master worlds (no separate world-creation button)

 town NPCs and merchants can move in in any difficulty

 True Eye of Cthulhu has a new attack pattern (hover, dash, blue-fire burst) and long-range bolts

 bags open from the inventory, applicator items work through a tap panel, event/doll slot items work from the inventory

 item descriptions are translated to Russian, Brazilian Portuguese and Spanish

1.3.8.5

- 5+ new items:

 new boots

 new pickaxe

 and more!

- added a plethora of new unique and mythic unique enchant rolls!

- minor tweaks & balance changes:

 tooltip glow has been re-worked to match the enchantment rarity and is ON by default
 
 added true tooltips to required mods as well as made the mod's tooltip background color match the enchantment tiers

 re-worked chronomancer's armor set

 added a sprite sheen for unique, mythic unique and amalgam weapons

 added dust emission when holding a unique, mythic unique or amalgam weapon

 more re-sprites and general sprite polishing

 fixed new bags not detecting items inside properly

 buffed intestinal invader

 buffed optical nerve

 soulglow merchant's soul shop prices have been reduced once again

 omen of persistence now costs only 10 souls to use

 voidstep anklet now also grants a 5% chance to dodge

 buffed raw radianite sword

 buffed inflorescent sword
 