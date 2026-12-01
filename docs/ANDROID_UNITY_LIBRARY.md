# Android Unity library smoke test

The Flutter shell opens Unity's full-screen Android Activity in a separate process. The export contains only Sandbox. Android passes a per-launch callback endpoint to Unity's Activity and passes a command endpoint back on readiness. Kotlin links that transport to the Flutter method channel `com.beyondthesilence/sandbox`.

## Versioned message contract

```json
{"version":1,"requestId":"flutter_1","type":"applySettings","payload":{"audio":"on","settings":{"version":1,"audioEnabled":true,"difficulty":"standard"}}}
```

Every message carries an integer `version`, a `requestId` of 1–64 ASCII letters, digits, underscores, or hyphens, a case-sensitive `type`, and a JSON object `payload`. The transport accepts up to 4,096 characters per message. Unity generates its own IDs for events. `ack` and `error` echo the request ID. An error without a usable incoming ID uses `invalid_request` and is uncorrelated. Payload readers ignore extra fields.

| Direction | Type | Payload |
| --- | --- | --- |
| Unity → Flutter | `ready` | `scene: Sandbox` and a versioned `progressSummary` when Unity can provide a snapshot. Commands can begin. |
| Flutter → Unity | `applySettings` | `audio: on` or `off` with optional typed `settings`. Sandbox validates the settings and applies audio to the Unity listener. |
| Flutter → Unity | `startGame` | `scene: Sandbox`, a nonempty `message` of at most 120 characters, and `outcome: none`, `complete`, or `die`. |
| Unity → Flutter | `ack` | Acknowledges a validated request. |
| Unity → Flutter | `error` | `code` identifies a rejected request, such as `unsupported_type`, `invalid_settings`, or `duplicate_request`. |
| Unity → Flutter | `gameStarted` | `scene: Sandbox`. |
| Unity → Flutter | `progressUpdated` | `scene: Sandbox` and integer `percent` from 0 to 100. |
| Unity → Flutter | `chapterCompleted` | `scene: Sandbox`. Emitted for the mock completion outcome. |
| Unity → Flutter | `playerDied` | `scene: Sandbox` and `reason: mock`. Emitted for the mock death outcome. |
| Unity or Android Activity → Flutter | `returnToMenu` | `reason: button` or `back`. Flutter reports the return after Android finishes unloading Unity and delivers the Activity result. |

Each launch has its own readiness, command, and callback state. A second launch is rejected while one is active. Commands sent before readiness fail immediately. Unity rejects repeated request IDs and limits its request history to 256 entries per launch. Flutter ignores duplicate or late callbacks and discards invalid envelopes. Android allows 45 seconds for Unity startup and 8 seconds for Back or unload to finish. Flutter allows 50 seconds for readiness and 5 seconds for native calls and command replies. An active Sandbox session can remain open indefinitely.

See the [campaign and local data contract](../ARCHITECTURE.md#campaign-and-bridge-contract) for the summary and settings fields, ownership, and cache reconciliation.

## Engine lifetime and Android behavior

- Android launches one Unity Activity in the `:unity` process. Returning to Flutter unloads the player and finishes the Activity. A later launch starts a new session and waits for a new `ready` event. The host treats unload as terminal for that session. Unity can keep memory after unload until its process exits. [Unity Android library lifecycle](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/developing/unityasa-library)
- Backgrounding an active Sandbox uses the Unity Activity's normal pause and resume callbacks. Return through Android Recents to resume the same session. If Android reclaims a process, the bridge does not restore its state.
- Android Back before readiness cancels the launch. The Activity intercepts Back before Unity's view can consume it. Once ready, the Activity emits the menu event and unloads Unity through the same return path as the on-screen button. A timed-out return closes the Activity and reports failure.
- The Unity Activity requests Android audio focus while resumed and releases it on pause. Unity mutes on focus loss or ducking and restores audio on gain if the current setting allows it. [Android audio focus](https://developer.android.com/media/optimize/audio-focus)
- Both activities request sensor landscape. Unity renders in its own full-screen Activity. Android can override orientation requests on large screens. [Android orientation behavior](https://developer.android.com/about/versions/16/behavior-changes-16)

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

### Export from the Editor

If batch Unity export is unavailable, open the project with the pinned Editor and select an Android Build Profile. In that profile, use a scene list override containing only `Assets/BeyondTheSilence/Scenes/Sandbox.unity`. Confirm Sandbox contains the **Library smoke test** object with `SandboxLibraryDemo`. Set the Android player application entry to **Activity**, target API to **36**, and verify IL2CPP with ARM64 selected. Enable **Export Project** in the Android profile, choose **Export**, and select `unity_game/Builds/SandboxLibrary`. Restore the previous profile and any temporarily changed player settings when the export finishes. Review the source diff for incidental Editor changes, then run the Gradle AAR assembly and Flutter APK commands above.

## Verify on an authorized ARM64 phone

1. Use `adb devices -l` to confirm the phone is in the `device` state. Install `flutter_app/build/app/outputs/flutter-apk/app-debug.apk` using `adb install -r`.
2. Open **Beyond the Silence** and tap **Launch Unity**. Confirm Unity fills the screen and displays the Sandbox floor and the JSON payload containing `"message":"Started from Flutter"`.
3. Tap **Return to menu** in Unity. Confirm that the Flutter home screen shows **Returned from Unity**.
4. Launch again, press Home while Sandbox is visible, and restore it through Recents. Confirm the payload is still visible. Press Android Back and confirm Flutter shows **Returned from Unity**.
5. In a Flutter debug build, open **Bridge diagnostics**. Select **Test invalid message**, return from Sandbox, and confirm the list shows `error · … · unsupported_type` followed by successful settings and start acknowledgments. The mock outcomes exercise `chapterCompleted` and `playerDied`. The diagnostics screen is only available in debug builds.

For log evidence, run `adb logcat -d -s SandboxBridge Unity` and look for Unity readiness, ACKs, pause and resume entries, and the Flutter Activity result.

[Unity 6.3 Android library documentation](https://docs.unity.com/en-us/engine/6000.3/manual/platform-specific/android/developing/unityasa-library) · [Flutter platform channels](https://docs.flutter.dev/platform-integration/platform-channels)
