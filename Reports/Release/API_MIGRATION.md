# CD-052: obsolete API migration for the public release (2026-11-18)

User request: "Make sure the Unity 6 Editor runs fine without errors/warnings so that other modders can easily use the released Unity
project too". User decision for the compiler warnings of the original game code: **"Migrate the APIs"**.

## Before
The release compile (run `rv5`, fresh Library) had 0 errors and 246 warnings, all in the original game code:
- 189 CS0618 (obsolete members);
- 18 CS0067, 15 CS0219, 14 CS0414, 6 CS0252, 1 each of CS0108, CS0109, CS0659 and CS1522.

## Rule: each obsolete call becomes what the obsolete member's own body does in Unity 6000.3.8f1
Evidence:
- **The IL of each Unity member:** `ildump/il_6000.3.8f1.txt`, made by `Inventory/tools/release_verify/EW2IlDump.cs`, an editor
  script run in the verify copy only. It resolves each call, field and string operand.
- **Glu's own sources** for the AInAppPurchase members.

| member (sites) | Unity 6 body (IL) | migrated to |
|---|---|---|
| `Object.FindObjectOfType(Type)` (69) | `FindObjectsOfType(t, false)[0]` or null | `FindFirstObjectByType(t)` = `FindObjectsByType(t, Exclude, InstanceID)[0]` or null |
| `Object.FindObjectsOfType(Type)` (8), `FindSceneObjectsOfType(Type)` (1) | `FindObjectsOfType(t, false)` (native; the [Obsolete] text says it sorts by InstanceID) | `FindObjectsByType(t, Exclude, InstanceID)` |
| `Object.DestroyObject(o)` (4) | `Destroy(o, 0f)` | `Destroy(o, 0f)` |
| `Application.LoadLevel(string / int)` (8) | `SceneManager.LoadScene(x, Single)` | the same, fully qualified (the game has its own `SceneManager`) |
| `Application.LoadLevelAsync` (3) / `LoadLevelAdditiveAsync` (1) | `SceneManager.LoadSceneAsync(x, Single / Additive)` | the same |
| `Application.loadedLevelName` (2) / `loadedLevel` (2) | `GetActiveScene().name` / `.buildIndex` | the same |
| `Caching.IsVersionCached(url, int)` (5) | `IsVersionCached(url, new Hash128(0, 0, 0, v))` | the same (`unchecked((uint)v)`, the IL passes the int bits) |
| `ParticleSystem.enableEmission` set (2), `duration` (1), `loop` (1) | `emission.enabled` / `main.duration` / `main.loop` | the same |
| `Renderer.castShadows = false` (1) | `shadowCastingMode = b ? On : Off` | `shadowCastingMode = Off` |
| `Application.RegisterLogCallback(cb)` (1) | removes the callback of the previous call from `logMessageReceived` (and `...Threaded`), stores cb, adds it (a REPLACE) | `EW2U4Api.RegisterLogCallback(cb)`: the same body; `logMessageReceived +=` alone would stack callbacks |
| `SystemInfo.supportsRenderTextures` (1) | `return true` | `EW2U4Api.SupportsRenderTextures` (true; a property, so the shipped `if` keeps its shape) |
| Glu `AInAppPurchase.IsSubscriptionSupported` (8), `IsBillingSupported` (1), `UserID` (1), `e.IsQueried` (2), `item.SKU` / `receipt.SKU` (2) | Glu source: `IsSupported(StoreCapability.X)`, `UserId`, `ResponseOrigin == OwnedItemsQuery`, `Sku` | the same |

**FindObject(s)OfType equivalence, measured** (`release_verify` EW2ReleaseVerify v1.6, Play mode, runs `rv7` / `rv8` / `rv9`):
- **What it compares:** every 5 s, for every UnityEngine.Object type of the game assemblies (466 types),
  `FindObjectsOfType(t, false)` against `FindObjectsByType(t, Exclude, InstanceID)`: the same elements, in the same order, with the
  same array runtime type. The type matters because the game casts the result: `(MonoBehaviour[])` and `as PhotonView[]`.
- **Result:** rv9 made 8,388 checks (2,950 non-empty) with 0 differences.
- **Positive control:** the unsorted `FindObjectsSortMode.None` differs from the old call 938 times in the same run, so the comparer
  sees order.
- **Coverage:** boot, emptyScene and the world map. Levels are covered by the campaign regression below.

## Members with NO replacement in Unity 6: kept, with a line-scoped `#pragma warning disable 0618`
These sites are wrapped in one disable / restore block per run of lines: 42 blocks, each comment naming the members.

| member (sites) | why not migrated |
|---|---|
| `WWW` (33) | only replaceable by UnityWebRequest code that re-implements WWW (a different API); Unity's own WWW is still functional in 6000.3.8f1 |
| `Social` (22), `IAchievement` (5) | deprecated in Unity 6 with no successor API |
| `Application.isLoadingLevel` (3) | native internal call, no public equivalent |
| `TouchScreenKeyboard.done` (1) | native `GetDone`; `status` is also native, so equality is not proven |
| `AudioClip.isReadyToPlay` (1) | native; `loadState` is not proven equal |

## Other warnings: `p6_warning_fixes.py` + `p6_warning_fixes.tsv` (68 rows, reviewed)
- **CS0219 (15):** unused locals initialised with a constant are deleted. The compiler reports only constant initialisers, so no
  side effect goes. Each is the only write in its method, checked per method.
- **CS0414 (14):**
  - 10 never-read private fields are deleted with their constant assignments (11 lines); no reads in any `#if` branch.
  - The 4 `CFlurry` fields are read only in the Android branch, so they are kept with a `#pragma warning disable 0414`.
- **CS0067 (18):** never-raised events get empty `add { } remove { }` accessors. The public surface stays: the PlayHaven requests
  are subscribed through an interface. Nothing ever raised them.
- **CS0252 (6):** comparisons become `(object)a == (object)b`. The shipped comparison IS a reference comparison; casting to
  UnityEngine.Object would change it for destroyed objects.
- **The rest:**
  - CS0108: `new` added to `PhotonView.didAwake`, which hides Unity 6's new `MonoBehaviour.didAwake` as before.
  - CS0109: `new` removed from an interface member.
  - CS0659: `GetHashCode` returns `base.GetHashCode()`, the inherited hash as before.
  - CS1522: an empty `switch` on a parameter is removed.

## Tools (each pinned, idempotent, with a suite)
- `p6_api_migrate.py` v1, suite 6 cases. Rules are matched in code only (not comments or strings); 189 pinned sites.
- `p6_warning_fixes.py` v1, suite 6 cases. A site list with anchors made unique. It refuses when a pair matches more often than
  listed: the first attempt caught 3 weak anchors that would have deleted used code. It also refuses a DEL after a brace-less `if`.
- `EW2U4Api.cs`: the two engine bodies.

## Result
The fresh release compile (run `rv9`) gave 0 errors and 0 warnings. Play mode (boot to the world map) gave 0 warnings; its errors are
the game's own offline messages (kept, user decision) and one Unity Editor internal exception (Search indexer).

## Regression
Campaign autoplayer: see `regression/` and the CD-052 row in `COMPAT_DEBT.md`.
