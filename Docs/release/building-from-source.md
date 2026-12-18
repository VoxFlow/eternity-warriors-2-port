# Building from source

## Requirements

- **Unity 6000.3.8f1**, exactly this version, with Windows Build Support (Mono) and, for Android, Android Build Support (IL2CPP) with its OpenJDK and Android SDK & NDK
  Tools sub-modules ticked in Unity Hub.
- Nothing else: the build runs inside Unity and calls no outside script.

## Open and play in the editor

1. Open the repository folder in Unity Hub with Unity 6000.3.8f1. The first open imports everything, which takes a few minutes. A
   first open with a fresh `Library` compiles with 0 errors and 0 warnings.
2. Open the scene `Assets/Scenes/bootstrap.unity`.
3. Press **Play**.

The game boots as the shipped game did, but without asset bundles: the project keeps its developers' editor state, in which the
game's own non-bundle loading path runs. The editor's scene list holds `bootstrap` and the 38 bundle scenes, and the generated
pointers in `Assets/Editor/Late` let that path find its assets. From an empty profile, Play goes from `bootstrap` through
`enterPointScene` and `emptyScene` to the first tutorial level; with a save it goes to the world map.

**Editor Play keeps its own save**, apart from the Windows player's, so playing in the editor never touches the player's
progress. This is a port deviation: Unity gives the editor and the player the same folder. Editor Play's files are in a subfolder
named `Editor` of the folder Unity gives the editor under `AppData\LocalLow\glu`. In the latest release check that folder was
`E. Warriors 2`, so the save was `E. Warriors 2\Editor\files\savegame.bin`; the player's folder is `E_ Warriors 2`. To start Editor
Play from a new game, close the editor and delete that `Editor` subfolder.

In Play mode the Console shows a few errors that come from the original game. It expects Glu's online services, which no longer
exist, so it logs the same messages offline as the original does in the Unity 4.2.1 editor:

- `InvalidOperationException: GWalletHelper is not initialized` (twice at boot);
- `InvalidOperationException: Not initialized` (in-app purchase);
- `SendMessage onGWalletIAPRecommendationsChanged has no receiver!`;
- `User not signed in`;
- occasionally `PhotonView ID duplicate found` (the original's multiplayer objects).

Two more come from Unity 6, not the game: `Component GUI Layer in UICamera ... is no longer available` (Unity 6 removed
that component; the port's stand-ins do its work), and at times an `ArgumentOutOfRangeException` from the editor's own search
indexer.

Two editor guards keep the committed assets as they are:

- When Play ends, every material asset under `Assets/Bundles`, `Assets/Material` or `Assets/Resources` that Play changed is
  reloaded from disk. The shipped code writes to material assets at run time; on a phone those writes were lost at exit.
- An interactive editor save of a committed asset is refused, because a Unity 6 save rewrites it. The list is
  `Assets/Editor/EW2SaveGuard.txt`. Batch-mode runs, including the build, are exempt. **Tools > EW2 > Allow Saving Committed Assets
  (this session)** lifts the guard for one editor session.

Much of the data (navigation meshes, lightmaps, some meshes, particle and import settings) was converted from the original once,
by tools that are not in this repository. A Unity re-bake of a navigation mesh or a lightmap replaces the original data with
Unity 6's own. See [data sources](../technical/data-sources.md).

## Build the Windows player

Use `EW2Build.Run` from the command line:

```
Unity.exe -batchmode -quit -projectPath <repository> -executeMethod EW2Build.Run -ew2BuildOut <output folder>\EW2.exe
```

- The build first builds the 11 asset bundles under their shipped names and the store data bundle. If one fails, it stops before
  the player build.
- It writes the bundles' hashes and sizes into the game's bundle database and switches the game to bundle mode for this build
  only; both are restored afterwards and checked on disk.
- The player holds only the `bootstrap` scene, as the shipped player did; the other scenes are in the scene bundles.
- The bundles are copied next to the player under `EW2_Data/StreamingAssets/Bundles`, and the store data bundle `056a68f_431` to
  `EW2_Data/StreamingAssets`. On Windows the bundles keep the shipped LZMA compression.
- Every build from this repository is a release build: no development build, no test code. The player logs stack traces for
  errors, asserts and exceptions only (script code only); the setting is made for the build and restored afterwards.
- `build_result.txt` in the output folder is the build's record (result, errors, warnings, bundles copied, the restores). It
  counts one error on every build: the GUI Layer notice above, which Unity reports while building the `bootstrap` scene. The
  build exits 0 only when the player built and every restore holds; it exits 1 otherwise, and 2 when `-ew2BuildOut` is missing.

## Build the Android package

```
Unity.exe -batchmode -quit -projectPath <repository> -buildTarget Android -executeMethod EW2Build.Run -ew2Android ^
  -ew2BuildOut <output folder>\EW2port.apk ^
  -ew2Keystore Signing/ew2-port.keystore -ew2KeyAlias ew2port -ew2KeyPass <password from Signing/README.md>
```

- The build sets IL2CPP for 32-bit and 64-bit ARM (ARMv7 and ARM64), minimal managed code stripping (`Assets/link.xml` keeps the
  game's assemblies), no engine code stripping, OpenGL ES 3 and ETC2 textures. It sets the package name
  `com.glu.ewarriors2.port` and the shipped version, 4.3.1 (version code 435). All of these are restored after the build, so
  the project settings stay unchanged.
- The build adds the scripting define `EW2_DESKTOP_SDK` for this build only. Every platform guard of the code reads it, so the
  Android player uses the same desktop stand-ins as Windows for Glu's Java plugins, which this project does not contain. Without
  the define (Windows builds, and the editor on any build target) every guard reads as in the original game.
- The bundles are copied into `Assets/StreamingAssets/Bundles` for the build and removed afterwards. The Android player reads them
  in place from the APK, so they are built with LZ4 compression and stored uncompressed in the APK. `-ew2BundleCompression none`
  builds uncompressed bundles instead (for measurement).
- **Signing.** The project's signing key is public on purpose and is in `Signing/` (see `Signing/README.md` for the alias and
  password). A build signed with it installs as an update over the released APK and keeps the save. The key settings are used
  for that build only and restored afterwards, so no password stays in the project settings. Without `-ew2Keystore` the APK is
  signed with Unity's debug key; Android then refuses it as an update to the released APK until that is uninstalled, which deletes
  its save.

## Where to go next

- [Build validation](build-validation.md)
- [Code map](../technical/code-map.md)
- [Troubleshooting](../start/troubleshooting.md)
