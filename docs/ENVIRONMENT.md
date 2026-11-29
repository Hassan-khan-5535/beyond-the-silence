# Development environment

Inspected on 2026-11-30 (Asia/Karachi) from `D:\BeyondTheSilence`. The workspace already contains a Unity URP starter project in `unity_game`, an Android Flutter starter app in `flutter_app`, and an initialized Git repository. The existing Android APK and Unity Editor log were inspected. This audit changed documentation only.

## Verified machine and tooling

| Item | Observed result |
| --- | --- |
| Host | Windows 10 Pro 22H2 x64, build `19045.6466`. Intel Core i5-7300U and Intel HD Graphics 620, driver `31.0.101.2130`. |
| RAM | 7.89 GiB reported physical and usable. Available RAM ranged from 0.32 to 0.83 GiB in two snapshots. |
| Storage | `C:` had 7.31 GiB free of 166.00 GiB. `D:` had 23.91 GiB free of 72.36 GiB. |
| Unity Hub | Running Windows app version `4.0.2`, package build `4.0.2.65535`. |
| Unity Editor | One installed Editor found in the Unity CLI inventory, `6000.3.29f1` revision `96d2fe17529c` at `D:\6000.3.29f1\Editor\Unity.exe`. Matches `unity_game/ProjectSettings/ProjectVersion.txt`. CLI rows with blank install locations are available releases. |
| Unity Android Build Support | CLI inventory lists Android, Android SDK & NDK Tools, and OpenJDK. Bundled NDK is `27.2.12479018` (r27c) and bundled Temurin OpenJDK is `17.0.21`. |
| Shared Android SDK | Under the Editor’s `AndroidPlayer\SDK`. Installed platforms `android-34`, `android-35`, `android-36`, and `android-37.0`. Build Tools `36.0.0`, command-line tools `21.0`, platform tools/ADB `37.0.1`. Flutter Doctor confirmed accepted Android licenses. |
| Flutter and Dart | Stable Flutter `3.47.7`, framework revision `abaf9c5237`, with Dart `3.13.5`. Flutter is at `%USERPROFILE%\dev\flutter` and uses the shared SDK, side-by-side NDK `28.2.13676358` (r28c), and Android Studio’s JetBrains Runtime `25.0.4`. |
| Gradle | Unity’s bundled Gradle `9.3.1` launched on its JDK 17. Unity’s base template declares AGP `9.1.1`. Flutter’s wrapper is `9.3.1` and previously launched on JDK 25. Its project declares AGP `9.1.0` and Kotlin plugin `2.4.0` with Java and Kotlin output targeting JVM 17. A global Gradle executable was absent from PATH. |
| Git | `2.52.0.windows.1`. The existing debug APK is ignored by Git. |
| Unity CLI | Hub-installed CLI `1.0.1` runs via `%LOCALAPPDATA%\Unity\bin\unity.exe`. The command name `unity` was absent from PATH in the inspected shell. |
| Live Unity Editor automation | The project did not include Unity Pipeline at the time of this audit. Unity CLI `status` returned no connected Editor endpoints. Editor batch mode was later used to verify Sandbox. |
| Physical Android device | Host-side `adb devices -l` returned an empty list. Flutter Doctor listed Windows and two browsers only. |

## Recommended pins and compatibility

