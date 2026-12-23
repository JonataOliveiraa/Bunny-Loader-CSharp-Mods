# 1.0.2 - 2026-12-16

- Inset body joint anchors (head y=6, tail y=28 in 1x coordinates) to improve overlap around curved joints.
- Generate 2x nearest-neighbor textures at runtime; halve draw scale and double sprite origin to preserve physical size.
- Keep eight sprites, fifteen segments, directional mirroring and original gameplay unchanged.
- Offline checks only; device verification pending.

# 1.0.1 - 2026-12-16

- Generate eight game textures from raw pixel runs on the game thread, cache them, and retain V5 positioning and mirroring.
- Runtime verification pending.

# 1.0.0 - 2026-12-16

- Initial public release candidate based on the visually tested V5 renderer.
- Eight sprites and fifteen segments, anchor-based joints and directional mirroring.
- New icon and localized package information.
- No changes to the tested C# rendering logic or gameplay textures.
