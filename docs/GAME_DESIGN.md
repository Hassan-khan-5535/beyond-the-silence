# Game design

## The Forgotten House

The initial release is one complete abandoned-house chapter for Android, designed for an offline playthrough of approximately 10–15 minutes. The player explores in first person, solves three connected environmental puzzles, and escapes. Each solution provides access, an item, or information needed for the next step. Opening the exit and leaving the house completes the chapter.

The three levels give the search a progression from domestic rooms to the private upper floor and the basement utility areas. One seeded pickup lies on each inhabited floor. The dining and service stairs form a circuit through the upper hall. Two routes lead from the basement utility corridor to the secret room where the player finds the final clue. [Floor plan and objective route](HOUSE_GREYBOX.md)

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
