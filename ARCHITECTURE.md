# Architecture

## Runtime ownership

| Layer | Responsibility |
| --- | --- |
| Flutter shell | Android startup, title and settings screens, accessibility preferences, and entering or exiting gameplay |
| Android integration | Activity and lifecycle coordination, a versioned Flutter platform-channel contract, and initialization and shutdown of the Unity runtime |
| Unity URP | First-person controls, interaction, puzzles, enemies, survival systems, paranormal events, spatial audio, adaptive music, chapter scenes, and endings |
| Local persistence | Flutter owns shell preferences. Unity owns save slots and gameplay progress. Unity returns only the save summaries and status the shell needs. |

The Flutter Android host packages an exported ARM64 Unity library and opens Sandbox in a full-screen Activity in a separate process. The Kotlin channel delivers a start payload after Unity signals readiness and returns the menu result to Flutter. The combined debug APK passed one physical-device round trip. Offline launch, repeat launches, lifecycle behavior, and memory use still need device verification. [Android build and test instructions](docs/ANDROID_UNITY_LIBRARY.md) · [Pinned toolchains](docs/ENVIRONMENT.md)

## Unity modules

- A persistent session coordinates chapter loading, pause, checkpoints, and transitions. Chapter scenes own their environment, encounter placements, objectives, and local wiring.
- Separate character input, interaction, inventory, AI, puzzles, event scheduling, and audio. Use explicit interfaces at module boundaries. Share tunable settings through serialized data assets and keep mutable session state separate.
- Give chapters, checkpoints, clues, and choices stable IDs. Save a versioned checkpoint locally, with enough state to resume puzzle progress and preserve ending eligibility. Write through a temporary file and retain the last valid save if a write fails.
- Give events eligibility conditions, a cooldown, and safe exclusion zones. Use a controlled random seed in tests. Keep progression-critical events deterministic, and make chapter and checkpoint transitions safe to retry.
- Keep the Mobile Forward URP profile as the Android baseline. Profile quality changes and chapter transitions on the target phone before increasing rendering or asset budgets.

## Proposed shell contract

Launch or resume with a chapter or save-slot identifier and supported preferences. Return explicit ready, paused, exited, and failed states. Translate failures into a recoverable shell state and preserve the last valid checkpoint. Keep save access and inventory mutation in Unity. Test back navigation, backgrounding, process death, and repeat launches on Android. No service, login, or internet connection is required for the core loop.
