# Data sources

> Where the data in this repository came from, and what else the port was checked against. Much of the data was converted once,
> by tools that are not in this repository; `Docs/FROZEN_DATA.md` lists each conversion and the tool that made it.

## What the repository is built from

| Source | Used for | In this repository |
|---|---|---|
| The original Android release 4.3.1 (APK and its OBB expansion file; package `com.glu.ewarriors2`, version code 435), built with Unity 4.2.1f4 | everything: code, assets, settings, the 11 asset bundles, the 9 music tracks, the splash and the icons | no; only the exported assets |
| An AssetRipper 1.3.9 export of that package, by bundle | the project's assets, kept as the base | the exported and repaired assets |
| A second export with another ripper (ULegacy-Ripper 0.0.6) | an independent lineage to check the first | no |
| The shipped assemblies (Mono with IL) | the game's C# code | the recompiled code |
| The shipped Java classes and native wallet library, read | the behaviour the platform adapters copy | no |
| The shipped music files | played as shipped | `Assets/StreamingAssets`, byte for byte |
| The shipped splash and icons | start-up splash and the default icon | `Assets/Splash/splash.png` and the five `Assets/Icon/app_icon_*dpi.png` files, byte for byte |
| The official 1024 px App Store artwork of the game | the Windows icon sizes and the Android launcher icon | `Assets/Icon/app_icon_pc_1024.png` |

## What the port was checked against

| Source | Used for | In this repository |
|---|---|---|
| The Unity 4.2.1f4 editor running the export with the shipped bundles (the reference project) | the fidelity target and oracle: the original game in its developers' engine | no |
| Unity 4.2.1 engine binaries (the shipped Android engine library; the Windows editor and player with symbols) | engine rules no probe reaches, read in a disassembler; some of the editor's own functions run in an emulator | no |
| The real PhysX 2.8.3 libraries (from a Unity 4.3.3 source tree) | drop and character-controller rules | no |
| A Unity 4.5.4f1 editor and players | the stand-in oracle before the 4.2.1 editor was installed; later replaced by 4.2.1 measurements | no |
| Unity 6000.3.8f1 binaries with symbols | the Unity 6 side of the presentation and engine-work settings | no |
| An independent MP3 decoder | the check of the imported sound effects | no |
| Sibling ports of games of the same era (Star Warfare 2, Chop Chop Caveman, Dragon Slayer and others) | shared shims and tools: per-object lights, trails, transparent order, bundles read in place | ported files, with their origin in the file headers |
| Android devices: phone A, phone B, tablet C | device evidence for the Android build, and the shipped original run on phone A; never the fidelity target | no |

## Where to go next

- [Probe catalogue](probe-catalogue.md)
- [Code map](code-map.md)
