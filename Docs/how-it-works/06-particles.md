# Particles

## What the original uses

The game's effects are 713 Shuriken particle systems; the 2 legacy emitter sets it also ships are never reached. The game decides
that an effect is over when it does not loop and has no live particle left, and it returns the effect to its pool then. So any
engine rule that changes when particles live or die also changes how effects are pooled.

## The rules ported

Unity 6's Shuriken differs from Unity 4.2.1's in several rules and has no setting for them. Each rule below was measured on Unity
4.2.1f4 (its editor or a player) or read in its engine code.

- **Off-screen culling** ([CD-067](../technical/compatibility-register.md#cd-067),
  [CD-045](../technical/compatibility-register.md#cd-045)). An early tool assumed that Unity 4 simulates every system whether it
  is seen or not; that premise was false. Unity 4.2.1 clears and freezes a system when its renderer goes from seen to unseen, and
  when it is seen again catches it up or replays it. As data, every system is set to always simulate; a run-time rule then adds
  4.2.1's clear, freeze and catch-up on top, for the 142 one-shot systems that can be culled.
- **Shared start random** ([CD-018](../technical/compatibility-register.md#cd-018)). Unity 4 draws a new particle's start lifetime,
  size and rotation from one random fraction; Unity 6 draws each separately. In the 4.2.1f4 editor the start size fraction equalled
  the start lifetime fraction in all 142 particles measured (**proven**). The port gives newborn particles their start size and
  rotation from their lifetime fraction.
- **Play and switch-off** ([CD-063](../technical/compatibility-register.md#cd-063)). Three rules: Unity 6 adds an extra particle
  when Play finds live particles; a playing, emitting prewarmed loop ignores Play in 4.2.1; and a system switched off and on keeps
  its particles and clock as 4.2.1's switch-on rule says. Against the 4.2.1 editor, structural differences fell from 1,725 to 60.
- **Trails** ([CD-017](../technical/compatibility-register.md#cd-017)). Unity 4 builds a trail's width, colour and texture
  coordinate by point index; Unity 6 does it by distance. The port draws Unity 4's trail mesh and keeps Unity 6's trail component
  only to store its settings. Against a 4.2.1 player on OpenGL, 24 of 24 frames were pixel-identical. The trail's bounding box
  starts at the world origin and is replaced only when a camera draws the trail, as in 4.2.1.
- **Blood effects** ([CD-068](../technical/compatibility-register.md#cd-068)). Two blood hit effects ship with a negative own scale,
  which Unity 6 applies and Unity 4 did not. Their sign is flipped in the data, keeping the shipped size and rotation. The
  direction is **proven** on a 4.2.1f4 player; the remaining picture difference is most likely the one-frame timing listed below.

## Accepted differences

The maintainer accepted these as divergences instead of emulating them:

- a particle whose life ends exactly on a frame lives one frame longer in 4.2.1;
- after `time = 0` and Play on a playing loop, 4.2.1 restarts the emission count and Unity 6 carries it over;
- the frame on which a particle dies can differ by rounding, in about 20 % of cases at a fixed frame time and none of 20,000 with
  real frame times;
- in a frame longer than 0.03 s, 4.2.1 carries the left-over particle step into the next frame; 2 shipped systems show it, only
  on frames below the 60 fps minimum.

See [divergences](../fidelity/divergences.md).

## Where to go next

- [Animation and transforms](07-animation-and-transforms.md)
- [Rendering and lighting](05-rendering-and-lighting.md)
