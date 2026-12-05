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
