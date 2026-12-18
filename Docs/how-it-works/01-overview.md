# How it works: overview

> Plain-English summary of the port's design. Each subsystem page gives the details and the evidence labels:
> **proven** (measured against the original or its engine), **supported** (consistent evidence, not measured directly),
> **inferred** (reasoned, not measured), **candidate** (seen once, not confirmed by a second observation).

## The starting point

The source is the Android release 4.3.1 of Eternity Warriors 2: an APK plus an OBB expansion file. "4.3.1" is the game's
version; the shipped data was built with Unity 4.2.1f4. The game code shipped as Mono assemblies that still carry their IL.

Most of the content is not in the main game data. The original keeps it in 11 asset bundles and 38 streamed scenes inside the OBB,
and loads them through Glu's own bundle loader.

## The pipeline

1. **Shipped package to recovered project.** The shipped data was exported with AssetRipper, bundle by bundle, so that every asset
   keeps the identity the shipped bundles gave it. A second, independent ripper was run as a cross-check. Both exports are kept
   untouched.
2. **Recovered project to Unity 6 project.** The export was imported into Unity 6000.3.8f1. Removed Unity 4 APIs were fixed by
   source edits. Static data the new engine reads differently (navigation meshes, static batches, lightmaps, settings, textures,
   meshes, animation clips) was repaired once by re-runnable tools. The Unity 6 project is the only copy that is changed.
3. **Content.** Unity 6 cannot load Unity 4 bundles. The build therefore rebuilds the 11 bundles as Unity 6 bundles with the
   shipped file names, asset ids and scene names, so the original loader runs unchanged. See
   [assets, bundles and loading](03-assets-bundles-and-loading.md).
4. **Players.** The port builds a Windows 64-bit player (Mono) and an Android player (IL2CPP, ARMv7 and ARM64).

## The target

The port reproduces what the original developers saw in their Unity 4.2.1 editor. Phones running the original are evidence, not
the target. The port uses the shipped quality level 0 ("Fastest") on every platform; better settings are left to a later, opt-in
phase. Where the port departs from the original on purpose, the maintainer decided it, and the item is listed under
[divergences](../fidelity/divergences.md). How the 4.2.1 editor is used as the yardstick is described in
[the reference editor as oracle](02-the-reference-editor-as-oracle.md).

## The rule for each difference

The default is a persistent fix in the data, made once at build or editor time. A run-time shim is used only for a proven
engine-behaviour difference, for behaviour that is dynamic in the original, or for an external service. An engine-behaviour shim
is added only after a probe run on both engines has shown the difference.

The port has two kinds of run-time code:

- **Shims** emulate a Unity 4.2.1 engine rule that Unity 6 does not follow, for example 4.2.1's rotation maths
  ([CD-056](../technical/compatibility-register.md#cd-056)). They apply on every platform, so the Android build of the port does
  not run the shipped code path unchanged, by design.
- **Adapters** stand in at a platform or service boundary, for example the dead content servers
  ([CD-011](../technical/compatibility-register.md#cd-011)).

Data fixes need no run-time code: for example, the 48 compressed meshes carry the vertex values Unity 4.2.1 decoded from them
([CD-040](../technical/compatibility-register.md#cd-040)). Every shim, adapter and recorded data fix has a row in the
[compatibility register](../technical/compatibility-register.md), with the original's behaviour, the evidence, why data alone
cannot fix it, the acceptance tests and how to undo it.

## The release strip

The public release is generated from the development project by a tool that sorts every file into classes. It keeps the original
game files, the shims and adapters, the divergences the maintainer accepted, the build tools and the Editor Play path. It strips
the autoplayer, probes, meters, soak tests, test build options, the enhancement layer and retired register rows; harness blocks
inside kept files are removed and the file is kept. Records, reports and reference projects are not published; this documentation
is written from them.

The generator refuses an unclassified file and a kept file that names a stripped type. The release check opens the generated
project in Unity 6000.3.8f1 (0 errors, 0 warnings), plays it from an empty profile to the tutorial, and checks that the tree is
unchanged after opening and playing.

## The pages

| Page | Subject |
|---|---|
| [02 The reference editor as oracle](02-the-reference-editor-as-oracle.md) | The 4.2.1f4 reference, probes, autoplayer |
| [03 Assets, bundles and loading](03-assets-bundles-and-loading.md) | Rebuilt bundles, load path, data fixes, Editor Play |
| [04 Shaders](04-shaders.md) | Translating the shipped GLES programs |
| [05 Rendering and lighting](05-rendering-and-lighting.md) | Lightmaps, batching, per-object lights, draw order |
| [06 Particles](06-particles.md) | Shuriken rules of 4.2.1 on Unity 6 |
| [07 Animation and transforms](07-animation-and-transforms.md) | Legacy clips, rotation maths, re-parenting |
| [08 Physics and triggers](08-physics-and-triggers.md) | Character controllers, drops, trigger timing |
| [09 Navigation](09-navigation.md) | The 4.2.1 navigation mesh and agents |
| [10 Combat and input](10-combat-and-input.md) | The fight loop and the controls |
| [11 User interface](11-user-interface.md) | EZGUI menus and the HUD |
| [12 Audio](12-audio.md) | Sound effects and music |
| [13 Saves and settings](13-saves-and-settings.md) | Where the game keeps its data |
| [14 Timing and frame pacing](14-timing-and-frame-pacing.md) | Frame rate and timing rules |
| [15 Android](15-android.md) | The Android build |
| [16 PC adaptation](16-pc-adaptation.md) | Keyboard, mouse and window |
| [17 Online services](17-online-services.md) | Dead hosts and offline answers |

## Where to go next

- [The reference editor as oracle](02-the-reference-editor-as-oracle.md)
- [Every place the port differs](../fidelity/divergences.md)
- [The compatibility register](../technical/compatibility-register.md)
