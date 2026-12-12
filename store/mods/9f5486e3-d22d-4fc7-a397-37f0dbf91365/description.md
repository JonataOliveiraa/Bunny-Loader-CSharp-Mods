<p style="font-size:60px;font-weight:bold;line-height:1.1">TURN OFF FRAME SKIP!!!</p>

# TURN OFF FRAME SKIP!!!

If the water or the screen looks jittery, open the regular game Settings and turn **Frame Skip** off.

# LumiWorld: realistic lighting for Terraria Mobile

LumiWorld turns up the graphics with soft sun beams, warm bloom, rich colour grading and a different look for every biome. It runs on Bunny Loader and is built to work on phones, from weak ones to flagships. Almost everything can be tuned with a slider or switched off, so you can build the look you like and still keep the game smooth.

**Quick start:** open the mod settings and pick a Graphics level that matches your phone (see "Which level for my phone?"). Leave Auto Quality on. If the game ever feels heavy, read "Getting a smoother game" further down.

## Showcase
![Jungle at night with a lit pool and fireflies](showcase-jungle-night.jpg)

![Meteorite glowing beside a jungle pool](showcase-jungle-meteorite.jpg)

![Jungle by day with haze and sun beams](showcase-jungle-day.jpg)

![Daytime glass house with glowing torches](showcase-glass-house.jpg)

![Cavern with glowing light lines](showcase-cavern.jpg)

![Hallow edge at the dungeon wall](showcase-hallow-edge.jpg)

![Rain on the lens over a grassy surface](showcase-rain-light.jpg)

![Heavy rain with the screen bending](showcase-rain-heavy.jpg)

## What you get
- **Sun rays:** light shafts that break up between trees and hills, and warm up as the sun sinks.
- **Bloom and colour grade:** cool shadows, warm highlights, a horizon haze that follows the ground, and a soft vignette.
- **Biome looks:** each biome and cave type has its own colour, mist and glow.
- **Tile and ore glow:** hallowed, mushroom, corruption, crimson, jungle and hellstone tiles glow, and ores shine softly.
- **Water:** reflections, caustics on the lake floor, a bright surface, and deeper blue the lower you go. A Water Style slider picks Regular (clean), Current or Hyper (sparkle and stronger reflections).
- **Rain:** streaks bend the screen, with a clear zone around you and less effect when you are sheltered. Ordinary rain is medium; a storm is far heavier and faster.
- **Night:** stars, a bloom moon, fireflies and window light from lit houses.
- **Weather and life:** rain splashes on the ground (more in a storm), drips and splashes in caves, desert dust devils, and jungle fireflies and mist.
- **Events and fire:** Pumpkin Moon, Frost Moon, invasions and bosses each get their own mood, and torches give off thin smoke.
- **Motion blur:** a light streak when the camera moves fast, such as falling or flying.
- **Built for phones:** an automatic device check, automatic quality, and a benchmark that shows what costs the most.

## Graphics levels
Pick a level with the **Graphics** setting. Level 0 means "Custom": the mod uses your own sliders. Any level from 1 to 6 is a ready-made bundle that overrides the sliders it controls, so if a slider seems to do nothing, check that Graphics is set to 0.

| Level | Name | What it does |
|---|---|---|
| 0 | Custom | Uses every slider exactly as you set it. |
| 1 | Raw Potato | The lightest level. No extra screen passes: only a sky tint and the most basic look. For very weak phones. |
| 2 | Low | Sun and a light colour grade, weak bloom, simple water, fewer particles. No reflections, rain drops or waterfalls. |
| 3 | Medium | Adds the atmosphere pass (haze, fog, night sky), water reflections, rain drops, waterfalls, cave light shafts and tile glow. Medium bloom and motion blur. |
| 4 | High | Full bloom and grade, full-quality shaders, contact shadows, sharpening and the current glowing water. |
| 5 | Stadium Lights | Everything on High plus smoother lighting, the lens flare, stronger bloom and the Hyper water style. |
| 6 | Bunny Looking At The Sun | The strongest look: Stadium Lights with an even stronger bloom and lens flare for the sun. |

