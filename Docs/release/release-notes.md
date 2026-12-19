# Release notes

## v4.3.1-port.2

- Fixed: after the game was closed during a level in which Glu Coins were spent, every later start stayed on the loading bar.
  The original game does the same; the port now refunds those coins after the wallet is set up and starts normally. A save
  stuck this way in v4.3.1-port.1 starts again with v4.3.1-port.2, and the coins are credited.
  ([CD-085](../technical/compatibility-register.md#cd-085))
- Fixed: on a 90 Hz Android screen the game ran at 45 frames per second instead of 60. The game now asks Android for the
  screen's 60 Hz mode, and again when it gets focus back. A screen that stays at another rate is followed, never below 60.
  ([CD-033](../technical/compatibility-register.md#cd-033))
- The release smoke checks now also require that the game finishes its start-up, and include a run with a planted refund.
- Checked on Windows and on tablet C (Android 15, 90 Hz screen), see [build validation](build-validation.md). The Android
  package is signed with the same key, so it installs over v4.3.1-port.1 and keeps the save.

## v4.3.1-port.1 (first public release)

- Windows 64-bit player (Mono) and Android package (IL2CPP, 32-bit and 64-bit ARM), built from Unity 6000.3.8f1.
- Android package name `com.glu.ewarriors2.port`, version 4.3.1 (435), the shipped version. It installs beside the original game
  and is signed with the public key in `Signing/`, so later releases install over it and keep the save.
- The game of the 4.3.1 Android release, played offline. Requests to Glu's servers fail locally, as on a phone today. The Photon
  multiplayer library is unchanged.
- Windows: mouse and keyboard controls (see [controls](../start/controls.md)), a borderless full-screen window, the Glu splash
  only, and a player log file for crash reports.
- Editor Play keeps its own save, apart from the Windows player's.
- Every divergence the maintainer accepted is listed in [where the port differs](../fidelity/divergences.md). Among them: the frame
  rate is not the shipped game's 30 frames per second, the loading screen stays up at least 2.5 seconds, and every key release
  reaches the game.
- Checked on a fresh clone of the release commit: the clone equals the committed tree, both players build from it, and the tree
  is unchanged after the builds. Also checked on the latest release candidate: both players build from the generated tree and pass the release-build check; the tree
  is unchanged after opening and Play; Editor Play reaches the first tutorial with only the expected messages; the Windows
  player ran with a new profile and with older saves; the APK installed over the previous candidate on phone B, and the final package on phone A. See
  [build validation](build-validation.md).

## Known limits

- Not checked with the latest release candidate: the frame rate during a fight or a level load, and a level past level 2 on
  Android.
- Multiplayer: whether the original game's account on Photon's servers still answers has not been checked.
- The port has not been tested with a game pad.
- The frozen data (navigation meshes, lightmaps, some meshes and settings) cannot be regenerated from this repository; a Unity
  re-bake replaces it with Unity 6's own.
- Timing at uneven frame rates: the game's frame-counted rules were checked at steady frame rates, and only partly with uneven
  frame times. A fixed-step method that would remove this question is planned for a later release.
- One engine edge case of the trigger rules is not reproduced: a hit box rescaled to its own size re-tests contacts on Unity
  4.2.1 and not in the port. No code in the game makes that write to a hit box, so it cannot occur in play.

## Where to go next

- [Download and run](../start/download-and-run.md)
- [Build validation](build-validation.md)
