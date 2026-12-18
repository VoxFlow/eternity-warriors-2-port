# Code map

> Where things are in this repository. Paths are relative to the repository root. The port's own files are named; the rest is
> the original game as exported, with the port's call-site edits marked in comments by their register id.

## Top level

| Path | Contents |
|---|---|
| `Assets/` | The Unity project's assets (below) |
| `ProjectSettings/` | Unity 6000.3.8f1 project settings, with the shipped values the port restored |
| `Packages/` | `manifest.json` and `packages-lock.json` |
| `Docs/COMPAT_DEBT.md` | The full working [compatibility register](compatibility-register.md) |
| `Docs/FROZEN_DATA.md` | How the converted data was made, and why it cannot be remade from this repository |
| `Reports/Release/API_MIGRATION.md` | The obsolete Unity calls rewritten for Unity 6 ([CD-052](compatibility-register.md#cd-052)) |
| `Signing/` | The public Android signing key and its README |
| `README.md`, `RELEASE_STAMP.txt` | The release README, and the stamp the release generator wrote |

## Game code

| Path | Contents |
|---|---|
| `Assets/Scripts/Assembly-CSharp` | The game's recovered code (656 files: combat, AI, menus, store, saves), with the port's call-site edits |
| `Assets/Plugins/Assembly-CSharp-firstpass` | The game's first-pass code: the EZGUI and Photon scripts (mostly at the folder's top level), Glu's plugin wrappers (`Glu/Plugins/`) and top-level managers such as `AppManager.cs`, `AJavaTools.cs`, `GWallet.cs`, `AndroidInputManager.cs` |
| `Assets/Plugins/LitJSON.dll`, `Assets/Plugins/Photon3Unity3D.dll` | Libraries the game shipped with |

## The port's own code

| Path | Role |
|---|---|
| `Assets/Plugins/Assembly-CSharp-firstpass/Glu/EngineCompat/` | Engine-rule shims and engine-level adapters, named `EW2U4*` for Unity 4 rules (40 files) |
| `Assets/Plugins/Assembly-CSharp-firstpass/Glu/OffDevice/` | Platform adapters: Java helper answers, dialogs, input, wallet, dead hosts, store link |
| `Assets/Plugins/Assembly-CSharp-firstpass/Glu/OffDevice/Resources/ajt/` | The shipped Android strings and properties file the Java-helper adapter reads |
| `Assets/Plugins/LegacyNavigation/` | The Unity 4.2.1 navigation agent and crowd port, rotation maths and re-parent rules (19 files) |
| `Assets/Plugins/LegacyNetworking/` | The removed Unity networking surface, offline ([CD-001](compatibility-register.md#cd-001)) |
| `Assets/Plugins/LegacyGUIElements/` | Compile stand-ins for removed text and image components ([CD-002](compatibility-register.md#cd-002)) |
| `Assets/Scripts/Assembly-CSharp/EW2DesktopControls.cs` | The Windows keyboard and mouse schema ([CD-013](compatibility-register.md#cd-013)) |
| `Assets/Scripts/Assembly-CSharp/EW2DialogPopup.cs` | Glu's dialogs drawn in the game's own popup on Windows ([CD-004](compatibility-register.md#cd-004)) |

### EngineCompat files

Rendering: `EW2U4ForwardLights`, `EW2U4StaleLightmap`, `EW2U4RenderOrder`, `EW2U4XRayQueue`, `EW2U4MaterialQueue`,
`EW2U4ShaderLoad`. Particles and trails: `EW2U4Particles`, `EW2U4ParticleCull`, `EW2U4Shuriken`, `EW2U4Trail`. Physics:
`EW2Px28Drop`, `EW2U4LootDrop`, `EW2U4LootDropBody`, `EW2Px28Cct`, `EW2Px28CookedMeshes.g`, `EW2U4CctStepRecorder`,
`EW2U4CharacterMove`, `EW2U4ControllerPairHold`, `EW2U4TriggerStay`. Scripting runtime: `EW2U4Api`, `EW2U4Components`,
`EW2U4Delegate`, `EW2U4Destroy`, `EW2U4DontDestroy`, `EW2U4LevelLoaded`, `EW2U4Parent`, `EW2U4Sort`, `EW2U4WaitForSeconds`,
`EW2U4Display`, `EW2Layers`, `EW2Culture`. Audio: `EW2Audio`, `EW2AudioClip3D.g`, `EW2Mp3End`. Loading and timing:
`EW2U4BundleCache`, `EW2BundleInPlace`, `EW2LoadingMinTime`, `EW2FramePacing`, `EW2AsyncDns`, `EW2Tick` (inert).

### OffDevice files

`AJTDesktop`, `AJTDesktopDialog`, `AJTAndroidDialog`, `PropertiesKey` (Glu's Java helper); `SdkDesktop` (service wrappers);
`GWalletDesktop` (wallet); `EW2Touch`, `EW2Keys`, `EW2Pad`, `EW2DesktopWheel` (input); `EW2DeadHost`, `EW2ServerTimeStandIn`,
`EW2StoreLink` (dead services); `EW2BundleCompat` (bundle main asset); `EW2Shipped` (release answers in Editor Play).

## Editor scripts

| Path | Role |
|---|---|
| `Assets/Editor/EW2Build.cs` | Builds the Windows and Android players and the 11 bundles |
| `Assets/Editor/Bundles/` | `BundleLayout.cs` and `EW2BundleBuild.cs`: the bundle layout and bundle build |
| `Assets/Editor/EW2BundleInPlaceGradle.cs` | Android packaging step for bundles read in place ([CD-071](compatibility-register.md#cd-071)) |
| `Assets/Editor/Late/Resources/Late/` | 4,830 generated pointers that let Editor Play load assets without bundles |
| `Assets/Editor/EW2SaveGuard.cs`, `EW2SaveGuard.txt` | Refuses an interactive save of committed assets ([CD-072](compatibility-register.md#cd-072)) |
| `Assets/Editor/EW2MaterialGuard.cs` | Reloads materials Play changed ([CD-083](compatibility-register.md#cd-083)) |

## Data

| Path | Contents |
|---|---|
| `Assets/Scenes/bootstrap.unity` | The one scene outside the bundles; the game starts here |
| `Assets/Bundles/` | The contents of the 11 bundles, one folder each (`audio_sfx`, `databases`, `effects`, `font`, `model_enemy`, `model_map`, `model_others`, `prefabs`, `scenes_common`, `scenes_others`, `sprite_atlases`), plus `BundleLayout.asset`, `_Index` and `_StoreData` |
| `Assets/Mesh`, `Assets/AnimationClip`, `Assets/Material`, `Assets/Texture2D`, `Assets/Shader` | Exported assets outside the bundle folders, with the port's data repairs |
| `Assets/NavMesh/` | The original navmeshes converted to Unity 6's format |
| `Assets/Resources/EW2NavPolys/` | The original navmesh polygons the navigation port reads |
| `Assets/Resources/EW2Audio/EW2AudioMixer.mixer` | The mixer for Unity 4's 3D sound level ([CD-015](compatibility-register.md#cd-015)) |
| `Assets/StreamingAssets/` | The 9 shipped music tracks, byte for byte |
| `Assets/Splash/splash.png`, `Assets/Icon/` | The shipped splash and icons, and the 1024 px store artwork |

## Where to go next

- [Compatibility register](compatibility-register.md)
- [Data sources](data-sources.md)
- [Building from source](../release/building-from-source.md)
