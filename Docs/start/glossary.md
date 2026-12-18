# Glossary

| Term | Meaning |
|---|---|
| **Target** | What the original developers saw in their Unity 4.2.1 editor. Phone-only effects are out of scope. |
| **Oracle** | Something outside the port that shows what the original did: the shipped files, or the original game running in the Unity 4.2.1f4 editor. |
| **Reference project** | The exported game opened in the Unity 4.2.1f4 editor, playing the shipped bundles; used as the oracle. |
| **Two-engine probe** | One small test, run from the same source in the 4.2.1f4 editor and in Unity 6, to measure a difference between the engines. |
| **Shim** | A small piece of port code that restores a Unity 4.2.1 engine rule that Unity 6 changed. |
| **Adapter** | A small piece of port code that stands in for a platform service the port does not have (Glu's Java plugins, a phone's touch input on Windows). |
| **Divergence** | A known, recorded difference from the target that the maintainer accepted, with its reason. |
| **Candidate** | A difference seen once and not yet confirmed by a second, independent observation. |
| **Release candidate** | A complete set of release players (Windows and Android) built and checked before publication. |
| **Bundle** | One of the 11 asset bundles from which the game loads most of its content. |
| **Editor Play** | Pressing **Play** in the Unity editor. The game then runs its own non-bundle loading path, as in its developers' project. |
| **Frozen data** | Data converted from the original once, by tools that are not in this repository. A Unity re-bake would replace it with Unity 6's own. |
| **`EW2_DESKTOP_SDK`** | The scripting define the Android build sets so that the Android player uses the same desktop stand-ins as Windows. |
| **IL2CPP, Mono** | The two ways Unity runs C# code: compiled ahead of time (Android) or with a just-in-time runtime (Windows). |
| **EZ GUI** | The user-interface library the game is built with. |
| **Phone A, phone B, tablet C** | The Android test devices, named by label only. Phone A also ran the shipped original; phone B ran the port's release smokes. |
| **Photon** | The multiplayer service and library the game uses for player-versus-player play. |
| **GWallet** | Glu's wallet service, with a ledger file on the device; the port answers it with a desktop stand-in. |
| **Autoplayer** | The port's test driver that plays the game by itself. It is not in this repository. |
| **CD-nnn** | The id of an entry in the [compatibility register](../technical/compatibility-register.md). |

## Where to go next

- [What this project is](what-is-this.md)
- [Compatibility register](../technical/compatibility-register.md)
