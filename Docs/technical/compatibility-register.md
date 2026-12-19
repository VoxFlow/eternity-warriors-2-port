# Compatibility register

> Every adapter and data repair the port carries, with the reason Unity 6 needed it and the evidence behind it. The ids (CD-nnn)
> are the names the project used for them; comments in the source use the same ids. Retired, inactive and test-only entries are
> listed only by id at the end. The full working register, with every measurement, ships as `Docs/COMPAT_DEBT.md`.

**Classes.** *Shim*: restores what Unity 4.2.1f4 did, in code or in data. *Adapter*: answers for a platform, device or service
the port does not have. *Divergence*: changes the shipped behaviour on purpose, by the maintainer's decision (also listed in
[where the port differs](../fidelity/divergences.md)). *Editor support*: acts only in the Unity editor, never in a player.

**Evidence labels** follow the style of every page: **Proven** (measured against Unity 4.2.1f4 itself, its binaries or the
shipped package), **Supported** (consistent evidence, not measured directly), **Inferred** (reasoned, not measured).

**Paths** are relative to the repository root. `EngineCompat/` stands for
`Assets/Plugins/Assembly-CSharp-firstpass/Glu/EngineCompat/`, `OffDevice/` for
`Assets/Plugins/Assembly-CSharp-firstpass/Glu/OffDevice/`. Where an entry is data only, the one-time editor tool that wrote the
data is not in this repository; [data sources](data-sources.md) names it.

## Assets, bundles and loading

<a id="cd-010"></a>
### CD-010 Bundle main asset

- **Unity 6 changed:** Unity 4 bundles carry a main asset; Unity 6 bundles have none and the build cannot set one.
- **Adapter:** at the 4 places the game reads a bundle's main asset, the helper loads the shipped main container by name.
- **Class:** shim. **Cost:** none measured (once per load).
- **Evidence:** Supported: in a player run the store data loaded (254 entries, 39 purchase items).
- **Files:** `OffDevice/EW2BundleCompat.cs`; call sites in `Assets/Scripts/Assembly-CSharp/StoreDataManager.cs` and
  `Assets/Plugins/Assembly-CSharp-firstpass/AppManager.cs`.

<a id="cd-025"></a>
### CD-025 Shipped texture mip levels

- **Unity 6 changed:** the export held each texture as one image; Unity 6 rebuilds mip levels 1 to n from level 0, which differs
  from the levels the shipped textures carry.
- **Adapter:** 498 textures are kept as native texture assets holding the shipped levels: RGBA4444, RGB24 and DXT5 bit for bit,
  ETC levels decoded per level (a Windows build cannot ship ETC1).
- **Class:** shim (data). **Cost:** about 280 MB more text in the working tree; player bundles 92 MB down to 88 MB.
- **Evidence:** Proven: 498 / 498 assets checked against the shipped levels; built bundles 437 / 437 and resources 61 / 61 bit
  for bit; a planted fault is caught.
- **Files:** data only (the texture assets).

<a id="cd-037"></a>
### CD-037 Shipped asset names

- **Unity 6 changed:** the ripper added suffixes to same-named objects, and Unity 6 names an imported asset after its file, so
  font pages were named `big30_14` instead of `big30`; the game's font-name test failed and labels drew 34 % wider.
- **Adapter:** 58 assets moved, with their `.meta` files, into `_shipped_<N>` folders under their shipped file names; ids and
  references unchanged.
- **Class:** shim (data). **Cost:** none.
- **Evidence:** Proven: the pause screen's text dump equals the Unity 4.2.1 reference editor's on all 17 labels.
- **Files:** data only (the `_shipped_<N>` folders).

<a id="cd-040"></a>
### CD-040 Decoded compressed meshes

- **Unity 6 changed:** Unity 6 decodes Unity 4's compressed meshes differently: 95 of 99 loaded instances differed from 4.2.1
  (normals up to 0.198, dragon positions up to 0.014 m).
- **Adapter:** the 48 meshes the original stored compressed carry 4.2.1's decoded vertex data, uncompressed.
- **Class:** shim (data). **Cost:** none at run time.
- **Evidence:** Proven: after the rebuild 99 / 99 instances equal 4.2.1 bit for bit in every channel.
- **Files:** data only, under `Assets/Mesh`.

<a id="cd-062"></a>
### CD-062 Uncompressed bundle cache

- **Unity 6 changed:** Unity 5.3 and later store cached bundles recompressed as LZ4; 4.2.1 stored them as plain files and did not
  decompress on read.
