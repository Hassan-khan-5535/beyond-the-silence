# Local validation and build guide

Use the Unity version in [`ProjectVersion.txt`](../unity_game/ProjectSettings/ProjectVersion.txt) and the installed Android and Flutter tools in the [environment notes](ENVIRONMENT.md). Run the checks applicable to the change under the [test plan](../TEST_PLAN.md).

## Unity Editor

1. Open `unity_game` in Unity Hub. In **File → Build Profiles**, select Android and switch to it if needed. Wait for import and compilation, then review the Console for errors.
2. With Play Mode stopped, select **Tools → Beyond the Silence → Validate Project**. Search the Console for `[BTS]`. A passing run prints one success message. Each failure identifies the asset, object, or setting and suggests a repair. Save scene edits before checking them. The validator reads saved assets through preview scenes and leaves the open scene setup in place.
3. Open **Window → General → Test Runner**. Run **EditMode → Run All** for the shared contract fixtures and project validation tests. Run **PlayMode → Run All** in the Editor for the Bootstrap and Sandbox loading smoke test. Review the result of each suite and any Console errors.
4. For a manual visual check, open `Assets/BeyondTheSilence/Scenes/Sandbox.unity`, press Play, and look for the floor in the Game view. Exit Play Mode and check the Console. Use the Android procedure for the native bridge round trip.

The validator checks Bootstrap and Sandbox in the enabled build scene list, saved scenes and project prefabs for missing script components, the project-wide Input System asset, five resolved direct package versions, and the Graphics and Android URP renderer assignments. It checks a serialized string named `stableId` on scene components and project ScriptableObjects. IDs must be nonempty, trimmed, and unique across those definitions. Scene instances count toward uniqueness. Prefab templates are checked for missing scripts so a template does not count as a second instance of its scene ID.

### Optional PowerShell batch runs

Close the project in the Unity Editor first. From the repository root, use the installed Editor path on your machine. Run the commands one at a time. The Test Framework exits when it finishes and writes XML alongside the logs.

```powershell
$unity = 'D:\6000.3.29f1\Editor\Unity.exe'
$project = (Resolve-Path unity_game).Path
$logs = Join-Path $project 'Logs'
New-Item -ItemType Directory -Path $logs -Force | Out-Null

function Invoke-ProjectUnity {
    param([string[]]$Options)
    $arguments = @('-batchmode', '-nographics', '-projectPath', ('"' + $project + '"'), '-buildTarget', 'Android')
    $process = Start-Process -FilePath $unity -ArgumentList ($arguments + $Options) -WindowStyle Hidden -Wait -PassThru
    if ($process.ExitCode -ne 0) {
        throw "Unity exited with code $($process.ExitCode). Review the specified log and any test results."
    }
}

Invoke-ProjectUnity -Options @('-quit', '-executeMethod', 'BeyondTheSilence.EditorTools.ProjectValidator.RunBatch',
    '-logFile', ('"' + (Join-Path $logs 'project-validation.log') + '"'))

foreach ($mode in 'EditMode', 'PlayMode') {
    Invoke-ProjectUnity -Options @('-runTests', '-testPlatform', $mode,
        '-testResults', ('"' + (Join-Path $logs "$mode-results.xml") + '"'),
        '-logFile', ('"' + (Join-Path $logs "$mode.log") + '"'))
}
```

Check the validator success message and each XML file's result and test count. If batch mode cannot start because of licensing, graphics, or workstation limits, use the Editor menus above. Use the visual check for rendered output since the batch commands use a null graphics device. Record the actual check and outcome in each case.

### Sandbox input smoke test

Open Sandbox and enter Play Mode. Use **WASD** for movement, drag the mouse while holding its right button to look, and hold **Left Shift** to sprint. **Left Ctrl**, **E**, **F**, **Tab**, and **Esc** produce Crouch, Interact, Flashlight, Inventory, and Pause presses. Pause switches to Resume and clears movement and sprint. Release held inputs before pressing again after focus or pause changes. The readout shows movement, current and last look displacement, held Sprint, and the latest tap. Keyboard and mouse fallback is enabled for this scene in the Editor.

For a phone check, select Android in **File → Build Profiles** and use **Build and Run** on an authorized ARM64 phone. Keep Sandbox in the selected profile's scene list and open it directly by using a local profile scene list override containing only Sandbox. Drag the left joystick and right look area simultaneously, then release them separately. Current look returns to zero when the drag stops. Hold Sprint and tap the other buttons. Press Pause while holding movement, resume, and verify a fresh touch is required. Repeat after going Home and resuming through Recents. Check that every target fits the screen cutout in landscape and that touches beginning on buttons do not move the look area. Keep generated APKs under `unity_game/Builds/`.

### Sandbox player movement smoke test

In Sandbox Play Mode, the player camera faces the movement course. Move with the joystick or **WASD**, hold Sprint or **Left Shift**, and tap Crouch or **Left Ctrl** to toggle posture. Walk and sprint into the center wall, follow the walkable ramp on the left to its landing, and try the steeper ramp beside it. Walk up the four steps to the right of the wall. At the far-right canopy, approach standing, crouch to pass underneath, and try to stand. The capsule should stay crouched until it clears the canopy and receives a fresh stand press. Pause while moving or resizing, then resume and verify movement waits for fresh input. To inspect the course from above, use the Scene view or the inactive Sandbox Overview camera. Keep only one active AudioListener.

