# Porting a Unity 4 game to Unity 6: reusable notes

> Techniques from this port that should apply to other games of the Unity 4 era. They are lessons from one game; check each
> against your own game before relying on it.

## Set up the oracle first

- Use the exact engine as the oracle: open the export in the original Unity version (here 4.2.1f4) with the shipped bundles.
  A nearby 4.x editor is not a stand-in; Unity 4.5 differed from 4.2.1 on how navigation agents steer.
- Build each probe from one source for both engines, and write its predictions down before reading the output.
- Measure a rule inside the game on the exact engine before building a shim, with a meter that passes its own control.

## Keep the shipped loading path

- If the game loads its content from asset bundles, rebuild Unity 6 bundles with the shipped bundle names and asset ids rather
  than switching the game to a non-bundle mode: the shipped loader, cache and load timing then still run.
- Export by bundle: the ripper's type-grouped export could prove only 218 of 4,830 ids here.
- Unity 6 bundles have no main asset; find every place the game reads one.

## Check the export before anything else

- Scan the exported YAML for garbled hex arrays right after the rip: here every such array was garbled, and Unity 6 read -1 as
  268,435,455.
- Check the tag table: an empty first tag shifted every run-time tag by one.
- Imported assets take their file name in Unity 6, so a ripper's suffixes become run-time names; census code that tests names
  (here a font test made labels 34 % wider).

## Prefer data

Fix static data once, with tools, and keep run-time shims for engine rules, dynamic behaviour and missing services. Many Unity 4
results can be carried as data: the old engine's decoded meshes and animation curves, the shipped mip levels, a vertex layout the
new engine batches, a material queue value.

## Engine rules worth checking in any Unity 4 game

- coroutine wait wake-up, timed destroys, the level-loaded message order, delegates to a null object, equal-key sort order,
  child order after parenting, child searches below inactive objects;
- per-object light setup, stale lightmap state for unlit renderers, transparent and opaque tie order, dynamic batching layout,
  shader variants made at load;
- particle culling, the shared start random, Play and switch-off rules, negative scale on effects, trail geometry;
- the PhysX 2.8 character controller and contacts, when trigger pairs are re-tested, the first trigger Stay, the physics step
  value;
- the 3D sound level at the listener, how exported audio settings are read, where a streamed MP3 ends;
- layer names that collide with new built-in layers, string encoding of unpaired surrogates, float rounding in recompiled code.

The [engine differences](../technical/engine-differences.md) page gives this game's values for each.

## Platform code

- Unity 6 does not define `UNITY_5_0_OR_NEWER`; gate shared engine-version code on `UNITY_5_3_OR_NEWER`, or the 4.x branch
  compiles silently.
- The game branches on the debug-build flag; build release players for fidelity runs, and answer the shipped release values in
  Editor Play.
- A desktop stand-in for a native dialog must block the game's touches as the device's window does.
- A rewrite that turns desktop code on in the Android build is a fidelity change there: Android reports touches as mouse buttons.
- Switching to IL2CPP means re-checking every shim for run-time code generation.

## Frame rate

Converting per-frame rules to real time does not reproduce a 30 fps game above 60: rules reached through calls and per-frame
engine effects stay at the faster rate. This port caps at 60 and records the rest.

## Working practice

- Before building on a new rule or plan, have reviewers who did not write it check its premises; here they found broken premises
  in four of five plans.
- A shim that writes engine state to objects matching a condition must write the default back when an object stops matching.
- Every fallback in a dual-engine driver must exist in both engines.
- Re-check every line of a "what's left" list against the record it cites before closing anything.

## Where to go next

- [Engine differences](../technical/engine-differences.md)
- [Lessons learned](../quality/lessons-learned.md)
