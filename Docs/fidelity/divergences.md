# Where the port differs from the original

> Every place where the port knowingly differs from its target, with the reason. The target is what the developers saw in their
> Unity 4.2.1f4 editor, not a phone (see [the reference editor](../how-it-works/02-the-reference-editor-as-oracle.md)). Each item
> names the maintainer's decision. Quotes are the maintainer's words as the project records give them; where the records hold no
> words, the item says "recorded as accepted".

## The release list

The release may hold the original game, the port's shims and adapters, and the divergences the maintainer accepted; nothing else.
These ten were listed for the release.

| Item | What differs | The maintainer's reason | Register |
|---|---|---|---|
| Frame rate | The shipped game ran at 30 frames per second. The port caps at 60 on every platform, phones included (on Android it asks the screen for its 60 Hz mode), and converts the per-frame rules that visibly change at 60. | "60 as the minimum even on mobile"; the frame-rate method is left for later (see below). | [CD-033](../technical/compatibility-register.md#cd-033) |
| Loading hold | A level starts only after the loading screen has been up 2.5 seconds, on every platform. | On Windows a level loaded so fast that the loading tip only flashed; 2.5 s is about as long as a phone load took. "About 2.5 seconds is fine"; on the look: "Feels right". | [CD-046](../technical/compatibility-register.md#cd-046) |
| Region lookups | The multiplayer region ping looks up its three server names off the main thread. The shipped first launch froze 120 to 191 ms per region. | "Move it off-thread" | [CD-022](../technical/compatibility-register.md#cd-022) |
| Windows window | Borderless fullscreen instead of Unity 4.2.1's exclusive fullscreen. | "I want borderless window", for screen capture. | [CD-058](../technical/compatibility-register.md#cd-058) |
| Key and pad releases | Every key and pad button release of a frame reaches the game. The shipped code took one per frame and could leave the hero frozen in its charge. | "for our port real players would suffer" | [CD-064](../technical/compatibility-register.md#cd-064) |
| Particle lifetime ties | Unity 4.2.1 keeps a particle at exactly zero life one frame longer and counts a birth on the frame's end; the port does not emulate this. | Recorded as accepted, as a known one-frame difference. | [CD-063](../technical/compatibility-register.md#cd-063) |
| Particle restart | After `time = 0; Play` on a playing loop, 4.2.1 restarts the emission count and Unity 6 carries it over; not emulated. | "almost invisible to players & doesn't affect core gameplay" | [CD-045](../technical/compatibility-register.md#cd-045) |
| Android delegates | On Android, two empty-target delegates of one signature that point at different methods compare as equal. | No decision by the maintainer is recorded; the difference is stated in the register only. | [CD-036](../technical/compatibility-register.md#cd-036) |
| Splash size | Unity 6 scales the shipped Glu image to cover the window; 4.2.1 drew it at its pixel size. | The splash itself: "No Unity splash like original game, only Glu splash". The scaling is recorded as accepted as a Unity 6 limit. | [CD-048](../technical/compatibility-register.md#cd-048) |
| Crash logs on Windows | The Windows player writes a log file (off as shipped); stack traces are kept for errors and exceptions only. | Recorded as accepted; the recorded reason is that players can post crash logs. | - |

## Decided after the list

- **Android launcher icon.** Decided: the game's sharp 1,024-pixel App Store artwork without the Android frame, in place of the
  shipped 36 to 144-pixel icons. The maintainer: "Use this". The Windows program icon already uses the same artwork.
  ([CD-059](../technical/compatibility-register.md#cd-059))
- **Gamepads on Android.** The port counts only devices that report as gamepads. The original also counted phone B's
  fingerprint sensor as a gamepad and hid the touch attack button after the tutorial's first attack. The maintainer: "Gamepad
  buttons only". ([CD-007](../technical/compatibility-register.md#cd-007))
- **Bundles read in place on Android.** The Android build reads the game's bundles from the package instead of copying them into
  a cache at first launch. The reason recorded: the package was about 750 MB against the original's 450 ("I want Dragon Slayer's
  solution"). Windows and the editor keep the shipped flow. ([CD-071](../technical/compatibility-register.md#cd-071))
- **Incremental garbage collection** is on, where 4.2.1 paused the game for each collection. Only frame pacing differs. The
  maintainer: "Turn incremental GC on". ([CD-061](../technical/compatibility-register.md#cd-061))
- **Keyboard movement is instant** (input gravity and sensitivity 1000), not the shipped value 3 the 4.2.1 editor would have
  used for keyboard moves. The maintainer: "Keep
  instant". ([CD-021](../technical/compatibility-register.md#cd-021))
- **Mouse wheel on Windows** scrolls the game's lists by a fixed distance per wheel step, whatever the mouse. The maintainer: "it
  has to be fast & the speed is universal no matter the mouse". ([CD-073](../technical/compatibility-register.md#cd-073))
- **Boss Rush opens offline.** Where the dead server's time request fails, the computer's clock stands in, on every platform.
  The maintainer: "Always on, all builds". ([CD-057](../technical/compatibility-register.md#cd-057))
- **Store links** open the game's Play Store page in the Windows browser, by the maintainer's decision; Android opens the Play
  Store as shipped.
  ([CD-044](../technical/compatibility-register.md#cd-044))
- **Editor only:** Editor Play keeps its saves apart from the Windows player's ("Yes, separate them"), and an editor guard refuses
  an interactive save over the committed project assets. Neither is in a player.
  ([CD-066](../technical/compatibility-register.md#cd-066), [CD-072](../technical/compatibility-register.md#cd-072))
- **Crash refund at start-up.** The original refunds the Glu Coins spent in a level that was closed before it ended, but it
  does so before its wallet is set up, so every later start stays on the loading screen (the maintainer reproduced it with the
  original package). The port makes the same refund after the wallet is set up. The maintainer: "Fix it as deviation".
  ([CD-085](../technical/compatibility-register.md#cd-085))

## Small engine differences recorded as divergences

Each was measured against 4.2.1f4, judged small, and recorded with the maintainer's decision. No shim was built.

- **Trigger exits after a teleport** (spawn, respawn, cut-scene placement) run one physics step (0.02 s) apart from 4.2.1. The
  maintainer: "Leave as DEVIATED".
- **Particle death frame.** A particle dies one frame apart in about 20 % of cases at a fixed frame time, and in 0 of 20,000
  with real frame times. The maintainer: "Record as DEVIATED".
- **Long frames and particles.** In a frame longer than 0.03 s, 4.2.1 carries leftover particle time into the next frame and
  Unity 6 does not. Two shipped effects show a different particle count for one frame, only on hitch frames below 60 frames
  per second. The maintainer: "Accept it".
- **Order of tied transparent objects** switched on and off in one frame. A run-time census found about 90 first differences per
  game-minute, nearly all between look-alike sprites (two health bars, target arrows, damage numbers). The agent judged it minor;
  the maintainer's condition was "If it's not too visible & serious accept as deviation".
  ([CD-043](../technical/compatibility-register.md#cd-043))
- **Taps on an exact collider tie.** Unity 6 keeps the last registered button. On two world-map strips at tower-icon edges this
  opens the other panel: Dungeon 1 instead of Dungeon 2, and Dungeon 4 instead of the main tower; the player backs out. The
  maintainer: "Mark as DEVIATED since it's rare & easily undoable by players".
- **Loot-drop physics leftovers.** 55 of 2,000 drops onto a seam end 1 to 10 cm from where PhysX 2.8.3 puts them, and drops
  touching moving bodies are not emulated. The maintainer: "Record as DEVIATED".
  ([CD-029](../technical/compatibility-register.md#cd-029))
- **The smallest texture levels.** The 4.2.1 editor's phone emulator copies one block row into a 2x2 level; the port decodes it
  as phones and the format specification do. Seen only at 64 to 128 times minification. The maintainer chose the phones' decode.
- **One single-key animation curve** (a store button's drag offset) is applied by Unity 6 and not by 4.2.1; the button cannot
  be dragged, so nothing shows. The maintainer: "Record, no fix".
- **Gamepad buttons** on Windows are inferred from the shipped Android mapping and were never measured on a pad. The
  maintainer: "Yes" to recording this. ([CD-014](../technical/compatibility-register.md#cd-014))
- **Failed purchase message.** Real-money purchases cannot succeed in either version. The port shows a connection time-out
  after about 33 seconds; today's original most likely shows its purchase-failed message (inferred). The maintainer:
  "Accepted". ([CD-009](../technical/compatibility-register.md#cd-009))
- **A Unity 6 log message.** Unity 6 logs "Step Offset must be less or equal to ..." for one trap's zero-size controller; it has
  no effect on motion. Recorded as accepted; the record does not name who accepted it.

## Unity 6 differences not reproduced

- **The frame-rate method.** The port ships the 60 cap above. A 30 Hz game step with smoothing between frames, the way to keep
  every 30 fps rule at any display rate, is deferred to a second release. The maintainer: "Ok" to moving it, and earlier "ship
  the game as playable then work on the frame rate later". Tied to it and open: the feel of enemy movement, one-particle
  differences under uneven frame times, and the frame rules at uneven frame times.
- **One trigger case.** A same-value scale write on a watched hit box makes 4.2.1 re-test the pair; the port never enters. No
  game code makes that write on those boxes, so it is unreachable in play. The maintainer's rule: act on a physics difference
  only when it is reachable in play with a visible impact over 0.09 cm.
  ([CD-055](../technical/compatibility-register.md#cd-055))
- **Android number results** of the controller and navigation code were not replayed against Windows. On 32-bit ARM the rotation
  maths was bit-identical on 18,065 of 18,091 cases (the rest differ in the sign of an invalid number). The maintainer: "Skip
  as it's not noticeable".
- **Untested code.** 6,800 of 11,714 game methods never ran in any test, mostly the dead online services, player-versus-player
  and debug code. The maintainer: "Skip, not needed".
- **The x-ray effect in a full game frame** was not compared with 4.2.1; the effect itself matches. The maintainer: "Skip, not
  needed". ([CD-079](../technical/compatibility-register.md#cd-079))

## Not a divergence, though it looks like one

- **Editor-only drawing traits.** The developers' Windows editor drew some edges, anti-aliasing and fog through Direct3D 9. The
  maintainer was offered the editor look or the phone look and chose "Keep phone look"; under the project's target rule this
  counts as faithful.
- **Lightmap brightness.** Twice the stored lightmap value is what the developers' editor drew; it was first recorded as a
  divergence and then withdrawn.
- **Errors at quit.** Unity 6 threw two errors while quitting where none of 565 logs of the 4.2.1 reference shows them; the port
  stops at the same point without the log. The maintainer: "Silence them since it's faithful".
  ([CD-084](../technical/compatibility-register.md#cd-084))
- **Android dialogs** are the phone's own native dialogs, as the shipped Java layer drew them.

## Where to go next

- [Original behaviour that was kept](shipped-behaviour-kept.md)
- [Compatibility register](../technical/compatibility-register.md)
- [Timing and frame pacing](../how-it-works/14-timing-and-frame-pacing.md)
