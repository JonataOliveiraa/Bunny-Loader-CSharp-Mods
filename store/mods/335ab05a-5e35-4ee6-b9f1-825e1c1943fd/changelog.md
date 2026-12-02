# Changelog

## 1.13.6

- The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## 1.0.0

- First release: Flandre Scarlet boss, Scarlet Bat Charm, Scarlet Bat projectile.

## 1.0.1

- Fixed compile error (missing using for Color in FlandreBat).
- Boss health is now 5555555.

## 1.1.0

- Removed the bat attack.
- New AI: hovers 35 blocks above the player, wanders 5-10 blocks, rises 10-15 blocks to fire 3 volleys of 3 bullet rings.
- New projectile: Cyan Bullet.

## 1.2.0

- Music: EoSD Flandre theme when she appears; Extra Stage theme below 30% health.
- Bullet volleys play the ATTACK2 sound.

## 1.2.1

- Flandre hovers 25 blocks above the player.
- Bullets: fewer per ring so each one is separate, spawned further out, faster (11/13) and longer lived.

## 1.3.0

- Flandre hovers 15 blocks above the player.
- While shooting she drifts freely left/right and downward.
- Red magic circle drawn behind her.

## 1.3.1

- Smaller magic circle.
- Before shooting she flies far away from the player (14-24 blocks to the side), waits 1 second, then fires.

## 1.4.0

- Flandre flies 20 blocks away from the player and stops 2 seconds before shooting.
- After the rings she flies 25 blocks above the player, stands still and sprays big red orbs in a rotating plus shape.
- New projectile: Red Orb.

## 1.4.1

- Red orbs fly slower.

## 1.4.2

- Cyan bullets fly slower.

## 1.4.3

- Fixed compile error in FlandreOrb (missing using for Color).
- Author changed to MaryWortley.

## 1.5.0

- New attack: 5 seconds after the spin, Flandre dashes 3 times (red afterimages, ATTACK5 sound). Each dash leaves a row of yellow bullets that bloom into pillars (Twinkle sound).

## 1.5.1

- 0.7 seconds between dashes.
- The bullet row blooms into long lines of yellow bullets, with no fade effect.

## 1.5.2

- Every dash is 100 blocks long.
- When the bullet row blooms, the old yellow bullets vanish immediately.

## 1.5.3

- Yellow pillar lines stretch 50 blocks up and 50 blocks down; the bullet row is a bit sparser (every 10 blocks).

## 1.5.4

- Fixed compile error in FlandreTrailBullet (PreDraw override removed).

## 1.5.5

- Boss health is now 3495495.
- Spellcard sound and portrait are now used only when Flandre splits.

## 1.5.6

- New: at 80% health or less Flandre stops for 2 seconds (Spellcard.wav + portrait), then summons 3 clones. Clones cannot be damaged, circle the player for 10 seconds firing bullet rings, and disappear. She summons new clones whenever none are alive.
- The Spellcard sound and portrait no longer play at the 2-second wait before the bullet rings.

## 1.5.7

- Fixed compile error in FlandreClone (missing using).
- Clones use Flandre's own sprite, no red tint.
- The spellcard portrait is 70% opaque.
- New spellcard background: replaces the sky / biome backgrounds from the start of the split until the clones are gone, then the normal background comes back.

## 1.5.8

- Fixed compile error: the spellcard background now uses ModSky (CustomSky is sealed in this tModLoader version).

## 1.5.9

- Spellcard background no longer uses sky classes (not available in this tModLoader build): an invisible helper NPC (FlandreBackdrop) draws it behind the world.

## 1.6.0

- Clones have their own AI: every 2.5 seconds each one flies to a random spot around the player and uses a random attack (bullet ring, aimed fan, spinning cross of orbs). They no longer circle the player.
- The split is used only once per fight, between 80% and 65% health. The clones stay until Flandre is at 65% health, then fade away, and she can't split any more.
- The red spellcard background is drawn behind the tiles, so it no longer covers Flandre.

## 1.6.1

- Crash fix attempt for the spellcard: mono 16-bit Spellcard.wav (like the other sounds), smaller portrait/background textures, and the cosmetic parts (portrait, background, sound, background fade) can no longer throw.

## 1.6.2

- Fixed compile error in FlandreBackdrop (Texture2D.IsDisposed does not exist in this build).

## 1.6.3

- Clones: no UnifiedRandom (own small hash instead); clone AI and clone spawning can no longer crash the game: the first error is shown in the chat in red.

## 1.6.4

- Spellcard.wav re-encoded (mono 16-bit, clean header, normalised) and played at the player's position; sound errors are shown in the chat.
- Clones stay 30-35 blocks away from the player (upper half circle).
- Clone bullets are slower than Flandre's own (rings 3.5, fan 4.5, orbs 3.5).

