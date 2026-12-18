# Navigation

## What the original uses

34 shipped scenes carry Unity 4's navigation mesh data (Detour format version 13); 19 of the meshes are distinct. The scenes hold
130 `NavMeshAgent` components. The archer and skeleton enemy scripts stop their agent, then set new destinations while they move
the enemy with a `CharacterController` themselves.

## The navigation mesh

Unity 6 reads a newer format (version 16). The shipped tiles are translated field by field to version 16; the meshes are not
rebaked, because rebakes measured elsewhere covered 1.5 to 16 times the original area and made false connections. The scenes are
linked to the new mesh assets by a text patch, so no scene is re-saved. The tools were reused from a sibling port (COM Squad), with
their origin recorded.

## The agents

Unity 6's own agent does not reproduce 4.2.1's for these enemies; with it, enemies crossed fences. The Unity 4.5.4 proxy was no
help here: on targets off the navigation mesh it steered differently from 4.2.1.

**The 4.2.1 agent and crowd port** ([CD-006](../technical/compatibility-register.md#cd-006)). The port carries its own
implementation of Unity 4.2.1's agent and crowd, ported from the 4.2.1 engine code and checked against the 4.2.1 editor: route
search, path corridor, movement, ray casts, mesh topology, the path queue, the crowd update and 4.2.1's glue between agent and
transform. It is on by default. In the probes, 0 of 18,193 agent-frames differ from the 4.2.1 editor (**proven**). The crowd is
made again on each scene load, but not on an additive load. The enemy scripts' vector maths already runs as 4.2.1's
(see [rotation maths](07-animation-and-transforms.md#rotation-maths)).

In game, 8 enemies on an 8 m ring stayed within 0.05 m of the 4.2.1 editor for the first 150 frames in all four runs. Later both
engines diverge from run to run, because the game uses its own unseeded random numbers.

The reference project's navigation is certified at probe level: the 4.2.1 traces are explained by the editor's own machine code.
Its use inside the game is not separately certified.

## Android

The navigation code is written out in plain arithmetic, but no navigation case has run on an ARM device. The maintainer accepted
that the Android build's float results are not replayed against the Windows build; the expected size is last-digit rounding.

## Where to go next

- [Combat and input](10-combat-and-input.md)
- [Physics and triggers](08-physics-and-triggers.md)
- [Open questions](../technical/open-questions.md)
