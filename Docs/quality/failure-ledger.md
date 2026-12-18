# Failure ledger

> The project kept a ledger of every blocker and wrong turn, with its cost and the lesson. This page summarises the
> ones that shaped how the port was built. The full ledger is a working record and is not in this repository.

| What went wrong | Cost | What changed |
|---|---|---|
| Enemies appeared outside the tutorial's walls and fell out of the level. Engine rules were suspected; the cause was a shim's state kept on enemies reused from a pool. | about a session, and one wrong shim | Compare the history of the instances that fail (pooled or fresh) before blaming the engine; pooled shim state resets on disable. |
| The autoplayer reported 0 errors while a run's log held 97 exceptions: a version check compiled the old Unity 4 log hook. | about 15 runs, with wrong "0 errors" conclusions | Check a tool's own counter against the raw log in its first run. |
| The port's text was 34 % wider than on the phone. Fonts had taken the ripper's file names, and the game picks spacing by font name. | found by the maintainer, not by a census | Census where each asset's run-time name comes from, imported assets included. |
| A trigger shim treated an unchanged position as "not moved"; 4.2.1 counts any write. | about a day | Probe a negative control for every "nothing happens" premise: untouched, written unchanged, moved. |
| Offline checks of the controller emulation ran under .NET, while the game's Mono keeps float steps in double precision. | since the emulation was written; found in about 1.5 h | Validate float code on the runtime that ships it, replaying the game's own logged inputs. |
| Android builds saved to the wrong folder for two weeks; a build-time rewrite had changed the port's own device code. | about two weeks unnoticed | Port device code uses a guard form the rewrite keeps; the build copy is checked for it. |
| On the first Android candidate every touch on the combat buttons became a block: the Windows controls compiled into the Android build, and Android reports touches as mouse buttons. | about 15 minutes, found in the maintainer's play | Decide each desktop adapter per platform; run a touch device before a release candidate. |
| A 15-minute phone session was reported clean from the process id alone; its log held an uncaught exception from a shim that used run-time code generation, which IL2CPP lacks. | about 20 minutes, and two candidates | Report a soak only with its log check's verdict; after a backend switch, check every shim for run-time code generation. |
| Zombies showed the x-ray colour while in plain view: a shim left its sort values on objects that no longer matched its condition. | about a session | A shim that writes state on a condition writes the default back when the condition ends, with a planted fault. |
| A shim was approved and built for an anti-aliasing difference that was not there in the game: the probe camera differed from the game's. | about 2 hours and a reverted decision | Force the old behaviour in the game and require a visible change before writing a shim. |
| A script emptied the gap register: it opened the file before building the text, then failed. | about 25 minutes | Build the whole text first, write to a temporary file and replace. |
| The release project did not compile: a type declared inside a stripped file was still named by kept code. | about 30 minutes | A strip check reads what removed files declare, not only their names. |
| The touch attack button vanished after the tutorial's first attack. A port bug was assumed; the original did the same on a phone whose fingerprint sensor reports as a joystick. | about 1.5 hours | At the first run on a device, compare the input devices the game lists with the real ones. |
| Smoke checks held the wrong save folder and one re-saved the maintainer's own save. | about 1.5 hours over two sessions | List where the player writes before holding a profile. |
| A one-time 110 to 200 ms hitch in the tutorial was chased through five guesses, each with a build. | five builds | Capture a profile before timing candidates. |

## Where to go next

- [Lessons learned](lessons-learned.md)
- [Corrected claims](../history/corrected-claims.md)
