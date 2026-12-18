# Open questions

> What is known not to be settled. Items carry the scope of what was checked.

## Deferred to a second release: the frame-rate method

The original game ran at 30 frames per second. The port caps at 60 on every platform and converts the frame-counting rules a
player sees at 60 ([CD-033](compatibility-register.md#cd-033)). A method that would reproduce the original's timing more closely
(a 30 Hz game tick with display-rate interpolation) was put off by the maintainer, possibly to a second release. Bound to it:

- **Timing at 60 fps.** Converting per-frame rules does not reproduce every 30 fps effect: hits sampled at the physics step,
  animation events and input reads still run at the faster rate. These are recorded as differences.
- **Uneven frame times.** The converted rules were checked on uniform frame times; their behaviour when frame times vary is not
  validated.
- **Particles under uneven frame steps.** In a probe with a jittered clock, both engines' particle systems differ by one particle in
  short stretches; this is the engines' own bookkeeping, not a port adapter, and waits for the method.
- **AI feel.** No checks of how enemy movement feels were derived from the AI's state changes; they wait for the method, which
  changes the AI's random draws.

## Performance

- **Scene-start frames.** Frames of 100 to 320 ms are one-time first-use frames (scene start, spawn trigger, first fight). For
  the scene-start case, the shader preparation of [CD-060](compatibility-register.md#cd-060) costs up to 34.5 ms in the frame
  before a 198 ms frame; the two were not separated.
- **Texture memory on Android.** The Android build could ship the original's ETC1 textures as bytes, for about six times less
  texture memory. Deferred to the enhancements phase; not a fidelity item.

## Not settled by measurement

- **Music in the developers' editor.** The shipped code path gives no music in a Windows Unity 4.2.1 editor; whether the developers
  heard music is unknown. The maintainer chose to keep music in the port ([CD-047](compatibility-register.md#cd-047)).
- **Editor material writes.** Whether the 4.2.1 editor kept material changes made during Play into the next Play is inferred, not
  probed ([CD-083](compatibility-register.md#cd-083)).
- **X-ray in game.** The X-ray draw order is proven on fixtures, but the reference project has no working X-ray shader, so there is
  no 4.2.1 picture of it in game ([CD-079](compatibility-register.md#cd-079)).
- **Gamepad buttons on Windows.** The desktop button numbers are inferred from Unity's documentation; no console gamepad was tested
  ([CD-014](compatibility-register.md#cd-014)). The pad half of [CD-064](compatibility-register.md#cd-064) was read in code only.
- **Photon.** The port keeps the shipped Photon traffic; whether the shipped app id still connects was not traced
  ([CD-011](compatibility-register.md#cd-011)).
- **Rotation in game.** The rotation maths is proven offline and on a phone, but no in-game turn trace was compared with the
  4.2.1 reference ([CD-056](compatibility-register.md#cd-056)).
- **Splash size.** Away from the shipped 960 x 640 window, Unity 6 draws the splash larger in proportion
  ([CD-048](compatibility-register.md#cd-048)).
- **Lighting data on a fresh import.** What makes Unity rewrite the scenes' lighting data on a cold import is not established.

## Where to go next

- [Where the port differs](../fidelity/divergences.md)
- [Compatibility register](compatibility-register.md)
