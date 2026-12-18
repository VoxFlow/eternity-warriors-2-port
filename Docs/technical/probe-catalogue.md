# Probe catalogue

> The probes, comparers, autoplayer and checks that verified the port. **None of these tools is in this repository**: they
> depended on the Unity 4.2.1f4 reference project, the original package or the maintainer's devices, and the release generator
> strips them. This page records what each one asked, what it was compared with, and the result as recorded. "Suite" says
> whether the tool had its own test suite with planted faults.

## Drivers and reference runs

| Tool | Question | Oracle | Result as recorded | Suite |
|---|---|---|---|---|
| Autoplayer (in-player drivers for the tutorial, campaign, menus, shop and arena) | Does the game play unattended, and where does it stall or log errors? | the game's own state; the same drivers in the 4.2.1 reference project | the game plays through its tutorial, both towers, the dungeons, dragon and arena levels and every home menu | yes (runner and judge) |
| Reference runs | What does the original game do on the same route? | the rip opened in the Unity 4.2.1f4 editor with the shipped bundles | the oracle for the probes below | yes |
| Coverage census | How much of the game's code did the runs reach? | the shipped assemblies' method list | 41 % of game methods run (not re-measured since) | yes |

## Engine-rule probes (two engines, one probe source)

| Tool | Question | Oracle | Result as recorded | Suite |
|---|---|---|---|---|
| Coroutine wait probe and rule fit | When does a wait resume? | 4.2.1f4 editor | 1,920 / 1,920 at 30 and 60 fps with the port's wait | yes |
| Sort oracle check | In which order does a sort leave equal keys? | the shipped class library's code, and 4.2.1 | 21 / 21 equal to 4.2.1 | yes |
| Child-order comparer | Where does a child land after run-time parenting? | 4.2.1 reference, same scene | 191 / 193 parents equal before the shim, 193 / 193 after | yes |
| Rotation check | Do the game's rotation calls give 4.2.1's bits? | the 4.2.1 editor's outputs on identical inputs | 12,500 / 12,500 offline; 18,065 / 18,091 on phone A | yes |
| Transparent order probe | Which order breaks a transparent tie? | 4.2.1f4 | 12 / 15 steps equal; without the shim 0 / 15 | yes |
| Opaque order probe and census | Does an opaque prop draw where 4.2.1 draws it? | 4.2.1f4 | 16 / 16 poses in 4.2.1's order | yes (census) |
| X-ray order probe | Where does an X-ray glow draw against a lightmapped mesh? | 4.2.1f4 | the fixture matches 4.2.1 with the adapter | no |
| Material queue probe | Does a queue override survive a shader change? | 4.2.1f4 editor | 9 / 9 cases give the 4.2.1 numbers | no |
| Forward-light probe | Do per-object light values match Unity 4? | 4.2.1 read-outs | 118 / 118 scene samples within 1.3e-5 | yes |
| Trail probe and trail-bounds comparer | Does the trail draw as Unity 4's? | Unity 4 players; 4.2.1f4 | 24 / 24 frames pixel-identical | yes |
| Particle probes and comparers | Start values, culling, Play and switch-off rules | 4.2.1f4 editor | culling classification 713 / 713; structural differences 1,725 to 60 at 30 fps | yes |
| Mesh decode comparer | Do the stored meshes equal 4.2.1's decode? | the shipped player files | 99 / 99 instances bit-identical | yes |
| Mesh relayout comparer | Did the vertex move change any value? | the meshes before the move | 692 equal | yes |
| Native texture check | Do the textures carry the shipped mip levels? | the shipped textures | 498 / 498, built bundles bit for bit | yes |
| Static-batch split comparer | Did splitting the shipped static batches move any geometry? | the geometry before the split | 8,171 renderers, positions within 1.9e-5 m | yes |
| Settings comparer | Did Unity load the shipped layer matrix and quality level? | the values read from the shipped data | compared after the repair | yes (6 planted-fault cases) |

## Physics and navigation

| Tool | Question | Oracle | Result as recorded | Suite |
|---|---|---|---|---|
| Controller probe and comparers | Do controller moves equal PhysX 2.8.3's? | the real PhysX 2.8.3 controller library; 4.2.1 | 2,120 / 2,121 probe cases; 2,000 random scenes exact | yes |
| Drop probe | Do drop contacts equal PhysX 2.8.3's? | the real PhysX 2.8.3 libraries; 4.2.1 | 1,999 / 2,000 within 0.7 mm | no (planted fault in the run) |
| Trigger probe and in-game meter | When are trigger pairs entered and stayed? | 4.2.1f4 editor and the game on 4.2.1 | the Enter-step Stays removed exactly; hit rates close to 4.2.1's | yes |
| Navigation emulation | Does the ported agent and crowd code equal 4.2.1's? | the 4.2.1 editor's own functions run in an emulator | 0 of 18,193 agent-frames differ | yes |
| In-game crowd comparison | Do enemies move as on 4.2.1? | 4.2.1 reference, same level | 8 enemies within 0.05 m for the first 150 frames | no |

## Platform, audio and data

| Tool | Question | Oracle | Result as recorded | Suite |
|---|---|---|---|---|
| Networking parity | Does the offline networking layer behave as Unity 4 disconnected? | a Unity 4.5 editor | 240 match, 0 mismatch | yes |
| Java-helper self-test | Do the off-device answers equal the shipped Java code's? | expectations derived from the APK | 1,499 checks, 0 mismatches | in-player self-test |
| Java-bridge guard check | Is every Java call guarded off device? | the scripts | 0 open uses | yes |
| Wallet check | Does the local wallet keep the native library's rules? | the native library read | 42 / 42 | yes |
| Input check | Does the touch rewrite keep the Android branch? | the scripts | 0 findings | yes |
| Audio probe | How loud is a 3D sound at the listener? | Unity 4 | 26 / 26; ratio 1.3239 in the port | yes |
| PCM comparer | Are the imported sounds the shipped MP3 decode? | an independent decoder | 179 / 179; correlation 0.97 or more | yes |
| Music end check | Where does a music stream end? | 4.2.1's length rule, re-derived | all 9 tracks | yes |
| Data census | Does every serialized field equal the shipped data? | the shipped data | 184,252 objects paired, every difference explained | yes |
| Save round trip | Does a save load back unchanged? | the saved profile | 287 fields, 0 unexplained | yes |
| Frame-rule harness | Do the converted frame-counting rules keep their meaning at 60 fps? | the original rules at 30 fps | equal on the listed rules; rated bare for the rule bodies | yes |
| Compile check | Do both assemblies compile for Windows and Android outside Unity? | Unity 6's compiler | 0 errors | yes |

## Release checks

| Tool | Question | Result as recorded | Suite |
|---|---|---|---|
| Release census and generator | Is every file classified, and is the release free of test code? | 0 problems in the release stamp | yes |
| Release verify | Does the release open and play in Unity 6000.3.8f1? | 0 errors, 0 warnings; plays to the tutorial | no |
| Release build check and shim census | Is every shim in each built player, and no test hook? | run on both built players | yes |
| Drift check | Did a data or code rewriter's result drift since it ran? | read-only step of each release candidate | yes |
| Smoke runners, judge and log checker | Does a built player install, start and reach play on a PC and a phone? | the latest Android smoke on phone B: two launches, log clean, 59.9 fps | yes |

## Where to go next

- [Testing and validation](../quality/testing-and-validation.md)
- [Compatibility register](compatibility-register.md)