To reuse the player, place `Assets/BeyondTheSilence/Prefabs/PlayerController.prefab` at floor level with an upright, unit-scale root. Assign the scene's `MobileInputController` on the prefab instance. Tune speeds, gravity, capsule dimensions, slope limit, step offset, and footstep spacing in `Assets/BeyondTheSilence/Data/PlayerMovement.asset` or assign a separate settings asset. The motor publishes `Footstep` and `MovementNoise` events with position, gait, and noise strength after grounded movement. The Play Mode suite drives the same Gameplay actions against the authored course.

### Sandbox first-person camera smoke test

Drag the right look area on the phone or hold the right mouse button and move the mouse in Editor Play Mode. Complete a full turn, sweep up and down to both pitch stops, and move with the joystick or **WASD** while looking. Release both controls and verify the view holds steady. Confirm that crouching lowers the view. Pause and resume, then try Home and Recents on the phone. Movement and look should wait for fresh input. Check that the controls fit within the safe area in landscape.

The First Person Camera child exposes sensitivity, vertical field of view, pitch limit, and optional head bob. It defaults to a 65° vertical field of view, ±80° of pitch, and head bob disabled. Use the existing standalone Android procedure for the device check and keep the phone APK under `unity_game/Builds/`.

## Flutter shell

```powershell
Push-Location flutter_app
try {
    flutter pub get
    flutter analyze --no-pub
    flutter test --no-pub --reporter expanded
} finally {
    Pop-Location
}
```

Use `--no-pub` when dependencies have already been resolved. Look for zero analyzer issues and a passing test summary.

## Sandbox interaction smoke test

From the spawn point in Sandbox, turn right toward the low service bench. Center the crosshair on an object and use Interact (E in the Editor). Inventory (Tab) opens and closes the quest-item panel.

- Try the service shutter before collecting the key. Its locked hint should identify the missing item. The second shutter opens without a key.
- Collect the service key and spare fuse from the bench. Both names should appear once in Inventory. Try repeated presses on the pickups and on the switch. Read the maintenance note and press Interact again to dismiss it.
- Open the service shutter, walk through, and return. Both items should still be listed after using the key and after Pause/Resume. Starting a fresh Sandbox run resets the station and inventory together.
- Step out of reach or aim at scenery. Interact should leave the station unchanged. The automated Sandbox tests also place a solid obstruction directly between the camera and the key.

## Sandbox flashlight and survival smoke test

- Toggle Flashlight (F in the Editor). The HUD shows charge while the light is on. At empty charge the same lamp provides a shorter reserve beam. Use Interact on the replacement battery between the key and fuse on the service bench. A full lamp leaves the spare available.
- Sprint on open ground. On exhaustion the player walks. Release Sprint and allow stamina to recover to 25 before sprinting again. Health and stamina use a 0–100 scale.
- Pause while moving or aiming at a pickup. The simulation clock and battery drain should stop. Hold Interact across Resume and confirm the pickup remains until a fresh press. Reduced motion in the pause panel suppresses optional head bob. A connected menu host can handle Return to menu.

## Android export and device checks

Follow the [Windows export and build instructions](ANDROID_UNITY_LIBRARY.md#export-and-build-on-windows) to export Sandbox as an ARM64 Gradle project, assemble `unityLibrary-release.aar`, and build the combined Flutter debug APK. The same page includes an Editor export alternative and [device checks](ANDROID_UNITY_LIBRARY.md#verify-on-an-authorized-arm64-phone). Verify the package and ABI with `aapt dump badging <apk>` from the installed Android SDK Build Tools. Record the export, AAR assembly, APK build, and any authorized device run as separate outcomes.

## Git review and commit guidance

- Run `git status --short`, `git diff --check`, and `git ls-files --cached --others --exclude-standard`. Review changed Markdown links and Unity asset `.meta` pairs. Preserve their GUIDs.
- Run `git check-ignore -v` on representative Unity caches, test logs, exports, the AAR, the Flutter APK, local signing files, and private tracking paths. Review eligible binaries against the [asset license register](../ASSET_LICENSES.md).
- When a commit is authorized, stage the reviewed milestone paths explicitly, then inspect `git diff --cached --check` and `git diff --cached --stat`. Use a short imperative subject that describes the milestone, such as `Add Unity project validation and local smoke tests`. Include the milestone's public progress entry with its source, tests, and documentation.

## Progress log template

Add a dated entry with a descriptive milestone name to [PROGRESS.md](../PROGRESS.md). Use repository-relative links for evidence that belongs in Git and summarize results from ignored logs.

```markdown
## YYYY-MM-DD — Milestone name

- **Status** — Complete, in progress, or blocked.
- **Scope and changes** — What changed and which checks apply.
- **Evidence** — Commands or manual steps, tool and device versions where relevant,
  observed outcomes and counts, and the location of supporting logs or artifacts.
- **Blockers** — Failed, skipped, or pending checks and the condition needed to run them.
- **Rollback** — Milestone-specific files or settings to restore, including related
  Unity metadata and any build outputs to regenerate.
```
