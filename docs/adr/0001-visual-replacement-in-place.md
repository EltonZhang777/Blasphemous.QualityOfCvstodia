---
status: accepted
---

# Replace visual assets in place on qualified original objects

The game and Unity consumers already hold references to original `Texture2D` and `Sprite` objects, including references driven by Animator and other runtime paths. Creating a new texture or Sprite and rebinding consumers cannot reliably cover those paths, so an eligible `Texture2D` replacement updates the original texture's pixels in place, and an eligible `Sprite` replacement updates only that Sprite's logical pixel region in its shared original texture. Both require a captured, restorable original baseline; unsupported targets fail without changing the original. Existing references therefore observe the replacement without rebinding, while shared-region aliases, whole-texture consumers, and mip or filtering effects remain explicit consequences of changing the shared original.

## Considered Options

- Keep the original immutable and expose replacement objects for consumers to use explicitly. This isolates originals but does not replace what the game already renders.
- Create replacement Sprites and rebind consumers. This can isolate copies but cannot reliably cover Animator-driven and dynamically recreated consumers.

## Consequences

- Only targets whose original pixels can be captured and restored are eligible.
- Replacement is a game-visible, in-memory change to qualified original objects; the read API's borrowed-object rules do not authorize arbitrary consumers to mutate them.
- `Texture2D`-level replacement forms the base and `Sprite`-level replacement overlays its region. Different Sprite regions use per-pixel precedence, and removing a registration requires recomputing the affected pixels from remaining eligible registrations or the original baseline.
