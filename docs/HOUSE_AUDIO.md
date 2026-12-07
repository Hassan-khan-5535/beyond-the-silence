# The Forgotten House audio

The chapter owns a scene-scoped HouseAudio component. It uses the existing listener, motor footsteps, player vitals and interaction outcomes. Player cue variation has its own random state. The puzzle seed and item placement never read it.

The three floor beds crossfade using player height and the basement approach. Rain is positioned at windows. The basement drip and metal beds, attic creaks and powered hall hum originate from fixed positions. Short cues use distance attenuation and a single occlusion check when needed. Long positional beds refresh their low-pass and attenuation targets roughly four times per second while audible. The rattle and creak beds are edited recordings with fixed timing.

## Mixer and integration

Master, Ambient, Music, Player, Interactions, Horror and UI each have an exposed volume fader. Pause → Audio provides sliders and asset credits. Settings are normalized from 0 to 1, stored in Unity PlayerPrefs, and applied with fades. A future shell adapter can call HouseAudio.SetVolume and SaveVolumes. Closing the scene releases its sources, and the existing menu action stops audio before forwarding a return request.

Horror and enemy systems can call HouseAudio.PlayHorror with a HouseCue and a world position and use SetMusicTension for the tension bed. Cue playback returns whether a voice was available. The existing environment and player cues operate during normal exploration. The future horror cues require an explicit call.

The source pool has ten reusable one-shot voices. Short clips are imported as Vorbis and decompressed for playback. Long floor, weather, and authored Foley beds stream; shorter loops are compressed in memory where appropriate. The positional recordings are mono. No content requires a network connection. [Asset credits](../ASSET_LICENSES.md#the-forgotten-house-audio)

## Physical listening checks

Play offline in Standard and Low. Compare the parlor, upstairs washroom and basement footsteps, and use sprint and crouch to check effort, breathing and pulse. Test power, entry, exit and all puzzle feedback. Listen through a doorway and from the other landing for levels and direction, including rain and basement water. Sweep all seven volume sliders, pause and resume, use Home and Recents, then return to the game. Record headset and phone-speaker results and a continuous frame-timing trace during an escape. The Editor checks verify cue dispatch, spatial routing, volume and lifecycle state. Speaker balance and listening comfort depend on the physical test.

## Final sound polish backlog

- Replace or refine the surface-specific footsteps so wood, tile, and concrete sound convincing at each gait.
- Improve interaction Foley, especially cues that share recordings or sound too similar.
- Tune breathing and heartbeat audibility on the phone speaker and headphones at comfortable playback levels.
- Refine mix balance, variation and horror atmosphere during a full escape.
- Run a final sound-quality review on headphones and mobile speakers.

The current follow-up uses the existing recordings and mix groups. The longer movement hold, earlier fatigue onset, stronger gain and quicker fades apply only to the two player loops. Both are non-positional and follow the Player and Master faders.