**Nahh Brah I'm Too Low** is a separate emergency switch. It strips everything except the sun and the water reflection, and overrides every other setting. It exists for the weakest phones.

Note: these levels are designed bundles, not measured frame rates. Your phone, your world and what is on screen all change the result. Use the Benchmark (below) to see what is costing you frames.

## Which level for my phone?
Your phone's graphics chip (GPU) matters more than its brand. Adreno is Qualcomm's GPU, found in Snapdragon phones. Mali is Arm's GPU design, used by MediaTek, Samsung Exynos and others. The mod shows your GPU name in its startup report.

| GPU | Found in | Suggested level |
|---|---|---|
| Adreno 660 and up | Snapdragon 8 series | High to Stadium Lights |
| Adreno 618 to 642 | Snapdragon 7 series and older flagships | Medium to High |
| Mali-G76 and up, Immortalis, Xclipse | Newer Dimensity, Exynos | Medium to High |
| Mali-G31 to G57, older Adreno | Entry and mid-range phones | Low or Nahh Brah |
| Mali-T series, PowerVR | Very old phones | Nahh Brah I'm Too Low |

These are suggestions, not measured frame rates. If your phone is not listed, start one level lower than you think you need and move up while watching the frame rate.

## Built for weak devices
- **Auto Device Check:** before a world loads, the mod reads your GPU name and CPU core count and guesses whether the device may lag. If so, it turns on Nahh Brah I'm Too Low for that session only, without changing your saved settings, and tells you in chat. You can turn this off in the settings.
- **Auto Quality:** the mod watches your frame rate. If it falls below the Target FPS, it lowers its heaviest effects in steps (lowest shader quality, then bloom, then the colour grade, then the sun pass) and brings them back when there is room. It also scales down the number of glow, water and particle effects gradually before it switches whole effects off, and it counts how far you have zoomed out, because zooming out shows many more tiles at once.
- **Target FPS:** the frame rate Auto Quality tries to hold. 30 is a good default for phones; raise it if your phone can hold more.

## Settings guide

The number sliders use whole numbers. On the ones that go up to 200 or 300, 100 is the normal strength, so you can go lower or higher from there. Sliders that stop at 100 are a plain percentage.
Every setting is listed below with what it does and how it affects smoothness. "Heavy", "medium" and "light" describe the relative cost on a phone, not exact numbers.

### General
- **Graphics (0 to 6):** the quality bundle described above. 0 uses your own sliders.
- **Auto Device Check:** see "Built for weak devices". Keep it on unless you know your phone is strong and it is wrongly flagging it.
- **Nahh Brah I'm Too Low:** the emergency low mode. The single biggest saving, but it removes almost all of the look.
- **Photo Mode:** puts everything at its best for a screenshot and turns motion blur off. Turn it off again to play; it is heavy.
- **Shadow Lift (0 to 100):** a faint light added so black ground and caves keep a hint of shape. Raise it if parts of the ground turn pure black; lower it for a darker, moodier cave.
- **Tile Glow and Tile Glow Amount:** hallowed, mushroom, corruption, crimson, ice, jungle, hellstone and gem tiles glow. Medium cost. The amount slider changes how bright the glow is; on a weak phone turn Tile Glow off or lower the amount.
- **Ore Glow:** ores shine in their own colour where they show in the open. Light cost.
- **Ultra Bloom:** a bigger, brighter glow for hallow, mushroom biomes and shimmer. Medium cost; it is not available on Raw Potato or Low.
- **Biome Fog and Biome Look:** how thick the biome fog is and how strong the biome bloom tint and colour grade are. Lower them for a more neutral look; light cost.
- **Biome Name:** shows the biome's name in chat when you enter it.
- **Low Health Glow:** a red glow at the screen edges when your life is low.
- **Zoom Alignment:** makes the glows, water, lamp light and weather effects follow the game's zoom, so they stay on the tiles when you zoom in or out and cover the whole screen when zoomed out. Keep it on. If anything looks to be in the wrong place when you zoom, turn it off and tell the author.
- **Sun Follows Zoom:** scales the sun light shafts with the game's zoom. The sun and moon glows fade out while you are zoomed in or out so they cannot drift away from the sun or moon. Turn this off only if the rays look misplaced when you zoom.
- **Rain Clear Zone (0 to 12):** how many blocks around you the rain warp and drops do not reach. Raise it if rain over your character is distracting.
- **Rain Style (Wavy or Straight):** Wavy bends the picture like water running down a window. Straight keeps the picture steady.
- **Auto Quality and Target FPS:** see above.
- **Debug and Benchmark:** tools for finding what costs frames; see "Finding what is slow".

