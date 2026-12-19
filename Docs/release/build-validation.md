# Build validation

What was checked for v4.3.1-port.2, then on the release candidate of v4.3.1-port.1, built by the maintainer from the generated release tree, and what is still to
be checked on a fresh clone of this repository.

## v4.3.1-port.2

Two changes from v4.3.1-port.1: the crash refund at start-up
([CD-085](../technical/compatibility-register.md#cd-085)) and the 60 Hz screen-mode request on Android
([CD-033](../technical/compatibility-register.md#cd-033)). Checked on 2026-12-19 on a fresh clone of its source commit:

| Check | Result |
|---|---|
| Release tree generated again from the development project | only `GameManager.cs`, `EW2FramePacing.cs`, the register and the release stamp differ from v4.3.1-port.1 |
| Opens in Unity 6000.3.8f1 with a fresh `Library`, Windows and Android targets | 0 compiler errors, 0 warnings; Editor Play to the first tutorial with only the expected messages; tree unchanged |
| Both players built from the clone | succeeded; release-build check and shim census clean; clone unchanged after the builds |
| Windows player, a refund planted (50 Glu Coins) on an existing save | v4.3.1-port.1 stayed on the loading screen (the start-up check fails, as expected); v4.3.1-port.2 reached the game, cleared the refund and wrote the wallet |
| Windows player: new profile, own save, a save from an earlier build, the extracted zip | each passed, start-up check included |
| Android package | signed with the same key as v4.3.1-port.1 |
| Tablet C (Android 15, 90 Hz screen), installed over an earlier build with its save | install kept the save; two launches, one process each, start-up finished, log clean; the screen switched to 60 Hz and the game ran at 60.2 frames per second (95th percentile 16.70 ms, no slow frame); v4.3.1-port.1 ran at 45 there |
| Tablet C, Home and back | the screen went to 90 Hz on the home screen and was at 60 Hz again within 3 seconds of returning; same process |

The short runs now also require that the game finishes its start-up: a run that stays on the loading screen fails, even when the
window answers and the save is kept.

## How the release tree is made

The release tree is generated from the development project by a script, under the maintainer's rule: it keeps the original
game, the port's shims and platform adapters, and the divergences the maintainer accepted; nothing else. Every file of the
development project is classed first; an unclassified file stops the generator. The generator removes the test and measurement
code (whole files, and the test-only blocks inside kept files) and refuses a kept file that still names a removed type.

| Step | Latest release candidate |
|---|---|
| Content census | 12,736 files classed, 0 unclassified |
| Release tree generated | 227 files removed, 68 C# files rewritten, 402 test-only blocks removed; no problem reported |

## The maintainer's release builds

| Check | Windows | Android |
|---|---|---|
| Opened in Unity 6000.3.8f1 with a fresh `Library` (editor on the Windows and on the Android build target) | 0 compiler errors, 0 compiler warnings, 0 shader import warnings | the same |
| Editor Play from an empty profile | `bootstrap` to the first tutorial level; only the expected messages (see building from source), 0 unexpected | the same |
| Release tree unchanged after opening and Play | 0 changed files | the same |
| Player build | succeeded | succeeded; signed with the public key |
| Release-build check (no removed test type, test switch or test marker in the built player) | clean | clean |
| Every shim type of the compatibility register present in the built player | clean for 46 register rows | the same |
| Short run, first install (60 s) | the hero spawned in the first fight after 8.4 s; the maintainer's profile restored unchanged | - |
| Short run, the maintainer's own save | save kept and written back | - |
| Short run, a save from an earlier build | save loaded and written back; both currency balances unchanged | - |
| Short run, a save written by Editor Play (negative control) | the player quit and dropped the save, as the original does | - |
| Install over the previous release candidate | - | succeeded on phone B (Android 12) |
| Two launches, log check | - | one process each; log check clean (only known lines) |
| Frame rate in the idle tutorial room | - | 59.9 frames per second on a 60 Hz panel; 95 % of frames within 17.1 ms, none over 25 ms |

Two short runs of the Windows player first found one file written outside its own folders, in another game's folder. The player
cannot name that folder, and that game's own files had been written before the run started; the write is most likely another
program's. Both runs were repeated with no stray file.

On a test build of the same source, the port's autoplayer (not in this repository) played five levels of towers 1 and 2 in fast
mode: four were won, with no death; the fifth reached the run's time limit. Its log held no quit-time error. The errors it held
were the known offline messages, errors the original also throws in the Unity 4.2.1 editor, and errors caused by the autoplayer
choosing a level without choosing a tower, which a player cannot do.

## Earlier release candidates

The release candidate before the latest one was played by the maintainer, who reported no issue; the latest one differs from it
only at quit time and in the editor. Earlier candidates of the same line were installed and played on phone A (a
15-minute session with the log checked: no crash; one Unity 6 warning about a zero-size character controller, already explained
and accepted) and launched on tablet C (Android 15; log check clean).

## To check on a fresh clone of this repository

These checks were run on a fresh clone of the release commit on 2026-12-18:

| Gate | What it checks | Result |
|---|---|---|
| a | Opens in Unity 6000.3.8f1 and compiles clean | passed: 0 compiler errors, 0 warnings, on Windows and Android targets |
| b | Editor Play from `bootstrap` to the first tutorial fight | passed: only the expected messages |
| c | The tree is unchanged after opening, playing and building | passed: 0 changed files |
| d | Windows and Android release builds pass the release-build check | passed: both built from the clone; the release-build check and the shim census clean |
| e | A short Windows run and a device install | passed: four Windows runs (new profile, own save, an older save, a refused editor save) and two launches on phone A |

## Not checked

- The frame rate of the release player during a fight or a level load.
- A level past level 2 played on Android with the latest release candidate.
- Play with a game pad.

## Where to go next

- [Release notes](release-notes.md)
- [Testing and validation](../quality/testing-and-validation.md)
