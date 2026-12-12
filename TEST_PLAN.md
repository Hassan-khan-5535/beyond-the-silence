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

## Final environmental dressing acceptance

Compare the same camera, render scale and flashlight state across each pair in the local house review gallery. Check both bathrooms, both bedrooms upstairs, the guest room, study, landings, storage, kitchen, dining room, parlor, hall, basement branches and secret room. Compare the powered and unpowered pendant at the fuse box. A wrong breaker sequence must leave the lens dark. The completed sequence should illuminate the opal lens and the existing hall light together.

Run the project validator and both Unity test platforms against the Android project. The five seeded escape cases cover the new lens assertions as part of the existing puzzle route. Compare serialized stable IDs, original colliders, light settings, puzzle components and the baked navigation data against the approved baseline. Check the Redmi build by SHA-256, and distinguish a stationary SurfaceFlinger sample from a timed physical escape.

## Lighting and enclosure acceptance

Compare the corrected house against the preceding dressing build at the same camera pose and render scale. Check visible materials, floor contact, frame fit, and routes with the flashlight both off and on. Use the in-game camera background in the appearance captures. Use a saturated diagnostic clear colour on the separate test camera to detect rendering gaps. Cover stair feet, mid-flights and landings in both directions, including views towards the basement soffit. Inspect the original collision and navigation data alongside the rendered enclosure.

On the Redmi, check the restored pendant and both graphics presets during a full physical escape. Capture the SurfaceFlinger timestamps and retain foreground, lifecycle and completion evidence with the results. Report long presentation gaps and whether they coincide with focus changes or interruptions.

## House audio acceptance

Use a fresh run with headphones, then repeat representative rooms on the phone speaker. Check wood, tile and concrete at normal and sprint pace and while crouching. Listen for the fatigue breathing and pulse, and verify that the electrical hum begins only after the breaker sequence. Use both stairs to assess the floor crossfades. Check that the ray-tested muffling opens up after passing a closed door.

Run the Android-target project validator and the full Edit Mode and Play Mode suites. Verify the five seeded escape routes and the route's cue assertions. Verify the in-game sliders, foreground and pause behavior, offline playback, and a complete physical escape with frame timing on the Redmi Note 9S. [Audio verification notes](docs/HOUSE_AUDIO.md#physical-listening-checks)

## Horror Director and difficulty acceptance

Run the project validator and both Unity suites against the Android target. Verify the five established Medium routes plus at least one complete seeded route on each other difficulty. Compare the original scene component records, all 55 stable IDs and the baked navigation asset against the accepted checkpoint.

Verify deterministic selection with matching seed and inputs, variation across seeds, profile pacing, eligibility and recovery. Exercise all ten event types. Confirm that there is only one active scare, that a chase or inspection can interrupt one, that both electrical events require power and that interruption or normal completion restores the pendant. Test reduced flashing and check that the flashlight works throughout.

On the Redmi Note 9S, verify the developer selector and capture sustained presentation timing while exploring all three floors, including a scare under Standard and Low. Record the APK size, thermal state, relevant lifecycle behavior and any unverified event or phone interaction. [Scare and difficulty guide](docs/HOUSE_HORROR.md)

For physical scare tuning, compare the same opening route on all four profiles and retain timestamped triggered and completed logs alongside what the player actually heard and saw. Exercise the ten individual preview controls separately from natural pacing. Check the persisted highlight, the active and next-run labels, and profile application after choosing **Start new test run**. Record Android launch-preview results separately from a player-controlled walkthrough.

Run separate five-minute Extra Hard passes for all three floors and for upstairs alone, including stationary listening. Record cooldown targets, successful start intervals, site names, floors, and rejection reasons. Test all seven room doors from fully open, partly open and closed positions. Repeat with an occupied sweep and confirm the collider and navigation obstacle follow the real leaf. Check upstairs hallway, landing, bedroom doorway and interior silhouette sightlines, plus the powered lamp and reduced-flashing safeguards.

To capture the four upstairs verification views, run the focused Play Mode test `UpstairsSilhouettesAreVisibleInHallLandingDoorwayAndBedroom` with `BTS_CAPTURE_SCENES=1`. Keep screenshot rendering separate from synthetic touch tests. The PNGs are written to the ignored Unity logs directory.
