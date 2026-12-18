# Android

## The build

The Android build is compiled with IL2CPP (Unity's C#-to-native compiler) for ARMv7 and ARM64, with OpenGL ES 3 and ETC2
textures. Its package name is `com.glu.ewarriors2.port`, version 4.3.1 (435), as the maintainer chose: different from the
original's, but similar.

## Glu's Java and native code

The shipped Android player called Glu's Java plugins and native libraries (bundle unpacker, wallet, Play Games, Facebook, Tapjoy),
which are not in the project. The Android build sets the `EW2_DESKTOP_SDK` define, so it compiles the same desktop stand-ins as
Windows ([CD-049](../technical/compatibility-register.md#cd-049)). Checks of the running platform still take the Android side: the
streaming-assets path, the Play Store link and Unity's on-screen keyboard. Real touches pass through unchanged, so multi-touch is
the phone's own.

## Asset bundles

The original copies its 11 asset bundles from the package into Unity's cache on first launch, decompressed; on the device that copy
plus the package came to about 750 MB. The maintainer chose Dragon Slayer's solution: the Android build stores the bundles in the
package with LZ4 compression and reads them in place, with no cache copy
([CD-071](../technical/compatibility-register.md#cd-071)). A cache left by an earlier port build is cleared once. On tablet C
the result took 244.9 MB of package and 7.0 MB of external files. This is a divergence; Windows and the editor keep the
shipped flow.

## Player settings

- **Drawing:** Unity 6 by default draws each frame into an off-screen buffer and copies it to the screen. Unity 4.2.1 had no such
  setting, so the port sets the blit type to Never and draws straight into the window
  ([CD-058](../technical/compatibility-register.md#cd-058)).
- **Gamepads:** only devices that report themselves as gamepads count (see [combat and input](10-combat-and-input.md)).
- **Icon:** the same art as the shipped icon, from the sharp 1024-pixel artwork and without the Android frame, by the maintainer's
  choice.
- **Frame rate:** a target of 60 frames per second (see [timing and frame pacing](14-timing-and-frame-pacing.md)).

## Devices tested

- **Phone B** (Android 12): the latest release candidate installed over the one before, two launches with a clean
  log, 59.9 frames per second in the tutorial room.
- **Phone A** (Android 13): the final package installed over an earlier port build, two launches with a clean log, 60 frames
  per second; earlier candidates and engine probes ran here too.
- **Tablet C:** a fresh install opened all 11 bundles in place and reached the tutorial fight.

Not checked on Android: a level played past level 2. The IL2CPP build's float results are not replayed against the Windows build;
rotation maths on ARMv7 matched in 18,065 of 18,091 cases (the rest differ in the sign of NaN), and ARM64 was not run. The
maintainer accepted this gap as a divergence.

## Where to go next

- [PC adaptation](16-pc-adaptation.md)