- **Adapter:** the cache stores bundles uncompressed (one setting made before the first scene).
- **Class:** shim. **Cost:** cached bundles take their uncompressed size on disk.
- **Evidence:** Supported: read in both engines' binaries; on phone A the LZ4 work in a level's first frame fell from
  70 samples to 0. On Android, [CD-071](#cd-071) reads the shipped bundles in place, so this entry matters mainly on Windows.
- **Files:** `EngineCompat/EW2U4BundleCache.cs`.

<a id="cd-071"></a>
### CD-071 Android bundles read in place

- **Unity 6 changed:** nothing in the engine; this is a choice of where bundles are read from. The shipped flow decompresses
  each bundle into a cache on first launch.
- **Adapter:** on the Android build only, the 11 bundles are built LZ4, stored uncompressed in the APK and read in place; a
  cache left by an earlier port build is cleared once. Windows and the editor keep the shipped flow.
- **Class:** divergence (the maintainer chose the Dragon Slayer port's solution). **Cost:** assets are decompressed as they
  load.
- **Evidence:** Supported: on tablet C the install took a 244.9 MB APK and 7.0 MB of files, against about 750 MB before.
- **Files:** `EngineCompat/EW2BundleInPlace.cs`, `Assets/Editor/EW2BundleInPlaceGradle.cs`, `Assets/Editor/EW2Build.cs`,
  a call in `Assets/Plugins/Assembly-CSharp-firstpass/AppManager.cs`.

<a id="cd-074"></a>
### CD-074 Texture quality limit on every texture

- **Unity 6 changed:** Unity 6 exempts a texture from the quality level's texture limit when a flag is set; 4.2.1 has no
  exemption, and the shipped quality level draws every texture from mip 1.
- **Adapter:** the flag is cleared on the 498 native textures of [CD-025](#cd-025), so they draw at half resolution like the rest.
- **Class:** shim (data). **Cost:** none at run time; half the texture memory for those textures.
- **Evidence:** Supported: read in the 4.2.1 player binary; a tool self-test with planted faults; a player build checked.
- **Files:** data only (the texture assets).

<a id="cd-082"></a>
### CD-082 Mesh vertex layout for dynamic batching

- **Unity 6 changed:** Unity 6 dynamic-batches only meshes whose tangent follows the normal; the shipped Unity 4 layout stores
  the tangent last, and 4.2.1 batched it.
- **Adapter:** 692 non-skinned meshes have the same vertex bytes moved into the order Unity 6 batches.
- **Class:** shim (data). **Cost:** none at run time; 4 to 14 fewer draws on 6 level scenes.
- **Evidence:** Proven: the shipped layout batched 20 of 20 in the 4.2.1 editor, and the relaid meshes batch 20 of 20 in both
  editors; a comparer finds 692 meshes equal in content.
- **Files:** data only, under `Assets/Mesh`.

## Shaders and rendering

<a id="cd-016"></a>
### CD-016 Unity 4 per-object lighting

- **Unity 6 changed:** Unity 6 sums light in linear space without Unity 4's doubling and fades only the fourth vertex light, so
  objects lit by several lights were up to 189 / 255 off.
- **Adapter:** a component computes Unity 4's per-object light values for each lit renderer, and the translated shaders read them.
- **Class:** shim. **Cost:** measured: 0.017 ms per frame on average in a 900-second campaign run.
- **Evidence:** Proven: 118 / 118 scene samples equal 4.2.1 read-outs; without the component 29 + 108 cases fail; planted
  faults caught. Ported from the Star Warfare 2 port's decompiled Unity 4.5 code.
- **Files:** `EngineCompat/EW2U4ForwardLights.cs`.

<a id="cd-034"></a>
### CD-034 Stale lightmap state

- **Unity 6 changed:** 4.2.1 leaves the previous draw's lightmap bound for an unlit renderer; Unity 6 binds none, so such a prop
  draws black when it is drawn first.
- **Adapter:** at scene load, when every lit renderer shares one lightmap, the affected unlit renderers get it through a property
  block; if lit renderers disagree, nothing is applied and it is logged.
- **Class:** shim. **Cost:** one pass per scene load; nothing per frame.
- **Evidence:** Proven: read in the shipped engine and measured in the 4.2.1 editor; in the port the affected prop draws its
  in-scene colour.
- **Files:** `EngineCompat/EW2U4StaleLightmap.cs`.

<a id="cd-043"></a>
### CD-043 Transparent draw order

- **Unity 6 changed:** when transparent objects tie on every other sort key, 4.2.1 draws them in its internal object-list order;
  Unity 6 orders them otherwise (0 of 15 probe steps equal).
- **Adapter:** each frame a copy of that list ranks transparent renderers under the 4.2.1 keys and writes the rank into their
  sorting order.
- **Class:** shim. **Cost:** measured: 0.688 ms per frame (230 us per call) in the latest record.
- **Evidence:** Proven: 12 of 15 probe steps equal 4.2.1 (the rest: two renderers re-enabled in one frame). The maintainer
  accepted the remaining same-frame call-order cases as a divergence.
- **Files:** `EngineCompat/EW2U4RenderOrder.cs`. Ported from the Chop Chop Caveman port.

<a id="cd-051"></a>
### CD-051 X-ray shader passes inlined

- **Unity 6 changed:** on a fresh import Unity 6 could import an X-ray shader before the shader whose pass it copies, and logged
  17 warning lines.
- **Adapter:** the 10 `UsePass` lines in 6 X-ray shaders hold the text of that pass.
- **Class:** shim (data). **Cost:** none.
- **Evidence:** Proven by output: shader import warnings 0; every pass equals the source pass.
- **Files:** data only: `Assets/Shader/*_xray.shader` (6 files).

<a id="cd-058"></a>
### CD-058 Direct presentation

- **Unity 6 changed:** by default Unity 6 draws each frame into an offscreen buffer and copies it; the 4.2.1 player drew
  straight into the window.
- **Adapter:** Android Blit Type "Never"; on Windows a bit-blt swap chain with no extra colour buffer.
- **Class:** adapter. **Cost:** on phone A the first level frame took less time with the setting than without.
- **Evidence:** Supported: read in both engines' binaries with symbols; on Windows the present mode was confirmed by output.
- **Files:** data only: `ProjectSettings/ProjectSettings.asset`.

<a id="cd-060"></a>
### CD-060 Shader programs made at load

- **Unity 6 changed:** 4.2.1 created every shader variant when a shader loaded; Unity 6 compiles a variant at its first draw,
  which stalls that frame.
- **Adapter:** before the first camera of each frame, every shader new since the last check gets all its variants created.
- **Class:** shim. **Cost:** measured: 0.010 ms per frame; on phone A about 1.9 s in the loading frames.
- **Evidence:** Supported: read in both engines' binaries; on the phone a level's first frame fell from 467-500 ms to 383-400 ms.
- **Files:** `EngineCompat/EW2U4ShaderLoad.cs`.

<a id="cd-061"></a>
### CD-061 Engine work structure

- **Unity 6 changed:** Unity 6 skins on the GPU and uses graphics jobs by default; 4.2.1 skinned on the CPU and rendered without
  graphics jobs.
- **Adapter:** CPU skinning and no graphics jobs on Windows. Unity 6's time-sliced garbage collection stays on, by the
  maintainer's choice (4.2.1 collected in one pause).
- **Class:** shim, with one divergence (garbage collection). **Cost:** not measured as a cost; two runs per side on a phone
  showed no difference either way.
- **Evidence:** Supported: read in both engines' binaries.
- **Files:** data only: `ProjectSettings/ProjectSettings.asset`.

<a id="cd-069"></a>
### CD-069 Material queue override kept

- **Unity 6 changed:** Unity 6 drops a material's own queue override when its shader is set (even to the same shader); 4.2.1
  keeps it.
- **Adapter:** around each material swap the game makes, the override is read and written back.
- **Class:** shim. **Cost:** not measured (two property reads per swap).
- **Evidence:** Proven in both editors with one probe (9 / 9 cases give the 4.2.1 numbers). In the campaign no material carried
  an override at a swap, so the case is latent in the shipped content.
- **Files:** `EngineCompat/EW2U4MaterialQueue.cs`.

<a id="cd-078"></a>
### CD-078 Opaque draw order: two PvP props

- **Unity 6 changed:** 4.2.1 sorts opaque draws by lightmap index before distance; Unity 6 does not, and hid an alpha-blended
  rune behind its backdrop in one geometry.
- **Adapter:** two materials used only in the first PvP arena get queue 2001.
- **Class:** shim (data). **Cost:** none.
- **Evidence:** Proven: measured on 4.2.1 and in the port's real scene (16 / 16 poses in 4.2.1's order); a census guard with
  planted faults.
- **Files:** `Assets/Bundles/model_others/basic_pvp_01_rune.mat`, `Assets/Bundles/model_map/basic_pvp_01_flag.mat`.

<a id="cd-079"></a>
### CD-079 Opaque draw order: X-ray materials

- **Unity 6 changed:** the same sort-key difference as [CD-078](#cd-078) put an X-ray glow before a lightmapped mesh that 4.2.1
  draws first.
- **Adapter:** an X-ray material at queue 2000 draws at 2002; its own queue is restored when it stops being X-ray, unless game
  code wrote one meanwhile.
- **Class:** shim. **Cost:** measured in harness builds; the figures are in the working register.
- **Evidence:** Proven on fixtures in both engines, with planted faults; no visible in-game case was found. There is no 4.2.1
  oracle for the in-game X-ray shader.
- **Files:** `EngineCompat/EW2U4XRayQueue.cs`.

## Particles and trails

<a id="cd-017"></a>
### CD-017 Unity 4 trails

- **Unity 6 changed:** Unity 6's trail sets width, colour and texture by distance and has no per-point mode; its default colour
  gradient for a trail made in code also differs.
- **Adapter:** the trail component stays the game's switch and parameter store; the adapter draws Unity 4's trail mesh.
- **Class:** shim. **Cost:** measured: under 0.001 ms per update on the dragon levels.
- **Evidence:** Proven: 24 / 24 frames pixel-identical to Unity 4 in a two-engine probe; faults caught. Ported from the shared
  reference shim of the Star Warfare 2 port.
- **Files:** `EngineCompat/EW2U4Trail.cs`.

<a id="cd-018"></a>
### CD-018 Shared particle start random

- **Unity 6 changed:** Unity 4 drew start lifetime, size and rotation from one random fraction; Unity 6 draws each on its own.
- **Adapter:** newborn particles get start size and rotation from their start-lifetime fraction before the first camera draws.
- **Class:** shim. **Cost:** measured: 0.022 ms per frame on average.
- **Evidence:** Proven: on the 4.2.1 editor the shared fraction shows a difference of 0; in game 1,338 particles with 0 wrong
  with the shim.
- **Files:** `EngineCompat/EW2U4Particles.cs`.

<a id="cd-045"></a>
### CD-045 Off-screen particle culling

- **Unity 6 changed:** 4.2.1 clears and freezes a particle system when it goes off screen and catches it up when seen again;
  no Unity 6 culling mode does this.
- **Adapter:** on top of [CD-067](#cd-067), 4.2.1's clear, freeze and catch-up rules per camera visibility.
- **Class:** shim. **Cost:** measured: 0.017 ms per frame on average.
- **Evidence:** Proven: rules read in the shipped engine; 713 / 713 systems classified as 4.2.1 does; the 4 target series
  equal 4.2.1 (2 bit for bit, 2 apart from a one-frame phase).
- **Files:** `EngineCompat/EW2U4ParticleCull.cs`.

<a id="cd-063"></a>
### CD-063 Particle play and switch-off rules

- **Unity 6 changed:** Unity 6's particle system adds a particle on a repeated Play, ignores 4.2.1's prewarm rule, and loses
  particles over a switch-off and on.
- **Adapter:** 4.2.1's rules for Play, prewarmed loops and switch-off, at the game's own particle calls and after the engine's
  particle update.
- **Class:** shim. **Cost:** about 0.04 ms per frame on a PC and 0.07 ms on phone A.
- **Evidence:** Proven: structural differences against the 4.2.1 editor fell from 1,725 to 60 at 30 fps and from 3,660 to 99 at
  60 fps; 6 of 7 planted faults caught. A sub-step carry on two systems in long frames is not emulated (maintainer's decision).
- **Files:** `EngineCompat/EW2U4Shuriken.cs`.

<a id="cd-067"></a>
### CD-067 Particle systems always simulated

- **Unity 6 changed:** Unity 6's load-time upgrade pauses an unseen particle system, so an unseen effect does not advance.
- **Adapter:** all 713 particle systems are saved with "always simulate" as the base; [CD-045](#cd-045) adds 4.2.1's culling.
- **Class:** shim (data). **Cost:** not measured on its own.
- **Evidence:** Proven: a property dump of 3,203,216 values shows only the 472 culling values changed; a planted change fails.
- **Files:** data only: prefabs and scenes under `Assets/Bundles`.

<a id="cd-068"></a>
### CD-068 Blood effects' scale sign

- **Unity 6 changed:** Unity 6 applies a negative scale to two blood effects' emission and drawing; Unity 4 showed them as if
  the scale were positive.
- **Adapter:** the sign is flipped; magnitude and rotation kept.
- **Class:** shim (data). **Cost:** none.
- **Evidence:** Proven: a shot comparison with a 4.2.1f4 player.
- **Files:** `Assets/Bundles/effects/onBleed.prefab`, `Assets/Bundles/effects/BloodShred.prefab`.

## Animation and transforms

<a id="cd-039"></a>
### CD-039 Child order after parenting

- **Unity 6 changed:** children parented at run time are listed by name in 4.2.1 and in insertion order in Unity 6.
- **Adapter:** after each of the game's 129 run-time parent assignments, the child moves to 4.2.1's position; 4.2.1's re-parent
  arithmetic is copied too.
- **Class:** shim. **Cost:** measured: 0.034 ms per frame (16 us per call).
- **Evidence:** Proven: on the tutorial level 191 / 193 parents equal before, 193 / 193 after.
- **Files:** `EngineCompat/EW2U4Parent.cs`, `Assets/Plugins/LegacyNavigation/EW2U4Reparent421.cs`.

<a id="cd-056"></a>
### CD-056 Unity 4 rotation maths

- **Unity 6 changed:** Unity 6's rotation maths gives other bits than 4.2.1 (1,972 of 5,000 and 3,174 of 7,500 probe cases).
- **Adapter:** the game's rotation calls run 4.2.1's maths, and each transform keeps a shadow of the rotation the game wrote.
- **Class:** shim. **Cost:** not measured (a lookup per rotation read); no allocation.
- **Evidence:** Proven: 12,500 / 12,500 offline cases and 5,500 / 5,500 calls on real transforms equal the 4.2.1 editor;
  18,065 / 18,091 on phone A (the rest a NaN sign).
- **Files:** `Assets/Plugins/LegacyNavigation/EW2U4Rot.cs`, `EW2U4Xf.cs`, `EW2U4NavLossy.cs` in the same folder.

<a id="cd-076"></a>
### CD-076 Decoded animation curves

- **Unity 6 changed:** Unity 6's handling of Unity 4's packed rotation curves posed bones up to 9.3 degrees off 4.2.1 mid-clip.
- **Adapter:** the 450 compressed clips hold the rotation keys and slopes 4.2.1 built at load.
- **Class:** shim (data). **Cost:** larger clip assets; bundles 2.1 MB larger; no decode at load.
- **Evidence:** Proven: the decoder read in the 4.2.1 binary; decoded keys equal 4.2.1's sampled poses on 2,200 / 2,200 samples.
- **Files:** data only: `Assets/AnimationClip`.

## Physics and triggers

<a id="cd-029"></a>
### CD-029 Loot drop contacts

- **Unity 6 changed:** the physics engine's contact solver; no setting reproduces PhysX 2.8's position-corrected contacts.
- **Adapter:** each equipment drop's contacts with the static floor and wall boxes follow PhysX 2.8.3 rules; Unity 6 keeps the
  body for other contacts.
- **Class:** shim. **Cost:** up to 3.5 us per drop per step.
- **Evidence:** Proven: the emulation equals the real PhysX 2.8.3 libraries on 1,999 / 2,000 cases within 0.7 mm and 4.2.1 on
  1,995 within 0.1 mm. The maintainer accepted two differences: a seam residual (55 of 2,000 drops off by 1-10 cm) and drops
  against the player.
- **Files:** `EngineCompat/EW2Px28Drop.cs`, `EW2U4LootDrop.cs`, `EW2U4LootDropBody.cs`.

<a id="cd-030"></a>
### CD-030 Exact physics step

- **Unity 6 changed:** Unity 6 converts the shipped step text 0.02 by truncation to 0.0199999921 s.
- **Adapter:** the step is written in Unity 6's rational form so it equals the shipped 0.02 exactly.
- **Class:** shim (data). **Cost:** none.
- **Evidence:** Proven: the step's bits equal 4.2.1; fixed time bit-equal on 1,080 / 1,500 samples, the rest 1 ulp.
- **Files:** data only: `ProjectSettings/TimeManager.asset`.

<a id="cd-032"></a>
### CD-032 PhysX 2.8 character controller

- **Unity 6 changed:** Unity 6's character controller steps and slides differently: wide controllers climbed each other in 26
  of 27 probe offsets.
- **Adapter:** the 4.2.1 controller (PhysX 2.8) runs for every agent and the player; the controller hit report follows 4.2.1.
- **Class:** shim. **Cost:** measured: about 140-150 us per emulated move.
- **Evidence:** Proven: 2,120 / 2,121 probe cases and 2,000 random scenes equal the real PhysX 2.8.3 controller library.
- **Files:** `EngineCompat/EW2Px28Cct.cs`, `EW2Px28CookedMeshes.g.cs`, `EW2U4CctStepRecorder.cs`, `EW2U4CharacterMove.cs`.

<a id="cd-055"></a>
### CD-055 Trigger pairs of the player's controller

- **Unity 6 changed:** 4.2.1 re-tests the player's controller against a trigger only in a step in which the controller was
  written; Unity 6 enters every pair at once.
- **Adapter:** 4.2.1's pair state for the two measured box kinds (spider web and poison shots, fire traps); every other pair
  keeps Unity 6's.
- **Class:** shim. **Cost:** measured: 0.0146 ms per frame with a watched box.
- **Evidence:** Proven: in the 4.2.1 editor twice identical; in game the hit rates per attacker come close to 4.2.1's (lava
  spider 91.4 / 91.7 %). Melee is unchanged.
- **Files:** `EngineCompat/EW2U4ControllerPairHold.cs`.

<a id="cd-077"></a>
### CD-077 First trigger Stay one step later

- **Unity 6 changed:** 4.2.1 sends a pair's first OnTriggerStay in the step after its Enter; Unity 6 also in the Enter step.
- **Adapter:** at the game's two trigger receivers, Stays in the step of their Enter are dropped.
- **Class:** shim. **Cost:** one lookup per Stay (not measured as frame time).
- **Evidence:** Proven: removes exactly the 180 Enter-step Stays in a two-engine probe; in game 69 / 69 web contacts follow
  4.2.1's rule.
- **Files:** `EngineCompat/EW2U4TriggerStay.cs`.

## Navigation

<a id="cd-006"></a>
### CD-006 Unity 4.2.1 navigation agents and crowd

- **Unity 6 changed:** Unity 6 keeps an agent stopped after Stop and snaps it back to a transform the script moved, dropping
  its own step.
- **Adapter:** a port of 4.2.1's agent and crowd code (route search, corridor, moves, crowd update) on the original navmesh
  polygons; on by default.
- **Class:** shim. **Cost:** measured: 0.041 ms per frame.
- **Evidence:** Proven: 0 of 18,193 agent-frames differ from the 4.2.1 editor in a probe; in game 8 enemies stay within
  0.05 m of 4.2.1 for the first 150 frames.
- **Files:** `Assets/Plugins/LegacyNavigation/` (the `EW2U4Nav*.cs` files), data in `Assets/Resources/EW2NavPolys` and
  `Assets/NavMesh/Converted`.

## Scripting runtime

<a id="cd-023"></a>
### CD-023 The "UI" layer name

- **Unity 6 changed:** Unity 6 has a built-in layer 5 named "UI", so the lookup returns 5 where 4.2.1 returned the game's own
  layer 16; objects moved to "UI" became invisible.
- **Adapter:** layer names look up the game's user layers first, then the engine's.
- **Class:** shim. **Cost:** not measured (24 name compares per call).
- **Evidence:** Proven: 16 on 4.2.1, 5 raw on Unity 6, 16 with the shim.
- **Files:** `EngineCompat/EW2Layers.cs`.

<a id="cd-024"></a>
### CD-024 Invariant culture

- **Unity 6 changed:** nothing in the engine: the shipped phone player parsed under the invariant culture, a Windows player
  takes the computer's regional settings (with German settings "0.7" parsed as 7).
- **Adapter:** the invariant culture is set before the first scene.
- **Class:** adapter. **Cost:** none measured (one call).
- **Evidence:** Supported: a planted German culture makes the check fire; with the shim parsing gives 0.7.
- **Files:** `EngineCompat/EW2Culture.cs`.

<a id="cd-028"></a>
### CD-028 Child search on inactive objects

- **Unity 6 changed:** Unity 4 finds nothing below an inactive object; Unity 6 searches it.
- **Adapter:** 74 of the game's child searches give Unity 4's answer on an inactive receiver.
- **Class:** shim. **Cost:** one flag read per call.
- **Evidence:** Proven: 30 / 30 call forms equal 4.2.1.
- **Files:** `EngineCompat/EW2U4Components.cs`.

<a id="cd-031"></a>
### CD-031 Timed destroys

- **Unity 6 changed:** Unity 6 destroys a timed object one frame earlier than 4.2.1 for all 8 delays tested.
- **Adapter:** the game's timed bullet destroys run on 4.2.1's frame.
- **Class:** shim. **Cost:** one list scan per frame while bullets are pending.
- **Evidence:** Proven: 15 / 16 frames equal 4.2.1 (the other an exact-equality frame).
- **Files:** `EngineCompat/EW2U4Destroy.cs`.

<a id="cd-035"></a>
### CD-035 Level-loaded message order

- **Unity 6 changed:** Unity 6 sends OnLevelWasLoaded in its own order; 4.2.1 sends it in ascending object id, skipping objects
  destroyed or switched off by an earlier receiver.
- **Adapter:** a dispatcher sends the game's 8 handlers in 4.2.1's order.
- **Class:** shim. **Cost:** one search per receiver type per load.
- **Evidence:** Proven: the tutorial's order equals the 4.2.1 reference on all 3 loads.
- **Files:** `EngineCompat/EW2U4LevelLoaded.cs`.

<a id="cd-036"></a>
### CD-036 Delegates to a null object

- **Unity 6 changed:** 4.2.1 creates a delegate to a method of a null object (it throws only when called); Unity 6 throws at
  creation, which left game state uncleared.
- **Adapter:** at 46 sites a null target gets a cached delegate that throws on call, as 4.2.1.
- **Class:** shim. **Cost:** a null test per creation.
- **Evidence:** Proven: creation, combine, remove and call equal 4.2.1's results; the 46 sites come from a census of the shipped
  code (547 creations).
- **Files:** `EngineCompat/EW2U4Delegate.cs`.

<a id="cd-038"></a>
### CD-038 Shipped sort order

- **Unity 6 changed:** the class library's sort orders equal keys differently (21 of 21 probe cases).
- **Adapter:** the shipped quicksort, transcribed from the shipped library, for the game's 6 sorts whose comparisons tie.
- **Class:** shim. **Cost:** not measured (lists under about 200 items, not per frame).
- **Evidence:** Proven: 21 / 21 equal 4.2.1.
- **Files:** `EngineCompat/EW2U4Sort.cs`.

<a id="cd-041"></a>
### CD-041 Coroutine wait wake-up

- **Unity 6 changed:** Unity 6 compares wait times at double precision and resumes one frame later in 551 of 1,920 cases at
  30 fps and 818 at 60 fps.
- **Adapter:** the game's 136 waits use a wait that follows 4.2.1's rule.
- **Class:** shim. **Cost:** one compare per waiting coroutine per frame.
- **Evidence:** Proven: 1,920 / 1,920 at 30 and 60 fps, and under uneven frame times.
- **Files:** `EngineCompat/EW2U4WaitForSeconds.cs`.

<a id="cd-050"></a>
### CD-050 Persistent child objects

- **Unity 6 changed:** for a child object the call has the same effect in both engines, but Unity 6 logs a warning (11 lines
  from start to the world map).
- **Adapter:** the engine call is skipped for a child; roots are unchanged.
- **Class:** shim (log only). **Cost:** one parent test per call.
- **Evidence:** Proven: effect measured equal on 4.2.1; the warnings are gone.
- **Files:** `EngineCompat/EW2U4DontDestroy.cs`.

<a id="cd-052"></a>
### CD-052 Obsolete API calls

- **Unity 6 changed:** Unity 6 marks many Unity 4 members obsolete; the compiler warned on the shipped code.
- **Adapter:** each call becomes what the obsolete member does; members with no replacement keep the call with the warning
  silenced on that line.
- **Class:** shim. **Cost:** none measured (same calls).
- **Evidence:** Proven: release compile 0 errors, 0 warnings; 8,388 find-call checks with 0 differences; campaign runs with the
  same outcomes.
- **Files:** `EngineCompat/EW2U4Api.cs`; the rewritten calls are listed in `Reports/Release/API_MIGRATION.md`.

<a id="cd-065"></a>
### CD-065 Display count

- **Unity 6 changed:** Unity 6 on Windows lists every monitor; 4.2.1 on Windows and Android reported one display, so an iOS-only
  TV mode became reachable on a two-monitor PC.
- **Adapter:** the game reads a display count of 1.
- **Class:** shim. **Cost:** none measured (a constant).
- **Evidence:** Supported: read in the 4.2.1 editor and player binaries; not run on a two-monitor PC.
- **Files:** `EngineCompat/EW2U4Display.cs`.

<a id="cd-070"></a>
### CD-070 Wallet text encoding

- **Unity 6 changed:** Unity 6's class library replaces unpaired surrogates, so 22 % of stored gem values never decrypt; 4.2.1
  round-trips all.
- **Adapter:** the wallet's text conversion copies characters raw, as 4.2.1; the stored format is unchanged.
- **Class:** shim. **Cost:** two array copies per gem read or write.
- **Evidence:** Proven: 25,728 values under each engine's runtime; with the fix 0 failures and stored strings equal to 4.2.1's.
- **Files:** `Assets/Plugins/Assembly-CSharp-firstpass/GWalletHelper.cs`.

<a id="cd-080"></a>
### CD-080 Float rounding in recompiled code

- **Unity 6 changed:** the compiler: the shipped code rounds 15 float results to single precision; the recompiled code kept them
  at double width.
- **Adapter:** an explicit cast at each of the 15 points.
- **Class:** shim. **Cost:** none.
- **Evidence:** Proven: a census of the compiled code finds the same rounding points as the shipped code.
- **Files:** edits in the game code, each marked in a comment.

<a id="cd-084"></a>
### CD-084 Quit-time exceptions

- **Unity 6 changed:** at player quit Unity 6 destroys a material before two game scripts clear it, which throws; 4.2.1's
  reference logs never show it.
- **Adapter:** if the material is already destroyed, the method returns where the exception would have ended it.
- **Class:** shim (log only). **Cost:** two null checks per destroy.
- **Evidence:** Supported: a player quit without either exception.
- **Files:** `Assets/Scripts/Assembly-CSharp/LowEndDeviceTexture.cs`, `Assets/Scripts/Assembly-CSharp/OctMap.cs`.

<a id="cd-085"></a>
### CD-085 Crash refund at start-up

- **The original did:** when the game was closed during a level after gems (Glu Coins) were spent there, the next start refunds
  them in `GameManager.Awake`, before the wallet is set up in `Start`. The refund throws, the engine switches `GameManager` off,
  and every later start stays on the loading screen. Unity 4.2.1 and Unity 6 both switch off a script whose `Awake` throws, so
  this is the original game's own behaviour, not an engine difference.
- **Change:** the same refund runs in `Start`, right after the wallet is set up; the refunded coins are credited and the start
  continues.
- **Class:** divergence (a shipped bug corrected). **Cost:** none.
- **Evidence:** Proven: the same probe source in both editors gives the same result (an `Awake` that throws: no `OnEnable`,
  `Start` or `Update`, the script switched off). The maintainer reproduced the hang with the original package on an Android
  emulator. The v4.3.1-port.1 Windows player with a planted refund stays on the loading screen; the v4.3.1-port.2 player reaches
  the game with the coins credited.
- **Files:** `Assets/Scripts/Assembly-CSharp/GameManager.cs`.

## Audio

<a id="cd-015"></a>
### CD-015 3D sound level

- **Unity 6 changed:** in Unity 4 a clip's 3D flag came from its import settings; in Unity 6 a source made in code plays 2D, and
  a 3D sound at the listener plays at a lower level.
- **Adapter:** each sound takes the shipped clip's 3D flag; 3D clips at the listener play through a mixer group at +2.406 dB.
- **Class:** shim. **Cost:** one group route per play.
- **Evidence:** Proven: probe 26 / 26; in-port ratio 1.3239. The maintainer judged the sound by ear: "Sounds right".
- **Files:** `EngineCompat/EW2Audio.cs`, `EngineCompat/EW2AudioClip3D.g.cs`, `Assets/Resources/EW2Audio/EW2AudioMixer.mixer`,
  calls in `Assets/Scripts/Assembly-CSharp/SoundManager.cs`.

<a id="cd-027"></a>
### CD-027 Sound effects as PCM

- **Unity 6 changed:** Unity 6 read the exported audio settings as Vorbis at its lowest quality (a second lossy encode) and cannot
  keep MP3 on Windows.
- **Adapter:** the 179 sound effects are imported as PCM, decoded once from the shipped MP3.
- **Class:** shim (data). **Cost:** audio bundle 1.9 MB up to 18.3 MB.
- **Evidence:** Proven: 179 / 179 clips checked; against an independent decoder all correlate at 0.97 or more.
- **Files:** data only: the import settings under `Assets/Bundles/audio_sfx`.

<a id="cd-047"></a>
### CD-047 Music stream end

- **Unity 6 changed:** Unity 6 decodes the music file to a longer length, with 17 to 33 frames of silence after the data; the
  4.2.1 player's audio library ended a stream at its estimated length.
- **Adapter:** the music source is stopped at 4.2.1's estimated end.
- **Class:** shim. **Cost:** one header read per track; one compare per frame.
- **Evidence:** Proven by output for one track in the 4.2.1 editor; the other 8 follow the same formula, not run.
- **Files:** `EngineCompat/EW2Mp3End.cs`, calls in `Assets/Scripts/Assembly-CSharp/SoundManager.cs`.

## Input

<a id="cd-007"></a>
### CD-007 Android input device list

- **Unity 6 changed:** the shipped code asks Android's Java player for input devices. Off Android there is no Java side; on
  Android Unity 6's player lacks the 4.2 queries, so a phone listing a joystick-like device threw every frame.
- **Adapter:** off Android the list stays empty (the game's no-gamepad state). On Android, 4.2's own device query, listing only
  gamepads (the maintainer's choice: a sensor counted as a pad hid the touch attack button).
- **Class:** adapter, with a divergence on Android (gamepads only). **Cost:** 0.0026 ms per frame.
- **Evidence:** Proven by output: Java exceptions in a Windows player run fell from 173,878 to 0; on phone B from
  7,507 in 2 minutes to 0.
- **Files:** `Assets/Plugins/Assembly-CSharp-firstpass/AndroidInputManager.cs`.

<a id="cd-012"></a>
### CD-012 Mouse as a touch

- **Unity 6 changed:** a Windows player makes no touch from the mouse, and built players force the game's UI to touch only.
- **Adapter:** mouse button 0 is finger 0; real touches win; on Android the touch path passes through unchanged.
- **Class:** adapter. **Cost:** one mouse read per frame.
- **Evidence:** Supported: input checks with planted faults; the maintainer confirmed clicking and dragging in play.
- **Files:** `OffDevice/EW2Touch.cs`.

<a id="cd-013"></a>
### CD-013 Keyboard and mouse controls on Windows

- **Unity 6 changed:** nothing in the engine: the shipped game has no keyboard path in use (Glu's key handler is in the code
  but never called).
- **Adapter:** Glu's key handler is called on Windows (J, K, L, I, O, H) and the maintainer's PC schema is added: left click
  attack, right click block, Space charge, Q, E, 1, 2, P. Every action enters through the game's own button path. Touch
  devices are not affected.
- **Class:** adapter. **Cost:** none.
- **Evidence:** Supported: the maintainer confirmed keys, Escape and blocking in play.
- **Files:** `OffDevice/EW2Keys.cs`, `Assets/Scripts/Assembly-CSharp/EW2DesktopControls.cs`.

<a id="cd-014"></a>
### CD-014 Gamepad on Windows

- **Unity 6 changed:** the shipped gamepad design is fed by Android's Java device list, which [CD-007](#cd-007) leaves empty
  off device.
- **Adapter:** a desktop device list from connected pads and a button and axis table.
- **Class:** adapter. **Cost:** a name list per frame.
- **Evidence:** Inferred for the button numbers (from Unity's documentation, not measured); connect and disconnect worked in a
  harness run. No console gamepad was tested.
- **Files:** `OffDevice/EW2Pad.cs`.

<a id="cd-021"></a>
### CD-021 Keyboard movement stops at once

- **Unity 6 changed:** nothing in the engine: the shipped keyboard axis values were never reachable on a phone, and with them the
  hero kept moving after a key release.
- **Adapter:** the keyboard axes reach 0 within one frame of release, like the touch stick.
- **Class:** adapter (data). **Cost:** none measured.
- **Evidence:** Supported: the maintainer confirmed keyboard movement in play.
- **Files:** data only: `ProjectSettings/InputManager.asset`.

<a id="cd-064"></a>
### CD-064 Every key release delivered

- **Unity 6 changed:** nothing in the engine. The shipped handlers deliver one release per frame, so a lost release left the hero
  frozen in a charge; the 4.2.1 editor lost 7 of 7 injected releases.
- **Adapter:** every key or pad release of a frame is delivered; presses unchanged.
- **Class:** divergence (a correction of a shipped bug, the maintainer's decision). **Cost:** none measurable.
- **Evidence:** Proven for keys: the port delivered 7 / 7. The pad half is read in code only.
- **Files:** `Assets/Scripts/Assembly-CSharp/ButtonInput.cs`, `Assets/Scripts/Assembly-CSharp/GamePadManager.cs`.

<a id="cd-073"></a>
### CD-073 Mouse wheel on lists

- **Unity 6 changed:** nothing in the engine: in a Windows player the mouse is a finger ([CD-012](#cd-012)), so no hover pointer
  reaches a list.
- **Adapter:** the wheel moves the list under the mouse by a third of its visible length per notch, at any frame rate.
- **Class:** adapter (the step size is the maintainer's choice). **Cost:** a raycast per frame while the wheel turns.
- **Evidence:** Supported: 3 / 3 harness cases pass and a planted fault fails.
- **Files:** `OffDevice/EW2DesktopWheel.cs`.

## Platform and services

<a id="cd-001"></a>
### CD-001 Legacy networking

- **Unity 6 changed:** Unity's built-in networking (NetworkView, RPC) was removed in 2018.2; the game still calls it as a fallback
  and its scenes hold those components.
- **Adapter:** an offline layer re-implements the removed surface with Unity 4's disconnected behaviour.
- **Class:** adapter. **Cost:** none measured (no per-frame work).
- **Evidence:** Supported: the same probe on a Unity 4.5 editor and on Unity 6 with the layer: 240 matches, 0 mismatches.
- **Files:** `Assets/Plugins/LegacyNetworking/LegacyNetworkingTypes.cs`, `Assets/Plugins/LegacyNetworking/NetworkView.cs`.

<a id="cd-002"></a>
### CD-002 Legacy text and image components

- **Unity 6 changed:** the GUIText and GUITexture types were removed.
- **Adapter:** compile stand-ins only; the game never draws them.
- **Class:** adapter. **Cost:** none.
- **Evidence:** Supported: the only reachable user draws its text another way (source read).
- **Files:** `Assets/Plugins/LegacyGUIElements/LegacyGUIText.cs`, `Assets/Plugins/LegacyGUIElements/LegacyGUITexture.cs`.

<a id="cd-003"></a>
### CD-003 Intro movie call

- **Unity 6 changed:** the phone movie player does not exist in desktop players.
- **Adapter:** the call is compiled out on desktop. The movie file it names is not in the shipped package, so there was nothing
  to play.
- **Class:** adapter. **Cost:** none.
- **Evidence:** Proven: the file is absent from the APK and its expansion file.
- **Files:** `Assets/Scripts/Assembly-CSharp/VideoPlayerManager.cs`.

<a id="cd-004"></a>
### CD-004 Glu's Java helper (AJavaTools)

- **Unity 6 changed:** nothing in the engine: the helper's Java side exists only in the shipped APK.
- **Adapter:** on Windows, answers taken from the shipped Java code: locale, strings, the encrypted properties file, run counts,
  dialogs. Windows skips the notification opt-in and shows dialogs in the game's own popup. The Android build shows Glu's alerts
  and exit prompt as native Android dialogs with the original's dark theme.
- **Class:** adapter. **Cost:** not measured (calls are cached or event-driven).
- **Evidence:** Proven: an in-player self-test of 1,499 checks against the APK, 0 mismatches; the exit prompt seen as a native
  dialog on phone A and the theme on phone B.
- **Files:** `Assets/Plugins/Assembly-CSharp-firstpass/AJavaTools.cs`, `OffDevice/AJTDesktop.cs`, `OffDevice/AJTDesktopDialog.cs`,
  `OffDevice/AJTAndroidDialog.cs`, `OffDevice/PropertiesKey.cs`, `OffDevice/Resources/ajt/`,
  `Assets/Scripts/Assembly-CSharp/EW2DialogPopup.cs`.

<a id="cd-008"></a>
### CD-008 Glu service wrappers

- **Unity 6 changed:** nothing in the engine: the Java side of the ads, analytics, social and purchase wrappers does not exist off
  device.
- **Adapter:** 213 Java-bridge uses are guarded; off device they answer as the shipped code answers when the service is absent.
- **Class:** adapter. **Cost:** none measured (calls are rare).
- **Evidence:** Supported: a guard check finds 0 open uses; the Android branch is byte-identical.
- **Files:** `OffDevice/SdkDesktop.cs`; the guarded wrappers under `Assets/Plugins/Assembly-CSharp-firstpass/Glu/Plugins`.

<a id="cd-009"></a>
### CD-009 Wallet with its server gone

- **Unity 6 changed:** nothing in the engine: the wallet's native library is ARM and Android only, and its server is gone.
- **Adapter:** a local ledger with the native library's rules (overdraft refused, balance from the stored queue).
- **Class:** adapter. **Cost:** none (calls are rare).
- **Evidence:** Supported: the rules read in the shipped native library; 42 / 42 expectations met in a check run.
- **Files:** `Assets/Plugins/Assembly-CSharp-firstpass/GWallet.cs`, `OffDevice/GWalletDesktop.cs`.

<a id="cd-011"></a>
### CD-011 Dead content hosts

- **Unity 6 changed:** nothing in the engine: the version-check and store-data hosts no longer exist.
- **Adapter:** the request goes to a local address that cannot exist: the same failure the game expects, no network traffic.
  Photon's hosts are a different, operated service and are not redirected.
- **Class:** adapter. **Cost:** none.
- **Evidence:** Supported: a player run shows the failure and the local fallback with no request.
- **Files:** `OffDevice/EW2DeadHost.cs`.

<a id="cd-022"></a>
### CD-022 Region lookup off the main thread

- **Unity 6 changed:** nothing in the engine: the shipped code looks up server names on the main thread, freezing the game
  120-191 ms per region on a new profile's first launch.
- **Adapter:** the same lookup on a worker thread; the result rule is unchanged.
- **Class:** divergence (the maintainer's decision). **Cost:** not measured.
- **Evidence:** Supported: two fresh-profile runs without the freezes.
- **Files:** `EngineCompat/EW2AsyncDns.cs`, a call in `Assets/Plugins/Assembly-CSharp-firstpass/PingCloudRegions.cs`.

<a id="cd-044"></a>
### CD-044 Rate-game link

- **Unity 6 changed:** nothing in the engine: the shipped link uses a store address scheme a PC cannot open.
- **Adapter:** on Windows the store page opens in the browser; on Android the link is unchanged.
- **Class:** adapter (the maintainer's decision). **Cost:** none measured.
- **Evidence:** Supported: link cases checked in a player run; the browser opening itself was not clicked.
- **Files:** `OffDevice/EW2StoreLink.cs`.

<a id="cd-049"></a>
### CD-049 Android build without Glu's Java and native plugins

- **Unity 6 changed:** nothing in the engine: the shipped plugins were in the APK's compiled code and native libraries, which the
  port does not have.
- **Adapter:** at Android build time the code compiles the Windows build's adapter paths; run-time platform checks still take the
  Android side. Saves live in the app's internal folder, as the original's (inferred).
- **Class:** adapter. **Cost:** none at run time.
- **Evidence:** Supported: build records; Android smoke runs reach gameplay.
- **Files:** `Assets/Editor/EW2Build.cs`.

<a id="cd-057"></a>
### CD-057 Boss Rush server time

- **Unity 6 changed:** nothing in the engine: Boss Rush asks a dead server for the time and stays locked without it.
- **Adapter:** when that request fails, the device clock's UTC time is used, as the server's answer would have been.
- **Class:** adapter (the maintainer's decision, on every platform). **Cost:** not measured.
- **Evidence:** Supported: Boss Rush opened in a harness run on Windows and on phone A.
- **Files:** `OffDevice/EW2ServerTimeStandIn.cs`, a call in `Assets/Scripts/Assembly-CSharp/HttpManager.cs`.

## Timing and presentation

<a id="cd-033"></a>
### CD-033 Frame pacing

- **Unity 6 changed:** nothing in the engine for the cap itself: the shipped game caps itself at 30 fps in code, and several game
  rules count frames.
- **Adapter:** a 60 fps cap on every platform (on a PC display whose rate is a multiple of 60 through VSync, otherwise a cap;
  on Android a 60 fps target, with a request for the screen's 60 Hz mode, because Unity 6 rounds the target down to a
  fraction of the screen's rate: 45 on a 90 Hz screen); the frame-counting rules a player sees at 60 are converted to their per-1/30 s meaning. Hits
  sampled at the physics step, animation events and input reads still run 60 times a second (recorded).
- **Class:** divergence (the maintainer's decision). **Cost:** 95th-percentile frame 16.7 ms at 60 against 33.4 ms at 30.
- **Evidence:** Supported: a rule harness on the real pacing file with planted faults (rated bare for the rule bodies); 60 fps
  held on the maintainer's PC; 60.2 fps on tablet C's 90 Hz screen with the mode request (45 without it). The 30 Hz game-tick method is deferred; see [open questions](open-questions.md).
- **Files:** `EngineCompat/EW2FramePacing.cs`.

<a id="cd-046"></a>
### CD-046 Loading screen held

- **Unity 6 changed:** nothing in the engine: a phone's level load took seconds, so the loading tip was readable; on a PC it
  flashes.
- **Adapter:** the level starts after the loading screen has been up 2.5 s, on every platform.
- **Class:** adapter (the maintainer's decision). **Cost:** the hold itself.
- **Evidence:** Supported: player runs with and without; the maintainer's look: "Feels right".
- **Files:** `EngineCompat/EW2LoadingMinTime.cs`, calls in `Assets/Scripts/Assembly-CSharp/SceneManager.cs`.

<a id="cd-048"></a>
### CD-048 Shipped splash

- **Unity 6 changed:** the upgrade left Unity 6's default splash, and Unity 6 has no centred mode for a splash image.
- **Adapter:** the shipped splash image byte for byte on black, no Unity logo.
- **Class:** adapter (data). **Cost:** none.
- **Evidence:** Proven: the image equals the shipped file. Away from the shipped 960 x 640 window the image is drawn larger.
- **Files:** `Assets/Splash/splash.png`, `ProjectSettings/ProjectSettings.asset`.

<a id="cd-059"></a>
### CD-059 App icon

- **Unity 6 changed:** the port had Unity 6's default icon.
- **Adapter:** the Windows icon sizes use the official 1024 px store artwork; every Android density uses the same artwork; the
  default icon stays the shipped 144 px file.
- **Class:** adapter (the Android artwork is the maintainer's choice). **Cost:** none.
- **Evidence:** Proven: the shipped icons byte for byte; settings read back.
- **Files:** `Assets/Icon/` (the shipped `app_icon_*.png` files and `app_icon_pc_1024.png`).

## Editor only

<a id="cd-026"></a>
### CD-026 Release answers in Editor Play

- **Unity 6 changed:** the editor reports a debug build, so Editor Play ran the developers' debug code, including an
  Android-only native call that aborted start-up.
- **Adapter:** in Editor Play the game's 103 debug and editor checks answer as the shipped release player; outside Play and in
  players the engine answers.
- **Class:** adapter. **Cost:** none.
- **Evidence:** Supported: Editor Play reaches the first scene without the error.
- **Files:** `OffDevice/EW2Shipped.cs`.

<a id="cd-066"></a>
### CD-066 Editor saves kept apart

- **Unity 6 changed:** nothing in the engine: the editor and the Windows player share one save folder, so Editor Play wrote over
  the player's save and wallet.
- **Adapter:** in the editor only, saves go to an `Editor` subfolder; players unchanged.
- **Class:** divergence (editor only, the maintainer's decision). **Cost:** none.
- **Evidence:** Supported: an editor run wrote its own files and left the player's byte-equal.
- **Files:** `OffDevice/AJTDesktop.cs`.

<a id="cd-072"></a>
### CD-072 Save guard

- **Unity 6 changed:** a Unity 6 editor save rewrites the assets it touches.
- **Adapter:** an interactive save of the committed assets is refused; new files and batch mode are not affected.
- **Class:** editor support. **Cost:** none in players.
- **Evidence:** Supported: a self-test.
- **Files:** `Assets/Editor/EW2SaveGuard.cs`, `Assets/Editor/EW2SaveGuard.txt`.

<a id="cd-083"></a>
### CD-083 Material guard

- **Unity 6 changed:** in the editor the game's texture animation writes to the project's material assets during Play.
- **Adapter:** materials Play changed are reloaded from disk when Play ends.
- **Class:** editor support. **Cost:** not measured (once per Play exit).
- **Evidence:** Inferred: whether the 4.2.1 editor kept such writes was not probed.
- **Files:** `Assets/Editor/EW2MaterialGuard.cs`.

## Removed

Not in this repository, or present but inert: CD-005 and CD-020, CD-054 (retired); CD-019 and CD-042 (test builds only);
CD-053 (an enhancement, off and stripped); CD-075 (reverted); CD-081 (an experimental 30 Hz game tick; `EngineCompat/EW2Tick.cs`
ships inert).

## Where to go next

- [Engine differences](engine-differences.md)
- [Code map](code-map.md)
- [Where the port differs](../fidelity/divergences.md)
