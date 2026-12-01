# Progress

## 2026-12-01 — Foundation publication checkpoint

- **Status and scope** — Publication checks passed for the versioned Flutter–Unity bridge and Android lifecycle, campaign contracts and shared fixtures, Unity validator, automated tests, documentation, and Unity metadata. Extended Git exclusions for local Codex snapshots.
- **Evidence** — Reran `flutter analyze --no-pub` with zero issues and `flutter test --no-pub --reporter compact` with 38 of 38 tests passing. Reviewed the latest Unity `6000.3.29f1` Android-target logs and NUnit results. The validator reported zero issues, Edit Mode passed 34 of 34 tests, and Play Mode passed 1 of 1 with null graphics. Inspected the existing debug APK with `aapt dump badging` and confirmed `com.beyondthesilence.flutter_app`, ARM64, minimum API 25, and target API 36. [Local verification guide](docs/LOCAL_VERIFICATION.md)
- **Outstanding checks** — Earlier combined APK builds and physical-device bridge checks remain recorded below. This checkpoint reviewed existing Android evidence. Offline cold start, standalone Unity Android execution, audio playback under focus changes, final visual verification, and on-device performance profiling remain open.
- **Rollback** — Revert the foundation checkpoint as a unit if necessary. Re-export the Unity library and rebuild the Flutter APK from the restored source for any Android retest.

## 2026-12-01 — Unity project validation and local verification

- **Status** — Complete. The validator, separate Unity test suites, and local verification guide passed the milestone checks.
- **Scope and changes** — Finished the Editor-only **Tools → Beyond the Silence → Validate Project** command and its batch entry point. The validator checks required scenes, Input System configuration, missing script components, stable IDs, direct package pins, and basic URP setup. Added an Edit Mode test for the current project and the open-scene setup, stable ID diagnostic tests, and a Play Mode smoke test for Bootstrap and Sandbox. Documented local test commands, the Android export and build procedure with an Editor alternative, Git review and commit guidance, and a progress entry template. [Local verification guide](docs/LOCAL_VERIFICATION.md)
- **Unity evidence** — The initial Android-target batch run exposed an ambiguous `PackageInfo` reference. After qualifying the Package Manager type, Unity `6000.3.29f1` ran `-executeMethod BeyondTheSilence.EditorTools.ProjectValidator.RunBatch` with exit code 0 and zero validation issues. `-runTests -testPlatform EditMode` passed 34 of 34 tests, including 29 contract fixtures and five validator cases. `-runTests -testPlatform PlayMode` passed the Bootstrap and Sandbox smoke test, including camera, directional light, and floor checks. Both test runs exited 0 with zero failures or skips. Logs and NUnit XML are under `unity_game/Logs/`. Unity logged a startup licensing token diagnostic and obtained entitlement before running the checks.
- **Flutter and repository evidence** — `flutter analyze --no-pub` returned zero issues and `flutter test --no-pub --reporter expanded` passed 38 of 38 tests. Reviewed Git status, ran `git diff --check`, checked the documentation links, verified seven new Unity metadata pairs, and confirmed that `git check-ignore -v` excludes representative test output, exports, the APK, signing files, and private notes.
- **Blockers and deferred checks** — No blocker for this milestone. The Play Mode smoke used null graphics. Visual rendering, Android export and packaging, and physical-device runtime were outside this validation and documentation change and were not rerun. Offline cold start, standalone Android runtime verification, and device performance evidence remain open for their existing roadmap gates.
- **Rollback** — Revert the validator, its tests and test assembly changes, related Unity `.meta` files, and local guide edits together. The smoke tests require no campaign data or scene changes.

## 2026-12-01 — Campaign data and bridge contract

