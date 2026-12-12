# House scares and difficulty

The Difficulty Config asset lives in `Assets/BeyondTheSilence/Data/House Difficulty.asset`. Medium is the default. The profile is fixed when the scene begins so resource placement, objective reminders and battery use stay consistent for the run.

| Profile | Integration identifier | Scare cooldown | Intensity | Battery drain | Spare batteries | First aid | Extra objective guidance |
| --- | --- | --- | --- | --- | --- | --- | --- |
| Easy | `easy` | 60 to 90 s | 0.78× | 0.72× | 2 | 2 | On |
| Medium | `medium` | 35 to 60 s | 1.00× | 1.00× | 2 | 2 | On |
| Hard | `hard` | 25 to 40 s | 1.16× | 1.25× | 1 | 1 | Off |
| Extra Hard | `extra_hard` | 15 to 30 s | 1.50× | 1.55× | 1 | 0 | Off |

Cooldown ranges are targets between successful starts. Frequency and progression bias each draw within its range. A rejected site retries quickly or hands the opportunity to another eligible event. Easy gives the player more flashlight time using the established pickup locations. Extra objective guidance supplies locations for some next steps. The puzzle notes, contextual prompts, mandatory items, and the 4.5 m emergency flashlight beam remain available at every difficulty. The profile also stores enemy speed, sight, hearing, aggression, attack damage and search multipliers, and a checkpoint policy. Those fields are integration contracts for future systems. Unknown integration identifiers resolve to Medium.

In an Editor or Development Build, pause the standalone house and open **Developer difficulty**. The panel shows **Active** and **Next run**. The selected row is highlighted and marked **[Selected]**. Choose **Start new test run** to apply it immediately to a fresh run. The selection persists on that installation and defaults to Medium until changed. Resuming keeps the current run’s profile.

## Scare behavior

The director uses the run seed to initialize an independent random stream. Equal seeds repeat the schedule when supplied with equal clocks, player positions and progression. Different routes through the same seed can make different events eligible. The opening draw becomes available at 48 to 60 seconds on Easy, 28 to 40 on Medium, 20 to 32 on Hard, and 15 to 27 on Extra Hard. Standing still leaves scheduling active. Between scares, the director gives nearby visible events a brief opportunity before falling back to positional audio. It rotates across event types and observes per-event recovery. The basement uses its own metal and sound positions. Active events end on inspection, pause, backgrounding, death, escape or chase takeover.

| Event | Placement and action |
| --- | --- |
| Door slam | An open or partly open ordinary hinged door closes rapidly. Its slam cue plays when the real leaf reaches the frame. |
| Door movement | An ordinary closed room door opens using the same sweep checks as a slam. |
| Knock | Positional knocks from windows and the secret-room branch. |
| Distant footsteps | Two positional phrases advance along a short clear segment from an authored house location. Closed walls retain light audio filtering. |
| Whisper | Low positional voice from a nearby site on the listener’s floor. |
| Flicker | One soft dip in the restored hall pendant or a brief pulse in the existing upstairs sconce bulb. |
| Blackout | Brief fade of the restored hall pendant and its lens, with full state restoration. |
| Moving decoration | Small movement from an existing taper, study book or bath toy. |
| Metal disturbance | Positional scrape from the powered basement and utility area. |
| Silhouette | Temporary grounded figures across halls, rooms, bedroom approaches and staircase landings. |

Visible props use camera framing and line of sight at the start. Looking away preserves the sound and animation so the scare can finish. Walking close to an active prop or operating its door cancels the illusion. Decorations use renderer-only copies. Ordinary room doors move the original leaf, collider and navigation obstacle together. An occupied sweep stops or rejects this movement. A player can reopen a slammed door normally. The basement hatch, secret-room gates and final escape door retain their puzzle rules. The upper sconce pulse uses the existing bulb mesh and restores its material. The ground pendant retains its original scene lighting outside a temporary powered event. Baked light, ambient illumination and flashlight output continue through each effect. The `ReducedFlashing` property suppresses these two events and cancels an active lamp effect.

