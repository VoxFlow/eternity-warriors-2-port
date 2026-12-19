# Testing and validation

> How the port was checked. The tools named here are not in this repository; see the
> [probe catalogue](../technical/probe-catalogue.md).

## The standard for a tool

Each tool shipped with its card: a test suite, planted faults, exit codes, a coverage line naming what it does not compare, and
an end marker. A tool is rated **extensive** when its suite plants a fault per compared field and grouping and its mutants are
killed; otherwise it is rated **bare / not up to par**, with the missing parts named. Reports give the rating with each result.

## The oracle: the Unity 4.2.1f4 editor

The reference is the ripped project opened in the Unity 4.2.1f4 editor with the shipped Android bundles, so it runs the original
game. Rules no probe reaches were read from the shipped engine library, and the drop and controller rules were run against the
real PhysX 2.8.3 libraries. The reference has known limits:

- it cannot run the shipped OpenGL ES 2.0 shader programs, so some renders were judged on the Unity 4.5.4 stand-in;
- its x-ray shader is a ripper placeholder, so it is no oracle for the x-ray effect;
- in batch mode some lightmapped surfaces draw pure white, so pictures come from the visible editor.

## Two-engine probes

A probe is built from one source for both editors and run with a same-input pair (A/A) and a planted fault. Examples:

- triggers: with the shim on, 18 of 19 player cases equal 4.2.1; with it off, 17 of 19 differ;
- the character controller against the real PhysX 2.8.3 on 1,536 box-corner cases, all equal;
- the arena fall: 180 of 180 lines identical between 4.2.1 and the port's controller emulation;
- the wallet round trip: 0 failures of 25,728 on 4.2.1's Mono, 5,711 on Unity 6 before the fix, 0 after.

## Autoplayer campaigns

An in-player autoplayer drives the game through its own input: the tutorial, both towers, the dungeons, dragon and arena levels,
and the menus. A 25-row campaign was the regression run, compared with the baseline of earlier runs. Shop, sell and upgrade
contract tests passed 16 of 16 on the port and the same on the 4.2.1 reference. On the latest candidate's source, a run won four
levels in both towers, up to the second tower's level 8 on Hard, with no deaths.

## Censuses

The engine API, system rules, data and platform calls were each censused against the shipped game. The data census paired
184,252 objects and explained all 58,024 differing fields. A coverage census found 4,845 of 11,713 game methods run (41 %); the
rest is mostly online play and the services behind the offline stand-ins.

## Release checks

- The release project opens in Unity 6000.3.8f1 with 0 errors and 0 warnings, plays from an empty profile to the tutorial with
  no unexpected message, and is unchanged after open and play.
- The release-build check finds none of the stripped names in either player.
- A shim census finds every registered shim in both players, and fails as it must on a planted missing one.
- A Windows smoke runs four save cases; an editor-stamped save quits and is deleted, as the original does.
- On phone B (Android 12) the latest candidate installed over the last, the log check was clean on two launches,
  and the tutorial room held 59.9 frames per second.

## Device checks

- Phone A ran a 15-minute session with the maintainer playing: one process throughout, no uncaught exception, and one
  accepted Unity 6 message.
- Tablet C (Android 15) held 90 frames per second at its 90 Hz panel, with 16 late frames in about four minutes of play;
  the maintainer accepted it. v4.3.1-port.1 ran at 45 frames per second there; v4.3.1-port.2 switches the screen to 60 Hz
  and ran at 60.2.
- The Android log checker sorts a session's log into classes (ahead-of-time compile, uncaught, native crash, fatal, not
  responding, error, known). It has planted faults for every class, and a real-phone oracle for four of them.

## The maintainer's own play

The maintainer listened ("Sounds right"), watched the loading hold ("Feels right"), confirmed mouse and keyboard ("Yes, all of
them"), played past the tutorial vases on phone B, and played the thirteenth candidate on Windows ("it seems fine").
That play stops at level 2, after the first block-to-parry tutorial; beyond it the autoplayer runs.

## What was not checked

- The frame-rate method, and the frame rules at uneven frame times: deferred to a second release.
- Phone A for the latest candidate; frame rate during a fight or a level load on the release player.
- A level past level 2 on Android.
- An incoming notification, low memory and airplane mode on a device.
- A console gamepad: the maintainer has none.
- 6,800 of 11,714 game methods, mostly dead online services, player-versus-player and debug code.
- A build from a fresh clone of the release repository (see [build validation](../release/build-validation.md)).

## Where to go next

- [Failure ledger](failure-ledger.md)
- [Build validation](../release/build-validation.md)
