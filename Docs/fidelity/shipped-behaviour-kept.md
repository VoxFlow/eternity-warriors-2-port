# Original behaviour that was kept

> Behaviour of the shipped game that a modern port might "fix" but this one keeps, because the target showed it. The target is
> what the developers saw in their Unity 4.2.1f4 editor. Where the port does change shipped behaviour, the item links to
> [the divergences](divergences.md).

## Quirks of the original

- **Errors the original logs offline.** With Glu's servers gone, the original logs its own messages at start: the offline update
  check, the wallet and in-app purchases not initialized, and a duplicate PhotonView message that both engines print. The port
  logs the same lines. So does the shipped game's `AddToThreat() THIS IS NOT GOOD!` error during play.
- **Errors the 4.2.1 reference throws too.** In a long campaign run the port logged errors in the hero's spawn and the potion
  purchase of the level screen; the 4.2.1 reference throws the same ones.
- **The arena fall.** In one of 1,667 recorded autoplayer runs (one of the 25 that reached that stage) the hero fell through the
  floor of a dungeon arena. The game moves the hero down by its full gravity value every frame. Unity 4.2.1's PhysX 2.8 controller
  ignores a floor it already touches, so that move passes through. In a probe the port's controller emulation and the 4.2.1f4
  editor gave 180 of 180 identical lines; Unity 6's own controller never falls. What put the hero against the floor is not known.
  The maintainer: "Accept since it's faithful".
- **A save from another platform.** The game ties a save to the platform that wrote it. A save stamped by another platform, or
  by Unity Editor Play, which shares the Windows save folder, makes the game start a new game, not save, and quit once. This is
  the original's own rule, measured on 4.2.1.
- **Boss animations that stop.** A boss can hang in a clip that never ends when a hit-stop and an animation freeze overlap. The
  game's own animation code does this the same way in both engines.
- **The loading logo** reaches into the black bars at wide screen shapes; the original does the same.
- **The dragon's fall sound** comes 1.28 s before its body lands, in both engines.
- **Not enough Glu Credits.** With no credits, the Endless mode's buff panel asks "Not enough Glu Credits. Buy more?", as the
  original does.
- **The 48-hour offers** start, save and count down, but their bonus needs a real-money purchase, and the store answers "Unable
  to bind to billing service", as the original does today. The maintainer: "Leave as is".
- **Multiplayer** stops at the same Google Play Services check in the 4.2.1 editor and in the port.
- **The run counter** behind the second-launch notification question returns the count read before it is raised, as the
  original's Java code does.
- **The charge stall** (a key release lost when two come up in one frame) and **the fingerprint sensor counted as a gamepad** are
  shipped behaviour that the port changes on purpose; see [the divergences](divergences.md).

## Unity 4.2.1 rules restored

Each was measured in the Unity 4.2.1f4 editor or read from the shipped engine library, then restored. Some parts were first
measured on a Unity 4.5.4 stand-in; the register labels those **supported**, not proven. See the linked pages.

- **Triggers.** 4.2.1 re-tests a trigger pair only in a physics step in which one of its shapes was written. On 19 player trigger
  cases the port matches 4.2.1 on 18; the other is not reachable in play. The first "stay" event comes one step after "enter".
  ([physics and triggers](../how-it-works/08-physics-and-triggers.md))
- **The PhysX 2.8.3 character controller, loot drops and 4.2.1's crowd steering** are transcribed and checked against the real
  libraries. ([navigation](../how-it-works/09-navigation.md))
- **Rotation and re-parent arithmetic** follow 4.2.1's results.
  ([animation and transforms](../how-it-works/07-animation-and-transforms.md))
- **Per-object lights, trails, shared particle randomness, lightmap binding and the order of tied transparent objects** follow
  4.2.1. ([rendering](../how-it-works/05-rendering-and-lighting.md))
- **Particles are culled when unseen and caught up when seen again**, as in 4.2.1. ([particles](../how-it-works/06-particles.md))
- **Music ends at 4.2.1's stream end**, and 3D sounds keep 4.2.1's loudness (Unity 6 played them about 1.32 times quieter).
  ([audio](../how-it-works/12-audio.md))
- **Delegates to a method on an empty reference** are created as in 4.2.1 instead of throwing.
- **One display.** The game sees one display, as 4.2.1 reported, so the iOS TV mode cannot move the picture to a second monitor.
- **Number parsing** uses the invariant culture, as on the shipped Android player; a Windows player would otherwise take the
  user's region and could read "0.7" as 7.
- **On Android** the saves are in the original's internal folder, and the native alerts use the dark device-default theme that the
  original's settings gave them. ([saves](../how-it-works/13-saves-and-settings.md), [Android](../how-it-works/15-android.md))

## Data carried as shipped

- The 11 bundles keep the shipped names and asset ids; all 4,830 ids equal the shipped names.
- The navigation meshes are the shipped tiles translated field by field, not rebaked.
- Static batches are split back to each object's own mesh, and Unity 6 batches them again at build, as Unity 4's build did.
- Shaders are translated from the shipped OpenGL ES 2.0 programs.
- 498 textures keep the shipped mipmap levels.
- Sound effects are the original's decoded sound; the nine music tracks are the shipped files, byte for byte.
- Mesh values the old engine decoded differently are written as 4.2.1 decoded them.
- The quality level is the shipped level 0, "Fastest", on every platform; the layer collision matrix comes from the shipped data.
- Fonts keep their shipped names, so text spacing matches.

## Where to go next

- [Where the port differs](divergences.md)
- [Compatibility register](../technical/compatibility-register.md)
