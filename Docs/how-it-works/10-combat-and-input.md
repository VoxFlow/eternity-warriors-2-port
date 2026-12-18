# Combat and input

## The fight loop is the original code

Fights run the game's own decompiled code. Every button, key and pad press enters the game through the shipped
`ButtonInput.ButtonAction`, the path the on-screen buttons use, so the game's own rules still apply: hidden buttons, cool-downs
and the tutorials.

## Hit boxes

A hit lands when a weapon's or a trap's trigger box touches a character. Unity 4.2.1f4 and Unity 6 report some of those
touches on different physics steps, so the port has two adapters at that boundary:

- **Trap and web boxes against a standing hero.** In Unity 4.2.1f4 a box switched on around a hero who stands still is
  reported only on a step in which the hero's controller is moved or placed.
  [CD-055](../technical/compatibility-register.md#cd-055) keeps that rule for the two kinds of box where it was measured; every
  other pair keeps Unity 6's rule. In a probe of 19 cases, 18 matched the 4.2.1f4 editor (**proven**); the 19th, a scale
  write, does not happen in play.
- **The first "stay" call.** Unity 4.2.1f4 sends a pair's first stay message on the step after it enters; Unity 6 also sends
  one in the same step. [CD-077](../technical/compatibility-register.md#cd-077) drops the extra one (**proven** in a probe in
  both editors).

After a teleport (spawn, respawn), the port runs trigger exit handlers one physics step (0.02 s) apart from 4.2.1. The
maintainer accepted this as a divergence. More in [physics and triggers](08-physics-and-triggers.md).

## Every release is delivered

The shipped keyboard handler took one key release per frame, and the shipped pad handler one event per frame. A lost release
can leave the hero stuck in a charge until the key is tapped again. In a probe in the 4.2.1f4 editor, two releases in one
frame lost one in 7 of 7 tries; the port delivered 7 of 7. The maintainer chose to fix it, so that players do not suffer from
it: [CD-064](../technical/compatibility-register.md#cd-064) delivers every release; presses are unchanged. The pad half was
checked by reading the code only. This is a divergence.

## Touch, keyboard, mouse and pad

| Input | What the port does |
|---|---|
| Touch (Android) | The phone's own touches, unchanged. |
| Glu's keys | J attack, K skill, L block, I charge, O potion, H dodge: the shipped handler, which had no caller ([CD-013](../technical/compatibility-register.md#cd-013)). |
| PC schema | Left click attack (hold), right click block or parry, Space charge, Q weapon skill, E special, 1 health potion, 2 rage potion, P pause. |
| Move | WASD or arrows; the hero stops within one frame of the key's release, like the touch stick ([CD-021](../technical/compatibility-register.md#cd-021)). |
| Pad | The shipped pad design, fed from Unity's joystick list on PC ([CD-014](../technical/compatibility-register.md#cd-014)). |

The PC schema was the maintainer's choice. A left click over a menu or button stays a tap. On a phone or tablet the schema does
nothing. On Android only devices that report themselves as gamepads count as pads: the original counted a phone's fingerprint
sensor as a pad and hid the touch attack button. That filter is the maintainer's choice and a divergence. The pad button numbers
are inferred from the shipped Android mapping and were never tried on a real pad.

## Where to go next

- [User interface](11-user-interface.md)
