# Engine differences: Unity 4.2.1 and Unity 6

> The Unity 4.2.1f4 behaviours this game depends on that Unity 6000.3.8f1 changed, as the port met them. "How known" says
> whether the 4.2.1 side was measured: **Proven** (a probe in the 4.2.1f4 reference editor or player, or the shipped engine
> binary read and then probed), **Supported** (read in a binary, or measured on the Unity 4.5 stand-in used before the 4.2.1
> editor was installed), **Inferred**. Ids link to the [compatibility register](compatibility-register.md).

## Engine API and scripting runtime

| Area | Unity 4.2.1 | Unity 6 | How known | Port |
|---|---|---|---|---|
| Coroutine waits | resume in the first frame whose single-precision time reaches the wake time | compares in double; one frame later in 551 of 1,920 cases at 30 fps | Proven | [CD-041](compatibility-register.md#cd-041) |
| Timed destroy | first frame with time at or past the due time | one frame earlier for all 8 delays tested | Proven | [CD-031](compatibility-register.md#cd-031) |
| Level-loaded message | ascending object id, skipping objects removed by earlier receivers | its own order, varying between loads | Proven | [CD-035](compatibility-register.md#cd-035) |
| Delegate to a null object | created; throws only when called | throws at creation | Proven | [CD-036](compatibility-register.md#cd-036) |
| Sort with equal keys | the shipped class library's quicksort order | another order (21 of 21 cases differ) | Proven | [CD-038](compatibility-register.md#cd-038) |
| Child order after run-time parenting | by name | insertion order | Proven | [CD-039](compatibility-register.md#cd-039) |
| Child search below an inactive object | finds nothing | searches it | Proven | [CD-028](compatibility-register.md#cd-028) |
| Layer named "UI" | the game's layer 16 | built-in layer 5 | Proven | [CD-023](compatibility-register.md#cd-023) |
| Rotation maths | its own rounding | other bits in 1,972 of 5,000 cases | Proven | [CD-056](compatibility-register.md#cd-056) |
| Persistent child object | same effect, no log | same effect, a warning | Proven | [CD-050](compatibility-register.md#cd-050) |
| Text encoding of unpaired surrogates | copied raw | replaced; 22 % of wallet values fail | Proven | [CD-070](compatibility-register.md#cd-070) |
| Display count on Windows and Android | 1 | every monitor on Windows | Supported (binaries read) | [CD-065](compatibility-register.md#cd-065) |
| Material queue override through a shader change | kept | dropped | Proven | [CD-069](compatibility-register.md#cd-069) |
| Float locals in compiled code | rounded to single precision by the shipped code | kept wide by the recompiled code | Proven | [CD-080](compatibility-register.md#cd-080) |
| Bundle main asset | present | none | Supported | [CD-010](compatibility-register.md#cd-010) |
| Built-in networking, GUIText / GUITexture | present | removed | Supported | [CD-001](compatibility-register.md#cd-001), [CD-002](compatibility-register.md#cd-002) |

## Physics and navigation

| Area | Unity 4.2.1 | Unity 6 | How known | Port |
|---|---|---|---|---|
| Fixed step from the text 0.02 | exactly 0.02 (single precision) | truncated to 0.0199999921 s | Proven | [CD-030](compatibility-register.md#cd-030) |
| Character controller | PhysX 2.8 sweep, step and slide | wide controllers climb each other (26 of 27 offsets) | Proven (real PhysX 2.8.3 libraries) | [CD-032](compatibility-register.md#cd-032) |
| Drop contacts | PhysX 2.8.3 push-out, rest sink and sleep | another contact solver | Proven | [CD-029](compatibility-register.md#cd-029) |
| Trigger re-test of a controller-only shape | only in a step in which the controller was written | every pair at once | Proven | [CD-055](compatibility-register.md#cd-055) |
| First trigger Stay | the step after the Enter | also in the Enter step | Proven | [CD-077](compatibility-register.md#cd-077) |
| Navigation agent after Stop and a script move | resumes on a new destination; never moves the transform | stays stopped; snaps back to the moved transform | Proven | [CD-006](compatibility-register.md#cd-006) |

## Rendering

| Area | Unity 4.2.1 | Unity 6 | How known | Port |
|---|---|---|---|---|
| Per-object lights | vertex light doubled in gamma; last slot fades | linear, no doubling; only the fourth slot fades (up to 189 / 255 off) | Proven | [CD-016](compatibility-register.md#cd-016) |
| Unlit renderer after a lit one | keeps the previous lightmap bound | binds none | Proven | [CD-034](compatibility-register.md#cd-034) |
| Transparent ties | internal object-list order | another order (0 of 15 steps equal) | Proven | [CD-043](compatibility-register.md#cd-043) |
| Opaque sort | lightmap index before distance | another order: a blended prop hidden, an X-ray glow drawn early | Proven | [CD-078](compatibility-register.md#cd-078), [CD-079](compatibility-register.md#cd-079) |
| Dynamic batching | batches the shipped tangent-last vertex layout | batches only tangent-after-normal | Proven | [CD-082](compatibility-register.md#cd-082) |
| Shader variants | all created at shader load | compiled at first draw | Supported (binaries read); load-time effect measured on a phone | [CD-060](compatibility-register.md#cd-060) |
| Presentation | drawn straight into the window | offscreen buffer plus a copy by default | Supported (binaries read) | [CD-058](compatibility-register.md#cd-058) |
| Skinning, graphics jobs, garbage collection | CPU skinning, no graphics jobs, one-pause collection | GPU skinning, graphics jobs, time-sliced collection | Supported (binaries read) | [CD-061](compatibility-register.md#cd-061) |
| Texture quality limit | applies to every texture | a per-texture exemption | Supported (binary read) | [CD-074](compatibility-register.md#cd-074) |
| Compressed meshes | its own decode | another decode (normals up to 0.198 off) | Proven | [CD-040](compatibility-register.md#cd-040) |
| Compressed animation curves | its own decode | bones up to 9.3 degrees off mid-clip | Proven | [CD-076](compatibility-register.md#cd-076) |

## Particles and trails

| Area | Unity 4.2.1 | Unity 6 | How known | Port |
|---|---|---|---|---|
| Off-screen particle systems | cleared and frozen, caught up when seen | paused, or always simulated, by culling mode | Proven | [CD-045](compatibility-register.md#cd-045), [CD-067](compatibility-register.md#cd-067) |
| Start lifetime, size and rotation | one shared random fraction | drawn separately | Proven | [CD-018](compatibility-register.md#cd-018) |
| Play, prewarm and switch-off | 4.2.1's rules | an extra particle on Play; other prewarm and switch-off rules | Proven | [CD-063](compatibility-register.md#cd-063) |
| Negative scale on an effect | drawn as positive | mirrored | Proven | [CD-068](compatibility-register.md#cd-068) |
| Trail geometry | width and colour by point index | by distance | Proven | [CD-017](compatibility-register.md#cd-017) |

## Audio

| Area | Unity 4.2.1 | Unity 6 | How known | Port |
|---|---|---|---|---|
| 3D flag and level at the listener | from the clip's import settings; higher level at distance 0 | per source, default 2D; lower level | Proven | [CD-015](compatibility-register.md#cd-015) |
| Exported sound settings | MP3 as shipped | read as Vorbis at lowest quality | Proven | [CD-027](compatibility-register.md#cd-027) |
| Streamed MP3 end | at the audio library's estimated length | a longer clip with 17-33 frames of silence | Proven for one track | [CD-047](compatibility-register.md#cd-047) |

## Not engine changes

Some register entries answer for the device or the platform, not for Unity: the phone's Java plugins and services
([CD-004](compatibility-register.md#cd-004), [CD-008](compatibility-register.md#cd-008),
[CD-009](compatibility-register.md#cd-009)),
dead hosts ([CD-011](compatibility-register.md#cd-011), [CD-057](compatibility-register.md#cd-057)), touch-only input on a PC
([CD-012](compatibility-register.md#cd-012)), the parse culture ([CD-024](compatibility-register.md#cd-024)) and the phone's load
time ([CD-046](compatibility-register.md#cd-046)). The 30 fps cap is the game's own call; the port's 60 fps cap is a divergence
([CD-033](compatibility-register.md#cd-033)).

## Where to go next

- [Reusable notes for other ports](../knowledge/porting-unity4-to-unity6.md)
- [Compatibility register](compatibility-register.md)
