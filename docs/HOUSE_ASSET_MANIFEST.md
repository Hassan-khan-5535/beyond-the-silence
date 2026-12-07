# The Forgotten House asset manifest

The assets below form the reusable library for the furnished house. The expanded scene reuses the original rooms and puzzle wiring. Existing door and puzzle render meshes remain attached to their interaction objects. New fixed furniture and stair geometry use simple collision volumes included in the scene navigation bake.

Poly Haven applies CC0 1.0 to its assets. It permits modification, commercial Android distribution and redistribution of the asset files in the private source repository. Attribution is optional. Creator names are retained for provenance. Use the asset downloads themselves. The framed artwork has separate public-domain records in the asset register. [Poly Haven asset license](https://polyhaven.com/license) · [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)

| Priority | Slot | Verified source and author | Selection or substitute |
| --- | --- | --- | --- |
| Now | Shared dark wood | [Dark Wood](https://polyhaven.com/a/dark_wood), Dario Barresi, Dimitrios Savva and Rico Cilliers | Existing 1K material, shared by the crate, bed, chair and frame. |
| High | Walls | [Plastered Wall 02](https://polyhaven.com/a/plastered_wall_02), Charlotte Baglioni | Active 1K plaster with irregular stains and localized fine detail from the existing Worn Cracked Plaster diffuse. Warm, cool and cellar variants share both maps. |
| High | Basement floor | [Concrete Floor Damaged 01](https://polyhaven.com/a/concrete_floor_damaged_01), Rob Tuytel | Imported 1K material for concrete floors. |
| High | Doors | [Rough Pine Door](https://polyhaven.com/a/rough_pine_door), Dimitrios Savva | Imported 1K material and a 2 × 2.3 m visual. Reuse the existing door collider. |
| High | Fuse box | [Metal Plate 02](https://polyhaven.com/a/metal_plate_02), Rob Tuytel | Imported 512 px surface and authored shell, inset door and latch. |
| High | Diary | [Book Pattern](https://polyhaven.com/a/book_pattern), Rob Tuytel | Imported 512 px cover surface on an authored book with a separate page block. |
| High | Key and fuse | Project-authored | Brass key and cartridge fuse visuals with shared materials. Existing pickup volumes supply collision. |
| High | Flashlight | Project-authored. [Small Plastic Torch](https://polyhaven.com/a/small_plastic_torch), Abiyyu Panggalih, remains a reference. | Authored barrel, head, lens and switch. The 13K-triangle reference is deferred. |
| Medium | Basement crates | Existing primitive crate. [Wooden Crate 02](https://polyhaven.com/a/wooden_crate_02), James Ray Cock and Jurita Burger, remains a reference. | The realism pass fits Wooden Crate 02 over selected crate collision footprints. |
| Medium | Table | [Small Wooden Table 01](https://polyhaven.com/a/small_wooden_table_01), Ulan Cabanilla | Imported FBX with 512 px textures and one box collider. |
| Medium | Cabinet | [Painted Wooden Cabinet 02](https://polyhaven.com/a/painted_wooden_cabinet_02), Kirill Sannikov | Imported FBX with 512 px textures, fitted to 1.85 m height and one box collider. |
| Medium | Bed | Project-authored. [Old Bed Frame](https://polyhaven.com/a/old_bed_frame), Luca B, remains a 50K-triangle reference. | The realism pass uses the separate Vintage Day Bed model at three positions. |
| Low | Chair | Project-authored. [Wooden Chair 01](https://polyhaven.com/a/WoodenChair_01), Jake Mobley, remains a 20K-triangle reference. | The realism pass uses the separate Painted Wooden Chair 01 |
| Low | Sofa | [Painted Wooden Sofa](https://polyhaven.com/a/painted_wooden_sofa), Kirill Sannikov | Imported FBX with 512 px textures, fitted to 1.8 m width and one box collider. |
| Low | Picture | Harald Sohlberg and Jules Dupré. [Provenance and public-domain records](../ASSET_LICENSES.md#house-atmosphere-polish) | Two different 384 × 512 prints in the existing lightweight frame. |

## Import budget

- Prefer 512 px for small props and 1024 px for shared room materials. Reserve 2048 px for a close-up whose detail survives an on-device comparison. Keep PNG or JPG source maps, mipmaps, Android ASTC, sRGB for color, and linear normal maps. Disable texture read/write unless a runtime consumer needs it.
- Prefer one shared URP/Lit material per surface family, a few thousand triangles for visible furniture, and box colliders for static blockers. Fit visual replacements to the existing walkable space. Check doors and reachable interactions before placing furniture in the escape route.
- Source locations and project paths are recorded in the [asset license register](../ASSET_LICENSES.md). Model imports use individual FBX files, 512 px color and normal maps, and a shared material per prefab. The environment uses 1024 px surfaces where detail is more visible.

## Puzzle and survival props

The study lock plate, small key, wash cabinet false panel, folded notes, battery cells and first-aid cases are project-authored scene instances built from Unity primitives. They reuse registered Old Paper, Aged Brass, Charcoal, Weathered Door and Dirty Linen materials. Notes and supplies use fitted interaction colliders and sit on existing furniture or on the drawer and compartment ledges. The addition requires no new asset downloads, texture maps or dependencies.

## Realistic furnishing pass

| Model | Triangles per instance | Map size | Used in |
| --- | ---: | ---: | --- |
| Vintage Day Bed | 2,715 | 1024 px | Guest, master and children's bedrooms. The master pair of procedural frames is replaced by one fitted frame with bedding. |
| Painted Wooden Chair 01 | 724 | 512 px | Dining, ground-floor seating and study. |
| Wooden Bookshelf Worn | 10,106 | 512 px | Upper study. Kept to one instance. |
| Worn Metal Rack | 6,372 | 1024 px | Basement secret room. |
| Wooden Crate 02 | 5,176 | 512 px | Upper storage and basement storage routes. |

The five models replace visuals at 13 positions within the existing furniture envelopes. Each model has one shared URP material with ASTC 6×6 color and normals on Android. New renderers receive the refreshed baked lighting and cast shadows with the existing lighting configuration. The support furniture used by pickups, the existing interaction colliders and door carves, and the NavMesh remain in the escape route. Imported files and Unity metadata total approximately 5.19 MiB. [License register](../ASSET_LICENSES.md#realistic-house-furnishings)

The kitchen and bathroom fixtures, close-up puzzle and supply props, wardrobes, curtains, door handles and utility fittings retain their established visuals. For a candidate bathroom upgrade, Shedmon's 3,000-triangle Dirty Toilet is listed under CC Attribution. Open the model page, sign in if prompted, select **Download 3D Model**, and choose the original or FBX if offered. Retain the author, exact license link and original archive with the acquisition record before import. [Dirty Toilet model](https://sketchfab.com/3d-models/dirty-toilet-389d5427a1f344c4aa4883ec5a6aaf05)

## Approved kitchen and bathroom acquisition

The four models below were approved for the house pass. Sketchfab's official download endpoints require the downloader to be signed in. The user supplied four publisher-exported GLB files through the authenticated download. The project uses selected meshes and resized maps. The bathroom pack is a source for individual fixtures. Its full triangle count is listed for reference.

| Slot | Approved publisher listing | Creator | Published triangles |
| --- | --- | --- | --- |
| Kitchen | [Abandoned modular kitchen](https://sketchfab.com/3d-models/rusty-abandoned-modular-kitchen-game-ready-ue5-3254cbe921cf4e40a864245733601b8e) | olegolegperepelica | 4,542 |
| Refrigerator | [Vintage refrigerator](https://sketchfab.com/3d-models/fridge-c383302237e140668e0a52a9df1a10de) | lagesnpiet | 3,768 |
| Bathtub, sink and mirror | [The Bathroom (Free)](https://sketchfab.com/3d-models/the-bathroom-free-d5e5035dda434b8d9beaa7271f1c85fc) | Evan | 62,140 |
| Toilet | [Dirty Toilet](https://sketchfab.com/3d-models/dirty-toilet-389d5427a1f344c4aa4883ec5a6aaf05) | Shedmon | 3,038 |

1. Sign in to Sketchfab, open each publisher listing and select **Download 3D Model**.
2. Choose **Original** if it provides FBX or editable source meshes with textures. The **glTF ZIP** with its buffers and maps is the fallback for unavailable Original files or engine-only packages. Keep the original package intact.
3. Save the four archives in the ignored `unity_game/Logs/house-lighting-fixtures/source-archives/` folder. Review bundled attribution and texture sources before import, fit selected meshes around the existing support heights and interaction colliders, and bake the combined scene before Android packaging.

The combined build uses two 102-triangle worktops and a 60-triangle cabinet, a 1,722-triangle sink and taps, a 3,768-triangle refrigerator, and the 2,296-triangle bathtub, 728-triangle basin, 632-triangle mirror, and 3,038-triangle toilet where appropriate. Existing kitchen pickup supports and the false-panel cupboard remain at their verified heights. The refrigerator and toilets have simple clearance colliders with stationary navigation carving. The imported materials share their source textures at 512–1024 px with Android ASTC 6×6 compression. [Asset license and file audit](../ASSET_LICENSES.md#approved-kitchen-and-bathroom-listings)

## Remaining acquisition

The enemy remains unselected. The [Blocky Monsters free sample](https://vuena.itch.io/blocky-halloween-free) offers a CC0 rigged ghost with a blocky style. The [Mohini ghost](https://lowpolylanka.itch.io/psx-mohini-ghost-free) is a closer silhouette at 711 triangles, but its terms prohibit asset redistribution. Written permission for source sharing would be needed before using the latter in this repository. The approved intake requires no manual downloads or account access.

## Imported footprint

Sizes include files and Unity metadata within each asset folder. The table excludes the earlier Dark Wood and crate trial.

| Asset | Size | Triangles |
| --- | ---: | ---: |
| Worn Cracked Plaster | 1,699,134 bytes | Material |
| Rough Pine Door | 1,449,415 bytes | Material |
| Concrete Floor Damaged 01 | 1,272,365 bytes | Material |
| Metal Plate 02 | 128,802 bytes | Material |
| Book Pattern | 205,755 bytes | Material |
| Small Wooden Table 01 | 208,226 bytes | 3,410 |
| Painted Wooden Cabinet 02 | 251,535 bytes | 966 |
| Painted Wooden Sofa | 432,776 bytes | 5,826 |

The eight project-authored visual prefabs range from 36 to 252 triangles. The full addition, including prefab and folder metadata, is 5,787,572 bytes (5.52 MiB). The 19 original downloads total 8,582,712 bytes and are retained locally with the verified checksum manifest.

The atmosphere polish directory adds 2,168,776 bytes (2.07 MiB), including metadata. It contains six JPEG maps, 18 materials and 33 small meshes. The refreshed baked lighting folder occupies 2,073,760 bytes (1.98 MiB). The two framed prints use a 512 px cap. The plaster, wood and painted-pine derivatives use 1K maps. Both passes use the existing furniture library and keep the tubs and narrow side tables as simplified geometry.

## Three-level house expansion

The dining wing reuses the small wooden table and authored chairs. The upper level reuses the bed, cabinet, crate, and existing cottage artwork. The basement reuses the crates, cabinet, and matching concrete and metal surfaces. Built-in cube geometry supplies stairs, railings, open door casings, boarded window dressings, picture trim, work surfaces and utility fittings. The expansion adds scene instances using registered materials and refreshes the existing navigation and lighting bakes. The four lightmaps, probe data, reflection cubemap, and their metadata total 4,946,072 bytes.

## Final house dressing

The fixed scene group **Fixed house fixtures and belongings** holds the final light fittings and room props. The entrance, parlor, kitchen, guest room and dining room share the visual language of domestic glass shades, a stopped clock, a creased family photograph and an unlit taper. Upstairs, the study and dressing table have pipe lamps, the toy chest holds a single abandoned bath toy, and a crooked portrait overlooks the hall runner. The basement uses hanging and caged work lights, a spanner on the storage crate and a taper beside the secret-room diary. The wall switches are decorative.

The original baked window and threshold lighting, probes, flashlight settings and hall point light remain in service. New static props sample the existing probes. The opal lens has separate dark and powered materials. Its visual state follows the existing breaker event and exposes an explicit material switch for future flicker work. The house has the same realtime light budget in Standard and Low. The placement group adds no colliders, navigation obstacles or interactable targets. [Asset credits](../ASSET_LICENSES.md#final-house-fixtures-and-dressing)

## House-wide lighting and enclosure correction

The ground-floor exterior walls beside the dining and service stairs had a 0.30 m opening at the inter-floor band where the stair wells interrupt the slab. The basement stair side walls had a 0.43 m gap below their ceiling. The affected walls now use two shared closed meshes with continuously mapped plaster. Each retains its original transform and collision box. The surrounding door openings, treads, landings and NavMesh keep the established routes. The player camera still uses its original background colour.

Room lighting uses neutral ambient fill, soft cool window aperture bakes and broad, low-output ceiling-bounce approximations. The bake reduces the reach and strength of ambient occlusion so contact shadows no longer darken large areas of the rooms. The basement remains darker than the floors above. The hall pendant retains its breaker event and uses a warm-neutral beam directed below its shade. The flashlight, Standard and Low controls, and the mobile pipeline use the existing configuration.

The kitchen cupboard now bears against the solid wall beyond the jamb. The upstairs washroom mirror sits in front of the wall surface, and the sconce clears its frame. The ceiling shade material reads as matte glass when disconnected. These adjustments use the existing house decorations and furniture.
