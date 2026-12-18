# PC adaptation

## The rule

The shipped game is an Android build: the code its developers' editor would have run is compiled out, so there is no original
desktop behaviour to copy. The adapters below answer for Windows instead. The Windows player is 64-bit and runs on Mono.

## Input

- **Mouse as touch:** mouse button 0 is finger 0 ([CD-012](../technical/compatibility-register.md#cd-012)).
- **Keyboard and mouse in fights:** Glu's own key handler and the maintainer's PC schema (the full list is in
  [combat and input](10-combat-and-input.md)). The maintainer confirmed the real mouse and keyboard in play.
- **Mouse wheel:** scrolls EZGUI lists ([CD-073](../technical/compatibility-register.md#cd-073), see
  [user interface](11-user-interface.md)).

## The window

The Windows player runs as a borderless full-screen window, where Unity 4.2.1 used exclusive full screen. The maintainer chose this
for screen capture; it is a divergence. The player presents through a bit-blt swap chain, as 4.2.1's did, instead of Unity 6's
flip model, which copies every frame once more ([CD-058](../technical/compatibility-register.md#cd-058)). That reading comes from
the engines' code and a setting; no frame capture checked it (**supported**). On the maintainer's PC the player held 60 frames per
second (16.65 ms) both borderless and windowed.

## Desktop answers

- **Device facts:** [CD-004](../technical/compatibility-register.md#cd-004) answers the game's questions to Glu's Java helper
  from the PC: window size, the system language, a stable per-machine device id, and the save folder. App facts come from the
  shipped manifest and resources.
- **Number format:** the Android player parsed numbers in the invariant culture; a Windows player takes the user's region, where
  "0.7" can read as 7. [CD-024](../technical/compatibility-register.md#cd-024) sets the invariant culture before the first scene.
- **Second monitor:** Unity 4.2.1 reported one display on these platforms. Unity 6 lists every monitor, which made an iOS-only
  TV mode reachable on a two-monitor PC. [CD-065](../technical/compatibility-register.md#cd-065) reports one display.
- **Rate-this-game button:** the shipped store link has no handler on a PC, so the port opens the Play Store page in the browser
  ([CD-044](../technical/compatibility-register.md#cd-044)).
- **Quality level:** the game's own rule for machines with more than two processor cores is kept.
- **Log file:** the Windows player writes Unity's log file, which the shipped game had off. This is a divergence; the recorded
  reason is crash reports.

## Where to go next

- [Online services](17-online-services.md)
