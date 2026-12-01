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
