# Roadmap

The Android launch is **The Forgotten House**, one complete offline abandoned-house chapter designed for approximately 10–15 minutes of gameplay. The target is stable **30 FPS on the Redmi Note 9S**. Record the evidence and unresolved blockers in [PROGRESS.md](PROGRESS.md).

## Initial release scope

- First-person movement with a flashlight, inventory, health, and stamina.
- Three connected puzzles that lead to a complete escape objective, with checkpoint saving, death, retry, and chapter completion.
- One supernatural enemy with chasing and hiding, plus bounded randomized horror events and jump scares.
- Realistic 3D models and textures optimized for Android, spatial sound effects, environmental ambience, heartbeat, and adaptive background music.
- A polished Flutter main menu and essential settings. Use the existing native bridge to launch the Unity chapter and return to the shell.

## Delivery milestones

| Milestone | Depends on | Acceptance evidence |
| --- | --- | --- |
| Camera controller | Verified Sandbox mobile look input and player movement | First-person yaw and bounded pitch use the existing Look input. The view follows crouch height and stays still when paused. Touch and Editor fallback work without movement regressions. Passed in Sandbox in the Editor and on the Redmi Note 9S. |
| Player interaction and survival | Camera controller | The player can interact, use the flashlight, manage puzzle items, take damage, and sprint with stamina in the house test environment. |
| House escape and recovery | Player interaction and survival | Three connected puzzles lead to escape. Checkpoint restore, death, retry, and completion work from fresh and resumed runs. |
| Threat, sound, and house polish | House escape and recovery | One enemy can chase the player and lose them at valid hiding spots. Bounded scares preserve progression. Spatial effects, ambience, heartbeat, and adaptive music support the chapter. Realistic house assets fit the Android performance target. |
| Flutter menu and Android integration | House escape and recovery, existing Flutter–Unity bridge | The shell presents Start, Continue when a checkpoint exists, and essential settings. The combined app launches the house offline and passes launch, pause, resume, Android Back, and return-to-menu checks. |
| Android launch candidate | Threat, sound, and house polish, plus Flutter menu and Android integration | A release candidate passes full offline play and checkpoint recovery on the Redmi Note 9S, meets the 30 FPS target, and passes packaging, accessibility, and asset license checks. |

The mobile input system, player controller, Flutter–Unity bridge, campaign contracts, and project validator are the implementation baseline. Use the installed packages while they meet the release requirements. Run the validator and focused Editor tests during iteration. Reuse compatible build artifacts and schedule new Android builds when a change needs device evidence or reaches an integration or release gate. Follow the [test plan](TEST_PLAN.md).

Final sound polish includes more convincing footsteps and interaction Foley, clearer breathing and heartbeat, improved balance and variation, and a full headphone and phone-speaker listening review. [House audio backlog](docs/HOUSE_AUDIO.md#final-sound-polish-backlog)

Final horror polish covers scare intensity, positional cue quality and silhouette appearance. [House horror backlog](docs/HOUSE_HORROR.md#final-polish-backlog)

The house scare and difficulty foundation belongs to the threat milestone. The four house profiles expose integration settings for the future enemy, checkpoints and Flutter selection. [House scares and difficulty](docs/HOUSE_HORROR.md)

## Future expansion

Five additional chapters, cross-chapter progression, branching endings, and advanced nonessential systems are deferred. Each expansion chapter stays gated on the launch chapter and its preceding dependencies. The [future expansion plan](docs/FUTURE_EXPANSION.md) preserves the original six-chapter vision and endings.
