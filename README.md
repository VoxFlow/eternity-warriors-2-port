# Eternity Warriors 2: Unity 6 port (Windows and Android)

> **Notice.** Eternity Warriors 2 was published by Glu. The game, its name and all of its content are the property of their
> rights holders. This repository is an unofficial, non-commercial preservation and research project and is not affiliated with
> or endorsed by the rights holders. It includes the original game's assets so that the project builds as it is; they remain the
> rights holders' property. See the [disclaimer](Docs/start/disclaimer.md). The documentation was produced with AI assistance and
> reviewed by the maintainer; treat it as a technical record that may contain errors.

This project rebuilds the Android release of Eternity Warriors 2 (version 4.3.1, Unity 4.2.1f4) as a Unity 6000.3.8f1 project
that builds a Windows 64-bit player (Mono) and an Android player (IL2CPP, 32-bit and 64-bit ARM). Glu's servers are gone. The
port answers every request to Glu's hosts locally, as the failure a phone sees today, without network traffic. The multiplayer
library (Photon) is left as the original shipped it: on a new profile it looks up Photon's region servers, but multiplayer
itself does not start, as in the original game without Google Play services.

The guiding rule throughout was fidelity to the shipped game, measured against one target: what the original developers saw in
their own Unity 4.2.1 editor. Where Unity 6 behaves differently from Unity 4.2.1 in a way the game relies on, the 4.2.1 behaviour
was measured in the Unity 4.2.1f4 editor and restored: as data where data can carry it, and as small, registered run-time shims
where it cannot. Every divergence from that target that the maintainer accepted is listed with its reason.

## Playing

Ready-made packages are on the **Releases** page of this repository, not behind the *Code* button (the source tree holds no
built player). See [download and run](Docs/start/download-and-run.md) and [controls](Docs/start/controls.md).

## Building from source

The repository is a complete Unity project. It opens in Unity 6000.3.8f1, runs in the editor with **Play** from the `bootstrap`
scene, and builds the Windows and Android players from a command line with `EW2Build.Run`. See
[building from source](Docs/release/building-from-source.md).

## Repository contents

| Here | What it is |
|---|---|
| `Assets/Scripts/Assembly-CSharp`, `Assets/Plugins/Assembly-CSharp-firstpass` | The game's two C# assemblies, decompiled, with the port's API updates and registered changes |
| `Assets/Plugins/Assembly-CSharp-firstpass/Glu/EngineCompat` | The shims that restore Unity 4.2.1 engine behaviour |
| `Assets/Plugins/Assembly-CSharp-firstpass/Glu/OffDevice` | The desktop stand-ins for the phone platform and Glu's Java plugins |
| `Assets/Plugins/LegacyNavigation` | Unity 4's navigation, ported |
| `Assets/Plugins/LegacyNetworking`, `Assets/Plugins/LegacyGUIElements` | Stand-ins for Unity 4 APIs that Unity 6 removed: the built-in networking (offline) and `GUIText` / `GUITexture` |
| `Assets/Plugins/Photon3Unity3D.dll`, `Assets/Plugins/LitJSON.dll` | The Photon multiplayer library, left as the original shipped it, and the LitJSON library |
| `Assets/Bundles` | The contents of the 11 shipped asset bundles, one folder per bundle, the store data bundle, and the bundle layout the build uses |
| `Assets/Scenes` | `bootstrap`, the only scene built into the player; the game's other scenes ship in the scene bundles |
| `Assets/AnimationClip`, `Assets/Mesh`, `Assets/Material`, `Assets/Shader`, `Assets/Texture2D`, `Assets/NavMesh`, ... | The original assets, exported from the shipped package and converted where Unity 6 would read them differently |
| `Assets/Resources`, `Assets/StreamingAssets` | Assets the game loads by name, and its 9 streamed music tracks |
| `Assets/Editor` | The player and bundle build (`EW2Build`), and editor guards that keep Play mode and editor saves from changing committed assets |
| `Assets/Editor/Late` | Generated pointers that let the game's own non-bundle loading path run in Editor Play |
| `Assets/Icon`, `Assets/Splash` | The launcher icons and the Glu splash image |
| `ProjectSettings`, `Packages` | The Unity project settings, with the shipped values the port restored, and the package list |
| `Signing` | The public Android signing key and its notes |
| `Docs` | This documentation. `Docs/COMPAT_DEBT.md` is the project's working register, kept for the code comments that cite it; the paths it names (`EW-2-Dev/...`, `Inventory/...`, `Reports/...`) are in the private development project, not here. The readable version is the [compatibility register](Docs/technical/compatibility-register.md) |

Deliberately not here: the original package, the port's autoplayer and test tools, measurement probes, comparison tools, the
Unity 4.2.1 reference project, the tools that converted the frozen data once, and the project's working records. Glu's Java
plugins and native libraries were never part of the project. The documentation was written from the records; see the
[probe catalogue](Docs/technical/probe-catalogue.md) and the [code map](Docs/technical/code-map.md).

## Documentation

| Section | Contents |
|---|---|
| [Start here](Docs/start/what-is-this.md) | What the project is, download and run, controls, disclaimer, credits, glossary, troubleshooting |
| [How it works](Docs/how-it-works/01-overview.md) | The pipeline, the 4.2.1 reference editor as oracle, and each subsystem: assets and bundles, shaders, rendering and lighting, particles, animation, physics and triggers, navigation, combat and input, user interface, audio, saves, timing, Android, PC, online services |
| [Fidelity](Docs/fidelity/shipped-behaviour-kept.md) | Original behaviour that was checked and kept, and every accepted divergence |
| [History](Docs/history/project-phases.md) | Project phases and claims that were later corrected |
| [Quality](Docs/quality/testing-and-validation.md) | How the port was tested, the failure ledger, lessons learned, working with AI agents |
| [Release](Docs/release/building-from-source.md) | Build instructions, validation, release notes |
| [Technical](Docs/technical/code-map.md) | Code map, compatibility register, engine differences, probe catalogue, data sources, open questions |
| [Reusable notes](Docs/knowledge/porting-unity4-to-unity6.md) | Techniques that apply to other Unity 4 era ports |

## Scope

- **Platforms:** Windows, 64-bit (Mono), in a borderless full-screen window; Android (IL2CPP, armeabi-v7a and arm64-v8a, OpenGL
  ES 3).
- **Content:** the game of the 4.3.1 Android release, played offline.
- **Not included:** anything that needed Glu's servers or Glu's Java plugins (wallet, in-app purchases, offers, ads, content and
  version checks). Those requests fail locally, as on a phone today; see [online services](Docs/how-it-works/17-online-services.md)
  and [where the port differs](Docs/fidelity/divergences.md).
- **Multiplayer:** the Photon library is unchanged. Whether the original game's account on Photon's servers still answers has not
  been checked.

## Where to go next

- [What this project is](Docs/start/what-is-this.md)
- [Download and run](Docs/start/download-and-run.md)
- [Building from source](Docs/release/building-from-source.md)
