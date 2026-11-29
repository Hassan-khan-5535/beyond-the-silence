# Repository instructions

## Development workflow

1. Read the current work item, [PROGRESS.md](PROGRESS.md), [ROADMAP.md](ROADMAP.md), and the affected project files. Inspect the working tree and Git status before editing. Reuse existing projects, assets, settings, and verified work.
2. Check the milestone dependencies in the roadmap and progress record. **Do not start a future chapter until its dependencies have passed their required checks.** Report missing or failed evidence and resolve only the prerequisites within the current work item’s scope. Treat pending device verification as pending.
3. Keep changes focused on the current milestone. Preserve unrelated changes, Unity asset GUIDs and their paired `.meta` files, source configuration, and compatible save data. Obtain approval before destructive edits, asset removals, or out-of-scope system changes. Preserve the parent repository and existing project directories.
4. Keep credentials, signing material, generated caches, build outputs, and unapproved third-party binaries out of Git. Review [ASSET_LICENSES.md](ASSET_LICENSES.md) before importing an external asset. Use Git status and ignore checks whenever work affects repository layout or generated output.
5. Run the applicable checks in [TEST_PLAN.md](TEST_PLAN.md). Report the commands actually run, their observed results, and any failed, blocked, or skipped checks. Distinguish source inspection, a successful build, and a successful device run.
6. Append a milestone entry to [PROGRESS.md](PROGRESS.md) with the scope, changes, verification evidence, and remaining blockers. End work at the agreed milestone and confirm scope before starting another milestone or chapter.

## Project boundaries

- `unity_game/` owns playable scenes, controls, simulation, rendering, audio, and chapter progression.
- `flutter_app/` owns the Android shell and forwards gameplay requests through the integration boundary when that milestone is authorized.
- `docs/` holds the design and environment evidence. Keep decisions consistent with the current [architecture](ARCHITECTURE.md) and [roadmap](ROADMAP.md).
- Android is the first target. Critical game paths must work offline. Keep gameplay and engine details out of the shell.