### Sun
- **Sun Shader:** the sun glow and the light shafts. This is one of the heavier parts. Turn it off for a big saving if you do not need the rays.
- **Sun Shine (0 to 200, 100 is normal):** the strength of the lens flare when the sun is on screen on a clear day.
- **Sun Rays (0 to 200, 100 is normal):** how strong the light shafts are. Lowering this does not save frames by itself; turn Sun Shader off for the saving. Lower it if the shafts feel too strong.

### Water
- **Water Style (0 to 2):** 0 Regular is clean blue water with a soft reflection and no glow effects, and is the lightest. 1 Current is the full glowing water with light patterns on the lake floor. 2 Hyper adds twinkling sparkle on the ripples, deeper colour and stronger reflections, and costs the most. Graphics levels 1 to 6 set this for you; set Graphics to 0 to choose it yourself.
- **Water Reflection and Reflection Strength:** the mirror image on lakes. Medium cost. Lower the strength for a subtler mirror.
- **Water Glow And Glitter:** the glowing animated water, the light patterns and the sun glitter. This is one of the more expensive effects on big lakes. Turn it off for a clean, cheap lake.
- **Water Foam:** foam at the surface and shore. Light cost.
- **Waterfalls:** glowing water streams and spray. Light to medium cost.

### Rain
- **Rain Look:** the rain streaks that bend the screen. Heavier in storms. Turn it off if the rain slows the game down.
- **Rain Drops:** drops on the lens. Light to medium cost.
- **Lightning:** the flash and colour shift when lightning strikes.

### Look
- **Bloom (0 to 200, 100 is normal):** how strongly bright things glow. Bloom is a heavy full-screen effect. Setting it to 0 turns it off and is one of the best ways to gain frames.
- **Bloom Smoothness (0 to 100):** softens the edges of the bloom and calms the pulsing, which removes the fizzy shimmer on bright glows. Higher is calmer; 0 is the sharpest. If bright glows look fizzy, raise it. It costs almost nothing.
- **Grade, Grade Strength (0 to 100):** the colour grade: cool shadows, warm highlights, haze and vignette. The strength slider goes from plain game colours (0) to the full cinematic look (1). Light to medium cost.
- **Color Tint (0 to 100):** how much blue shadow and warm highlight the grade adds. 0 keeps the original colours.
- **Horizon Haze (0 to 100):** the pale wash along the ground line. 0 removes it.

### Atmosphere and detail
- **Atmosphere:** haze, fog, wet look, rainbow, stars, underwater effect, heat shimmer, vignette and grain. A full-screen pass, medium to heavy. Turn it off on weak phones.
- **Motion Blur (0 to 200, 100 is normal):** a light streak when the camera moves fast. Light cost. Set it to 0 if you dislike it or want a little extra speed. It turns itself off when you stand still.
- **Motion Blur On/Off:** a switch for the motion blur. It overrides every Graphics level. Photo Mode also turns the blur off.
- **Distance Haze (0 to 100):** a blue-green mist on far hills and mountains.
- **Biomes:** the per-biome fog colour, tint and particles.
- **Particles:** the small living details: fireflies, drips, splashes, dust devils, smoke. Light, but turn it off on a very weak phone.
- **Light Spill:** bounce light from the ground and coloured light around torches and lava.
- **Wet Ground:** a glossy sheen on wet ground and ice.
- **Lamp Bloom (0 to 200, 100 is normal):** the size and strength of the glow around torches, lanterns and gems.
- **Smooth Lighting and Smooth Strength:** softens the blocky tile lighting. This is heavier, so it starts off. Turn it on only on a strong phone.
- **Shader Quality (0 to 2):** how many screen samples the shaders take. 0 is the fastest, 2 the best. Lowering this is an easy way to gain frames with little visible change.
- **Contact Shadows:** a soft shadow under you and nearby creatures. Off by default and not used until High.

