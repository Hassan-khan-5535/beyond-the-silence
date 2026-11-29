# Progress

## 2026-11-30 — Unity Android and Flutter shell checkpoint

Environment verification, repository setup, Unity Android configuration, and the Flutter Android shell are complete. Follow the dependency checks in [ROADMAP.md](ROADMAP.md) for subsequent work.

- The pinned toolchains and repository foundation are in place. The Unity Android project has Bootstrap and Sandbox scenes, landscape settings, and a mobile URP profile. The recorded Android-target Editor compilation and Sandbox Play Mode smoke check passed.
- The Flutter shell builds as an Android debug APK. At this checkpoint, `flutter analyze --no-pub` reported zero issues and `flutter test --no-pub` passed all four widget tests. The user installed and launched the debug APK on a physical Android phone and visually verified the landscape layout, dark interface, title, Launch Unity button, and status display.
- Unity integration is unavailable because the Flutter bridge is a placeholder. The phone displayed the expected message. Launch button behavior and Unity integration have no physical-device test result.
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
