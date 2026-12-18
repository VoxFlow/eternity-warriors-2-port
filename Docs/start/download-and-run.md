# Download and run

## Where to get it

Ready-made packages are attached to the **Releases** page of this repository. The source tree holds no built player: the green
*Code* button downloads the source project, which has to be built first; see
[building from source](../release/building-from-source.md).

## Windows

1. Download the Windows package and extract it to a folder you can write to.
2. Run `EW2.exe`.

The game starts on the Glu splash; there is no Unity splash. It runs in a borderless full-screen window. See
[controls](controls.md) for the mouse and keyboard.

The save is kept in your user profile, in `AppData\LocalLow\glu\E_ Warriors 2` (the save file is `files\savegame.bin` there).
The game's player preferences (Unity's PlayerPrefs) are kept in the Windows registry under
`HKEY_CURRENT_USER\Software\Glu\E. Warriors 2`. The Windows player also writes a log file, which the shipped game did not, so
that a crash can be reported with its log: `AppData\LocalLow\glu\E. Warriors 2\Player.log` (the previous run's is
`Player-prev.log` beside it).

## Android

1. Download the APK to the device and allow installing apps from your browser or file manager when Android asks.
2. Install it. It installs beside the original game, under its own package name, `com.glu.ewarriors2.port`.

- The APK of the latest release candidate is about 249 MB, because it carries all the game's bundles inside.
- The device needs OpenGL ES 3 and a 32-bit or 64-bit ARM processor. The project's minimum Android setting is API level 25.
- The save is kept in the app's internal storage, as the original kept it. Uninstalling the app deletes it.
- The release candidates were installed and run on phone B (Android 12), phone A and tablet C
  (Android 15); see [build validation](../release/build-validation.md).

## Updating

- **Android:** install the new APK over the old one. Every release APK is signed with the project's public key, so an update keeps
  your save. A copy signed with another key (for example a build of your own signed with Unity's debug key) has to be uninstalled
  first, and uninstalling deletes its save.
- **Windows:** the save is in your user profile, not in the game's folder, so replacing the game's folder keeps it (inferred from
  the save location).

## Where to go next

- [Controls](controls.md)
- [Troubleshooting](troubleshooting.md)
