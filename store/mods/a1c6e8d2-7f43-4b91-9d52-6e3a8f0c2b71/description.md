# Weapon Level

## About the mod

Weapon Level adds individual progression to weapons. Every weapon earns experience by helping defeat hostile NPCs and gains levels that improve its combat attributes.

Progress is tracked separately for each weapon ID in each world. This means the same weapon can have a different level and amount of experience in another world. Your weapons' progress is saved with your character.

In multiplayer, every player has their own levels, experience, and gems. Each player who damages an enemy earns experience for the weapon they are holding. Everyone must use the same version of the mod.

Summon and sentry weapons can also progress as support equipment: when a player involved in defeating an NPC has summon or sentry weapons in their inventory, those weapons receive the kill's experience as well. The amount gained appears as cyan combat text.

## Attributes gained per level

Bonuses begin after Level 1. Every weapon gains the following:

- **+1 flat damage** per level gained
- **+1% total damage** per level gained
- **+1% critical strike chance** every **2 levels**
- **+1% use speed** per level gained, up to a maximum multiplier of **2x** the weapon's original use speed
- **+0.02 weapon scale** per level gained, up to a maximum bonus of **+1.0** (melee weapons only)
- **-1% mana cost** per level, up to a maximum reduction of **-75%** (weapons that use mana)
- **+1 bonus projectile** every **10 levels** (weapons that fire projectiles)

### Bonus projectiles

Every 10 levels, a weapon that fires projectiles shoots one extra projectile each time it is used. Each bonus projectile:

- deals **10% of the weapon's damage** (minimum 1)
- spawns with a slight random position offset
- hits each enemy only once

Bonus projectiles do not apply to weapons without projectiles, nor to summon, sentry, channeled or buff-summoning weapons. The tooltip shows the bonus projectile line only on weapons that can fire them.

### Tooltip

The weapon tooltip shows the level and EXP, the resulting damage, critical chance, mana cost and use speed, with the amount gained in cyan. Scale is applied to melee weapons but is not displayed in the tooltip.

## Experience

### Experience required for the next level

The required experience is calculated from the weapon's current level:

`EXP = 100 + (25 * level * level)`

For example:
- Level 1 → 125 EXP
- Level 2 → 200 EXP
- Level 3 → 325 EXP
- Level 4 → 500 EXP
- Level 5 → 725 EXP
- Level 6 → 1,000 EXP

Any excess experience carries over when the weapon levels up.

### Experience gained from defeating an NPC

Experience is awarded only when a hostile NPC is killed. The base reward is:

`Base EXP = (25% of NPC max life) + (50% of NPC damage) + (100% of NPC defense)`

Each NPC kill applies one random variation between **-5% and +5%** to the base reward:

`Final EXP = Base EXP * random multiplier (0.95 to 1.05)`

The same final reward is granted to each weapon credited with damaging that NPC. Eligible summon and sentry weapons in the involved player's inventory also receive the reward as support weapons.

## Experience potions

The Merchant sells a **5% Weapon EXP Potion**, available normally, and a **10% Greater Weapon EXP Potion**, available only in Hardmode. Each potion increases weapon experience gained for **4 minutes**. If both buffs are active, only the stronger 10% bonus applies; the bonuses do not stack.