## Getting a smoother game
Work down this list until the game feels smooth. Each step costs a little more of the look.

1. **Keep Auto Quality on** and set Target FPS to the frame rate you want. It does most of the work for you.
2. **Pick the right Graphics level** for your GPU. Dropping one level is the quickest change.
3. **Lower Shader Quality** to 1 or 0. The picture changes very little.
4. **Switch Water Style to 0 (Regular)** or turn off Water Glow And Glitter. Big lakes cost the most.
5. **Lower or turn off Bloom.** Setting Bloom to 0 is one of the strongest single savings. If the glow looks fizzy instead, raise Bloom Smoothness first.
6. **Turn off Sun Shader** if you do not need the light shafts.
7. **Turn off Atmosphere** and Particles for a larger saving.
8. **Avoid zooming far out** in busy areas. Zooming out shows many more tiles at once, which makes the glow and water effects work harder. The mod scales its effects down for you, but fewer tiles on screen is always lighter.
9. **Last resort:** turn on Nahh Brah I'm Too Low.

### Tips for a cleaner look at the same speed
- Raise **Bloom Smoothness** rather than lowering Bloom if the glow looks harsh.
- Use **Water Style 0** for a calm lake, and Style 2 only for screenshots.
- Lower **Biome Fog** and **Distance Haze** if the picture feels milky.
- Lower **Grade Strength** if the colours feel too strong.

## Finding what is slow
- **Debug:** prints, every few seconds in chat, how many milliseconds each part of the mod uses on the processor, and your frame rate.
- **Benchmark:** stand still in a world for about 40 seconds. The mod switches each screen effect off in turn (sun rays, grade and bloom, atmosphere, water reflection, rain, lens drops) and prints the frame rate for each in chat. An effect that gains many frames when it is off is the one costing you the most. Turn Benchmark off afterwards.
- **Startup report:** when a world loads, the mod prints a short report in chat with the version, your GPU name and whether the shader backend is ready. Include this if you ask for help.

## Troubleshooting
- **A slider does nothing:** Graphics is set above 0, which overrides it. Set Graphics to 0 to use your own sliders.
- **Bright glows look fizzy or shimmer:** raise Bloom Smoothness, or lower Bloom.
- **The sun or moon glow disappears when I zoom:** that is on purpose. The glow fades while you are zoomed in or out, because it cannot be matched exactly to the game's own sun and moon at every zoom. It returns at the normal zoom.
- **Caves or the ground look pitch black:** raise Shadow Lift.
- **Glows or water look misplaced, or only cover part of the screen, when zoomed:** make sure Zoom Alignment is on. If it is already on, turn it off and see if that is better, then tell the author which zoom level you used.
- **The game lags only when zoomed out or near big lakes:** set Water Style to 0 or turn off Water Glow And Glitter.
- **The mod switched itself to the low mode:** that is Auto Device Check. Turn it off in the settings if your phone is strong.

## Credits
Made by kanevoid20 and Callytails.

**Built on**
- BunnyShine (same author): sun light shafts, bloom, colour grade and heat shimmer.
- The sun ray method comes from the public "Volumetric Light Scattering as a Post-Process" technique, GPU Gems 3, chapter 13.

**Inspired by** (ideas only, the code here is our own)
- supchyan, Rain Overhaul: bending the screen with rain.
- yiyang233, Lights And Shadows: shadows and lighting that react to the scene.
- RandomComputerUser, Fancy Lighting: smoother, more natural lighting.
- Lucille Karma, Realistic Sky: a more natural sky and night sky.

The soft light textures (Glow, Flare, Caustics) are drawn by code from simple shapes unless image files are placed in the Assets folder.
