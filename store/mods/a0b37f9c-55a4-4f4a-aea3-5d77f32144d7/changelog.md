# Changelog

## v1.0.1

### Changed
- The package now carries the compiled mod instead of its C# sources, so Bunny Loader loads it without compiling it on the device first.

## v1.0.0

### Added
- Standalone C# port for Bunny Loader.
- Preloads and retries the scare sound so the first jumpscare can play it.
- Counts held movement and action controls as player input.
- Keeps successful AFK rolls queued until the player provides input.
- Supports jumpscare volume from 0.5x to 5x.
