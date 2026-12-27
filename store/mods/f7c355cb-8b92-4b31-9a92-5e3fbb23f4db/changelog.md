# Changelog

## 1.3.9 - 2026-12-27

- Fixed Genoshi's Exchange giving the wrong item (for example a Shadow Key turning into wood)
- Fixed Menace's swords stuck in the ground being invisible: they now draw in the normal projectile layer
- Performance optimization with no behavior change: removed scans that ran every tick with nothing happening (standing in town, the mod made thousands of pointless game queries per tick)
- Lighter boss fights: boss projectiles no longer scan all 255 player slots every tick, and target search tests distance before the expensive checks
- Minions, sentries and pets look for a new target every few ticks instead of every tick (acquisition may lag up to ~0.1s); dust and particles off screen are no longer processed
- Cinematic encounters and world checks run on intervals instead of every tick (may lag up to 0.5s)
- Lighter interface per frame and type/texture caches on hot paths
- Seth's Dragon ray color fixed: the beam was washed out to white with rainbow fringes and more than double the PC width; it now draws with the ray's own flame texture tinted by Seth's flame color, at the original PC scale. The same fix covers the Lunarflare pillar, the Hummer trail and the Skull transformation
- Trail colors fixed on the Gravekeeper moth, Void Bolt, Paraffin Flaming Bolt, Constellation Bolt and Baseball: they now draw with their own texture instead of whatever trail was drawn before them. The Vinemonger chain and the Master Paraffin pet flame now use their frame crop instead of squeezing the whole frame sheet
- Heavy sword sprite no longer disappears when hitting an enemy, dummy or boss: the blade now stays visible through the impact freeze, like on PC

## 1.3.7 - 2026-12-24

- Photography posters now show their photo: in the inventory, hotbar and album icons, on the dropped item, and on the poster placed on the wall
- Photography poster name fixed: it no longer shows the raw localization key; each poster now shows "Poster: <NPC>" in your language (the same format was fixed in a few buff and projectile names, and three Seth projectile names that were missing were added)
- Big warning at the top of the mod description: bugs and anything else must be reported on the Bunny Loader Discord server, to Mantovani

## 1.3.6 - 2026-12-13

- New 'Vampire's Rage' touch button: it appears while the Scarlet Staff's vampire is summoned and unleashes her rage (the old Shift + double-tap down combo still works)
- Armor set abilities and The Hummer's execution attack now point to the 'Armor ability' button in their descriptions; the button also shows up while riding The Hummer with its upgrade
- Envelopes, crates and treasure bags now say to tap 'Use' in the inventory to open, instead of right click
- Fixed the Dungeon Envelope not opening: it shows the Open option again and opens when you have a Golden Key (without a key, nothing is consumed and no reward is given)
- Item descriptions now mention the secondary attack button instead of right click
- Fixed the Smart Stick's Quantum Rift sentry dealing no damage (its chain lightning was missing the friendly flag; the Sparky whip's chain lightning had the same issue and was fixed too)
- Fixed exception spam when drawing armor if an equipment slot value fell outside the valid range (reported with the JellySlimeplate; the same guard was added to the Crab Breastplate, Froglet pet and Phantom Hat drawing)
- Fixed heavy melee weapons letting you hover while falling with the stick held diagonally down (removed the fall brake during swings)
- Vulcan's armor reforge now uses the Armor Polisher interface: your equipped pieces show up and are selected by tapping, with the coin cost shown before reforging

## 1.3.5 - 2026-12-11

- Fixed a crash when hitting with the Monolith Tome after long sessions (a stale cached item could make the shield cooldown lookup null); rechecked the Zweihander, Chikage, Big Gaboonga and Eccentric Scissors cooldowns, which already use a live/fresh item

## 1.3.4 - 2026-12-10

- Fixed Astral Chaos not firing (the charge never spawned because the use animation was too short for the shot to trigger)

## 1.3.3 - 2026-12-10

- Fixed the Stranded Ship and Basalt locked chests: the 3 Frostbite chests on the ship now open without a key, each with a different main item (FrostyGlove, Starburst Staff, Klobbe), and the 7 locked chests open with a key — exactly 1 Champion chest (Memento Vivere, Epic Seth Lore, Seth Wings, Basalt Old Music Box) and 6 Tectonic chests with different weapons and accessories. Loot stays correct after reloading the world
- The Stranded Ship now spawns buried inside the underground ice biome, with snow and ice around it
- Mana Overflow golden stars now display correctly, sized to match the blue stars
- Ability icons (Solstice flame, Ethereal Bond bar and minion gimmicks) now stay anchored to the player at any zoom
- Fixed the Relay Mirror, Unity and Space Cell Phone teleport
- Fixed the Potion Cauldron UI opening by itself while fighting near it — it now only opens when you tap it
- Fixed item cooldowns getting stuck
- Fixed the Breathtaker mini-boss not spawning (the match now drops correctly)
- Several fixes to match the PC version of the mod
- Fixed Astral Chaos not firing (only the book-raising animation played)
- Fixed Celestial Globe not hiding the werewolf/merfolk transformation when hidden
- Fixed Photography unlock notifications showing raw keys instead of text

## 1.3.2 - 2026-12-07

- Fixed the stack overflow crash when equipping Brightstone Chunk or Alluring Skull at night and spawning a minion or sentry
- Rebuilt the Armor Polisher UI in the native Terraria style — it now works with all vanilla and mod armor, shows each piece's prefix and effect, and only consumes a kit when polishing
- Fixed talking to the Spirit after defeating her boss
- Fixed Lazurite ore, bar and brick (and other placeable items) not stacking
- Small performance cleanups

## 1.3.0 - 2026-12-05 - 1.3: various fixes and general improvements

- Armor fixes (medium and low from the audit) and missing gores fixed.
- Voodoo Heart fixed: the first-hit effect no longer stays stuck on screen, and the invisible strike projectiles no longer linger and tank the FPS — double damage still works.
- Recipe groups fixed (Stargazer Robe and Trapper's Hook recipes work again).
- Armor Polisher UI in English for international players.
- Long single-line tooltips now broken into lines.
- Various fixes and general improvements across the port.
