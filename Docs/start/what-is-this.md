# What this project is

## The original game

Eternity Warriors 2 is a game for Android published by Glu in 2013 and built with Unity 4.2.1f4. The player's hero fights through
the levels of a series of towers, in Normal and Hard versions, reached from a world map. In a fight the hero moves with an
on-screen joystick and uses on-screen buttons to attack, block and parry, charge, dodge, use a weapon skill and a special, and
drink health and rage potions. An early tutorial teaches blocking and then parrying. The game has a store with
two currencies, and it had online parts: player-versus-player play over the Photon multiplayer service, and Glu's wallet, in-app
purchases, offers, ads and content checks on Glu's servers. Glu's servers no longer exist.

The port is based on the Android release 4.3.1 (package `com.glu.ewarriors2`, version code 435): an APK with an expansion (OBB)
file that holds the game's data. Its content loads from 11 asset bundles holding 38 scenes.

## What this port is

The port is a Unity 6000.3.8f1 project that reproduces that release on Windows and on current Android devices:

- **Code.** The game's two shipped C# assemblies were decompiled and recompiled for Unity 6. The code calls that Unity 6 removed
  or marks obsolete were rewritten to what they do in Unity 6, or kept with the reason named. The release holds only the original
  game, the port's shims and platform adapters, and the divergences the maintainer accepted.
- **Assets.** Scenes, prefabs, models, animation, textures, shaders and audio were exported from the shipped package. The 11
  bundles are rebuilt for Unity 6 under their shipped names, file names, asset ids and scene names, so the game's own bundle
  loader runs unchanged. Where Unity 6 reads the same data differently from Unity 4.2.1, the data was converted so that Unity 6
  gets what 4.2.1 got: for example the decoded mesh values, the navigation meshes (translated field by field, not re-baked) and
  the static batches.
- **Engine behaviour.** Where Unity 6 behaves differently in a way the game relies on, the 4.2.1 behaviour was measured and
  restored by a small run-time shim, after a probe in both engines showed the difference. A few engine parts were transcribed
  whole: the PhysX 2.8.3 character controller, the loot-drop contacts, and Unity 4.2.1's navigation crowd step.
- **Platforms.** On Windows the mouse acts as the phone's finger in menus, and a mouse and keyboard scheme drives the hero in a
  fight. The Android build uses the same desktop stand-ins as Windows for Glu's Java plugins, which the project does not contain,
  and keeps its save in the app's internal storage, where the original kept it.
- **Services.** Requests to Glu's hosts are answered locally as the failure a phone sees today, without network traffic. The
  Photon multiplayer library is left as the original shipped it.

## The fidelity target

The target is not "what a phone showed" but what the game's developers saw in their Unity 4.2.1 editor. Phone effects such as
floating-point rounding, graphics-chip precision and texture-compression artefacts are out of scope. Where the editor showed
something only because of its host renderer or editor tooling, not because of the game or the engine, the maintainer chooses case
by case between the editor's look and the phone's. The reference for every measurement is the Unity 4.2.1f4 editor playing the
shipped bundles. See [the reference editor as oracle](../how-it-works/02-the-reference-editor-as-oracle.md).

## What it is not

- It is not a remake or remaster. The port runs at the shipped quality level; better settings are left for a later, opt-in step.
  The few deliberate differences from the target are listed in [where the port differs](../fidelity/divergences.md).
- It is not affiliated with the rights holders. See the [disclaimer](disclaimer.md).

## Where to go next

- [Download and run](download-and-run.md)
- [How it works: overview](../how-it-works/01-overview.md)
- [Fidelity: where the port differs](../fidelity/divergences.md)
