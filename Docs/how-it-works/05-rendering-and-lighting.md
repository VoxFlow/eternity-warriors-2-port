# Rendering and lighting

## What the original draws

The shipped game runs at quality level 0 ("Fastest"): no per-pixel lights and no shadows. Fog is on in 29 of 39 scenes, and 34
scenes have one baked lightmap each. The scenes hold 807 lights, and the original renders with the forward path. The port keeps
level 0 on every platform; the layer collision matrix and the quality level are set from values read in the shipped data.

## Data repaired once

- **Static batches.** The shipped scenes hold Unity 4's build-time static batches: one combined mesh per scene (34 scenes), with
  8,171 renderers each owning one part of it. Unity 6 drops that ownership on import, so a tool splits each renderer back to its
  own mesh, the state of the project before Unity 4's build, and Unity 6's build batches them again. The split was checked over
  8,171 renderers: positions within 1.9e-5 m, normals within 3e-7, texture coordinates equal.
- **Lightmaps.** Unity 4 baked each batched renderer's lightmap offset into its second texture coordinates; the split meshes keep
  them. The lightmaps are bound through Unity 6's per-scene lighting data, and the 90 lights the original treated as baked are
  listed there as baked.
- **Vertex layout** ([CD-082](../technical/compatibility-register.md#cd-082)). Unity 6 batches dynamic meshes only when the tangent
  follows the normal; the shipped Unity 4 layout stores it last. 692 non-skinned meshes were re-laid out with the same bytes in
  that order, so they batch as in 4.2.1.
- **Opaque order, data half** ([CD-078](../technical/compatibility-register.md#cd-078)). Unity 4.2.1 sorts opaque objects by
  lightmap among other keys, which Unity 6 does not. Two player-versus-player prop materials whose order matters now sit one
  queue step later, so they draw after the lightmapped backdrop as in 4.2.1.

## Run-time rules

- **Per-object lights** ([CD-016](../technical/compatibility-register.md#cd-016)). Unity 4 doubled vertex-light colours, summed
  spherical-harmonics lights in gamma space and faded the last vertex-light slot; Unity 6 does not, and objects lit by several
  lights were up to 189/255 off. A component computes Unity 4's inputs per renderer. The rule matched 118 of 118 cases read out of
  4.2.1. No visible in-game difference has been shown.
- **Lightmap state of unlit objects** ([CD-034](../technical/compatibility-register.md#cd-034)). Unity 4.2.1 leaves the previous
  lightmap bound when an object has none; Unity 6 binds nothing, so such a prop drew black when it drew first. When every lit
  renderer of the scene uses the same lightmap, the port gives that lightmap to the affected unlit renderers.
- **Transparent ties** ([CD-043](../technical/compatibility-register.md#cd-043)). Transparent objects that tie on every sort key
  draw in Unity 4.2.1's internal list order. The port ranks them by the same keys and that list. In a two-engine probe 12 of 15
  steps matched 4.2.1 with the shim and 0 of 15 without it. For objects switched off and on within one frame, the maintainer
  accepted the port's approximation as a divergence.
- **Render queue kept** ([CD-069](../technical/compatibility-register.md#cd-069)). Unity 4.2.1 keeps a material's own queue
  through a shader change or a property copy; Unity 6 drops it. The port writes it back. No such case was found in the campaign.
- **X-ray materials** ([CD-079](../technical/compatibility-register.md#cd-079)). The x-ray effect swaps shaders at run time; such a
  material at queue 2000 draws at 2002, which reproduces Unity 4.2.1's opaque order in two-engine fixtures.
- **Engine work** ([CD-061](../technical/compatibility-register.md#cd-061)). As in 4.2.1, the port skins characters on the CPU and
  renders without graphics jobs on Windows.

## Where to go next

- [Particles](06-particles.md)
- [Shaders](04-shaders.md)
- [Divergences](../fidelity/divergences.md)
