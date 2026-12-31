## Changelog

## 1.4.0
# New
- Added visual optimization options (DisableDust, DisableGore, SimpleSky, HideRain, HideStars)
- Added LightBrightnessPercent slider (-50% to +50%) to adjust projectile and local lighting brightness
- Included current brightness value in diagnostic logs

# Fixes
- Fixed HideStars handling for Main.star structs and added safe guard against uninitialized star arrays
- Preserved user brightness adjustments alongside projectile dimming and FX reduction