## 1.6.5

- Second spellcard (once, at 65% health): sound + portrait + red background, then 4 waves of coloured orbs burst out of both sides of Flandre like wings; after 1.5 seconds they fall slowly. New projectile FlandreWingOrb (5 colours).

## 1.6.6

- Fixed compile error in FlandreWingOrb (no custom PreDraw: the 5 colours are frames of one sheet).

## 1.6.7

- Second spellcard reworked ("Starbow Break" style): rainbow wings = 5 concentric rings of orbs (40 per ring, every ring turned half a step) bursting out all around Flandre, so no angle is left uncovered; they fall slowly after 1.5 seconds.
- The spellcard now lasts until Flandre is at 50% health: after the wings she keeps laying rows of orbs (random order, from the left or from the right, with a gap near the player) that fall down.

## 1.6.8

- Second spellcard wings are now two sets of concentric ARCS (left wing and right wing, 5 colours each) instead of full rings; there is a gap straight above and below Flandre.
- After the wings, the following attacks are rows of orbs laid from the left or from the right that then fall down.
- The spellcard now lasts until Flandre is at 40% health (was 50%).

## 1.6.9

- Wings are now long curves (5 colours per wing) that sweep out from Flandre's head to the left and right and bend downwards, plus a small arc of orbs above her head.
- Rows of orbs now stay still for 2 seconds and then all fall together.

## 1.7.0

- New bullet spawn effect (done with scale/alpha in AI, no PreDraw override): every bullet (cyan bullets, red orbs, rainbow orbs, yellow dash bullets) first appears big and blurry and quickly shrinks to its normal size while becoming solid.

## 1.7.1

- Fixed compile error CS0115 (PreDraw(ref Color) does not exist in this tModLoader): the spawn effect now only uses Projectile.scale and Projectile.alpha.

## 1.8.0

- Music: the Neizvesten remix plays when Flandre is below 50% health (the Extra Stage theme still takes over below 30%).
- New attack right after the second spellcard (once): Flandre flies far away (45 blocks to one side) and fires 4 lines of knives in an X shape that keeps turning; the turning speed and direction change all the time. It lasts 25 seconds.
- During it, volleys of slow orbs appear at random 60 blocks to the left and right of the player and fly 70 blocks.
- New projectiles: Red Knife and Slow Orb (sprites made from the images supplied).

## 1.8.1

- Fixed compile errors in FlandreKnife and FlandreSlowOrb (missing using for Color).
- During the knife attack Flandre now freezes completely (state 11) from the moment she arrives until the attack ends.

## 1.8.2

- The ATTACK4 sound plays every time the knives are fired.

## 1.8.3

- Knife attack: twice as many knives (every line is twice as dense) and the X turns about twice as fast.

## 1.9.0

- Spellcard mechanism reworked: a spellcard now starts the very moment her health reaches its threshold (80% = split, 65% = wings). Whatever she was doing (volleys, spin, dashes, rows, the split) is cancelled at once and all her bullets are cleared.
- Fixed the first spellcard having no sound: the Spellcard sound (and the other sounds) are now loaded in advance at the start of the fight.

## 1.9.1

- New background (BossBackground.png) shown the whole time Flandre is there; the spellcard background still appears on top of it during the spellcards.

## 1.10.0

- Final spellcard: at 20% health Flandre starts a permanent spellcard that lasts until she dies. Whatever she was doing is cancelled. She stands still and fires 8 dense spiral arms of small blue bullets that keep turning (the direction reverses every 8 seconds) with gaps between the arms, and at random moments a big orb (4 colours, only the black centre hurts) in a random direction or aimed roughly at the player.
- New projectiles: Blue Bullet, Big Orb.
- New boss background image.

## 1.11.0

- Final spellcard: the first attack (blue spiral + big orbs) now lasts only 10 seconds. Then every bullet disappears and Flandre waits 3 seconds.
- New second attack (until she dies): every ~1.7 seconds she fires red bullets in the shape of 3 arcs above her and 5 lines fanning out below her.
- At the same time 2 magic circles fly around at random, each shooting 2 slowly turning red lasers (they turn in opposite directions). A thin dotted line shows where a laser will be for about 1 second before it becomes dangerous.
- New projectiles: Red Bullet, Magic Circle, Red Laser (sprites made from the images supplied).

## 1.11.1

- Every bullet (cyan, red orbs, rainbow orbs, yellow pillar pieces, knives, slow orbs, blue bullets, big orbs, red bullets) now flies 300 blocks from where it appeared and then disappears. They no longer expire by time (the lasers are not bullets and are unchanged).

