## Changelog

Format: versions from newest to oldest. Dates use the YYYY-MM-DD format.

0.15.5 — 2026-12-27

- Descriptions, guide, FAQ and item tooltips corrected to the real numbers: sword +23% per completed adaptation (up to +150%), light cuts from 6 adaptations (up to 8), 500 HP healed on completion, Evolution up to +275% damage and +155 defense.
- Touch buttons named as they work on the phone in every language; no keyboard keys in player text.
- Lighter and smoother: two duplicated sound files removed (same sound, kept once), wave target search staggered between waves, wave trail drawing limited to its real trail, dead dedicated-server guards removed.
- Published by Mantovani with the author's permission; Umgallego remains the author.

0.15.4 — 2026-12-27

- Optimization: the wave no longer scans every NPC each tick; it searches every 6 ticks and just revalidates its stored target in between. Fewer trail particles per wave, and the sword reads the player data once per damage calculation.


0.15.3 — 2026-12-24

- New sprites for the Sword of Extermination and its wave.
- Wave rework: it grows as it leaves, steers slightly toward the nearest enemy (about 16 tiles), slows down over a target to hit several times (up to 5 hits, every 10 ticks per enemy) and fades out at the end. Each later hit by the same wave deals 12% less damage (max -48%), so total power stays controlled.
- Visuals: blue energy trail, glow and sparkles on the wave, hit burst, and a blue trail on the blade while swinging.
- Guide and FAQ fixed: the waves start at 4 completed adaptations.


0.15.2 — 2026-12-23

- Balancing: combined damage bonuses from Evolution and Reinforcement are capped at ×4.5. At high Evolution levels, Reinforcement still provides at least +15% damage (nothing changes during the early and mid-game). The combined defense from all mod bonuses (Adaptive Guard, Reinforcement, Evolution, and Mastery) is capped at +170.
- Compatibility with other mods: invalid or unknown resistance values are ignored and never grant immunity. Damage and offensive bonus hooks catch unexpected errors, log them once, and allow the hit to proceed without modification.
- Performance: the target key is calculated once per hit instead of twice; periodic reconciliation iterates through adaptations once instead of three times; the HUD panel caches visible lines per tick instead of recalculating them multiple times per frame; the per-enemy cooldown table now has a limit.
- Interface: a thin bar below the panel title displays progress toward the next Mastery level.
- Saving: a corrupted Mastery record no longer prevents the character from loading (the record is ignored and Mastery resets to 0).


0.15.1 — 2026-12-21

Combat Mastery

Adaptation remains the core system; Mastery adds small, capped bonuses.

- Combat Mastery (levels 0 to 10), independent of each adaptation's progress. It increases through different threats dealing significant damage (+2 the first time), fights you participate in (+1), long fights (+3), adaptations completed during combat (+4), and using Reinforcement or Reversal during combat (+1). Hits dealing less than 6 damage or 3% of maximum health never count. Each threat grants fight points a maximum of 4 times, and fight points have a 30-second cooldown: taking damage from a harmless source does not increase Mastery.
- Defense: against a threat currently being learned (not yet fully adapted), up to 6% reduced damage (proportional to progress), up to +3% against repeated attack sequences, up to 20% reduced knockback, and up to +20% resistance to learned debuffs (total resistance capped at 90%). Additional damage reduction costs 1.5 energy per hit and does not work without energy. Starting at level 3, gain +1 defense every 3 levels (maximum +3) during combat, provided at least one adaptation is complete.
- Attack: up to +5% damage (proportional to progress) against a studied threat that has attacked you within the last 1.5 seconds, added to the existing offensive bonus. No bonus against unstudied threats.
- Energy: energy costs are up to 5% cheaper; total cost reduction (Evolution + Mastery) never exceeds 35%.
- Reversal Energy review: passive healing from Evolution no longer stacks with Reversal healing while it is active, and life stolen by attacks is capped at 2% of maximum health per second.
- Sword of Extermination: up to +10% damage from Mastery, separate from the growth cap (+150%), and only when at least one adaptation is complete.
- HUD: the panel title displays the level ("Mst. N"); leveling up triggers a notification; "/mahoraga status" displays the level, points, known threats, and fights.
- New Combat Mastery option (enable/disable), available in all five languages.

0.12.0 — 2026-12-20

Added

