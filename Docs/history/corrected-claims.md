# Corrected claims

> Beliefs the project held and later disproved, kept so nobody has to rediscover them. Each gives the wrong belief, what
> disproved it, and what is true instead.

## Retracted: a trigger rule given to the knowledge base

**The claim.** Unity 4.2.1 re-tests a trigger pair at every character-controller move, even one that moves nothing. The project
contributed this to the shared knowledge base.
**What disproved it.** The idle player calls that move every frame, yet in the 4.2.1 game web shots hit a still player late or
never in 86 to 92 % of cases. The first probe's character carried an enabled box collider; the game's player does not. Rebuilt
from the player's own components, a move of zero or of gravity alone never re-tested the pair.
**What is true.** For the player's controller-only body, a move re-tests the pair only if it displaces it. A correction was
proposed to the knowledge base.
**Lesson.** Build a probe fixture from the game's own setup, not a generic one.

## Corrected: what "moved" means for a trigger

**The guess.** A hit box whose position did not change since the last physics step counts as not moved.
**What corrected it.** Probes in both editors: same-value writes, a move and back, and a constant animation all make 4.2.1 enter
at once. A shim built on the guess was switched off after about a day of work.
**What is true.** Unity 4.2.1 re-tests a pair in any step in which one of its shapes was written.

## Withdrawn: a lightmap divergence

The port's Windows lightmaps were first recorded as a divergence, because a test rig showed the 4.2.1 editor drawing them four
times brighter. That rig fed the Android-encoded lightmap to the desktop decoder, a pairing no 4.2.1 editor makes. With the
lightmap encoded for the desktop, the 4.2.1 editor matches the port, so the entry was withdrawn as faithful.

## Disproved beliefs about the engine and the game

| Belief | What is true | Source |
|---|---|---|
| The game's "4.3.1" is the Unity version. | The data files name Unity 4.2.1f4; 4.3.1 is the game's version. | data file headers |
| Unity 4.5.4 stands in for 4.2.1 on enemy steering. | Toward targets off the navigation mesh, 4.2.1 reached 6 of 12 and 4.5 1 of 12. | probe in both editors |
| The 4.2.1 Windows player makes its shader programs at first draw. | It makes them when the shader loads. | engine library read |
| Bosses hanging in a clip are a port difference. | The game's own animation code does it in both engines. | probe in both editors |
| The port plays a dragon boss's fall sound 2 to 3 s late. | Both engines agree within 0.04 s; the thud comes before the landing in both. | probe in both editors |
| An Endless-mode stall is an enemy stranded off the navigation mesh. | The hero is frozen in its charge by a key release the shipped keyboard code lost; 4.2.1 does the same. | probe in both editors |
| Scaling per-frame rules by frame time gives the 30 fps game at any rate. | Not above 60: rules reached through calls, and per-frame engine effects, are not reached. | two fresh reviews |
| The zombies' x-ray glow comes from Unity 6 sorting opaque objects by distance. | Stale sort values left by a port shim caused it. | probe and in-game dump |
| Unity 6 anti-aliases an underwater capture camera unlike 4.2.1. | In game 0 pixels differ; the probe camera differed from the game's. The shim made for it was reverted. | in-game frames |
| Unity 4.2.1 decodes the sound effects longer than Unity 6. | The extra frame came from the importer's re-encode; the shipped bundle gives the same length on 179 of 179 clips. | 4.2.1 editor dump |
| The original's alerts use an old dialog theme. | The shipped settings give the dark device-default theme. | manifest and a phone |
| The arena fall is a port bug. | It is 4.2.1's own character-controller behaviour. | probe in both editors |

## Records corrected in review

- A Windows regression recorded as a comparison of both engines compared the port with its own earlier runs.
- Performance figures recorded for the release were fast-mode CPU frame times of the test player.
- A 15-minute phone session reported as "one process, no crash" held an uncaught exception. Its fix covered delegates of up to
  four parameters; the next candidate still threw, and the candidate after it covered eight.
- A record said an Android code branch never compiled. It did; the fix written on that belief was dead code and was reverted.
- A gap pass claimed a save load and a settled line that the records do not show; both were reopened.
- A list of 126 open fidelity lines held 32 distinct gaps; a line-by-line check then corrected 25 of 103 lines.
- The autoplayer's error counter read 0 for about 15 runs while a run's log held 97 exceptions.

## Mistakes in the process

- **Output in the wrong folder.** A runner split paths at spaces, so eight runs wrote probe output into the maintainer's
  downloads folder.
- **An emptied register.** A script opened the gap register for writing before building its text, failed, and left it empty; it
  was rebuilt from the last commit and the session's notes.
- **A save overwritten.** Smoke checks held the wrong save folder, and one re-saved the maintainer's own save with no copy.
- **A shim with no effect.** A shim was approved and built for a difference that was not there in the game; it was reverted.

## Where to go next

- [Project phases](project-phases.md)
- [Failure ledger](../quality/failure-ledger.md)
