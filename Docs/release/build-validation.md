# Build validation

What was checked on the latest release candidate, built by the maintainer from the generated release tree, and what is still to
be checked on a fresh clone of this repository.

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
