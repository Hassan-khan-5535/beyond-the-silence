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
| Medium | Basement crates | Existing primitive crate. [Wooden Crate 02](https://polyhaven.com/a/wooden_crate_02), James Ray Cock and Jurita Burger, remains a reference. | Reuse the existing crate and its one box collider. |
| Medium | Table | [Small Wooden Table 01](https://polyhaven.com/a/small_wooden_table_01), Ulan Cabanilla | Imported FBX with 512 px textures and one box collider. |
| Medium | Cabinet | [Painted Wooden Cabinet 02](https://polyhaven.com/a/painted_wooden_cabinet_02), Kirill Sannikov | Imported FBX with 512 px textures, fitted to 1.85 m height and one box collider. |
| Medium | Bed | Project-authored. [Old Bed Frame](https://polyhaven.com/a/old_bed_frame), Luca B, remains a 50K-triangle reference. | Primitive bed frame, mattress and pillow with one box collider. |
| Low | Chair | Project-authored. [Wooden Chair 01](https://polyhaven.com/a/WoodenChair_01), Jake Mobley, remains a 20K-triangle reference. | Primitive wooden chair with one box collider. |
| Low | Sofa | [Painted Wooden Sofa](https://polyhaven.com/a/painted_wooden_sofa), Kirill Sannikov | Imported FBX with 512 px textures, fitted to 1.8 m width and one box collider. |
| Low | Picture | Harald Sohlberg and Jules Dupré. [Provenance and public-domain records](../ASSET_LICENSES.md#house-atmosphere-polish) | Two different 384 × 512 prints in the existing lightweight frame. |

## Import budget

- Prefer 512 px for small props and 1024 px for shared room materials. Reserve 2048 px for a close-up whose detail survives an on-device comparison. Keep PNG or JPG source maps, mipmaps, Android ASTC, sRGB for color, and linear normal maps. Disable texture read/write unless a runtime consumer needs it.
- Prefer one shared URP/Lit material per surface family, a few thousand triangles for visible furniture, and box colliders for static blockers. Fit visual replacements to the existing walkable space. Check doors and reachable interactions before placing furniture in the escape route.
- Source locations and project paths are recorded in the [asset license register](../ASSET_LICENSES.md). Model imports use individual FBX files, 512 px color and normal maps, and a shared material per prefab. The environment uses 1024 px surfaces where detail is more visible.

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
