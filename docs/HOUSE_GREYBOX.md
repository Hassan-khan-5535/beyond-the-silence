# The Forgotten House greybox

Open `Assets/BeyondTheSilence/Scenes/Chapter01_House.unity` in the pinned Unity Editor and enter Play Mode. The scene shares the player prefab, input actions, touch canvas and survival HUD with Sandbox. Aim the crosshair and press Interact to use items and fixtures. Use the keypad buttons on screen.

## Floor plan

Positive Z is north. Coordinates are in metres.

```text
                              North
                 Basement and diary (Z 22)
                               |
                12 steps, down 2.16 m
                               |
                      Locked door (Z 12)
                        Hall fuse box
     +------------------+--------------+-------------------+
     | Kitchen          |              | Bathroom          |
     | Item site       +-- Hall north +-- Item site       |
     |        |         |              |                   |
     |   shared door    |      |       +-------------------+ Z 6
     |        |         |              | Bedroom           |
     | Living room      +-- Hall south +-- Hiding anchor   |
     | Item site, hide  |              |                   |
     +------------------+-- Entrance --+-------------------+ Z 2
                        | Spawn, light |
                        +-- Exit/keypad+ Z 0
                           Escape landing
```

The main footprint is 16 × 12 m. Ground-floor doorway openings are 2 m wide and 2.3 m high. The stair bay has twelve 0.18 m risers, 0.40 m treads and 2.8 m of clear width. Walls, treads, doors, floors and the escape landing rails use box colliders.

## Access graph

- The entrance leads to the hallway. The south hall opens to the living room and bedroom. The north hall opens to the kitchen and bathroom. The living room connects directly to the kitchen, closing the chase loop through the hall.
- Pick up the flashlight beside the entrance. The living room, kitchen and bathroom provide candidate sites for the fuse and key. A seeded selection places them in two distinct sites. All three sites are accessible from the entrance before restoring power.
- Use the fuse box at the north end of the hall to restore power. The basement door requires both power and the key. It stays open after unlocking, and the stairs provide a continuous return path from the diary.
- Read the diary in the basement, then return to the entrance and enter its three digits on the front keypad. Step through the open front door onto the landing to complete the run. Restart reloads the scene, resets the timer and inventory, and starts a fresh seed by default.

Scene objects expose stable `house.*` IDs for fixtures, pickup sites, hiding anchors and the escape threshold. Essential items remain in inventory throughout the run. The diary stays readable, and an incorrect code clears the keypad for another attempt. For reproduction, set the seed on the `HouseObjectives` component under `Player controls`. A nonnegative value repeats the same placement on scene load and restart. The default value of `-1` selects a fresh seed each run.

## Navigation

The `House geometry` object holds the baked NavMeshSurface, collected from its child physics colliders with a 0.1 m voxel size. To refresh the bake after changing geometry, select that object and use its Bake control. The two movable doors sit outside the bake source and use carving obstacles. The main patrol loop runs through the hall, living room and kitchen. Basement stairs and landing also have navigation coverage. Sandbox remains the input and movement regression scene.

## Furnishing and lighting

The furnished house reuses the original structural colliders and objective anchors. The bed and sofa fit inside their previous collision footprints. Additional furniture and narrow pickup stands use single box colliders and local NavMesh carving. Door and pickup meshes ride on the existing interaction objects.

Room lighting uses a darker non-directional bake with ambient occlusion and eighty probes. The flashlight and the restored hall light are the only realtime gameplay lights. Both settings use hard flashlight shadows with a 256 px mobile map. The beam reaches 8 m on full power and 4.5 m at reserve. **Lighting: Low** in the pause menu uses 80% of the Standard linear render scale. Both modes keep the bake, the same beam output, the same puzzle rules, and native-resolution touch UI. The setting persists for the house.

The two frames contain different public-domain cottage paintings. The curtains, tub, papers, pipework and side tables are lightweight authored geometry. Production prop substitutions and license details are listed in the [asset manifest](HOUSE_ASSET_MANIFEST.md).