- Continuous Reversal Energy: activate it to heal a percentage of maximum health per second while consuming energy. Movement speed is reduced by 15%, attacks steal 4% of their damage as health, and it automatically turns off when health is full or energy runs out. It has a short cooldown and a recovery period afterward.
- Energy Mastery: completed adaptations reduce energy costs by up to 30%, increase regeneration by up to +100%, and increase Reversal healing by up to 6% of maximum health per second. With 8 adaptations, Reinforcement retains 25% of regeneration; with 10, Reversal removes one debuff every 2 seconds.
- Clickable energy buttons (Reinforcement and Reversal) in the HUD panel, with ready, active, and cooldown states.
- New options: Maximum Energy (%), Energy Regeneration (%), and Energy Buttons, translated into all five languages.
- Energy regeneration now scales with maximum energy, and each successful hit restores a small amount of energy.

Fixed

- HUD position is now saved per character (previously, it reset to the default position every time the game was opened). Changing X/Y in the settings restores the position.
- Removing the Wheel or dying now disables Reinforcement and Reversal Energy.

Documentation

- New license, updated Guide and FAQ (Explosion category, single HUD panel, maximum energy of 500, health restored upon completion).

Special Thanks!

- Special thanks to the Chefão-71 channel for posting a video about the mod!

0.11.0 — 2026-12-18

Added

- Explosion adaptation: hostile explosive projectiles (bombs, grenades, rockets, and similar projectiles) share an Explosion category. Once completed, you become immune; while learning, damage is gradually reduced.
- Passive Evolution regeneration: slow healing over time that increases with completed adaptations (with a low cap to remain useful without breaking the game).
- Explosion icon and translations in all five languages.

Changed

- Banner recreated in JPEG format at a standard size so it appears on the mod page.
- "/mahoraga reset" usage text updated (removes Impact, adds Explosion).

Acknowledgments

- Special thanks to Mantovani for reworking the mod's sprites!

0.10.0 — 2026-12-17

Added

- Guide and FAQ inside the mod.
- HUD panels that can be dragged with your finger, positioned above the inventory.

Changed

- Upon completing an adaptation, the source no longer deals any damage (previously, it dealt 1 damage), and fully restores 520 health.
- Adapting to drowning grants unlimited gills.
- Sword of Extermination: base damage 21, with 20% growth per completed adaptation (maximum +400%).
- Evolution: up to +262% damage and +137 defense. Reversal Energy is stronger (heals up to 355).
- The completed adaptations HUD displays "Complete · Immune".
- Sprites redesigned to match the game's style, tooltips split into short lines in all five languages, and the tilted Wheel spins above the player's head.
- Descriptions rewritten in all five languages, with the mod's color theme.

Removed

- Direct Impact and Suffocation categories (Suffocation temporarily removed for review).
- Internal test item and code.

0.9.0 — 2026-12-15

Added

- Adaptation upon defeating enemies: killing enemies also teaches the Wheel, with enemy families sharing the same adaptation (bosses remain individual).
- New categories: Curse, Bleeding, Corrosion, and Knockback.
- More debuffs from the base game added to existing categories (including Stinky as Poison).
- Repeated exposure acceleration and offensive bonus against already learned targets.
- FAQ page.

0.8.0 — 2026-12-13

Added

- Sword of Extermination: grows with completed adaptations and unlocks light slashes starting at 3 completed adaptations.
- Recipe: Wheel of Adaptation + Hellstone Bars + Gold Bars, crafted at a Mythril Anvil.

0.7.0 — 2026-12-13

Added

- Cursed Energy: charges when taking damage; consumed by Body Reinforcement (Z) and Reversal Energy (X).
- Touch buttons and interface feedback.

0.6.0 — 2026-12-12

Added

- Wheel sound effects (click, bell, rising tone, pulse) and more dynamic animation (scale pulse, particles, glow).
- Visual option to enable/disable Wheel sounds.

0.5.0 — 2026-12-12

Added

- Adaptation by projectile type.
- Environmental events: falling, lava, and drowning, each with its own progress.
- Evolution: permanent increases to damage and defense for each completed adaptation.
- Minor healing upon completing an adaptation.

0.4.0 — 2026-12-11

Added

- Progressive adaptation (0% to 100% resistance while learning).
- Individual adaptation for each enemy.
- Maximum damage reduction setting against a specific enemy.
- Combat messages ("Adapting X%", "Resisted").

Changed

- Completed adaptation against an enemy: damage fixed at 1 (later replaced by total immunity).

0.3.0 — 2026-12-10

Added

- Adaptation system with six categories: fire, poison, ice, shock, control, and direct impact.
- Compact HUD and completed adaptation icons.
- "/mahoraga status" and "/mahoraga reset" commands.
- Gameplay and visual settings.

0.2.0 — 2026-12-09

Added

- Wheel of Adaptation (accessory) that learns from fire.

0.1.0 — 2026-12-08

Added

- Base project: manifest, main class, and logging system.