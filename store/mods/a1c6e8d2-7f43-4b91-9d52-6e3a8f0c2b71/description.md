# Weapon Level

## About the mod

Weapon Level adds individual progression to weapons. Every weapon earns experience by helping defeat hostile NPCs and gains levels that improve its combat attributes.

Progress is tracked separately for each weapon ID in each world. This means the same weapon can have a different level and amount of experience in another world. Your weapons' progress is saved with the world.

Summon and sentry weapons can also progress as support equipment: when a player involved in defeating an NPC has summon or sentry weapons in their inventory, those weapons receive the kill's experience as well. The amount gained appears as cyan combat text.

## Attributes gained per level

Bonuses begin after Level 1. Each level gained adds:

- **+1 flat damage**
- **+1% total damage**
- **+1% critical strike chance**
- **+0.1 weapon scale**, up to a maximum bonus of **+1.0**
- **+1% use speed**, up to a maximum multiplier of **2x** the weapon's original use speed

The flat damage and total-damage bonuses are applied together. The weapon tooltip displays the resulting damage and shows the added amount in cyan. Critical chance and use speed also show their cyan bonus. Scale is applied to the weapon but is not displayed in the tooltip.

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
