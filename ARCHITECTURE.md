# Architecture

## Runtime ownership

| Layer | Responsibility |
| --- | --- |
| Flutter shell | Android startup, title and settings screens, accessibility preferences, and entering or exiting gameplay |
| Android integration | Activity and lifecycle coordination, a versioned Flutter platform-channel contract, and initialization and shutdown of the Unity runtime |
| Unity URP | First-person controls, house interactions and puzzles, the enemy and hiding, player health and stamina, horror events, spatial audio, adaptive music, and the escape objective |
| Local persistence | Unity owns active gameplay, checkpoints, and canonical campaign progress. Flutter owns shell preferences and keeps a read-only view of Unity's last campaign summary. |

The Flutter Android host packages an exported ARM64 Unity library and opens Sandbox in a full-screen Activity in a separate process. The Kotlin channel delivers a start payload after Unity signals readiness and returns the menu result to Flutter. A previous combined APK passed repeat launch, Home and Recents, Android Back, and return-to-shell checks on the Redmi Note 9S. A standalone Sandbox APK passed mobile input checks on the same phone, and the later player movement suite passed in the Editor. The launch candidate still needs combined offline startup, audio playback during focus changes, and on-device performance verification. [Android build and test instructions](docs/ANDROID_UNITY_LIBRARY.md) · [Pinned toolchains](docs/ENVIRONMENT.md)

## Initial release implementation

- Reuse `MobileInputController`, the `PlayerController` prefab and movement data asset, the Flutter–Unity bridge, campaign contracts, and project validator. The camera can consume the existing `LookDelta`, pause state, and player posture. Keep movement, player state, and audio coupled through only the inputs and events they need, including the existing footstep and noise events.
- Let a single Unity run coordinator handle the house session, pause, checkpoint recovery, death, and completion. The house scene owns its environment, puzzle links, escape objective, encounter placements, and hiding spots. Extend the existing Flutter shell for the menu and essential settings. Defer generalized campaign routing and expanded subsystems until the [future expansion](docs/FUTURE_EXPANSION.md) needs them.
- Use stable IDs for the house, checkpoints, puzzle state, and required items. Write versioned checkpoints through a temporary file and retain the last valid save on failure. Persist enough player and puzzle state to resume the escape. Keep required progression deterministic and use controlled seeds to test bounded horror events, cooldowns, and safe zones.
- Keep the Mobile Forward URP profile as the Android baseline. Reuse assets and tune mesh detail, texture size, lighting, and audio imports against measurements from representative scenes on the Redmi Note 9S. Launch targets stable 30 FPS. Use Editor validation and targeted device builds to limit iteration cost. [Initial release design](docs/GAME_DESIGN.md) · [Test plan](TEST_PLAN.md)

## Campaign and bridge contract

| Type | Version 1 JSON representation |
| --- | --- |
| `ChapterId` | A case-sensitive string from `chapter_01` through `chapter_06`. These IDs are stable, independent of scene names and titles. |
| `RunId` | A nonzero UUID in lowercase, hyphenated form. Unity will assign it when it creates a run. |
| `Difficulty` | One of `story`, `standard`, or `survival`. The default is `standard`. |
| `Settings` | An object with integer `version`, Boolean `audioEnabled`, and string `difficulty`. Audio defaults to enabled when no readable settings file exists. Sandbox applies audio and validates the difficulty value for future use. |
| `ProgressSummary` | An object with integer `version`, integer `revision` from 0 through 9,007,199,254,740,991, a `completedChapters` array of distinct chapter IDs, and `lastRunId` as a run ID or JSON `null`. An empty campaign has revision 0, an empty array, and a null run ID. The summary reports completed chapters and carries no unlock rules. |
| `BridgeMessage` | A JSON object containing integer `version`, string `requestId`, case-sensitive string `type`, and object `payload`. `ready` can include `progressSummary`, and `applySettings` can include `settings`. Legacy messages can omit these fields. If both settings and the legacy `audio` field are present, their audio values must agree. |

The launch plan uses the first existing chapter ID for The Forgotten House and reserves the other IDs for expansion. Keep the current wire format, readers, and fixtures compatible. Launch uses the existing bridge lifecycle and a single escape result. Any new essential preferences still need implementation and contract verification when that work is authorized.

All records use UTF-8 JSON without a byte-order mark. Writers emit unique property names. Readers ignore unknown fields in supported versions and reject missing required fields, incorrect JSON types, invalid IDs, and unsupported versions. This includes the required, nullable `lastRunId` field. The bridge envelope and each stored record carry independent versions. Additive optional fields can stay in the same version. Breaking changes require a version bump and an explicit migration from each supported on-disk version. No migrations are needed for the first version. Unity preserves unreadable and newer canonical files for recovery. Flutter falls back to defaults for unreadable preferences without rewriting them on read. It can replace an unreadable cache from a subsequent valid Unity snapshot. [Shared contract fixtures](contracts/campaign-v1-fixtures.json) · [Message types and Android lifecycle](docs/ANDROID_UNITY_LIBRARY.md)

## Local data and readiness

| Data and owner | Location | Lifetime and reset |
| --- | --- | --- |
| Flutter preferences | Android `filesDir/bridge-data/settings.json` | Persist across launches. An explicit preferences reset restores the defaults and leaves campaign data intact. |
| Flutter's cached Unity summary | Android `filesDir/bridge-data/progress-cache.json` | Can be discarded independently of canonical data. A cached result is stale until a valid Unity snapshot arrives for the current launch. |
| Unity canonical campaign summary | `Application.persistentDataPath/campaign/progress-summary.json` | Unity reads it at readiness. A missing file means an empty campaign. An unreadable file is preserved and Unity omits the snapshot. When campaign writes are implemented, Unity will increment the revision on each canonical change and start at revision 0 after reset. |
| Unity active gameplay and checkpoint | Active state lives in Unity memory. Reserved checkpoint path is `Application.persistentDataPath/runs/<RunId>/checkpoint.json`. | Active memory ends with the session. Future checkpoints will be versioned Unity records written through a temporary file, preserving the last valid checkpoint on failure. A future confirmed campaign reset will clear Unity's progress and runs. |

After native readiness Flutter takes the entire Unity snapshot, including a lower revision after a reset, and updates its in-memory view and local cache. It never merges the cache into Unity. When readiness has no snapshot, Flutter retains the last valid cache as stale. Mock Sandbox progress, completion, and death messages never change the cached campaign summary. Flutter sends the current preferences after readiness and Unity applies them for the session. This data flow uses local app storage and requires no account or backend. App data deletion can remove both stores. The current implementation reads Unity's summary and writes only Flutter's preferences or cache. Checkpoint saving and writing the house completion result are launch work. Migration from later formats, confirmed campaign reset, and cross-chapter unlocking are deferred.

The Android host excludes the Flutter contract storage and Unity campaign and run directories from Android backups and device transfer. Unity's Android persistent data path normally maps to the app's external files directory. [Android backup rules](https://developer.android.com/identity/data/autobackup) · [Unity persistence path](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/application/persistentdatapath)
