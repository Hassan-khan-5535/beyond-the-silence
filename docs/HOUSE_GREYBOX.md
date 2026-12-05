# The Forgotten House floor plan and walkthrough

Open the house scene in the pinned Unity Editor and enter Play Mode. On a touch device, tap a visible nearby object, aim and tap its interaction prompt, or use Interact. The prompt operates the target displayed when the tap began if the crosshair still has a clear view of it at release. Drag in the look area to turn. All three interaction methods use the same 2.5 m reach, obstruction and puzzle checks. Use the on-screen buttons for the front keypad. [House scene](../unity_game/Assets/BeyondTheSilence/Scenes/Chapter01_House.unity)

## Floor plan

Positive Z is north. The main house occupies its original 16 × 12 m footprint. The west dining wing adds 6 m of width, and the east service-stair enclosure adds 3.4 m. The upper floor is 3.5 m above the entrance. The basement floor is 2.16 m below it.

| Level | Rooms and connections |
| --- | --- |
| Ground | The entrance leads to the main hallway, with the living room and kitchen to the west and the guest bedroom and bathroom to the east. The living room, kitchen, and dining room form a loop. The dining room has the main stair. The guest bedroom leads to the service stair. The north hall retains the fuse box and locked basement door. |
| Upper | The main stair reaches the west landing, and the service stair reaches the east landing. The cross-hall gives access to the master bedroom, children's room, and study to the south and the bathroom and storage room to the north. The landings connect through the hall, providing two ways back down. |
| Basement | The original stair opens into the utility corridor. The storage area to the west and the electrical room to the east both connect around the back to the secret room. The player can enter via one room and return via the other. The original basement door remains the connection to the ground floor. |

The two upper stairs each have twenty 0.175 m risers, 0.30 m treads, and roughly 2.2 m clear width. The original basement stair retains twelve 0.18 m risers and 0.40 m treads. New interior doorways are roughly 2 m wide and 2.22 m high. Rails and solid side walls bound the stairs and landings.

## Objective route

1. Pick up the flashlight at the entrance. Search the lower living spaces and the upper floor for the fuse and basement key. Each seed assigns exactly one pickup to each floor. Four ground-floor sites cover the living room, kitchen, bathroom, and dining sideboard. Four upper sites cover the master dressing table, children's toy chest, study desk, and storage sorting table. The current objective gives the relevant floor.
2. Read the kitchen maintenance note. Open the north hall fuse-box cover and insert the fuse into the empty slot. Operate the breakers in order 2, 1, 3 to restore power. A wrong switch resets the sequence and leaves the fuse installed.
3. Read the dining sideboard ledger for the study drawer combination. Unlock the drawer and take the small compartment key. Read the letter inside for the location of the false panel in the ground-floor bathroom wash cabinet. Open the cupboard and unlock the false panel to find the missing diary page.
4. Use the existing key at the basement door once power is restored. Follow either basement utility route to the secret room. The diary on the writing table gives the first and last PIN digits, 4 and 7. The loose page gives the middle digit, 1.
5. Return to the entrance after recovering both pieces. Enter 417 and step onto the landing. Restart clears the run. A nonnegative seed on HouseObjectives repeats key, fuse, battery and study combination selection.

The previously observed run took about four minutes in the original layout. The expanded interaction build logged a **9:03** escape on the Redmi Note 9S. The tester completed the puzzle expansion and estimated 10–15 minutes. A recorded first-time completion time remains part of release verification. [Progress](../PROGRESS.md)

## Navigation and anchors

The existing House geometry NavMeshSurface bakes from its child physics colliders at 0.1 m voxel size. Interior door openings, all three stairs, the upper floor loop, and both basement approaches to the secret room share this baked surface. The guest bedroom, both bathrooms, upstairs bedrooms, study, and upper storage have hinged doors. They can be operated from either side without a key and carve the doorway while closed. The ground-floor leaves swing away from the person opening them. Upstairs leaves swing into the rooms to keep the narrower hall clear. A closing leaf reverses if a character is in its swing. The living, dining, and kitchen connections stay open. The front and basement gates keep their existing puzzle requirements.

Hiding markers sit in the living room, guest bedroom, beside the master wardrobe and storage crates, and behind the basement storage furniture. Event anchors mark the dining and children's windows, upper landing, electrical room, and secret room. Patrol points connect the dining room, upper landings and hallway, and both branches of the basement loop. These are authored markers for future work. Existing fixture and pickup IDs are preserved.

## Furnishing and lighting

The dining table and chairs, beds, desk, washstand, tub, storage crates, electrical cabinet, and secret writing table give rooms distinct uses. Curtains, boarded windows, worn surfaces, an existing cottage print, and the darker utility rooms carry the established atmosphere. The expansion uses the approved prefab and material library plus project-authored geometry. [Asset manifest](HOUSE_ASSET_MANIFEST.md)

The ground-floor pickups sit on a parlor table, the kitchen counter, the wash cabinet, or the dining sideboard. All eight candidate positions are measured at their support surfaces. The flashlight rests on the entry table and the diary and loose papers rest on the secret-room desk. The dining table and chairs leave a wider wall-side aisle, the upstairs sorting table sits farther inside storage, and the basement crate clears the east utility turn. The study drawer has a moving tray for the key and letter. The ground bathroom cupboard opens onto a false panel with a loose page resting on its ledge. Optional letters sit on the toy chest and sorting table. One spare battery chooses the dining sideboard or kitchen counter; a second chooses the master dressing table or sorting table. First-aid cases sit on the ground bathroom countertop and upper washstand. The moving puzzle fixtures and supply actions expose events for future sound work.

The living-room sofa sits beneath the window on the solid part of the west wall. The guest bed's headboard faces the south wall, leaving the approach to the service stair clear. Both ground-floor pictures are mounted on solid walls clear of the newer door openings.

The house uses baked room lights, lightmaps, and probes. The flashlight and power-restored hall light remain the only realtime gameplay lights. Standard and Low use the same 256 px hard-shadow flashlight, with an 8 m full beam and 4.5 m reserve. Low uses 80% of the Standard linear render scale. The graphics setting persists and the touch UI remains at native resolution.

## Realistic furnishing pass

The guest, master and children's beds, dining and study chairs, upper study bookshelf, basement secret-room rack, and selected storage crates use licensed textured meshes. Their meshes rest at the existing floor level and fit within the original footprints. The original collision proxies, pickup supports, navigation asset and puzzle wiring remain in service. The static lighting was rebaked with the existing house settings. [Model and placement inventory](HOUSE_ASSET_MANIFEST.md#realistic-furnishing-pass)
