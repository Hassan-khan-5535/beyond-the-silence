# Game design

## The Forgotten House

The initial release is one complete abandoned-house chapter for Android, designed for an offline playthrough of approximately 10–15 minutes. The player explores in first person, solves connected environmental puzzles, and escapes. Each solution provides access, an item, or information needed for the next step. Opening the exit and leaving the house completes the chapter.

The three levels give the search a progression from domestic rooms to the private upper floor and the basement utility areas. One seeded pickup lies on each inhabited floor. The dining and service stairs form a circuit through the upper hall. Two routes lead from the basement utility corridor to the secret room where the player finds the main diary. A loose page on the ground floor completes its clue. [Floor plan and objective route](HOUSE_GREYBOX.md)

## Chapter puzzles and supplies

- The dining-room ledger gives the seed-specific combination to the study drawer. The drawer contains a small key and a letter pointing to the false panel inside the downstairs wash cabinet. Opening the cabinet and unlocking its panel reveals the missing diary page.
- The kitchen maintenance note gives the order for the three numbered hall breakers. Install the existing seeded fuse, then operate the switches. An incorrect switch restarts the sequence with the fuse still installed. Hall power and the seeded basement key are both needed for basement access.
- The diary gives the first and last keypad digits. The recovered page gives the middle digit. The front keypad is available after power restoration and recovery of both pieces. Inspect the diary again to read the entries together.
- Optional letters reveal fragments of the household's history and use a distinct prompt. Spare batteries have separate seeded site groups and can refill the beam through inventory. First-aid cases are optional and restore up to 35 health per case. The inventory disables use at full health or charge. The reserve beam remains available when the battery is depleted.
- Puzzle objects retain stable IDs for future checkpoint work. A future checkpoint needs to retain the run seed, gathered and spent supplies, fuse installation, solved breakers, unlocked drawer, open compartment, and recovered evidence.

## Player and threat

- Use the existing touch input and player movement for the first-person view, walking, sprinting, and crouching. Add a flashlight for exploration, an inventory for puzzle items, health for damage and death, and stamina for sustained sprinting.
- Give one supernatural enemy a readable chase and a way for the player to break pursuit by hiding. Provide reachable hiding spots and clear feedback when the threat has passed.
- Vary selected horror events and jump scares with authored triggers, cooldowns, and safe zones. Keep required clues, hiding routes, and the escape objective available across event variations.
- Build a tension cycle with realistic spatial sound effects, environmental ambience, a heartbeat cue, and adaptive background music that follows exploration, threat, and recovery. Provide captions or visual equivalents for sounds needed to play.

## Presentation and recovery

- Build a coherent house from realistic 3D models and textures optimized for Android. Reuse rooms, props, materials, and textures where appropriate. Profile representative rooms, chase routes, flashlight use, and scares against the stable 30 FPS target on the Redmi Note 9S.
- Save at authored checkpoints so the player can resume, retry after death, and complete the escape. Restore the puzzle items, solved state, and player state required to continue.
- Present a polished Flutter main menu with Start, Continue when a checkpoint exists, and essential settings for audio, look sensitivity, and captions. Use the existing bridge for launch, settings, and return to menu.

The remaining five chapters, branching endings, and advanced systems are deferred. [Original Greyhaven vision and future expansion](FUTURE_EXPANSION.md) · [Delivery roadmap](../ROADMAP.md)
