# Frozen data: how the shipped data of this project was made

Much of the data in this project is not Unity's own output. It was converted from the original game's files by tools that ran
once, during the port. The tools and their inputs (the ripped game, its dumps and census files) are **not part of this
release**. So this data is **frozen**: the project uses it as it is, and nothing here can make it again.

What that means when you change the project:
- **Navigation:** the levels walk on the original game's navmeshes, translated tile by tile, and the enemy crowd reads the
  original polygons from `Assets/Resources/EW2NavPolys`. If you re-bake a navmesh in Unity, the agents move on Unity's new mesh,
  but `EW2NavPolys` still holds the old polygons. Nothing in this project rebuilds them.
- **Lighting:** the lightmaps are the original game's own textures, and each scene's lighting data was written from the
  original lightmap assignment, with no bake. A Unity bake replaces both with Unity 6's result, which looks different.
- **Lights, meshes, particles, textures:** their values are the original game's values, restored where the import changed
  them. If you edit them, you edit the original values. There is no step that restores them afterwards.

Paths below that start with `Inventory/` or `Reports/` name files in the development workspace, which is not part of this
release. Each row names its entry in `Docs/COMPAT_DEBT.md` (CD-xxx) where it has one; that entry holds the evidence.

## The import

| data | made by | tool and version | record |
|---|---|---|---|
| Everything under `Assets/` at the start of the port: scenes, prefabs, meshes, textures, audio, materials, shaders and the decompiled code | export of the original Android game v4.3.1 (APK and its asset bundles, built with Unity 4.2.1f4) | AssetRipper 1.3.9 | development baseline `cf42920b` |
| 58 assets back under their original names (the ripper had added suffixes to same-named objects) | moved with their `.meta` into `_shipped_<N>` folders; GUIDs and references unchanged | `Inventory/tools/p27_name_restore.py` v2, from the census `p27_asset_names.py` | CD-037 |

## Graphics

| data | made by | tool and version | record |
|---|---|---|---|
| Texture import settings (every texture `.meta`) | rewritten from the original Unity 4.2.1 values of each texture | `Inventory/tools/ug6_texture_census.py` v1 and `ug6_texture_repair.py` v1 | UG6 item 4 |
| The 34 scene lightmaps (`LightmapFar-0.png`) | the original textures, decoded and imported raw (no re-compression) | editor tool `EW2LightmapImport` v1 | UG6 item 5 |
| Each scene's lighting data | written from the original lightmap assignment, no bake | `Inventory/tools/ug6_lightingdata.py` v1.2 | UG6 item 6 |
| The 807 lights | keep their original intensity (the translated shaders keep Unity 4's lighting term) | editor tool `EW2LightRestore` v1 | UG6 item 9 |
| Materials on the game's own `Diffuse` shader | pointed at the translated `Assets/Shader/Diffuse.shader` instead of Unity 6's built-in one | `Inventory/tools/ug6_diffuse_repoint.py` v1 | UG6 item 9 |
| 10 `UsePass` lines in 6 X-ray shaders | replaced by the text of the pass they used | `Inventory/tools/p6_usepass_inline.py` (applied with v1; v1.1 checks it) | CD-051 |
| The 48 meshes the original stored compressed | Unity 4.2.1's decoded vertex data written in, compression off | editor tool `EW2MeshDecodeRestore` v1 | CD-040 |
| The 692 non-skinned meshes under `Assets/Mesh` whose vertices stored the tangent last (the Unity 4 order) | the same bytes per vertex moved into the order Unity 6 dynamic-batches (position, normal, tangent, then the rest); values, indices, submeshes and bounds unchanged | editor tool `EW2MeshRelayout` v1.0 (2026-12-10), checked by `Inventory/tools/compare_mesh_relayout.py` | CD-082 |
| All 713 particle systems | re-saved by Unity 6 with culling mode "always simulate"; only the particle-system parts of each file replaced | editor tool `EW2PfxResave` v1 and `Inventory/tools/pfx_resave_splice.py` v1.0 | CD-067 |
| The `onBleed` and `BloodShred` effects | their negative scale made positive (Unity 6 mirrors a negatively scaled effect; Unity 4 did not) | `Inventory/tools/pfx_negscale_fix.py` v1.0 | CD-068 |

## Navigation

| data | made by | tool and version | record |
|---|---|---|---|
| `Assets/NavMesh/Converted` (19 navmeshes) | the original Unity 4 navmesh tiles translated field by field to Unity 6's format, then written as navmesh assets | `Inventory/tools/p3n_to_nm16.py` v1, then editor tool `EW2NavMeshFromOriginal` v1.1 | CD-006 |
| The scenes' link to those navmeshes | one line per scene added to its navigation settings | `Inventory/tools/p3n_link_scenes.py` v1 | CD-006 |
| `Assets/Resources/EW2NavPolys` | the original navmesh polygons, with their search trees and agent values, one file per navmesh | `Inventory/tools/p3n_navpolys_export.py` v4 (format 3) | CD-006 |
| The enemy AI's navigation calls | routed through the port's Unity 4 agent | `Inventory/tools/p3n_nav_rewrite.py` v2 | CD-006 |

## Audio

| data | made by | tool and version | record |
|---|---|---|---|
| `Assets/Resources/EW2Audio/EW2AudioMixer.mixer` | the mixer that plays 3D sounds the way Unity 4 did | editor tool `EW2AudioMixerBuild` v1 | CD-015 |
| `EW2AudioClip3D.g.cs` (which clips are 3D) | generated from the original clips' 3D flags | `Inventory/tools/audio_clip3d_table.py` v1 | CD-015 |

## Bundles and Editor Play

| data | made by | tool and version | record |
|---|---|---|---|
| `BundleLayout.asset` (which asset goes in which of the 11 bundles) | from the original bundles' contents | editor tool `EW2BundleLayoutTool` v2 | Reports/P3 |
| `Assets/Editor/Late` (what Editor Play loads instead of bundles) | one entry per bundle-layout entry | editor tool `EW2EditorPlayPath` v1 | - |

## Project settings, splash and icon

| data | made by | tool and version | record |
|---|---|---|---|
| Layer collision matrix and default quality levels | the original values, which the rip had garbled or made up | editor tool `EW2ShippedSettings` v1 | - |
| Start-up splash | the original splash image and mode | editor tool `EW2SplashSetup` v1.1 | CD-048 |
| App icons (`Assets/Icon`) | the original APK's icons, byte for byte | editor tool `EW2IconSetup` v1.0 | CD-059 |
| Android blit and Windows swap-chain settings | set to match Unity 4.2.1 | editor tool `EW2BlitSetup` v1.1 | CD-058 |
| GPU skinning, graphics jobs, incremental GC | off, as Unity 4.2.1 worked | editor tool `EW2EngineWorkSetup` v1.0 | CD-061 |

## Code changes made by tools

| change | tool and version | record |
|---|---|---|
| Obsolete Unity 4 API calls rewritten to their Unity 6 forms | `Inventory/tools/p6_api_migrate.py` (applied with v1; v1.2 checks it) | CD-052, `Reports/Release/API_MIGRATION.md` |
| Compiler-warning fixes | `Inventory/tools/p6_warning_fixes.py` (applied with v1; v1.1 checks it) | CD-052 |
| `DontDestroyOnLoad` calls routed through the port's Unity 4 rule | `Inventory/tools/p6_dontdestroy_rewrite.py` (applied with v1.1; v1.2 checks it) | CD-050 |
