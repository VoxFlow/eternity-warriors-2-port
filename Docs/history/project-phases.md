# Project phases

> How the port came to be, in order. Dates are left out on purpose; the order is what matters.

## Identify and rip

The game came as an Android package plus a separate data file (OBB). Every data file names Unity 4.2.1f4; the "4.3.1" in the file
name is the game's version, not Unity's. The package's own engine libraries are small Glu loader stubs; the real libraries sit in
the data file. Two independent rippers exported the game, and both exports were kept untouched and hashed.

## The route: rebuilt bundles

The shipped game loads its content from 11 asset bundles and 38 streamed scenes, not from its build settings. Unity 6 cannot load
Unity 4 bundles, so the build rebuilds 11 Unity 6 bundles with the shipped file names, asset ids and scene names, and the game's
own bundle loader runs unchanged. Editor Play keeps the developers' non-bundle path, so the project stays editable. Running the
player without bundles was rejected: the shipped loading path would then never run.

## Data first, shims second

The rule was fixed before the first patch: repair static data once with re-runnable tools, and add a run-time shim only for a
proven engine difference, dynamic original behaviour or an outside service, each registered. The navigation meshes were
translated from the shipped tiles, static batches split back, and shaders translated from the shipped programs.

## The oracle: from a stand-in to the exact engine

No 4.2.x editor was installed at first, so Unity 4.5.4 served as a stand-in and its results were labelled supported, not proven.
Unity 4.2.1f4 was then installed, and the ripped project was opened in it with the shipped Android bundles: a reference that runs
the original game. The stand-in had differed from 4.2.1 on enemy steering, so rules fitted on it were measured again.

## Engine behaviour

Engine rules the game relies on were measured with probes built from one source for both editors, then restored. Where a call-site
shim fell short, whole subsystems were transcribed and checked against the real libraries: the PhysX 2.8.3 character
controller, its loot-drop contacts, and 4.2.1's crowd steering for enemies.

## An autoplayer

An in-player autoplayer drove the tutorial, both towers, the dungeons, dragon and arena levels and a menu tour through the game's
own input, so that runs could be repeated and compared with the 4.2.1 reference.

## Android

Android builds (IL2CPP, 32- and 64-bit ARM) were added. The Android build compiles the Windows code paths and their adapters in
place of the shipped Java plugins and native libraries, which the project does not have.

## The target fixed

The fidelity target was fixed as the developers' Unity 4.2 project and engine behaviour, not device behaviour. A later rule covers
what the developers' Windows editor drew only because of its host renderer: there the phone may be chosen, but only after the
maintainer is asked with both options.

## The release plan

A phased plan, after Dragon Slayer's port, then ran: a checkpoint; a close-out with the maintainer's own looks and listens; release
tools (a content census, a release-build checker and an Android log checker); a Windows regression and a performance check;
Android checks; release candidates; this staging; and publishing only on the maintainer's go. The release holds the original game,
shims, adapters and the accepted divergences, and nothing else. A fix in any later phase goes back through the Windows regression.

## Closing the fidelity gaps

The project's open knowledge-base rules were labelled by kind: 633 at first, 244 of them fidelity. Fresh-context reviews checked
each open line against the record it cited, and the gaps were then worked one per pass, each with a probe in both editors. Seven
fidelity lines remain, all tied to the frame-rate method that the maintainer deferred to a second release.

## Release candidates

Fourteen release candidates were made. From the sixth on, each follows one procedure: a drift check, the content census, the
release project, an editor check of it, both players built from it and the release-build check, then smokes on Windows and an
Android device. A census of every shim in both players was added from the eighth. The maintainer played the thirteenth ("it
seems fine"); the fourteenth changes only quit time and the editor.

## Where to go next

- [Corrected claims](corrected-claims.md)
- [Testing and validation](../quality/testing-and-validation.md)