## 1.11.2

- Red laser: the supplied red laser image is now used as it is (cut into consecutive pieces along the beam) instead of a stretched cross-section, so the laser keeps the white-hot to red gradient and the pointed tip.

## 1.11.3

- Bullets now disappear after flying 150 blocks (was 300).
- Final spellcard, second attack: the red pattern is aimed, its middle line points at the player.
- Laser pieces now start exactly at the centre of their magic circle.
- Damage: every bullet deals 150, every laser deals 50.

## 1.11.4

- Scarlet Bat Charm: Flandre is now spawned directly 15 blocks above the player (instead of NPC.SpawnOnPlayer), with a chat message; if there is no free NPC slot a red message says so.
- Flandre can no longer despawn by timeout while her target is alive.

## 1.11.5

- Fixed compile error CS1061 in FlandreSummonItem (Player.GetSource_ItemUse does not exist in this tModLoader): the spawn now uses EntitySource_Misc.
- New mod icon (icon.png and icon_small.png) made from the supplied Flandre picture.

## 1.11.6

- Fixed compile error CS0246 (EntitySource_Misc does not exist): the charm uses NPC.SpawnOnPlayer again and then moves Flandre to her hovering spot, with a chat message (red error message if she could not be spawned).

## 1.11.7

- Red laser redone with the new supplied image (red-outlined lens, red near the magic circle and white at the far end).
- Damage of every bullet is now 30 (lasers still deal 50).

## 1.11.8

- Final spellcard, second attack: the magic circles and their lasers are gone. Instead two lasers pointing in opposite directions shine out of Flandre herself and slowly turn around her (the first one starts out aimed at the player).
- Second spellcard: the longer it lasts, the faster the rows of orbs appear (shorter pause between rows, rows laid faster, shorter hold) and the faster their orbs fall (higher starting speed, and they keep speeding up while falling).
- After the second spellcard (until the final spellcard): Flandre moves faster, her bullets fly slower (70%) but she attacks more often (shorter pauses, more volleys, faster orb spray and knife lines), and she can randomly use the knife spin attack again (15 seconds, not more often than every 30 seconds).

## 1.11.9

- Final spellcard, second attack: the lasers no longer turn. At random moments Flandre slashes with a laser instead: a thin line shows where the slash starts, then the laser sweeps across a wide arc very quickly, with a big red orb at its base like the hilt of a sword.
- While the laser sweeps, orbs of every colour (red, yellow, cyan, magenta, green) appear along it, hang for a moment and fall behind it like the trail of a slash.
- New sprites from the supplied pictures: FlandreSlashOrb.png (5 coloured orbs) and FlandreSlashHilt.png (big red orb).

## 1.11.10

- Laser slash: LASER2.wav now plays the moment the laser starts to slash (converted to 16-bit, added to the sound preload).

## 1.11.11

- Fixed compile error CS0115 in FlandreSlashBeam: PreDraw now uses this tModLoader's signature (SpriteBatch spriteBatch, Color lightColor) and spriteBatch.Draw.

## 1.11.12

- Fixed compile error CS0115 again: the big red orb at the base of the laser slash is now its own projectile (FlandreSlashHilt) drawn by the normal projectile drawing, so no PreDraw override is needed.

## 1.11.13

- Laser slash warning now lasts 3 seconds and plays Caution.wav (new file Assets/Sounds/Caution.wav) when the warning line appears.
- The orbs left behind by the slash now fall extremely slowly.

## 1.11.14

- The second spellcard (rainbow wings) now ends when Flandre reaches 50% health (it was 40%). The knife attack and the faster "after second spellcard" behaviour now start at 50% health too.

## 1.11.15

- Flandre's red bullet pattern in the final spellcard now fires 3 lines of bullets instead of 5 (the 3 arcs stay).
- Slash trail goes back to 6 orbs per row.

## 1.11.16

- Orbs left by the laser slash are smaller (scale 0.6 -> 0.4, smaller hitbox) and fall a little faster.
- Final spellcard, first attack (waiting + blue spiral): Flandre cannot take damage while it lasts, so it always runs to its end.

## 1.11.17

- Final spellcard, first attack (blue spiral) now lasts 30 seconds instead of 10 (Flandre stays invulnerable during it).

## 1.11.18

- All bullet hitboxes (orbs, bullets, knives, slash orbs) are 50% smaller. Lasers and the slash hilt are unchanged.
- Orbs left by the laser slash fall at 80% of their original speed (acceleration 0.144, max 8).

## 1.12.0

