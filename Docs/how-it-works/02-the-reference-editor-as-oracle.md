# The reference editor as oracle

## Why an oracle is needed

A port can only be called faithful if each behaviour is compared with something outside the port that shows what the original
did. The fidelity target is what the developers saw in their Unity 4.2.1 editor, so the main oracle is that exact engine: the
Unity 4.2.1f4 editor. A nearby Unity 4 version is not a stand-in. Before the 4.2.1f4 editor was installed, Unity 4.5.4f1 served as
a proxy; on enemy steering toward targets off the navigation mesh it turned out to differ from 4.2.1. Results measured only on the
4.5.4 proxy therefore count as **supported**, not proven, unless they were re-run on 4.2.1.

## The reference project

The reference project is the export opened in the Unity 4.2.1f4 editor. Its content comes from the shipped bundles, copied
unchanged; only the scripts, the bootstrap scene, Resources and settings come from the export. It uses the same platform stand-ins
and the same autoplayer as the port, and none of the port's engine-behaviour shims. The game's own release and debug checks answer
as they did in the shipped release build. The editor draws pictures only outside batch mode.

The reference is certified per subsystem, against an independent oracle: the shipped bytes, the shipped engine library, the 4.2.1
editor binary, or an engine rule measured on 4.2.1 itself. Agreement between the port and the reference never counts as
certification. On its first issue the certificate had 6 subsystems certified, 12 known to differ from the original and 7 unknown.
A difference between the port and the reference, in a subsystem that is not certified, goes to certifying that subsystem first.

Known limits of the reference:

- Its bundle files are byte-identical to the shipped ones (16 of 16 files), but its own textures and shaders are imports from the
  export, and its shaders are ripper placeholders, so its pictures of materials and particles are not certified.
- The shipped GLES2 shader programs cannot run in the 4.2.1 Windows editor, which compiled its own Direct3D 9 code from shader
  source the project does not have. Shader pictures were therefore compared against the 4.5.4 proxy (see [shaders](04-shaders.md)).
- Its build target is Windows standalone, so it feeds shipped Android-encoded data (lightmaps, ETC textures) to desktop decoders.
  A difference on such data counts as an artefact of the reference until a run with data re-encoded for that path agrees.

## Reading the 4.2.1 engine

Some rules depend on code inside the engine. For those, the shipped 4.2.1 engine library was read with a disassembler, as were the
4.2.1 editor and player binaries with their symbols. Some of the 4.2.1 editor's own functions were run in an x86 emulator on the
port's inputs. For drops and character controllers, the real PhysX 2.8.3 libraries (from the Unity 4.3.3 source tree) were run in
a harness. Rules found this way include the lightmap binding of unlit objects, the order of the scene-loaded callback and the
character controller's hit report.

## Two-engine probes

A probe is built from one source for both engines and run in the 4.2.1f4 editor and in Unity 6000.3.8f1. In the later work each
probe was run twice on each engine (an A/A pair, which must agree with itself) and once with a planted fault, which the comparison
must catch. The probe's predictions are written down before its output is read, and wrong predictions are kept. Before a shim is
built, the rule is also measured inside the game on 4.2.1, with a meter that must pass its own control. The trigger rule in
[physics and triggers](08-physics-and-triggers.md) is an example.

## Autoplayer comparisons

An in-player autoplayer drives the tutorial, the campaign (both towers, the dungeons, the dragon and arena levels) and a tour of
the menus through the game's own input. Each run is judged by its error signatures; 4 of them were also seen on 4.2.1 itself. A
save round trip saved 287 fields and left 0 unexplained differences after reload. The autoplayer's own play can mislead: one
timing gap on the trigger rule came from how the autoplayer played, not from the engine.

The autoplayer, the probes and the meters are stripped from the public release; they are described in the
[probe catalogue](../technical/probe-catalogue.md). Not every path was exercised: in the last coverage count, 6,800 of 11,714
game methods never ran in any test, mostly dead online services, player-versus-player and debug code.

## Phones

The shipped original was also run on phone A, from a repackaged copy with its engine libraries restored from the
game's expansion file so that it starts on a current phone. These runs are evidence; phone behaviour
stays outside the fidelity target.

## How a finding becomes a fix

Before a new rule or plan is built on, it gets an independent premise review: fresh reviewers are given the code and data, not
the author's conclusions.
In one audit such reviews found broken premises in four of five plans. Claims that turned out false are kept in a ledger of false
hypotheses, superseded rather than deleted; see [corrected claims](../history/corrected-claims.md).

## Where to go next

- [Assets, bundles and loading](03-assets-bundles-and-loading.md)
- [The probe catalogue](../technical/probe-catalogue.md)
- [Testing and validation](../quality/testing-and-validation.md)
