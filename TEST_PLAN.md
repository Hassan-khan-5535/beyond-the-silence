# Test plan

Use the [local validation and build guide](docs/LOCAL_VERIFICATION.md) for commands, Editor alternatives, and the progress entry template.

Use the validator and focused Editor suites during iteration. Reuse a compatible build for checks it can still exercise. Build a fresh Android artifact when changed behavior needs device evidence or to verify a combined integration or release candidate.

## Verification by change type

| Scope | Required checks |
| --- | --- |
| Docs or repository rules | Review the tree and Git status, verify changed links, and use `git check-ignore -v` and `git ls-files --cached --others --exclude-standard` to review generated files, credentials, binary candidates, and representative Unity `.meta` files. |
| Flutter code | Run `flutter analyze` and `flutter test` from `flutter_app`. Cover changed navigation or state with widget or unit tests where appropriate. |
| Unity code or content | Open with the pinned Editor, check the Console, and run applicable Edit Mode and Play Mode tests in Unity Test Runner. Cover deterministic puzzle and save behavior with focused tests. Exercise scene loading, affected interactions, and chapter exits in Play Mode. |
| Android packaging or integration | Run `flutter build apk --debug` for the Flutter host and build the Unity Android player when Unity packaging is affected. Verify the intended package and target ABI. Use `adb devices -l` before installing the APK on the authorized phone. Record artifacts and device results separately. |
| Assets | Confirm the license record and retained Unity metadata. Inspect imports and test affected scenes for missing references, visual or audio regressions, and excessive memory use. |

## Camera controller gate

In Sandbox, exercise the existing touch Look input and Editor mouse fallback. Check yaw, pitch limits, crouch view height, and pause and focus recovery. Confirm that movement, collision, and input release still behave as recorded in [PROGRESS.md](PROGRESS.md). Record Editor and device results separately.

## The Forgotten House launch gate

On the Redmi Note 9S, cold-launch the combined app offline and complete the escape from a fresh start and from a saved checkpoint. Verify Flutter Start, Continue, settings, and return to the shell. Solve all three linked puzzles with captions enabled and check that required clues and hiding routes remain available across eligible event variants. Exercise flashlight, inventory, health, stamina, chasing, hiding, randomized scares, spatial audio cues, ambience, heartbeat, and adaptive music. Check death, retry, checkpoint restoration after process termination, completion, pause and resume, and Android Back. Time a representative first playthrough against the approximate 10–15 minute design target.

For event scheduling, test repeatable seeds, cooldowns, and safe zones. Test save interruption and recovery, plus compatibility with any previously supported save version. Verify package and architecture, inspect the accessibility paths, and review asset licenses before release.

Measure frame timing against the stable 30 FPS target on the Redmi Note 9S, including flashlight use, busy rooms, chases, and scares. Record sustained dips and stalls, peak memory, load times, and thermal behavior during a representative play session. Use these measurements to set concrete asset and runtime budgets. Record the device model, Android version, build, test scope, and failures. Leave the release gate pending when a required device check lacks evidence.

## Future expansion

Apply the chapter gate again to each expansion environment, including supported saves and downstream progression. Test every branch and ending when branching outcomes enter scope. [Future expansion plan](docs/FUTURE_EXPANSION.md)
