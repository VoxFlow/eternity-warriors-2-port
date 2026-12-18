# Physics and triggers

Unity 4.2.1 uses PhysX 2.8.3. The game moves its player and enemies with `CharacterController`, detects hits with trigger boxes,
and spawns loot drops as physics bodies. The maintainer's rule for this subsystem: a physics
difference is acted on only when it is reachable in play and has a visible effect larger than 0.09 cm.

## The physics step

**Fixed step** ([CD-030](../technical/compatibility-register.md#cd-030)). The shipped step is 0.02 s. Unity 6 reads the shipped
setting by truncation to 0.0199999921 s, which drifts by about 1.4 ms per hour. The port stores the shipped step exactly. The
layer collision matrix is set from the shipped values.

## Character controllers

**The PhysX 2.8 controller** ([CD-032](../technical/compatibility-register.md#cd-032)). Unity 6's controller algorithm differs,
and with it wide controllers (guards, minotaurs, yetis and others) climb or stick on each other. The port
runs PhysX 2.8's controller algorithm, read in the PhysX 2.8.3 libraries, for every enemy controller and for the player, together
with 4.2.1's own glue around it. Against the real PhysX 2.8.3 controller, 1,536 of 1,536 box-corner lanes and 92,160 moves were
equal.

## Loot drops

**Drop bodies** ([CD-029](../technical/compatibility-register.md#cd-029)). A drop is a single box with frozen rotation. The port
emulates PhysX 2.8.3's contacts between a drop and the static ground and wall boxes: the first-step push-out with friction, a
0.02 m rest sink, the landing slide and the energy sleep. On 2,000 probe cases the real PhysX 2.8.3 libraries matched Unity 4.2.1
(median 1e-5, worst 0.73 mm). Two leftovers were accepted as divergences: 55 of 2,000 drops at a seam between two ground boxes end
1 to 10 cm from PhysX 2.8.3, and a drop's contacts with moving partners (the player, other bodies) stay Unity 6's.

## Triggers

Probes on both engines, using the game's own trigger compositions, found four rule differences:

| Rule | Unity 4.2.1 | Unity 6 | In the port |
|---|---|---|---|
| D1: first Stay | one step after the Enter | in the Enter step too | ported (CD-077) |
| D2: collider disabled in its own Enter | delivers that step's other Enters | drops them | not ported |
| D3: pair becomes eligible while overlapping | waits for a step in which a shape is written | enters at once | ported (CD-055) |
| D4: controller moved by a transform write | follows one step late | same step | accepted divergence |

**D1** ([CD-077](../technical/compatibility-register.md#cd-077)) made a web's damage-over-time effect start one step (0.02 s)
early. With the port's rule, 69 of 69 web contacts in game got their first Stay one step after the Enter, as in 4.2.1.

**D2** was not ported because no case of it occurs in the campaign.

**D3** ([CD-055](../technical/compatibility-register.md#cd-055)) matters for the player against spider webs, poison shots and fire
traps. In the 4.2.1 game a still player was hit late or never in 86 to 92 % of web cases and 53 to 57 % of trap cases; in the port
before the fix, in 0 % and 14 to 15 %. Melee hits are equal in both engines. A first shim that compared poses was wrong and was
removed. The current shim holds the pair until the player's controller is written in a step, for the two measured hit-box kinds
only; every other pair keeps Unity 6's rule.

A later port run checked the shim against 4.2.1 with the probe's player cases. With the shim on, 18 of 19 cases were equal to
4.2.1 in every Enter, Exit and Stay; with it off, 17 of 19 differed. The one case not reproduced is a same-value scale write on a
watched hit box: Unity 6 does not mark such a write as a change. Game code does not scale those boxes while they are watched, so
the case is not reachable in play.

**D4** moves the trigger exits after a teleport (spawn, respawn, a scripted placement) by one step (0.02 s) against 4.2.1.

## Where to go next

- [Navigation](09-navigation.md)
- [Combat and input](10-combat-and-input.md)
- [Divergences](../fidelity/divergences.md)
