# Troubleshooting

| Problem | What to do |
|---|---|
| Windows: the game closed right after loading, and started a new game the next time | The save in its folder was written on another platform, for example a save copied there from Unity's Editor Play. The original does the same: a save whose platform mark is not the running platform's starts a new game, and the game quits once. The player does not keep that save. |
| Every start stays on the loading bar (v4.3.1-port.1) | The game was closed during a level after Glu Coins were spent there; the original game has the same fault. Install v4.3.1-port.2: it starts and credits the coins. |
| Windows: Esc in the first tutorial fight shows an exit prompt | That is the original's exit prompt. After the tutorial, Esc in a fight pauses the game. |
| Windows: the game does not react to keys | Keys are not read while a game pad is enabled. |
| Online features (store purchases, offers, player-versus-player) do not work | Glu's servers are gone; the port answers their requests as the failure a phone sees today. |
| Android: the install is refused as an incompatible update | The installed copy was signed with another key. Uninstall it first; this deletes its save. |
| Editor: Play goes to the world map, not the first tutorial | Editor Play found its own earlier save. Close the editor and delete Editor Play's `Editor` save folder (see [building from source](../release/building-from-source.md)). |
| Editor: the Console shows `GWalletHelper is not initialized`, `Not initialized`, `User not signed in` or other service errors in Play mode | They come from the original game, which logs them offline as the original does in the Unity 4.2.1 editor. The full list is in [building from source](../release/building-from-source.md). |
| Editor: an `ArgumentOutOfRangeException` from `UnityEditor.Search` on the first open | That one comes from the Unity editor's search indexer, not from the game. |
| Editor: saving an asset is refused | A guard refuses interactive saves of the committed assets, because a Unity 6 save rewrites them. New files save as usual. To allow it for one editor session, use **Tools > EW2 > Allow Saving Committed Assets (this session)**. |
| Editor: a material changed during Play is back to its old value | When Play ends, the editor reloads every material that Play changed, as a phone discards such changes at exit. |
| Building: `build_result.txt` says `result=BundleBuildFailed` | The asset bundles did not build, so the player was not built. `bundle_build.txt` beside it names the failure. |

## Where to go next

- [Download and run](download-and-run.md)
- [Building from source](../release/building-from-source.md)
- [How it works: saves and settings](../how-it-works/13-saves-and-settings.md)
