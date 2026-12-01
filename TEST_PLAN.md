# Test plan

Use the [local validation and build guide](docs/LOCAL_VERIFICATION.md) for commands, Editor alternatives, and the progress entry template.

## Verification by change type

| Scope | Required checks |
| --- | --- |
| Docs or repository rules | Review the tree and Git status, verify changed links, and use `git check-ignore -v` and `git ls-files --cached --others --exclude-standard` to review generated files, credentials, binary candidates, and representative Unity `.meta` files. |
| Flutter code | Run `flutter analyze` and `flutter test` from `flutter_app`. Cover changed navigation or state with widget or unit tests where appropriate. |
| Unity code or content | Open with the pinned Editor, check the Console, and run applicable Edit Mode and Play Mode tests in Unity Test Runner. Cover deterministic puzzle and save behavior with focused tests. Exercise scene loading, affected interactions, and chapter exits in Play Mode. |
| Android packaging or integration | Run `flutter build apk --debug` for the Flutter host and build the Unity Android player when Unity packaging is affected. Verify the intended package and target ABI. Use `adb devices -l` before installing the APK on the authorized phone. Record artifacts and device results separately. |
| Assets | Confirm the license record and retained Unity metadata. Inspect imports and test affected scenes for missing references, visual or audio regressions, and excessive memory use. |

## Chapter gate

On the baseline physical arm64 Android phone, test the chapter offline from a fresh entry and a saved checkpoint. Complete every required puzzle with captions enabled and check required clue reachability under each eligible event variation. Exercise fail and retry, pause and resume, Android back, chapter exit, and reload after process termination. Verify saved clues, choices, checkpoint state, and downstream ending eligibility.

For event scheduling, test repeatable seeds and boundary conditions such as cooldowns and disabled zones. For saves, test a prior supported version and an interrupted write when persistence changes. For Chapter 6, test each ending and the effect of missing evidence.

Use a provisional 30 fps target on the agreed baseline phone. Record frame timing, peak memory, load times, and thermal behavior during a representative play session. Set concrete acceptance budgets after profiling the vertical slice. Record the device model, Android version, build, test scope, and failures. Treat a missing device or unexecuted required test as a blocker for the dependent milestone.
