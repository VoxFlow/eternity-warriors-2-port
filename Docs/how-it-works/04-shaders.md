# Shaders

## The problem

The original ships 58 shaders; 15 of them are pure fixed-function shaders, which Unity 4 turned into programs itself. The export
could not recover the shaders as usable source: it left placeholder shaders, which drew the interface pink or opaque and lost the
blending.

## Translating what shipped

The port rebuilds the shaders from the GLES2 programs that shipped inside the game, one translated shader per original, so the
arithmetic the phone ran is kept. The translator is the shared knowledge base's GLES-to-Unity tool, copied and extended for this
game. The translated shaders keep the shipped names, properties, sub-shaders, tags and render state, and the original asset ids.

- 44 shipped shader objects were translated from their programs.
- 10 fixed-function shaders (509 materials) were rebuilt as the program Unity 4's GLES2 generator made for them. The generator's
  templates were read in the shipped 4.2.1 engine library; its fog, for example, is computed from the GL clip-space depth.
- 5 fixed-function shaders (81 materials) stay as shipped text, because Unity 6's own emulation draws them equal to the reference.

Rebuilding mattered most for the main environment shader, "Mobile/Unlit (Supports Lightmap)" (324 materials). Unity 6's emulation
of it was up to 90/255 off in the lightmapped pass, and its fog 53 to 82 off; the rebuilt program is 0 to 2 off.

Where Unity 6 feeds a program different built-in values from Unity 4, the translator applies named rules so the program sees what
Unity 4 gave it. Among them:

- the Unity 4 object-scale and inverse-world inputs;
- the doubled vertex-light colours of Unity 4;
- spherical-harmonics ambient light converted to gamma space, as Unity 4 summed it;
- the Unity 4 lightmap sample;
- full-screen programs written in raw GL clip space, flipped and depth-mapped for Direct3D;
- the world normal for objects with non-uniform scale;
- the Unity 4 per-object light inputs, read from a component
  ([CD-016](../technical/compatibility-register.md#cd-016); see [rendering and lighting](05-rendering-and-lighting.md)).

## How it was checked

The shipped GLES2 programs cannot run in the 4.2.1 Windows editor, so the pictures were compared against Unity 4.5.4f1 drawing the
shipped program text. These results are **supported**, not proven. In the first comparison 36 of 36 translated shaders were within
2/255 per channel, and 5 of 5 planted faults were caught.

Two residuals are recorded. One pixel of the environment-mapped shader differs by 3/255; the cause was narrowed to the shader
compiler's rounding, and no single reference value exists. The rim-lit shader differs under non-uniform scale, but a census of the
whole campaign found its 42 renderers at uniform scale in every sampled frame, so it is unreachable in play.

## Other shader work

- **Shared pass** ([CD-051](../technical/compatibility-register.md#cd-051)). Six x-ray shaders borrowed a pass from another shader
  by name. On a fresh import Unity 6 imported them before that shader and logged warnings. The pass text is now inside each
  shader, so import order no longer matters.
- **When programs are made** ([CD-060](../technical/compatibility-register.md#cd-060)). Unity 4.2.1 created a shader's programs
  when the shader loaded; Unity 6 creates them at first draw. The port creates every variant of each newly loaded shader before
  the first camera of the frame. On phone A a level's first frame took 383 to 400 ms with it and 467 to 500 ms without.
- **Variants in the builds.** A census of one release candidate's Android and Windows builds found no shader variant missing that
  the sources need, in either build. The 108 fixed-function passes are not judged by that census.

## Where to go next

- [Rendering and lighting](05-rendering-and-lighting.md)
- [Engine differences](../technical/engine-differences.md)
