# Roadmap

These milestones define dependencies and acceptance evidence. No future chapter starts before every prerequisite milestone and preceding chapter has passed its required checks. Record the evidence and unresolved blockers in [PROGRESS.md](PROGRESS.md).

| Milestone | Depends on | Pass criteria |
| --- | --- | --- |
| Environment and repository | Existing machine and starter projects | Tool versions and limits recorded, projects preserved, Flutter baseline tests pass, repository rules verified |
| Unity gameplay foundation | Environment and repository | Player controls, interaction, checkpoint persistence, and chapter transitions pass in the Editor. Unity builds and launches on an authorized Android device. |
| Flutter shell integration | Environment and repository, a runnable Unity player | Combined Android APK builds and launches offline. Launch, pause, resume, back navigation, and return to shell pass on device. |
| Chapter 1 vertical slice | Gameplay foundation and Flutter shell integration | A player completes the chapter on Android from a fresh start and from a checkpoint. Required interactions, captions, failure recovery, and runtime budgets pass. |
| Chapter 2 | Chapter 1 passed | Sound-based stealth, hiding, and hospital puzzle pass the chapter gate. |
| Chapter 3 | Chapter 2 passed | Tunnel routing, pump puzzle, and all eligible event variants preserve progression. |
| Chapter 4 | Chapter 3 passed | The relay puzzle is solvable with captions and the encounter preserves checkpoints and escape routes. |
| Chapter 5 | Chapter 4 passed | Shelter evacuation, evidence state, and resume behavior pass the chapter gate. |
| Chapter 6 | Chapter 5 passed | All three endings are reachable through their intended conditions and stable after reloading. |
| Android release candidate | All six chapters passed | Complete offline playthrough, packaging, performance, save compatibility, accessibility, and asset license review pass. |

Each chapter inherits the [test plan](TEST_PLAN.md). Track open issues while independent prerequisites are in progress. A missing prerequisite or a failed mandatory check blocks the dependent chapter.
