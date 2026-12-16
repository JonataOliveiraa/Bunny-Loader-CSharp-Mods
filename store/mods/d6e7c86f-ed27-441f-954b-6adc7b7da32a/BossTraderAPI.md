# Quality of Life Mod — Developer Guide

The Boss Trader API allows other mods to register their bosses and summon items with the Boss Trader NPC.

Integrations are optional. Your mod does not require Quality of Life to function.

## Requirements
- Bunny Loader 0.5.15 or compatible.
- Quality of Life installed.
- Cross-mod Call support.

## Registering a Boss
```
qol.Call(
    "BossTrader.RegisterBoss",
    "yourmod:yourboss",
    (Func<bool>)(() => YourWorld.downedYourBoss)
);
```
Parameters:
- ``BossTrader.RegisterBoss`` = Registration command.
- ``yourmod:yourboss`` = Unique boss identifier.
- ``YourWorld.downedYourBoss`` = Boss defeat flag.

## Registering a Summon
````
qol.Call(
    "BossTrader.RegisterSummon",
    ModContent.ItemType<YourSummon>(),
    500000,
    true,
    "yourmod:yourboss"
);
````
Parameters:
- ItemType = Summon item ID.
- Price = Shop price in copper coins.
- Hardmode = true or false.
- BossKey = Required registered boss key.

## Hardmode-Only Summon
```
qol.Call(
    "BossTrader.RegisterSummon",
    ModContent.ItemType<YourSummon>(),
    500000,
    true
);
```
## Custom Unlock Condition
```
qol.Call(
    "BossTrader.RegisterSummon",
    ModContent.ItemType<YourSummon>(),
    500000,
    false,
    null,
    (Func<bool>)(() => YourWorld.specialCondition)
);
```
## Return Values
- true = Registration accepted.
- false = Invalid data or duplicate registration.

## Important Notes
- Boss keys should be unique.
- Register bosses before summons that depend on them.
- The summon item must exist when registered.
- The defeat callback must return the actual boss defeat status.
- QoL does not need to be installed for your mod to function.

## API Commands
- BossTrader.RegisterBoss
- BossTrader.RegisterSummon

## main.cs
```
using System;
using Terraria.ModLoader;

namespace ExampleMod
{
    public class ExampleMod : Mod
    {
        public override void PostSetupContent()
        {
            // Check whether Quality of Life is installed.
            if (!ModLoader.TryGetMod("quality_of_life", out Mod qol))
                return;

            string bossKey = "examplemod:exampleboss";

            // Register the boss.
            qol.Call(
                "BossTrader.RegisterBoss",
                bossKey,
                (Func<bool>)(() => ExampleWorld.downedExampleBoss)
            );

            // Register the boss summon.
            qol.Call(
                "BossTrader.RegisterSummon",
                ModContent.ItemType<ExampleSummon>(),
                500000,
                true,
                bossKey
            );
        }
    }
}
```