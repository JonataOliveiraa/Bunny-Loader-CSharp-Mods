# Changelog

## 1.3.1

- The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## 1.3.0

- Ported from JavaScript to C# (Bunny Loader 0.4.0+).
- Music now plays through the game's music (loops, follows the music volume); OGG/MP3/WAV only.
- World sounds use a new save format; worlds saved by the JavaScript version lose their shared sounds (re-share them).

## 1.2.0

- Music: sounds over 10 s loop as music (one at a time).
- Multiplayer limit: shared sounds up to 10 s and 2 MB; single player has no length limit.

## 1.1.0

- Volume up to 200%.
- Multiplayer: share sounds into the world, everyone can play them for everyone.

## 1.0.0

- First version (also reads sounds bundled in Assets/Sounds): draggable button, import from folder, sound board, stop, clear and volume.
