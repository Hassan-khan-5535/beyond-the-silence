# Beyond the Silence

Beyond the Silence is an Android-first, offline 3D first-person psychological survival horror game. The six-chapter story follows a former emergency dispatcher through an abandoned evacuation network as she searches for her missing sister and uncovers why the town went silent.

The repository contains the existing Unity URP and Flutter starter projects. Gameplay, the Flutter–Unity bridge, and the chapters are planned.

| Path | Purpose |
| --- | --- |
| `unity_game/` | Unity URP project for gameplay, scenes, rendering, and audio |
| `flutter_app/` | Flutter Android shell for startup, menus, settings, and entering gameplay |
| `docs/` | Game design and verified development environment |

## Start here

- [Development protocol](AGENTS.md) and [progress](PROGRESS.md)
- [Game design](docs/GAME_DESIGN.md) and [architecture](ARCHITECTURE.md)
- [Roadmap](ROADMAP.md) and [test plan](TEST_PLAN.md)
- [Environment and pinned tools](docs/ENVIRONMENT.md) and [asset licenses](ASSET_LICENSES.md)

Open `unity_game` with the Editor version in `unity_game/ProjectSettings/ProjectVersion.txt`. From `flutter_app`, run `flutter analyze` and `flutter test`. With the pinned Android toolchain in place, use `flutter build apk --debug` to verify shell packaging. Run device checks when ADB reports an authorized physical phone.

Version the Unity source assets and their `.meta` companions together. Include Unity package manifests and project settings, and the Flutter source, Android build configuration, and app lockfile. Review the candidate file list before staging. Keep generated outputs, local credentials, and unapproved binary deliveries out of commits.
