---
status: accepted
---

# Use low-level substitute playback for FMOD event replacements

Blasphemous audio is driven mainly by FMOD Studio events, and the supported replacement route must cover event playback beyond a curated game audio manager while remaining an event-level API. The chosen route replaces playback at the game's managed FMOD call boundary with consumer-owned audio prepared through FMOD's low-level sound APIs. The replacement follows the original event path across bank generations, supports independent instances and the agreed transport and 3D controls, and is documented as a substitute layer rather than a recreation of the original Studio event graph.

## Considered Options

- Require Studio semantic parity. Arbitrary consumer audio cannot be turned into a Studio event without capabilities outside this feature's scope, including building or replacing banks.
- Require `Blasphemous.NewbieEltonLibs` as a runtime prerequisite. Its verified import and one-shot playback do not provide the full instance, lifecycle, looping, and 3D contract, and packaging would add a separately supplied runtime dependency.

## Consequences

- Game logic that depends on original event parameters, DSP, buses, snapshots, or timeline callbacks may observe different behavior; consumer documentation must state those limits.
- Already-started substitute sounds continue after unregistering, displacement, or unload of the original bank generation. Only subsequent starts follow the remaining effective registrations or the original event.
- AssetAccessor owns its import, playback, handles, and cleanup. It may adapt MIT-licensed reference code with the required notices, but it does not require an external library at runtime.
- Managed interception cannot cover native or otherwise unmanaged FMOD playback, and the required controls and 3D behavior still require real-game verification.