- Defined version 1 C# and Dart models for chapter and run IDs, difficulty, settings, campaign summaries, and bridge messages. Unity owns active gameplay, checkpoints, and the canonical campaign summary. Flutter owns preferences and reconciles its read-only cached view from Unity's readiness snapshot, including after a revision reset. Documented the JSON format, file locations, migration policy, and reset behavior. [Architecture](ARCHITECTURE.md#campaign-and-bridge-contract)
- Unity `6000.3.29f1` ran the Edit Mode suite with `-runTests -testPlatform EditMode` and passed all 29 shared JSON fixture cases. `flutter analyze --no-pub` found zero issues and `flutter test --no-pub --reporter compact` passed all 38 tests, including the same fixtures, local storage, and readiness reconciliation. [Shared fixtures](contracts/campaign-v1-fixtures.json)
- Exported Sandbox with `-buildTarget Android -executeMethod BeyondTheSilence.ExportSandboxLibrary.Run`, assembled the ARM64 Unity AAR with `:unityLibrary:assembleRelease --offline`, and built the combined debug APK with `flutter build apk --debug --target-platform android-arm64 --no-pub`. Git excludes the generated export, APK, logs, and private tracking file. [Android build instructions](docs/ANDROID_UNITY_LIBRARY.md#export-and-build-on-windows)
- `adb install -r` and `adb shell am start -W` installed and cold-started the combined APK on the Redmi Note 9S. MIUI blocked automated taps, so the developer used the phone. `adb logcat -d -s SandboxBridge Unity` recorded readiness, settings and start acknowledgments, and return to menu. `adb shell run-as com.beyondthesilence.flutter_app cat files/bridge-data/progress-cache.json` confirmed that Flutter cached Unity's version 1 empty campaign with revision 0 and a null run ID.
- Checkpoint creation, chapter unlocking, campaign writes and reset, and migrations from later formats are outside this milestone. Offline cold start and Android performance profiling remain open.

## 2026-12-01 — Versioned Flutter–Unity bridge and Android lifecycle

- Added a versioned JSON contract with request IDs, validation, correlated ACK and error replies, readiness, timeouts, and duplicate guards. The existing full-screen Sandbox uses the native Activity bridge for `applySettings`, `startGame`, and menu return. Progress, completion, and death remain mock events. Flutter debug builds expose bridge diagnostics. [Contract and Android lifecycle notes](docs/ANDROID_UNITY_LIBRARY.md)
- Re-exported Sandbox with the pinned Unity Editor, assembled the ARM64 AAR, and built the combined debug APK with `flutter build apk --debug --target-platform android-arm64 --no-pub`. `flutter analyze --no-pub` reported zero issues and all eight widget and contract tests passed with `flutter test --no-pub`.
- Installed the APK on the Redmi Note 9S (Android 12, API 31). Unity's view consumed Android Back during the first test. After intercepting Back in the Activity, rebuilt and reinstalled the APK. The developer confirmed repeated launches and returns, Home and Recents background and foreground behavior, and return to Flutter via Android Back. Diagnostics displayed `unsupported_type` and the run continued. ADB logs showed the rejected request followed by acknowledged settings and start requests, pause and resume in the same session, and a successful Flutter Activity result.
- Real gameplay, offline cold start, audio playback under focus changes, and on-device performance profiling remain unverified.

## 2026-12-01 — Android Unity library smoke test

- Exported Sandbox as an ARM64 Unity Android library with Unity `6000.3.29f1` and assembled the AAR with `:unityLibrary:assembleRelease`. The Flutter host opens a full-screen Unity Activity in a separate process. The Kotlin channel hands over the start JSON when Unity signals readiness and returns the menu event to Flutter when Unity unloads. See [export and build instructions](docs/ANDROID_UNITY_LIBRARY.md).
- `flutter analyze --no-pub` reported zero issues. `flutter test --no-pub` passed all five widget tests, including the JSON payload and return status test. `flutter build apk --debug --target-platform android-arm64 --no-pub` built the combined APK. The APK manifest reports ARM64 and minimum API 25.
- Installed the combined APK with `adb install -r` on the Redmi Note 9S (Android 12, API 31). MIUI blocked ADB input injection, so the developer tapped **Launch Unity** and **Return to menu** on the phone. They confirmed that Sandbox displayed **Started from Flutter** and the Flutter home screen displayed **Returned from Unity**. ADB logs corroborated the Unity readiness signal, displayed JSON, and Flutter receipt of `return_to_menu`.
- Checkpoint verification reran the documented Gradle AAR assembly against the existing export, Flutter analysis, all five widget tests, and the ARM64 debug APK build. All passed. The APK contained the Unity and Flutter native libraries, Sandbox scene data, and the dedicated Unity Activity. The export, APK, and build caches remain excluded by Git.
- The initial smoke test covered one physical-device round trip. The lifecycle entry above records the subsequent repeat-launch, pause, resume, and Android Back checks. Standalone Unity Android execution, offline cold start, and performance profiling still require verification under the [test plan](TEST_PLAN.md).

## 2026-11-30 — Flutter deployment over Android USB

- The developer connected a Redmi Note 9S (Android 12, API 31, ARM64) over USB debugging. Enabling **Install via USB** after signing into a Xiaomi account resolved the phone’s installation restriction. The developer confirmed that `flutter run` installed and launched the Flutter shell directly on the phone.
- At that stage the shell used a placeholder bridge. The USB deployment checked only the Flutter shell.
- Profile the combined build during a representative on-device session. Record frame timing against the provisional 30 fps target, peak memory, load times, and thermal behavior. Set acceptance budgets after profiling the vertical slice. See the [test plan](TEST_PLAN.md).

## 2026-11-30 — Unity Android and Flutter shell checkpoint

Environment verification, repository setup, Unity Android configuration, and the Flutter Android shell are complete. Follow the dependency checks in [ROADMAP.md](ROADMAP.md) for subsequent work.

- The pinned toolchains and repository foundation are in place. The Unity Android project has Bootstrap and Sandbox scenes, landscape settings, and a mobile URP profile. The recorded Android-target Editor compilation and Sandbox Play Mode smoke check passed.
- The Flutter shell builds as an Android debug APK. At this checkpoint, `flutter analyze --no-pub` reported zero issues and `flutter test --no-pub` passed all four widget tests. The user installed and launched the debug APK on a physical Android phone and visually verified the landscape layout, dark interface, title, Launch Unity button, and status display.
- At that checkpoint the Flutter bridge was a placeholder. The phone displayed the expected unavailable message during the visual check.
- Remaining verification includes building and running a standalone Unity Android player, validating a combined Android build with a real bridge, and testing offline launch, pause, resume, back navigation, and return to Flutter on an authorized Android phone. For workstation-driven device tests, confirm `adb devices -l` lists the phone as `device`. Gameplay and chapter acceptance checks remain open and depend on the roadmap gates.
- Unity's standalone Android identifier is still the template value, and the Flutter release configuration still uses debug signing. Those are release follow-ups.
- The checkpoint audit confirmed Git excludes the APK, generated project files, caches, and checked credential paths. The Unity scene and folder metadata are included.

## 2026-11-30 — Flutter Android shell

- Reused Flutter `3.47.7` and Dart `3.13.5`. Replaced the counter demo with a local dark theme, responsive home, About navigation, and launch status. Organized `lib/` into screens, widgets, models, services, and theme. The Launch Unity button calls an injectable placeholder bridge that reports Unity as unavailable. No runtime dependencies were added.
- Kept the existing Android application ID `com.beyondthesilence.flutter_app` and target API 36. Set the launcher label to Beyond the Silence, requested landscape in both directions, and set minimum API 25 to match the Unity player. The Flutter layout adapts to narrow windows, including where Android ignores orientation restrictions on large screens. [Android orientation behavior](https://developer.android.com/about/versions/16/behavior-changes-16)
- `flutter analyze` reported zero issues. `flutter test` passed four widget tests covering landscape layout, navigation, the placeholder, mocked launch and duplicate requests, and retry after failure. `flutter build apk --debug` succeeded. Verified the application ID, minimum and target API levels, label, and orientation in the packaged manifest. The debug APK remains ignored by Git.
- The user installed and launched the Flutter debug APK on a physical Android device. They visually verified landscape orientation, the dark interface, the game title, the Launch Unity button, and the launch status display. The display showed the expected placeholder message, “Unity integration is unavailable.”
- Launch button behavior and Unity integration remain unverified on the physical device.

## 2026-11-30 — Unity Android foundation

- Configured the existing Unity `6000.3.29f1` project (revision `96d2fe17529c`, player version `0.1.0`, Android version code `1`). Retained the resolved package pins for URP `17.3.0`, Input System `1.20.1`, AI Navigation `2.0.16`, Unity UI (uGUI) `2.0.0`, and Test Framework `1.6.0`.
- Created the nine project folders under `Assets/BeyondTheSilence`, with Unity metadata. Added an empty Bootstrap scene and a Sandbox scene with one camera, one directional light, and a floor. The build scene list puts Bootstrap first and Sandbox second. The template SampleScene is disabled in the list.
- Selected Android in the Editor and configured landscape-only autorotation in both directions. Kept the Android ARM64 target and API 25 minimum. Mobile Forward URP uses render scale 0.8, HDR off, and a 25 m shadow distance. Verified Force Text serialization and Visible Meta Files.
- Unity batch mode opened Sandbox with Android active, entered Play Mode, and verified the camera, directional light, and floor. A URP render readback confirmed that the floor appeared against the background. The Play Mode check and a separate Android-target compilation after removing the temporary automation both exited with code 0. Editor startup logged licensing and terrain shader diagnostics, with no C# compile errors and no Play Mode errors.
- To repeat in the Editor, open **File → Build Profiles** and select Android as the active platform. Open `Assets/BeyondTheSilence/Scenes/Sandbox.unity`, press Play, and check the Game view and Console. Android APK packaging and physical-device execution were outside this milestone and remain unverified.

## 2026-11-30 — Initial commit audit

- Verified the parent Git repository, reviewed the initial commit candidates, and found no nested repositories or submodule declarations in the project directories.
- Confirmed that Git excludes the Unity caches and generated project files, Flutter and Gradle output, the debug APK, and representative local credentials. All 20 Unity asset `.meta` files remain eligible for tracking. Repository checks covered this milestone.

## 2026-11-30 — Repository and planning documents complete

- Preserved the existing Flutter and Unity starter projects. Added the root development protocol, project overview, architecture, roadmap, test plan, and asset license register. Established a proposed six-chapter story in [Game design](docs/GAME_DESIGN.md).
- Extended the root Git ignore rules for local signing files, credentials and additional generated files. Verified the requested files and their relative Markdown links. Reviewed Git status and all 98 eligible files, including 20 Unity asset `.meta` files. The APK and representative caches and credentials were excluded. No candidate exceeded 5 MiB or matched the credential patterns checked. Git still has zero tracked files.
- `flutter analyze --no-pub` passed with zero issues, and `flutter test --no-pub` passed the existing widget test (1 of 1).
- Unity Android packaging, physical device testing and Flutter–Unity integration remain open. The last environment audit found no reachable Android phone. This milestone changed documentation and Git ignore rules only. The chapter dependency gates apply before chapter work begins.

## 2026-11-30 — Environment inspection complete

- Audited the existing Unity and Flutter projects, machine resources, installed Android tools, and available Editor automation. Recorded reproducible checks, compatibility sources, recommended pins, mobile URP settings, and manual follow-up in [Development environment](docs/ENVIRONMENT.md).
- Flutter analysis passed with zero issues. The existing widget smoke test passed (1 of 1). Confirmed the previously built debug APK is present and ignored by Git.
- ADB listed no phone during this audit. Unity Android packaging and a combined Unity–Flutter build remained unverified.
- The audit updated documentation only.
