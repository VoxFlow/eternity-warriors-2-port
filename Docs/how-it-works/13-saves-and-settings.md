# Saves and settings

## The save file

The game's own save code writes one binary file, `savegame.bin`, in the app's `files` folder. It starts with the tag `GLU2` and is
encrypted with a key. Settings such as the Music and Sound switches are in it too.

## A save belongs to one platform

The shipped code writes the platform name (`Application.platform`) into the save. On loading, a save stamped with another platform
makes the game start a new game, stop saving and quit. The port keeps that rule: in the latest release-candidate check, a save
stamped by the editor made the Windows player quit and delete it, as the original does.

## Where the save lives

- **Android:** the original's internal app folder again, as the shipped Java answered. Unity 6's own data folder can switch between
  internal and external storage between launches, which would look like a new game. Saves of earlier port builds are copied over
  once. That a release build saves there was **inferred** on one phone, not read from the folder.
- **Windows:** the user's `AppData/LocalLow/glu/E_ Warriors 2` folder, Unity's data folder for the player.
- **Gems (hard currency):** the wallet ledger. The original kept it in a shared `/sdcard/.gwallet` folder that modern Android
  no longer lets an app write; the Android build keeps it in the app's own external folder, the nearest place of the same kind.
  The ledger is stored as JSON; the original's native file format is not reproduced
  ([CD-009](../technical/compatibility-register.md#cd-009)).

## Playing in the editor

Unity gives Editor Play and the Windows player one data folder. Editor Play then wrote over the player's save, and the platform
rule above threw the other's save away. [CD-066](../technical/compatibility-register.md#cd-066) moves the editor's save, wallet
and preference files into an `Editor` subfolder of the editor's data folder; players are unchanged. This was the maintainer's choice
and is a divergence.

## Stored values

The gem balance is stored encrypted. Unity 6's text encoding breaks 22 % of those values (measured on 25,728 values with the game's
own code), where Unity 4.2.1f4's Mono reads back every value. [CD-070](../technical/compatibility-register.md#cd-070) restores the
4.2.1 encoding; the stored format is unchanged and every 4.2.1-written value tested reads back.

## Old saves load

In the latest release-candidate check on Windows, the player kept the maintainer's own save, and loaded an older save with its
content and wrote it back. On the older save, soft currency (10,003,543) and gems (980,067) were the same before and after;
a new install starts at 250 and 5. Only these two values were compared.

## Where to go next

- [Timing and frame pacing](14-timing-and-frame-pacing.md)
