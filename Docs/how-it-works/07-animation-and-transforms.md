# Animation and transforms

## Legacy animation clips

The game animates its characters with Unity's legacy Animation component, and the code finds clips by name. Unity 6000.3.8f1
keeps the clip names on import, so no fix is needed there; a census tool guards it after an engine upgrade.

**Compressed clips** ([CD-076](../technical/compatibility-register.md#cd-076)). 450 shipped clips store their rotation curves
packed. Unity 6's own handling of the packed curves posed bones up to 9.3 degrees away from 4.2.1 mid-clip. The 450 clips are now
stored with the rotation keys Unity 4.2.1 decodes from them, worked out from 4.2.1's own decoding functions. In a two-engine pose
probe, 177 of 177 sampled clips are within 0.001 degrees of 4.2.1. The maintainer has not yet looked at the poses in game.

Two more checks found no port difference:

- Queued animation clones: 172 of 172 animation states equal in both engines.
- A boss that stalls on a clip that never ends: reproduced line for line on both engines, so it is shipped behaviour and is kept
  (see [shipped behaviour kept](../fidelity/shipped-behaviour-kept.md)).

One clip difference was accepted as a divergence: the game's one single-key clip curve (a button's drag offset) is applied by
Unity 6 and not by 4.2.1. The button cannot be dragged, so nothing visible changes.

## Rotation maths

**4.2.1's rotation maths** ([CD-056](../technical/compatibility-register.md#cd-056)). The game turns every enemy, the player, the
camera and the bullets with rotation calls each frame. Unity 6's maths gives other bits: 1,972 of 5,000 and 3,174 of 7,500 probe
cases differed. Unity 6 also renormalises a stored rotation with its own arithmetic, so correct maths alone would drift back
through the transform. The port runs 4.2.1's rotation maths, written out in C#, and keeps beside each transform the 4.2.1 rotation
the game wrote. In the Unity 6 editor the game's calls on real transforms matched 4.2.1 in 5,500 of 5,500 cases. On phone A
phone (ARMv7) 18,065 of 18,091 results were bit-identical; the rest differ in the sign of a not-a-number value.

## Re-parenting

**Child order and pose** ([CD-039](../technical/compatibility-register.md#cd-039)). When game code gives an object a new parent at
run time, Unity 4.2.1 inserts it among its siblings by name (before the first sibling whose name sorts after it, ignoring ASCII
case); Unity 6 appends it. On the tutorial level, 191 of 193 parents had equal child order before the fix, and the 2 differences
were reproduced exactly by the 4.2.1 rule. The port also recomputes the local scale through the world pose, as 4.2.1's re-parent
arithmetic does.

## Where to go next

- [Physics and triggers](08-physics-and-triggers.md)
- [Timing and frame pacing](14-timing-and-frame-pacing.md), for animation events at 60 fps
