<p style="font-size:60px;font-weight:bold;line-height:1.1">TURN OFF FRAME SKIP!!!</p>

# TURN OFF FRAME SKIP!!!

If the water or the screen looks jittery, open the regular game Settings and turn **Frame Skip** off.

# BunnyShine: Visual Shaders

**BunnyShine** is a visual enhancement mod for Terraria on Bunny Loader. It combines lighting, colour, atmosphere, water and weather effects into a configurable screen-effects pipeline, with options intended to let players balance visual quality and performance.

## Current features

### Lighting and image treatment
- **Bloom:** soft glow around bright lights and the sun.
- **Light bleed:** light softly spilling onto nearby surfaces.
- **Edge darkening:** subtle shading around crevices and tile edges.
- **Sun and moon rays:** atmospheric shafts of light during the day and at night.
- **Colour grading:** adjustable contrast, saturation, cool shadows and warm highlights.
- **Biome colour grading:** environment-dependent colour tints.
- **Vignette:** gentle darkening around the screen edges.
- **Horizon mist:** cool atmospheric haze near the horizon.

### Environment and biome effects
- **Cave effects:** coloured shafts, haze and shine in special areas such as Shimmer and glowing mushroom caves.
- **Independent biome brightness sliders:** separately adjust Shimmer caustics and glowing mushroom highlights.
- **Ambient particles:** biome-related particles such as snow glitter, mushroom spores, Shimmer sparkles and Underworld embers.
- **Heat haze:** rising-air distortion in hot areas such as deserts and the Underworld.

### Water and movement
- **Water reflections:** reflections on flat water and Shimmer.
- **Swimming ripples:** expanding rings around the player while swimming.
- **Underwater visuals:** a blue-green tint, distortion and moving light patterns while submerged.
- **Motion blur:** configurable blur when the camera moves quickly.

### Weather and rain
- **Rain streaks:** layered animated rain on the screen.
- **Wet-glass distortion:** refraction that bends the scene behind the rain.
- **Lens droplets:** animated water beads, including sliding droplets and trails.
- **Rain atmosphere:** cool, overcast colour and haze.
- **Six storm levels:** Drizzle, Light Rain, Steady Rain, Heavy Rain, Downpour and Extreme Downpour.
- **Rain controls:** separate controls for overall rain intensity, distortion, fog, visibility radius and fog strength.
- **Lightning flashes:** brief bluish flashes during heavy rain.

The rain and lens-droplet shader passes are based on the creator's LumiWorld v1.41.21 implementation and integrated into BunnyShine.

### Cinematic and camera
- **Filmic tone mapping:** bright areas roll off softly into white instead of clipping.
- **Eye adaptation:** the picture over-exposes briefly when you step into light and settles back.
- **Boss moments:** a darker, more contrasty look during boss fights, with a flash when a boss appears or is gone. Works with modded bosses.
- **Rain establishing shot:** stand still in the rain and a short TV-style shot plays once, with cinema bars, a hidden interface, a camera glide, rack focus and faint puddle reflections. Any movement ends it.
- **Light bounce and deeper contact shadows:** coloured light tints nearby dark surfaces, and crevices get darker.
- **Look presets:** soft, vivid and cinematic, on top of low, normal, high, max and off.
- **Experimental radiance cascades:** light spreads into dark surfaces and caves and dark walls block it. Off by default, heavy, and the effect is subtle.

### Player feedback
- **Health pulse:** a red screen-edge pulse when health is low and a brief flash when the player is hit.

## Configuration and performance

The mod configuration provides switches and sliders (sliders are whole numbers, 100 is the normal amount) for its visual effects. It also includes quality and automatic performance options that can reduce effects when the frame rate falls below the configured target, then restore them after performance stabilizes.

Available chat commands include:
- `/shine preset low`
- `/shine preset normal`
- `/shine preset high`
- `/shine preset max`
- `/shine preset off`
- `/shine status`
- `/shine rain test`
- `/shine list`

The `/shine max` preset is intended for screenshots and may be demanding on lower-end devices. Individual settings can be adjusted in the mod configuration.

## Requirements and notes

- Requires Bunny Loader with screen effects enabled.
- If **Screen Effects** is disabled in Bunny Loader settings, BunnyShine cannot display its visual effects.
- Performance depends on device capability, game scene and selected quality/settings.
- Some effects are situational and only appear in the relevant biome, weather, water or movement conditions.

## Credits

- **Callytails** — Creator of BunnyShine.
- **LumiWorld** — Callytails' own project and source for the rain and lens-droplet shader implementation used in BunnyShine.
- **GPU Gems 3, Chapter 13** — reference for the sun-ray/light-shaft technique.

## Related mod pages

- Lights and Shadows: https://steamcommunity.com/sharedfiles/filedetails/?id=2670628346
- Fancy Lighting: https://steamcommunity.com/sharedfiles/filedetails/?id=2822950837
- Rain Overhaul: https://steamcommunity.com/sharedfiles/filedetails/?id=2981525206

## Credits

Built with AI assistance (Claude), reviewed and tested by Callytails.
