# Timing and frame pacing

## How fast the original ran

The shipped game asks for 30 frames per second: `GameManager.Awake` sets a target frame rate of 30, with vertical sync off. Some of
its rules count frames instead of time, so they assume 30 frames per second.

## The port runs at 60

The maintainer set 60 frames per second as the minimum on every platform, phones included. The port replaces the shipped target
([CD-033](../technical/compatibility-register.md#cd-033)):

- **Windows:** vertical sync every k refreshes on a display of k x 60 Hz, otherwise a 60 frames-per-second cap. The mode is applied
  again when the display's refresh rate changes.
- **Android:** a target of 60 frames per second. Unity 6 rounds an Android target down to a whole fraction of the screen's
  rate, so on a 90 Hz screen a target of 60 gives 45. The game therefore asks Android for the screen's 60 Hz mode (or
  another multiple of 60) at the current resolution. It asks again when the app gets focus back and when the resolution
  changes. A screen that stays at another rate is followed at its own rate, never below 60.

This is a divergence the maintainer accepted. A release player always paces at 60. Running at the display's own rate is not in
this release; the method for higher rates is decided later.

## Keeping the 30-frame rules

The game's frame-counting rules are rescaled to their meaning per 1/30 second on real frame time, for example list scrolling,
spinners, the purchase time-out and hit budgets. Rules that visibly change at 60 were converted, among them enemy turning, combo
and critical-bar pops, and the block-input pauses. Some differences at 60 stay and are recorded: hits are sampled at the
50 Hz physics step, animation events fall on 60 frames-per-second frames, and input is read 60 times a second.

## Measured

- **Windows:** in a one-hour real-time run of a test build with the release code paths, frames took 16.667 ms at the median and
  17.078 ms at the 99th percentile. Six frames took over 100 ms, each at a one-time event such as a scene's first frames.
- **Android:** on phone B with a 60 Hz panel, the release candidate ran at 59.9 frames per second in the idle
  tutorial room. The frame rate in a fight or during a level load was not measured on the release player.
- **Android, 90 Hz screen:** on tablet C, v4.3.1-port.1 ran at 45 frames per second. With the 60 Hz mode request
  (v4.3.1-port.2), the screen switched to 60 Hz and the game ran at 60.2 frames per second, 95th-percentile frame 16.70 ms,
  with no slow frame in the idle tutorial room. After Home and back the screen was at 60 Hz again within 3 seconds.

## Coroutine waits

The game waits with `WaitForSeconds` at 136 places in 44 files. Unity 4.2.1f4 rounds the wake time to single precision; Unity 6
compares at double precision and resumed one frame later in 551 of 1,920 probe waits at 30 frames per second.
[CD-041](../technical/compatibility-register.md#cd-041) uses the 4.2.1 rule, which matched 1,920 of 1,920 (**proven**).

## Fixed step

The shipped physics step is 0.02 s, stored as decimal text. [CD-030](../technical/compatibility-register.md#cd-030) writes it in
Unity 6's fraction form so that the step has the same bits as in Unity 4.2.1f4.

## Garbage collection

The port collects garbage incrementally instead of in 4.2.1's single pause. This was the maintainer's choice and is a divergence.
Only frame pacing differs: the game's own collection calls are full collections in both modes.

## Where to go next

- [Android](15-android.md)