Future threat code can read `HorrorDirector.Difficulty`, set `SetEnemyPresence` for suspense music and heartbeat, and call `SetChaseActive` to interrupt a scare and pass in a chase origin for positional audio. Scare sites add no colliders, navigation obstacles, or runtime lights. Directed sounds use the existing Horror and Master mixer controls, a wider near-field zone and lighter occlusion than ordinary interaction sounds. Environmental beds dip slightly during a scare. All audio is bundled and previous attribution and [final polish](HOUSE_AUDIO.md#final-sound-polish-backlog) continue to apply. [Asset register](../ASSET_LICENSES.md)

## Verification

Follow the [test plan](../TEST_PLAN.md#horror-director-and-difficulty-acceptance). On the Redmi, first take the same two-minute exploration route on Easy and Extra Hard. Skip manual previews for this comparison so the diagnostics count scheduled scares only. Walk the entrance hall and kitchen, then go upstairs and return. Repeat on Medium and Hard, using the same graphics preset, audio volume and pace. Record the first cue, the events you could hear or see, and any interruptions. Check Standard and Low during separate outings.

To preview an individual scare, position the player before pausing, open **Horror diagnostics**, pick a cue, and tap **Resume**. The director waits about two seconds, then tries for up to eleven seconds to find a valid position. Check the diagnostics for the latest trigger or rejection. Open the ordinary door before a slam preview, then step clear of the swing. Start with a closed door to preview supernatural opening. Look toward the target from two to six meters away. For decoration movement, aim at the dining taper or study book. For a silhouette, look down the front hall, along the upper corridor, across a landing, or into the open child bedroom. For metal, stand at the foot of the basement stairs. Restore power and stand in the ground hall for the flicker and blackout. Pause or go Home during one, then check that the pendant returns to its powered state.

The Developer Build logs the seed, active profile, gameplay timestamp, route or preview source, site, mixer volume, and result. ADB can queue a single safe preview on a standalone cold start using `am start -S --es bts.horror.preview Knock` with the house activity. This preview uses the same eligibility checks as the pause-panel controls. The full offline escape, speaker audibility review and physical Flutter return remain separate device checks.


## House-wide coverage and runtime evidence

| Area | Added coverage |
| --- | --- |
| Ground floor | Living room window, dining passage, kitchen floorboards, guest bedside, bathroom, both ordinary room doors, staircase approach, and living room and kitchen silhouettes. |
| Upper floor | All five ordinary doors, east and west halls, stair landings, bath, stores, study, bedroom doorway and interiors, portrait movement and the landing sconce. |
| Basement | Stair foot, return corridor, both storage and utility sides, position-specific knock, whispers, footsteps and metal, and additional silhouettes. |

The director reports a completed event after a minimum measured exposure. Visual events sample framing and line of sight. Audio checks use a live voice, enabled mixer gains and estimated listener attenuation. These checks measure playback conditions. Physical listening determines whether the result was audible and convincing on the Redmi.

For the five-minute Extra Hard check, reserve one pass for the ground-floor route, upper landing and basement after restoring power. Use a separate five-minute pass upstairs through the landing, both halls, the bedroom doorways and the study. Include a stationary listening interval upstairs. Keep the natural pacing pass free of previews and note the event time, location and what was visible or audible.

## Final polish backlog

- Fine-tune scare intensity, cue variation and recovery intervals by floor and difficulty using longer play sessions, with particular attention to Extra Hard.
- Refine scare sound quality, spatial balance and cue variation on headphones and the Redmi speaker. Keep the existing footsteps, Foley, breathing and heartbeat work in the [sound polish backlog](HOUSE_AUDIO.md#final-sound-polish-backlog).
- Refine silhouette poses, proportions, contrast and appearance timing in hallways, doorways and dark rooms. Retain grounded placement and reliable exposure checks.

The separate upstairs-only Redmi pass, full offline escape, phone-speaker audibility review and physical Flutter return remain pending. [Verification record](../PROGRESS.md#2026-12-12--horror-development-milestone-approved)