- **Unity:** Keep `6000.3.29f1`, URP `17.3.0`, Unity’s bundled OpenJDK 17.0.21, NDK r27c and Gradle 9.3.1, and its generated AGP 9.1.1 configuration. Keep the installed API 36 SDK platform and Build Tools 36.0.0 available for Android verification. Unity 6.3 documents r27c and JDK 17, and the installed editor meets the documented Windows build requirement. The host is near Unity’s 8 GB RAM recommendation. [Editor release](https://unity.com/releases/editor/whats-new/6000.3.29f1) · [Android dependencies](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup/supported-dependency-versions) · [Unity 6.3 system requirements](https://docs.unity.com/en-us/engine/6000.3/manual/get-started/install-and-upgrade/getting-started-installing-unity/system-requirements)
- **Flutter:** Keep `3.47.7` with Dart `3.13.5`, wrapper `9.3.1`, AGP `9.1.0`, Kotlin `2.4.0`, compile and target SDK 36, Build Tools `36.0.0`, and NDK r28c. Keep the observed JBR 25.0.4 for the Flutter Gradle runtime and JVM 17 for Java/Kotlin output. Flutter’s tagged source sets API 36 and r28c. Android’s AGP 9.1 compatibility table lists Gradle 9.3.1, Build Tools 36.0.0, default NDK r28c and minimum JDK 17. Gradle 9.3.1 supports running on Java 25. This exact Flutter project already produced a signed debug APK. [Flutter SDK archive](https://docs.flutter.dev/install/archive) · [Flutter 3.47.7 Android defaults](https://github.com/flutter/flutter/blob/3.47.7/packages/flutter_tools/gradle/src/main/kotlin/FlutterExtension.kt) · [AGP 9.1 compatibility](https://developer.android.com/build/releases/agp-9-1-0-release-notes) · [Gradle Java compatibility](https://docs.gradle.org/current/userguide/compatibility.html)
- **Future Android integration:** Retain separate NDK pins for the existing projects. Use an arm64 Android device for combined testing. An exported Unity library, its ABI and native dependencies, and the combined Gradle build still need validation together. [Unity as a Library](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/developing/unityasa-library)

### URP baseline for this PC

At the time of this audit, Android selected the Mobile quality level, which uses `Mobile_RPAsset.asset` and the Forward `Mobile_Renderer.asset`. The mobile renderer had no renderer features. The asset used render scale 0.8, HDR on, MSAA off, the SRP Batcher on, depth and opaque textures off, and one 1024-pixel main-light shadow cascade at 50 m. Additional-light and soft shadows were off. See [progress](../PROGRESS.md) for later changes to HDR and shadow distance.

Keep Forward, render scale 0.8, the SRP Batcher, and the existing texture and antialiasing settings for the initial Android profile. Start with HDR off until a required effect justifies it. Test a 20–30 m shadow distance in interior scenes and keep one 1024-pixel cascade. Bake static lighting when practical and profile the cost of a real-time flashlight shadow separately. Test a 30 fps target on a physical device before raising quality. Use the Mobile profile for routine Editor previews and close memory-heavy applications before builds. The measured RAM headroom makes concurrent Unity, Gradle and an emulator a poor fit. These are proposed settings. [Unity 6.3 URP performance guidance](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/introduction/configure-for-better-performance)

## Commands and observed checks

Run from the repository root in PowerShell with a Windows account that can access ADB, the local user profile, and the installed Flutter and Gradle caches.

```powershell
$editor = 'D:\6000.3.29f1\Editor'
$android = Join-Path $editor 'Data\PlaybackEngines\AndroidPlayer'
$sdk = Join-Path $android 'SDK'
$adb = Join-Path $sdk 'platform-tools\adb.exe'
$unityCli = Join-Path $env:LOCALAPPDATA 'Unity\bin\unity.exe'

git status --short
git --version
Get-Content unity_game/ProjectSettings/ProjectVersion.txt
(Get-Item "$editor\Unity.exe").VersionInfo.ProductVersion
Get-Process -Name 'Unity Hub' | Select-Object -First 1 -ExpandProperty Path
& $unityCli --version
& $unityCli editors
Get-ChildItem "$sdk\platforms","$sdk\build-tools","$sdk\cmdline-tools" -Name
Get-Content "$android\NDK\source.properties","$sdk\ndk\28.2.13676358\source.properties"
& "$android\OpenJDK\bin\java.exe" -version
& "$android\OpenJDK\bin\java.exe" -classpath "$android\Tools\gradle\lib\gradle-gradle-cli-main-9.3.1.jar" org.gradle.launcher.GradleMain --version
& $adb version
& $adb devices -l

Get-CimInstance Win32_ComputerSystem | Select-Object TotalPhysicalMemory
Get-CimInstance Win32_OperatingSystem | Select-Object Caption,OSArchitecture,FreePhysicalMemory
Get-CimInstance Win32_VideoController | Select-Object Name,DriverVersion
[IO.DriveInfo]::GetDrives() | Where-Object IsReady | Select-Object Name,AvailableFreeSpace,TotalSize

rg -n '"com\.unity\.pipeline"' unity_game/Packages/manifest.json unity_game/Packages/packages-lock.json
Push-Location unity_game
try { & $unityCli status } finally { Pop-Location }

Push-Location flutter_app
try {
    flutter --version
    flutter doctor -v
    Get-Content android/gradle/wrapper/gradle-wrapper.properties
    flutter analyze --no-pub
    flutter test --no-pub
} finally { Pop-Location }
git check-ignore -v flutter_app/build/app/outputs/flutter-apk/app-debug.apk
```

- **Tests at the time of the audit:** Flutter analysis passed with zero issues. The counter widget smoke test passed (1 of 1). Flutter Doctor passed Android tooling and flagged missing Visual Studio for Windows desktop builds. Current test results are in [progress](../PROGRESS.md).
- **Existing build evidence:** The previous `flutter build apk --debug` succeeded and `apksigner` verified the artifact. The 143.52 MiB APK still exists at `flutter_app/build/app/outputs/flutter-apk/app-debug.apk` and Git ignores it. This audit reused that build evidence. The existing Unity Editor log shows successful script compilation and a loaded `SampleScene`. A Unity Android player build and a combined Unity–Flutter build remain unverified.

## Blockers and manual follow-up

| Gap | Manual step | Exact verification command |
| --- | --- | --- |
| ADB listed no Android device during the audit. Automated device tests require an authorized connection. | Enable Developer options and USB debugging on an arm64 Android phone. Connect it with a data cable, unlock it, and authorize the workstation when the phone asks. If Windows cannot see the interface, install the phone vendor’s ADB driver. [Android hardware setup](https://developer.android.com/studio/run/device) | `& $adb devices -l` must show a row in state `device`. Run `& $adb shell getprop ro.product.cpu.abilist` and confirm `arm64-v8a`, then run `flutter devices` from `flutter_app`. |
| Live Unity Editor automation is optional for local development. | If a workflow needs it, configure Unity Pipeline and open `unity_game`. Editor batch mode covers the existing Sandbox verification. [Unity CLI documentation](https://docs.unity.com/en-us/unity-cli) | Run `& $unityCli --version` and `& $unityCli status` from `unity_game`. Live Editor automation requires a reachable project endpoint. |
| Visual Studio is missing. Blocks Flutter Windows desktop builds only. | If a Windows desktop target is added, install Visual Studio with **Desktop development with C++** and the workload defaults. [Flutter Windows setup](https://docs.flutter.dev/platform-integration/windows/setup) | `flutter doctor -v` must show a passing Visual Studio check. |
| Low available RAM and limited `C:` headroom. Limits concurrent builds and emulation. | Close idle memory-intensive apps before a build and prefer the physical phone over an emulator. Recheck disk headroom before adding SDK or asset packages. | `Get-CimInstance Win32_OperatingSystem \| Select-Object FreePhysicalMemory` and `[IO.DriveInfo]::GetDrives() \| Where-Object IsReady \| Select-Object Name,AvailableFreeSpace`. |

### Restore tools on another machine if needed

1. Install Unity Hub from Unity. Select the exact Editor release `6000.3.29f1` and include Android Build Support, Android SDK & NDK Tools, and OpenJDK. For a Hub-managed Editor use **Installs → Manage → Add modules**. Verify with `& $unityCli editors` and the module and version commands above. [Unity module installation](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/getting-started/sdksetup/install-dependencies)
2. Extract the Flutter `3.47.7` Windows SDK from the archive and add its `bin` directory to PATH. Use `flutter config --android-sdk "$sdk"` to point Flutter to the intended SDK. If the Android components are missing, use SDK Manager to add API 36, Build Tools 36.0.0 and side-by-side NDK 28.2.13676358, then review licenses with `flutter doctor --android-licenses`. Verify with `flutter --version`, `flutter doctor -v` and the NDK source-properties commands above. [Flutter Android setup](https://docs.flutter.dev/platform-integration/android/setup) · [Android side-by-side NDK installation](https://developer.android.com/studio/projects/install-ndk)
3. Install Git for Windows only if Git is missing and verify with `git --version`. Use the Gradle wrapper provisioned by Flutter and Unity’s bundled launcher for their respective projects. Verify Flutter's wrapper from `flutter_app\android` with `.\gradlew.bat --version`, using the JDK identified by `flutter doctor -v`. [Git for Windows](https://git-scm.com/install/windows)
