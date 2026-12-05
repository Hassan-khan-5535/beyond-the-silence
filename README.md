# Beyond the Silence

Beyond the Silence is an Android-first, offline 3D first-person psychological horror game. The initial release plan for **The Forgotten House** targets a 10–15 minute escape from an abandoned house, with three connected puzzles and one supernatural pursuer.

The repository contains the playable Forgotten House scene, a Unity URP Sandbox with tested mobile input and player movement, a Flutter Android shell, a versioned Flutter–Unity bridge, campaign contracts, and a project validator. The native bridge currently opens Sandbox and returns to Flutter. The house has a standalone escape route, with stable 30 FPS on the Redmi Note 9S as the launch target. [House floor plan and walkthrough](docs/HOUSE_GREYBOX.md) · [Initial release design](docs/GAME_DESIGN.md)

| Path | Purpose |
| --- | --- |
| `unity_game/` | Unity URP project for gameplay, scenes, rendering, and audio |
| `flutter_app/` | Flutter Android shell for startup, menus, settings, and entering gameplay |
| `docs/` | Game design and verified development environment |

## Start here

- [Development protocol](AGENTS.md) and [progress](PROGRESS.md)
- [Game design](docs/GAME_DESIGN.md) and [architecture](ARCHITECTURE.md)
- [Roadmap](ROADMAP.md), [test plan](TEST_PLAN.md), and [local validation and build guide](docs/LOCAL_VERIFICATION.md)
- [Environment and pinned tools](docs/ENVIRONMENT.md), [Android Unity library build](docs/ANDROID_UNITY_LIBRARY.md), and [asset licenses](ASSET_LICENSES.md)

Open `unity_game` with the Editor version in `unity_game/ProjectSettings/ProjectVersion.txt`. From `flutter_app`, run `flutter analyze` and `flutter test`. Export and assemble the Sandbox library before running `flutter build apk --debug --target-platform android-arm64`. Run device checks when ADB reports an authorized physical phone. [Android build instructions](docs/ANDROID_UNITY_LIBRARY.md)

Version the Unity source assets and their `.meta` companions together. Include Unity package manifests and project settings, and the Flutter source, Android build configuration, and app lockfile. Review the candidate file list before staging. Keep generated outputs, local credentials, and unapproved binary deliveries out of commits.
