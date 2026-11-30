# Android Unity library smoke test

The Flutter shell opens Unity's full-screen Android Activity in a separate process. The export contains only Sandbox. The Unity scene acknowledges readiness before receiving a small JSON payload from its launch intent. **Return to menu** unloads Unity and returns an Activity result to Flutter over the platform channel. This is a debug integration check.

## Export and build on Windows

Use the pinned Unity and Flutter installations in the [environment notes](ENVIRONMENT.md). Unity compiles its ARM64 library with its bundled NDK r27c and JDK 17. The Flutter host consumes the resulting AAR and keeps its existing Android toolchain.

Close the Unity project before running the batch export. From the repository root in PowerShell, adjust the Editor path for your machine and run:

```powershell
$editor = 'D:\6000.3.29f1\Editor'
$project = (Resolve-Path -LiteralPath 'unity_game').Path
$exportLog = Join-Path $project 'Logs\SandboxLibraryExport.log'
New-Item -ItemType Directory -Path (Split-Path -Parent $exportLog) -Force | Out-Null
$unity = Start-Process -FilePath (Join-Path $editor 'Unity.exe') -PassThru -Wait -ArgumentList @(
    '-batchmode', '-nographics', '-quit', '-projectPath', ('"' + $project + '"'),
    '-buildTarget', 'Android', '-executeMethod', 'BeyondTheSilence.ExportSandboxLibrary.Run',
    '-logFile', ('"' + $exportLog + '"')
)
if ($unity.ExitCode -ne 0) { throw "Unity export failed. See $exportLog." }

$androidTools = Join-Path $editor 'Data\PlaybackEngines\AndroidPlayer'
$export = Join-Path $project 'Builds\SandboxLibrary'
$previousAndroidHome = $env:ANDROID_HOME
try {
    $env:ANDROID_HOME = Join-Path $androidTools 'SDK'
    $java = Join-Path $androidTools 'OpenJDK\bin\java.exe'
    $gradle = Join-Path $androidTools 'Tools\gradle\lib\gradle-gradle-cli-main-9.3.1.jar'
    & $java -classpath $gradle org.gradle.launcher.GradleMain -p $export --no-daemon --max-workers=2 :unityLibrary:assembleRelease
    if ($LASTEXITCODE -ne 0) { throw 'Unity AAR assembly failed.' }
} finally {
    $env:ANDROID_HOME = $previousAndroidHome
}

Push-Location flutter_app
try {
    flutter build apk --debug --target-platform android-arm64
    if ($LASTEXITCODE -ne 0) { throw 'Flutter debug APK build failed.' }
} finally {
    Pop-Location
}
```

The host reads `unity_game/Builds/SandboxLibrary/unityLibrary/build/outputs/aar/unityLibrary-release.aar`. The generated Gradle project, AAR and Flutter APK are ignored by Git. Re-export and reassemble the AAR after changing Sandbox or its Unity scripts.

## Verify on an authorized ARM64 phone

1. Use `adb devices -l` to confirm the phone is in the `device` state. Install `flutter_app/build/app/outputs/flutter-apk/app-debug.apk` using `adb install -r`.
2. Open **Beyond the Silence** and tap **Launch Unity**. Confirm Unity fills the screen and displays the Sandbox floor and the JSON payload containing `"message":"Started from Flutter"`.
3. Tap **Return to menu** in Unity. Confirm that the Flutter home screen shows **Returned from Unity**.
4. Launch again. Verify Android back navigation and pause and resume. For log evidence, run `adb logcat -d -s SandboxBridge Unity` and look for readiness, the displayed payload and `return_to_menu`.

[Unity 6.3 Android library documentation](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/developing/unityasa-library) · [Flutter platform channels](https://docs.flutter.dev/platform-integration/platform-channels)
