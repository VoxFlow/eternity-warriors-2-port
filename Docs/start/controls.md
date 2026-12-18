# Controls

## Android

The game is played by touch, as the original: the on-screen joystick moves the hero and the on-screen buttons attack, block, use
skills and drink potions. The Android back key works as the original's back key. The mouse and keyboard scheme below does
nothing on a phone or tablet.

## Windows

In menus the mouse acts as one finger: press, drag and release as a finger would. The mouse wheel scrolls the game's scroll lists.

In a fight:

| Input | Action |
|---|---|
| Left mouse button (hold) | Attack |
| Right mouse button (hold) | Block / parry |
| W A S D or the arrow keys | Move |
| Space | Charge (dash attack) |
| Q | Weapon skill |
| E | Special (when its button is shown) |
| 1 / 2 | Health potion / rage potion |
| P | Pause |
| Esc | Back; in a fight, pause and resume |

The keys that Glu left in the shipped code also work:

| Key | Action |
|---|---|
| J | Attack |
| K | Weapon skill (as Q) |
| L | Block / parry |
| I | Charge (as Space) |
| O | Health potion (as 1) |
| H | Dodge |

- A left click during a fight attacks only when it is not on a button or another control. On the fight screen's own buttons, the
  pause button and popups it is a finger tap.
- The on-screen joystick is not dragged with the mouse in a fight; the keys move the hero.
- A key works only where the matching on-screen button would work (hidden buttons, cool-downs, tutorials), because every key goes
  through the game's own button handler.
- Keys and mouse buttons are not read while a game pad is enabled. The shipped game's game-pad support is enabled on Windows, but
  the port has not been tested with a game pad.
- Every key release reaches the game. The original could lose a release when two keys came up in the same frame and leave the hero
  stuck in a charge; this is one of the [recorded divergences](../fidelity/divergences.md).
- Keys cannot be remapped.

## Where to go next

- [Troubleshooting](troubleshooting.md)
- [How it works: combat and input](../how-it-works/10-combat-and-input.md)
- [How it works: PC adaptation](../how-it-works/16-pc-adaptation.md)