- NEW: LAST STAND at 5% health (new spellcard, state 13). Flandre cannot be hurt for one minute (a hit that would kill her earlier leaves her at 1 health and starts it).
  - After a 2-second wait (portrait + Spellcard.wav) she summons 3 clones that only SLASH with a laser (1-second warning). Their laser does not hurt, it only leaves the trail of orbs.
  - The real Flandre turns into a ball of light (new FlandreLastOrb.png) that follows the player with no distance, 40% slower, and sprays rings of blue bullets in every direction. It does no contact damage.
  - After one minute she dies: Defeated.wav plays, her portrait (DefeatedPortrait.png) slides in on the right of the screen and the red line "You are just lucky than me" is typed out.
- FlandreSlashBeam / FlandreSlashHilt: ai[1] now also carries an owner code (0 = Flandre, n > 0 = a slash clone), which makes the laser harmless and shortens the warning to 1 second.

## 1.12.1

- Fixed compile error CS0426 in FlandreSlashBeam (the FlandreMod namespace was confused with the FlandreMod class): now uses a using directive for FlandreMod.Content.NPCs.

## 1.12.2

- Last stand: the ball of light is now as small as a bullet and 20% slower than normal instead of 40% (a bit faster).
- Last stand bullets (new FlandreLastBullet) use the same image as the ball of light.
- Defeat portrait replaced with the new Flandre picture.

## 1.12.3

- Last stand: the light now moves at most 70% of the player's top running speed (no longer adds the player's own speed), so the player can always outrun it.

## 1.12.4

- Damage of all projectiles raised by 60%: every bullet now deals 48 (was 30), every laser deals 80 (was 50).

## 1.12.5

- Damage of all projectiles raised by another 50%: every bullet now deals 72 (was 48), every laser deals 120 (was 80).

## 1.12.6

- Last stand (5% health): new DART attack, starting 2 seconds after the clones appear and lasting until she dies.
  - A dart appears 40 blocks from the player at a random angle. A long, thin line flashing red and white shows where it will fly (aimed at the player); FlandreAttack.wav (ATTACK.wav) plays when the line appears.
  - After about 0.7 seconds the dart shoots along the line (FlandreAttack5.wav / ATTACK5.wav plays) and, as it flies, sheds animated fire bullets that spread out to the left and right of its direction.
  - The longer the last stand lasts, the faster the darts fly (12 -> 32 px per tick) and the more often they come (every 1.8 s -> every 0.4 s).
- New projectiles: Red Dart, Fire Bullet, Dart Warning (sprites made from the supplied images). New sound: FlandreAttack.wav.

## 1.13.0

- Last stand: removed the ball of light that followed the player and its sprayed rings. Flandre keeps her normal look and moves normally (she can hurt on contact again).
- Last stand, first 25 seconds: walls of red bullets (100 blocks long, with a gap) fly in from the left, right, above and below the player (50 blocks away); a 50x100 block rectangle of blue bullets (with a gap) appears around the player and shrinks instead of flying; big orbs (FlandreBigOrb sheet) are fired randomly.
- Last stand, after 25 seconds: thin big rings of small blue bullets appear at random spots 20 blocks from the player, faster and faster. Darts continue.
- Slash clones leave fewer orbs (3 per row instead of 6, every 4 ticks instead of 2).
- FlandreBlueBullet: ai[1] > 0 sets its lifetime in ticks.

## 1.13.1

- Last stand: fewer bullets (walls, squeeze rectangle, big orbs and blue rings are about half as dense / frequent).
- Last stand: the clones no longer slash. Instead two magic circles fly around Flandre and each one randomly fires a burst of red lasers (warning line, laser, fade).
- FlandreLaserBeam: lasers are now bursts (240 ticks) that start at a random angle; knockBack carries the circle's age.

## 1.13.2

- Last stand: the dart no longer sheds fire bullets. Instead 10 fire bullets appear in a circle around the player (14 blocks away) and chase them at 80% of the player's running speed until the boss dies.

## 1.13.3

- Magic circles of the last stand: the red lasers are replaced by 3 lines of small red bullets (the red bullet sprite) that spin fast (0.032 rad/tick) around each circle.
- Fire bullets of the last stand now form a ring that orbits the player at a constant 14-block distance instead of closing in on him.

## 1.13.4

- Last stand: the darts ramp up twice as fast (top speed / fastest rate after 12.5 s instead of 25 s).
- Last stand: the magic circles and their bullet lines are removed. 3 clones of Flandre fly around the player instead and, with every dart, each throws a coloured knife (new FlandreCloneKnife, 6 colours) at the player at the dart's speed and on the dart's beat.

## 1.13.5

- Fixed compile error (missing using for Color in FlandreKnifeClone and FlandreCloneKnife).
