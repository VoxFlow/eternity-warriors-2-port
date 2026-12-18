# User interface

## EZGUI

The game's menus and combat buttons are built with EZGUI, a user-interface library for Unity. The shipped data holds 4,859 EZGUI
sprites, 1,566 text labels and 471 buttons.

## Touch and the mouse

In a built player, EZGUI switches itself to touch input (the shipped `UIManager` code). On Android every finger is a touch, as
before. On Windows a mouse makes no touch in Unity 6, so [CD-012](../technical/compatibility-register.md#cd-012) turns mouse
button 0 into finger 0; real touches win while the screen is touched.

On PC players, [CD-073](../technical/compatibility-register.md#cd-073) adds the mouse wheel to EZGUI scroll lists: one notch moves
the list under the mouse by a third of its visible length, the same for any mouse and frame rate. The maintainer asked for it.
EZGUI's own wheel support is unused in a built player, because the player runs in touch mode.

## Layers

The shipped project names user layer 16 "UI". Unity 4.2.1f4 looks that name up as 16; Unity 6 answers 5, its own built-in UI layer,
which no game camera draws. Objects the game moved to "UI" were therefore invisible.
[CD-023](../technical/compatibility-register.md#cd-023) looks up the game's own layers first.

## Drawing order

Unity 4.2.1f4 draws transparent objects that tie on every sort key in the order they were added to the scene; Unity 6 does not.
[CD-043](../technical/compatibility-register.md#cd-043) ranks them under the 4.2.1 keys each frame. In a probe in both editors it
matched 4.2.1f4 on 12 of 15 steps, against 0 of 15 without it (**proven**). The other 3 are two objects switched on again in one
frame. In play, ties between objects switched in the same frame differ about 90 times per game-minute, nearly all between
look-alike sprites (two enemies' health bars, target arrows, damage text). The maintainer accepted this as a divergence.

A tap on the exact edge between two overlapping buttons keeps Unity 6's choice. On the world map this opens the wrong panel in two
strips at tower-icon edges, and the player backs out. The maintainer accepted this as a divergence.

## Dialogs and the loading screen

- On Android, alerts and the exit prompt use Android's own dialogs, as the shipped Java layer did. On PC they are drawn in the game,
  because a PC has no Android dialogs ([CD-004](../technical/compatibility-register.md#cd-004)).
- On the phones the game shipped for, a level took seconds to load, so the loading tip was readable; on a PC it flashes.
  [CD-046](../technical/compatibility-register.md#cd-046) starts the level only after the loading screen has been up 2.5 seconds,
  on every platform. This was the maintainer's choice and is a divergence.

## Where to go next

- [Audio](12-audio.md)
