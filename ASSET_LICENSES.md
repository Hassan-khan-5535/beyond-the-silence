# Asset licenses

Register third-party and generated assets before they are accepted into the project. Include textures, models, animations, fonts, music, sound effects, recordings, material packs, and native plugins.

## Intake rules

1. Record the author or supplier, original source, exact version or acquisition date, license and proof of permission, attribution, and where the asset will be used. Store receipts and license evidence in the team’s approved location.
2. Check whether the license permits commercial use, modification, distribution in a built Android game, and sharing source files with collaborators. Check per-seat and redistribution restrictions on purchased packages.
3. For generated assets, record the tool, generation date, and provenance of supplied references. Confirm the terms for the project’s intended use and record any attribution or disclosure requirement.
4. Record approval before importing. Keep unapproved assets and original vendor archives outside Git. Add Unity files and their accompanying `.meta` files together. Release builds must include required notices and credits.

## Register

The existing Unity and Flutter starter content remains in place. Review any retained template sample content for release use.

| Asset or path | Author and source | Version or date | License and evidence | Attribution or restrictions | Status |
| --- | --- | --- | --- | --- | --- |
| Dark Wood, `unity_game/Assets/BeyondTheSilence/Art/Materials/DarkWood/` | Dario Barresi (baking), Dimitrios Savva (photography), Rico Cilliers (tiling). [Poly Haven Dark Wood](https://polyhaven.com/a/dark_wood) | Asset ID `dark_wood`, 1K color and OpenGL normal maps, acquired 2026-12-03 | [Poly Haven asset license](https://polyhaven.com/license) and [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/) permit modification, commercial Android distribution and sharing the asset files in the private repository. | Attribution optional. Creator names retained here. | User approved this single trial on 2026-12-03. Imported and verified in Editor URP. |
| Basement Crate, `unity_game/Assets/BeyondTheSilence/Art/Props/BasementCrate.prefab` | Project-authored primitive geometry assembled in Unity 6000.3.29f1 from three Unity cubes and a box collider | Authored 2026-12-03 | Project geometry uses the CC0 Dark Wood material registered above. | Dark Wood credit retained above. | Procedural substitute. |

## Dark Wood source files

The two original downloads matched the size and MD5 reported by Poly Haven. Unity uses the original color JPEG and a losslessly encoded 8-bit RGB PNG derived from the higher-bit-depth source normal map. Both remain 1024 × 1024. [Official file manifest](https://api.polyhaven.com/files/dark_wood)

| Source file | Published MD5 |
| --- | --- |
| [1K diffuse JPEG](https://dl.polyhaven.org/file/ph-assets/Textures/jpg/1k/dark_wood/dark_wood_diff_1k.jpg) | `47fa883f1bb33acc5711245f64b75975` |
| [1K OpenGL normal PNG](https://dl.polyhaven.org/file/ph-assets/Textures/png/1k/dark_wood/dark_wood_nor_gl_1k.png) | `7efca4ea9d9116310971dd9fb83c0f7a` |

## House production intake

Authorized by the user on 2026-12-03 for individual lightweight house assets. Paths are relative to `unity_game/Assets/BeyondTheSilence/Art/`. Each named asset page lists CC0. The license permits commercial Android builds, modification and sharing source assets with collaborators through the private repository. Attribution is optional and the creators are credited here. Use the direct asset files from the official file manifests. [Poly Haven asset license](https://polyhaven.com/license) · [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)

| Source and author | Unity folder | Selected files |
| --- | --- | --- |
| [worn_cracked_plaster](https://polyhaven.com/a/worn_cracked_plaster), Amal Kumar. [Official files](https://api.polyhaven.com/files/worn_cracked_plaster) | `Materials/HouseSurfaces/worn_cracked_plaster/` | 1K color and normal |
| [rough_pine_door](https://polyhaven.com/a/rough_pine_door), Dimitrios Savva. [Official files](https://api.polyhaven.com/files/rough_pine_door) | `Materials/HouseSurfaces/rough_pine_door/` | 1K color and normal |
| [concrete_floor_damaged_01](https://polyhaven.com/a/concrete_floor_damaged_01), Rob Tuytel. [Official files](https://api.polyhaven.com/files/concrete_floor_damaged_01) | `Materials/HouseSurfaces/concrete_floor_damaged_01/` | 1K color and normal |
| [metal_plate_02](https://polyhaven.com/a/metal_plate_02), Rob Tuytel. [Official files](https://api.polyhaven.com/files/metal_plate_02) | `Materials/HouseSurfaces/metal_plate_02/` | 512 px color and normal, resized from 1K |
| [book_pattern](https://polyhaven.com/a/book_pattern), Rob Tuytel. [Official files](https://api.polyhaven.com/files/book_pattern) | `Materials/HouseSurfaces/book_pattern/` | 512 px cover color and normal, resized from 1K |
| [small_wooden_table_01](https://polyhaven.com/a/small_wooden_table_01), Ulan Cabanilla. [Official files](https://api.polyhaven.com/files/small_wooden_table_01) | `Props/Furniture/small_wooden_table_01/` | FBX with 512 px color and normal, resized from 1K |
| [painted_wooden_cabinet_02](https://polyhaven.com/a/painted_wooden_cabinet_02), Kirill Sannikov. [Official files](https://api.polyhaven.com/files/painted_wooden_cabinet_02) | `Props/Furniture/painted_wooden_cabinet_02/` | FBX with 512 px color and normal, resized from 1K |
| [painted_wooden_sofa](https://polyhaven.com/a/painted_wooden_sofa), Kirill Sannikov. [Official files](https://api.polyhaven.com/files/painted_wooden_sofa) | `Props/Furniture/painted_wooden_sofa/` | FBX with 512 px color and normal, resized from 1K |

Project-authored primitive geometry in `Props/HouseVisuals/` was assembled in Unity 6000.3.29f1 on 2026-12-03. It uses built-in meshes and the shared project materials or CC0 surfaces registered above. It has no separate external source or attribution requirement.

## House dressing

| Asset and import path | Source | Rights and use |
| --- | --- | --- |
| `unity_game/Assets/BeyondTheSilence/Art/HouseDressing/AgedHousePrint.png` | Original procedural illustration authored for the project with Python and Pillow on 2026-12-03. It depicts an invented house and has no external image references. | Project-owned furnishing-pass placeholder retained in the asset library. No third-party attribution. |
| `unity_game/Assets/BeyondTheSilence/Scenes/Chapter01_House/` | Scene lightmaps, light probes and environment reflection output baked in Unity 6000.3.29f1 on 2026-12-03 from the house geometry and the listed assets. | Project lighting data. The reused surface sources retain their registered CC0 provenance. |

## House atmosphere polish

The user authorized necessary, individually licensed assets for this pass on 2026-12-03. The following files are stored under `unity_game/Assets/BeyondTheSilence/Art/HouseDressing/Polish/`.

| Asset | Creator and evidence | Rights and use |
| --- | --- | --- |
| `PlasterColor.jpg`, `PlasterNormal.jpg` | Charlotte Baglioni, [Plastered Wall 02](https://polyhaven.com/a/plastered_wall_02). [Official file manifest](https://api.polyhaven.com/files/plastered_wall_02). Diffuse detail also reuses the registered Worn Cracked Plaster map. | [Poly Haven CC0 terms](https://polyhaven.com/license) permit editing, commercial distribution and source sharing. Color combines the 1K base with localized cracked detail and project-authored staining. The original 1K normal is retained. |
| `FishermansCottage.jpg` | Harald Sohlberg, *Fisherman's Cottage*, 1906. Art Institute of Chicago, Gift of Edward Byron Smith. [Item and public-domain flag](https://api.artic.edu/api/v1/artworks/152437?fields=id,title,artist_display,date_display,image_id,is_public_domain,credit_line) | The museum marks the image public domain. Resized and lightly aged for a framed print. [Art Institute image guidance](https://api.artic.edu/docs/#iiif-image-api) |
| `StormyCottage.jpg` | Jules Dupré, *The Cottage by the Roadside, Stormy Sky*, c. 1860. Art Institute of Chicago, Henry Field Memorial Collection. [Item and public-domain flag](https://api.artic.edu/api/v1/artworks/891?fields=id,title,artist_display,date_display,image_id,is_public_domain,credit_line) | The museum marks the image public domain. Resized and lightly aged for a framed print. [Art Institute image guidance](https://api.artic.edu/docs/#iiif-image-api) |
| `FloorColor.jpg` and `PineColor.jpg` | Derived with Pillow from the registered Poly Haven Dark Wood and Rough Pine Door diffuse maps. | CC0 derivatives with reduced saturation. |
| `Polish/*.asset` | Project-authored meshes assembled in Unity from simple geometry and shared materials. | Project geometry. Surface provenance follows the material entries above. |

The plaster downloads matched Poly Haven's source MD5 checksums, `3ca0d02e87ad5c6eb21efa4b05b7748e` (color) and `5419137dd937f95a849b884258fb8bb5` (normal). The museum IIIF endpoint required browser verification, so the public-domain reproductions came from the corresponding Commons file listings. [Sohlberg reproduction](https://commons.wikimedia.org/wiki/File:Sohlberg-Fiskerens_stue.jpg) · [Dupré reproduction](https://commons.wikimedia.org/wiki/File:Jules_Dupr%C3%A9_-_The_Cottage_by_the_Roadside%2C_Stormy_Sky_-_1894.1058_-_Art_Institute_of_Chicago.jpg)

The Sohlberg reproduction carries the Public Domain Mark. The Dupré reproduction also carries a CC0 dedication. The recorded rights allow the edited prints to be shared in the private source repository and distributed in the Android build. The credits above document provenance.

## Three-level house expansion

The expansion reuses the registered Poly Haven surfaces and furniture, the registered cottage artwork, and project-authored props. Stairs, trim, furnishings, and utility fittings added directly to the scene use Unity primitive geometry and registered materials. The refreshed lighting and navigation assets are project-generated data. See the [asset manifest](docs/HOUSE_ASSET_MANIFEST.md#three-level-house-expansion) for room uses.

## House accessibility and fixture interactions

The door leaves reuse the registered Pine Door visual and brass material. The fuse box, drawer, wash cabinet, and slots use project-authored primitive geometry with the registered wood, metal, and utility surfaces. The diary uses Unity's existing built-in UI font and project-authored text and page styling. The navigation and lighting bake are project-generated data.

## House puzzles and survival props

The combination plate, compartment key, false wash cabinet panel, notes, battery cells and first-aid cases are project-authored using Unity primitives and materials already recorded for the house. This scene pass adds no third-party downloads or separate asset permissions. [House asset manifest](docs/HOUSE_ASSET_MANIFEST.md#puzzle-and-survival-props)

## Realistic house furnishings

Acquired on 2026-12-05 for the existing three-level house. Each publisher file manifest supplied the direct asset URLs, byte sizes and MD5 hashes. The 15 original files matched all published sizes and hashes. The FBX files are unchanged from the publisher. Unity uses resized, re-encoded maps and project-authored URP materials. Raw downloads and computed SHA-256 records are kept in ignored local verification evidence. Poly Haven CC0 permits modification, distribution in Android builds and sharing the source files with collaborators. Attribution is optional. [Poly Haven license](https://polyhaven.com/license) · [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/)

| Imported model | Creator | Project location | Publisher download manifest |
| --- | --- | --- | --- |
| [Vintage Day Bed](https://polyhaven.com/a/vintage_day_bed) | Aron Łyczek | `Art/HouseRealism/vintage_day_bed/` | [Files and checksums](https://api.polyhaven.com/files/vintage_day_bed) |
| [Painted Wooden Chair 01](https://polyhaven.com/a/painted_wooden_chair_01) | Kuutti Siitonen | `Art/HouseRealism/painted_wooden_chair_01/` | [Files and checksums](https://api.polyhaven.com/files/painted_wooden_chair_01) |
| [Wooden Bookshelf Worn](https://polyhaven.com/a/wooden_bookshelf_worn) | Ulan Cabanilla | `Art/HouseRealism/wooden_bookshelf_worn/` | [Files and checksums](https://api.polyhaven.com/files/wooden_bookshelf_worn) |
| [Worn Metal Rack](https://polyhaven.com/a/worn_metal_rack) | Luca B | `Art/HouseRealism/worn_metal_rack/` | [Files and checksums](https://api.polyhaven.com/files/worn_metal_rack) |
| [Wooden Crate 02](https://polyhaven.com/a/wooden_crate_02) | James Ray Cock and Jurita Burger | `Art/HouseRealism/wooden_crate_02/` | [Files and checksums](https://api.polyhaven.com/files/wooden_crate_02) |

Paths above are relative to `unity_game/Assets/BeyondTheSilence/`. No paid packs or account-restricted asset files were imported.


## Approved kitchen and bathroom listings

Sketchfab identifies the approved kitchen, refrigerator, bathroom kit and standalone toilet as CC BY 4.0. That public license permits modification, commercial distribution and source sharing when the author is credited, the license is linked, and changes are identified. The team must also review the original archive for separately credited textures or other components. The user acquired the four GLB files through the authenticated publisher download. The local intake recorded each source filename, byte count and SHA-256. Only the selected mesh parts and their embedded texture maps were converted to Unity assets. The converted fixtures retain the source authors and CC BY 4.0 attribution requirements. [Publisher listings and manual download steps](docs/HOUSE_ASSET_MANIFEST.md#approved-kitchen-and-bathroom-acquisition) · [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/)


| Original asset | Creator | Download size | Source SHA-256 |
| --- | --- | ---: | --- |
| [Rusty Abandoned Modular Kitchen Game Ready (UE5)](https://sketchfab.com/3d-models/rusty-abandoned-modular-kitchen-game-ready-ue5-3254cbe921cf4e40a864245733601b8e) | [olegolegperepelica](https://sketchfab.com/olegolegperepelica) | 6,267,424 bytes | `8fada7a0a22be8f9e90b05ae5b25d49fb8609e5371dab64549037fb92f6471ed` |
| [Fridge](https://sketchfab.com/3d-models/fridge-c383302237e140668e0a52a9df1a10de) | [lagesnpiet](https://sketchfab.com/lagesnpiet) | 2,792,548 bytes | `8b24b595282217896b3c428a33e6956bd088b36981f6b8f57a3551f7e0b976de` |
| [The Bathroom (Free)](https://sketchfab.com/3d-models/the-bathroom-free-d5e5035dda434b8d9beaa7271f1c85fc) | [Evan](https://sketchfab.com/Evanz) | 39,307,616 bytes | `9edeb135ca1fefb93a96aebebdf3cce4b4204ebbb51a9a105230738377802042` |
| [Dirty Toilet](https://sketchfab.com/3d-models/dirty-toilet-389d5427a1f344c4aa4883ec5a6aaf05) | [Shedmon](https://sketchfab.com/shedmon) | 2,868,352 bytes | `6cc3a003d896fd512674001c7e098d3c8418c2a34b545125b57d35e000994dc4` |

The derivatives use flattened transforms, selected modules, secondary lightmap UVs, resized embedded maps and project URP materials. The bathroom basin uses the upper part of its source mesh so the interactive false-panel cabinet can remain below it. No additional gameplay or project dependencies were imported.

## Final house fixtures and dressing

Acquired 2026-12-06 under the final environmental dressing work item. The following Poly Haven assets use CC0. The direct 1K FBX and selected color images were checked against the MD5 values in the publisher's per-asset file manifests. Unity uses static meshes extracted from the selected parts, shared URP materials and color textures capped at 512 pixels. The project retains only the assets referenced by the scene. The original downloads and manifests are in the ignored Unity review directory. [Poly Haven license](https://polyhaven.com/license)

| Artist | Sources |
| --- | --- |
| Kuutti Siitonen | [Hanging Industrial Lamp](https://polyhaven.com/a/hanging_industrial_lamp), [Industrial Wall Lamp](https://polyhaven.com/a/industrial_wall_lamp), [Wooden Cutting Board](https://polyhaven.com/a/wooden_cutting_board) |
| Ulan Cabanilla | [Industrial Wall Sconce](https://polyhaven.com/a/industrial_wall_sconce) |
| James Ray Cock | [Modern Ceiling Lamp 01](https://polyhaven.com/a/modern_ceiling_lamp_01), [Bleach Bottle](https://polyhaven.com/a/bleach_bottle), [Decorative Book Set 01](https://polyhaven.com/a/decorative_book_set_01) |
| Josh Dean | [Lightbulb 01](https://polyhaven.com/a/lightbulb_01) |
| Mateusz Sadek | [Industrial Pipe Lamp](https://polyhaven.com/a/industrial_pipe_lamp), [Adjustable Wrench](https://polyhaven.com/a/adjustable_wrench) |
| Tina | [Brass Candleholders](https://polyhaven.com/a/brass_candleholders), first taper only, with the flame geometry omitted |
| Plat251 | [Rubber Duck Toy](https://polyhaven.com/a/rubber_duck_toy) |
| PierreB3D | [Wall Clock](https://polyhaven.com/a/wall_clock) |
| Rohit Seervi | [Dirty Carpet](https://polyhaven.com/a/dirty_carpet), applied to the parlor rug and hall runner |
| colormass and Rico Cilliers | [Terry Cloth](https://polyhaven.com/a/terry_cloth), applied to the upstairs washcloth |

The three artworks below are from The Metropolitan Museum of Art Open Access collection. Each acquisition record reports public-domain status. The project resizes and tones the reproductions for the house. The family photograph also has cropped edges, an added mat and two crease marks. The frames reuse the existing house frame geometry. [The Met Open Access policy](https://www.metmuseum.org/hubs/open-access)

| Work | Creator | Placement |
| --- | --- | --- |
| [Still Life with Apples and a Pot of Primroses](https://www.metmuseum.org/art/collection/search/435882) | Paul Cézanne | Dining room |
| [Self-Portrait with a Straw Hat](https://www.metmuseum.org/art/collection/search/436532) | Vincent van Gogh | Crooked frame on the upper landing |
| [Family Group](https://www.metmuseum.org/art/collection/search/283196) | Unknown photographer, 1861–65 | Guest-room frame above the bed |

The switch plates, rug and washcloth supports, and hall pendant's opal lens are project-authored Unity geometry. The existing wood and metal materials are reused on the passive switch assemblies.

## The Forgotten House audio

Acquired on 2026-12-07. The shipped house clips are edited selections. Sources were trimmed, faded, filtered, gain-matched, looped, mixed from recorded layers, or downmixed to mono for positional playback. Unity packages the derived assets and the pause menu exposes the attribution. Keep publisher archives and the detailed source and hash manifest in the ignored Unity audio working folder.

| Source | Creator and license | Use |
| --- | --- | --- |
| [Footsteps on different surfaces](https://opengameart.org/content/footsteps-on-different-surfaces) | Compiled and mastered by congusbongus. [Wood](https://freesound.org/people/swuing/sounds/38876/) and [concrete](https://freesound.org/people/swuing/sounds/38873/) recordings by swuing. Tile set combines the concrete recording with [Squeaky footstep](https://freesound.org/people/ceberation/sounds/235524/) by ceberation. [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) | Twelve player variations and edits for distant steps and pursuit. |
| [Various Sound Effects](https://opengameart.org/content/various-sound-effects) | laleksic, CC0 | Doors, drawers, failure, flashlight clicks, keys, paper, creaks and metallic Foley. |
| [202 More Sound Effects](https://opengameart.org/content/202-more-sound-effects) | OwlishMedia, CC0 | Cloth_04 edited for the first-aid pouch. |
| [100 CC0 metal and wood SFX](https://opengameart.org/content/100-cc0-metal-and-wood-sfx) | rubberduck, CC0 | Keys, fuse, panel and breaker hardware, pickups, power, knocks, door slam and basement metal layers. |
| [Park ambiences](https://opengameart.org/content/park-ambiences) | Thimras, CC0 | Two filtered excerpts of wind recorded in Adelaide for the ground and upper floors. |
| [AMB Rain Loop 2](https://opengameart.org/content/amb-rain-loop-2) | Kresiek The Furry, CC0 | Window rain. |
| [Water Drops](https://opengameart.org/content/water-drops) | CeoxBlackj, CC0 | Basement drip bed. |
| [The Shop](https://opengameart.org/content/the-shop) | LEGIT Audio, CC0 for the free OpenGameArt samples | Refrigerator drone edited as the energized fixture's electrical hum. |
| [Dark Cavern Ambient](https://opengameart.org/content/dark-cavern-ambient) | Paul Wortmann, CC0 | Basement air bed. |
| [horror breathing](https://opengameart.org/content/horror-breathing) | primbal, CC0 | Player breathing loop. |
| [15 vocal male strain/hurt/pain/jump sounds](https://opengameart.org/content/15-vocal-male-strainhurtpainjump-sounds) | qubodup, CC0 as dated on the source page | Damage and death. |
| [Heartbeat (single sound)](https://opengameart.org/content/heartbeat-single-sound) | Independent.nu, submitted by qubodup, CC0 | Heartbeat one-shot and exertion pulse loop. |
| [indistinctwhispering.wav](https://freesound.org/people/BlueSiren/sounds/377743/) | BlueSiren, CC0 | Filtered mono edit of the public high-quality preview for the reusable whisper cue. |
| [Horror Sound Effects Library](https://opengameart.org/content/horror-sound-effects-library) | [Little Robot Sound Factory](https://www.littlerobotsoundfactory.com/), [CC BY 3.0](https://creativecommons.org/licenses/by/3.0/) | Exit gate, distant breaths, creature presence and pursuit layer, stinger and tension bed. |

The CC0 sources use [CC0 1.0](https://creativecommons.org/publicdomain/zero/1.0/). The CC BY 3.0 sources permit editing and redistribution with attribution. Keep the in-game credits with distributions.
