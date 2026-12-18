// CD-043 (COMPAT_DEBT.md, KB topic 27 L-SYS-56, user decision 2026-11-14 "Yes, check and port"), SOURCE_FAITHFUL: Unity 4.2.1's draw
// order for transparent renderers that tie on every other sort key.
// Evidence (Reports/LSYS56/README.md):
//   - census (EW2SortTies, run sortsens_camp): 78 overlapping exact-tie pairs in play, 31 of 71 tested change pixels when their
//     order is swapped (pause window BG / BGalfa, HUD hp / potion and rage / mana buttons, blood effects, boss / enemy bars ...);
//   - two-engine probe (Inventory/probes/sortorder, the same C# in both engines): Unity 4.2.1f4 draws such ties in the order of its
//     scene node list (15 / 15 steps: create, deactivate, reactivate, disable, destroy, instantiate), Unity 6000.3.8f1 in another
//     order (0 / 15 steps equal).
// 4.2.1 rule (Reports/LSYS56/ida_421_sort.md: the shipped OBB libunity.so decompiled in IDA, forward comparator 0x12DFB4; the
//   same last key as Chop Chop Caveman's 3.5.6 decompile): keys, in order: render queue; the distance key, ascending (farther
//   first): ORTHOGRAPHIC (TransparencySortMode Orthographic, or Default with an orthographic camera) = view z of the world bounds
//   centre, ((y m6 + x m2) + z m10) + m14 in float, non-fused; PERSPECTIVE = -(((y - cy)^2 + (x - cx)^2) + (z - cz)^2), c = the
//   camera Transform position; minus the sorting fudge (ParticleSystemRenderer only, 0 for every other renderer); first-pass
//   flag; lightmap index; static batch index, higher first (filled only when the build has hasAdvancedVersion; EW2 ships no
//   static batches, so 0 for all); material slot index, lower first; shader instance ID; material instance ID; pass; last
//   roIndex = the renderer's position in the frame's transparent render list, which is the Scene node array in culling order.
//   Node array: a renderer that enters (activation, enable, creation) is front-inserted into a pending list that the next
//   UpdateAllRenderers appends (so one flush appends newest first); a renderer that leaves is removed by moving the LAST node into
//   its slot.
// PROVENANCE (port, not a new derivation): copied 2026-11-14 from Chop Chop Caveman (read-only source)
//   iOS Projects/Chop Chop Caveman/Dev-U6/Assets/Scripts/Assembly-CSharp/CCC.Scaffolding/CCCRenderOrder35.cs (CCC CD-ORDER35,
//   user decision there 2026-11-10; measured against Unity 3.5.7: 551 / 565 exact-tie pairs). EW2 changes: class name, EW2 debug
//   guards (EW2_HARNESS / DEVELOPMENT_BUILD / editor), the EW2Cost counter, the -ew2NoOrder A/B switch, and the same-frame entry
//   order measured on Unity 6 for EW2 (see NewestFirst).
// Port rule: a copy of the 4.x node array is kept and updated once per rendered frame, before the first camera culls; before EACH
//   camera culls (v2 2026-11-17), every transparent renderer (renderQueue > 2500) in its culling mask gets Renderer.sortingOrder =
//   its rank under the 4.x keys for that camera. Unity 6 compares sortingOrder before distance,
//   so its own depth math and tie order no longer decide. Nothing else about the renderer changes; the game and the port set no
//   sortingOrder (grep 2026-11-14: 0 writes) and the shipped data has none.
// Approximations: entries within one frame are appended in creation order (newest first), not in their true activation order (a
//   script cannot see it; probe step 12: two renderers re-enabled in one frame); leaving renderers in one frame are removed from the
//   highest index down; lightmap index, first-pass flag, pass and sub-materials are not modelled (the first material ranks); shader /
//   material instance IDs are Unity 6's (their relative order can differ from 4.2.1's for depth-tied DIFFERENT materials).
// Scope: PER_FRAME (the node array once per frame; the ranks once per rendering camera). Active on every platform (an engine difference, not a device one).
// v3 (2026-11-18, stage-1 performance, user "Yes, stage 1"; Reports/LSYS56/perf_v3_20261118.md): the same output, cheaper. Each step
//   below is identical by construction to v2 (the reference copy EW2U4RenderOrderRef, generated from v2, is compared with it every
//   frame by the harness A/B EW2U4RenderOrderAB, -ew2OrderAB):
//   A  a camera whose key list equals its previous one field by field (depth as raw bits) reuses the previous sorted order;
//   B  otherwise the previous sorted order (matched by renderer instance ID, current keys) is insertion-sorted with the same Compare:
//      with no NaN depth Compare is a strict total order (node indices are unique), so the sorted order is unique and equals v2's
//      List.Sort; a NaN depth, or more than 4n + 64 element moves, falls back to v2's List.Sort on the node-order list;
//   C  the entering renderers are sorted by instance IDs read once (Array.Sort on unique int keys = v2's NewestFirst order);
//   D  the scan reads each scanned renderer's instance ID once and tests it directly (no second list);
//   E  each node's material (Mat cache, queue, shader) and layer are read ONCE per render epoch, in node order right after the flush
//      (v2's first camera read every node in node order too, so the Mat cache fills at the same moment); every camera then filters
//      in managed code and reads Renderer.bounds itself (bounds stay per camera: EW2U4Particles' onPreCull, after this one, can move
//      a particle system's bounds between two cameras). A render epoch ends at the start of PostLateUpdate (a PlayerLoop step), so a
//      camera rendered by hand in Update (harness snapshot tools) does not lend its snapshot to the frame's real cameras.
//   Nothing changes for the node array itself: the flush still samples the same state at the same moment.
// v4 (2026-11-20, user "Yes, build it"; Reports/LSYS56/README.md "The dragon trail and CD-043"): PROXIES. A renderer that draws
//   FOR another one (CD-017's hidden MeshRenderer drawing the Unity 4 trail mesh of a TrailRenderer) is registered with SetProxy:
//   the scan never adds it as a node (4.2.1 had no such node), the source keeps its own node (it is enabled and active exactly
//   when 4.2.1's TrailRenderer was in the scene), the source's depth key is taken from the proxy's bounds (CD-017 sets them to
//   4.2.1's trail box), and the rank written for the source is written to the proxy too. Before v4 the trail was drawn by
//   Graphics.DrawMesh at sortingOrder 0, after every ranked renderer (probe EW2MiscProbe v19 TP / TO_shim: a quad in front of the
//   trail was covered; 4.2.1 and the pre-CD-043 port drew the quad on top). Planted fault P_noProxy (-ew2OrderFault): the mapping
//   is ignored (the proxy is skipped by the scan but never ranked: drawn at its default order 0, the pre-v4 behaviour).
// v4.1 (2026-12-03, final audit S1 #3): a material's shader and queue are read live at every snapshot, as 4.2.1 builds its sort
//   data from the material at each camera render (ForwardShaderRenderLoop prepare, libunity 0x1363F0); the per-material cache
//   (_mats) is gone. It kept the shader of a material forever (MaterialManager.RegisterMaterial assigns shaders to material
//   instances at run time) and grew by one entry per material instance ever ranked. Identical to 4.2.1 by construction.
// v4.2 (2026-12-03, RC6 play test: "the zombies have the x-ray effects attached at all times even though they aren't occluded"):
//   a renderer ranked while transparent KEPT its last rank (-16000 + n) after its material went back to an opaque queue: Rank
//   skips queue <= 2500 and nothing reset it. Unity 6 compares sortingOrder before distance for opaque draws too, so a zombie
//   (spawned transparent, then the game's x-ray set at queue 2000: ActionController.BornAniOver) drew its body and equipment in
//   the stale ranks' order and before the whole level (order 0): an equipment piece drawn after its own body ran the x-ray pass
//   (ZTest Greater) against the body's depth and glowed cyan (EW2XRayWatch v1.2, run xrw_rd_a: every zombie renderer at
//   sortingOrder -15964 .. -15987, queue 2000). 4.2.1 has no sortingOrder; the game and the shipped data set none, so an opaque
//   renderer's true value is 0: Snapshot now writes 0 to a node that is opaque and was ranked (or entered the array with a
//   non-zero order). Planted fault P_noReset (-ew2OrderFault): the reset is skipped (the v4.1 behaviour).
// v4.4 (2026-12-11, what's-left L26 L1): the opaque reset also resets the rank of the source's registered proxy (CD-017), which
// drew at that rank; the P_noReset plant skips both. Test: Reports/P27/render_writes/l26_probe (real CD-043 + CD-017 in a Unity 6
//   player; proxy rank after an opaque switch 0, with the proxy line planted out -15999).
// v4.5 (2026-12-11, pass 36, gap 3b683102; Reports/LSYS56/resid_20261211): SCENE-LOAD ENTRIES. 4.x queues a loaded scene's objects
//   for AwakeFromLoad sorted by ascending instance ID (scene IDs preallocated as base + fileID x 2) and front-inserts each renderer
//   into the pending list, so the flush appends them in DESCENDING ID: the lowest file ID draws last. v4.4 appended them ascending
//   like run-time entries, the reverse (two-engine probe run_resid.sh, step "load scene U V W": 4.2.1 U V W bottom..top, v4.4
//   W V U, the scene renumbered to the 4.2.1 file IDs; the game's Unity 6 scenes keep the 4.x path IDs as file IDs, and Unity 6
//   gives loaded objects IDs ascending with them). Now the renderers of a scene loaded since the last flush (SceneManager.sceneLoaded)
//   are appended after the flush's other entries, in descending instance ID; only objects loaded from the scene file count (positive
//   IDs): objects the scene's scripts create in the load frame keep the run-time rule (first v4.5 run: the probe's run-time quads,
//   created in the play-mode load frame, were caught). Later activations of scene objects keep the run-time
//   rule (probe steps "deactivate / reactivate U V W": 4.2.1 W V U, unchanged). Approximation: a scene object that is inactive at
//   load and activated before the next flush that has fresh entries counts as a load entry (the load frame, or later frames when no
//   camera renders in between; corrected 2026-12-17, audit N7). Planted fault S_asc (-ew2OrderFault): the v4.4 order.
//   Still approximated, measured in the same probe (steps 1, 3, 13): a renderer switched off and on within one frame (4.x moves it
//   to the end; the scan sees it unchanged) and the call order of several entries in one frame (4.x: the first call ends on top;
//   here: instance ID order). Neither is visible to a once-per-frame scan.
// v4.3 (2026-12-10, final audit c-1): Snapshot reads the queue first and the shader / material ID (still live) only for nodes
//   with queue > TransparentAbove, the only ones Rank() reads them for; ranks unchanged.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.LowLevel;

public static class EW2U4RenderOrder
{
	private const int TransparentAbove = 2500;   // queues above Geometry / AlphaTest
	private const int OrderBase = -16000;        // sortingOrder is 16-bit; ranks start here

	internal static readonly List<Renderer> _nodes = new List<Renderer>();
	internal static readonly List<GameObject> _gos = new List<GameObject>();
	internal static readonly List<int> _order = new List<int>();
	private static readonly Dictionary<int, int> _index = new Dictionary<int, int>();
	internal static readonly List<int> _nodeIds = new List<int>();
	internal static readonly List<int> _batch = new List<int>();
	private static readonly List<Key> _keys = new List<Key>();
	private static int _lastFrame = -1;
	public static int RankedCount { get; private set; }

	// v4 proxies: source renderer instance id -> the renderer drawing for it; the proxies' own ids (never nodes)
	private static readonly Dictionary<int, Renderer> s_Proxy = new Dictionary<int, Renderer>();
	private static readonly HashSet<int> s_ProxyIds = new HashSet<int>();

	public static void SetProxy(Renderer source, Renderer proxy)
	{
		if (source == null || proxy == null) return;
		ClearProxy(source);
		s_Proxy[source.GetInstanceID()] = proxy;
		s_ProxyIds.Add(proxy.GetInstanceID());
	}

	public static void ClearProxy(Renderer source)
	{
		if (source == null) return;
		ClearProxyId(source.GetInstanceID());
	}

	// audit 2026-12-17: by the source's instance id, for a caller whose source may already be destroyed (CD-017 v2.3 OnDestroy)
	public static void ClearProxyId(int sid)
	{
		Renderer old;
		if (s_Proxy.TryGetValue(sid, out old)) { if (old != null) s_ProxyIds.Remove(old.GetInstanceID()); s_Proxy.Remove(sid); }
	}

	static bool UseProxies()
	{
		return s_Proxy.Count > 0;
	}

	internal struct Key { public Renderer r; public int queue; public float depth; public int batch, shader, material, node, id; }
	internal static readonly List<float> _fudge = new List<float>();   // ParticleSystemRenderer.sortingFudge per node (else 0)

	// E: per-node snapshot of the material keys and the layer, one per render epoch
	private static readonly List<bool> _snOk = new List<bool>();
	private static readonly List<int> _snQueue = new List<int>(), _snShader = new List<int>(), _snMid = new List<int>(), _snLayer = new List<int>();
	private static int _snapEpoch = -1;
	private static int s_Epoch;
	private struct EpochStep { }

	// A / B: per camera, the previous key list as built (node order) and its sorted order
	private sealed class CamCache { public readonly List<Key> input = new List<Key>(); public readonly List<Key> sorted = new List<Key>(); public int usedFrame; }
	private static readonly Dictionary<int, CamCache> _cams = new Dictionary<int, CamCache>();
	private static readonly List<Key> _work = new List<Key>();
	private static int[] _posByNode = new int[0];
	private static bool[] _used = new bool[0];

	// C: entering renderers sorted by instance ID
	private static int[] _freshIds = new int[64];
	private static Renderer[] _freshR = new Renderer[64];
	private static int _freshN;
	// v4.5: scenes loaded since the last flush (their renderers enter in descending instance ID), and the partition buffers
	private static readonly HashSet<int> s_Loaded = new HashSet<int>();
	private static int[] _ldIds = new int[64];
	private static Renderer[] _ldR = new Renderer[64];

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Install()
	{
		Camera.onPreCull += PreCull;
		UnityEngine.SceneManagement.SceneManager.sceneLoaded += OnSceneLoaded;   // v4.5
		InstallEpoch();
	}

	// E: the render epoch counter, the first step of PostLateUpdate (inserted into the current PlayerLoop, as EW2U4ParticleCull does)
	private static void InstallEpoch()
	{
		PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
		if (root.subSystemList == null) return;
		for (int i = 0; i < root.subSystemList.Length; i++)
		{
			if (root.subSystemList[i].type != typeof(UnityEngine.PlayerLoop.PostLateUpdate)) continue;
			List<PlayerLoopSystem> l = new List<PlayerLoopSystem>();
			l.Add(new PlayerLoopSystem { type = typeof(EpochStep), updateDelegate = NextEpoch });
			if (root.subSystemList[i].subSystemList != null)
				foreach (PlayerLoopSystem s in root.subSystemList[i].subSystemList) if (s.type != typeof(EpochStep)) l.Add(s);
			PlayerLoopSystem p = root.subSystemList[i];
			p.subSystemList = l.ToArray();
			root.subSystemList[i] = p;
		}
		PlayerLoop.SetPlayerLoop(root);
	}

	private static void NextEpoch() { s_Epoch++; }

	private static void OnSceneLoaded(UnityEngine.SceneManagement.Scene sc, UnityEngine.SceneManagement.LoadSceneMode mode) { s_Loaded.Add(sc.handle); }


	// v2 (2026-11-17): the node array is flushed once per rendered frame, before the first camera culls; then EVERY camera ranks its
	// own transparent renderers just before it culls (4.2.1 sorts each camera's visible list on its own, with that camera's distance
	// mode). v1 ranked a renderer once per frame, for the lowest-depth camera whose mask had its layer, so a camera that shared
	// renderers with a lower-depth camera drew them in that camera's order (phone 2026-11-17: the start loading screen's logo fell
	// behind its picture while emptyScene's perspective Main Camera, depth -1, mask everything, was loaded under UILoadingCamera).
	private static void PreCull(Camera cam)
	{
		bool first = Time.frameCount != _lastFrame;
		_lastFrame = Time.frameCount;
		if (first) Flush();
		if (first || _snapEpoch != s_Epoch) Snapshot();
		Rank(cam);
	}

	// Renderer::UpdateAllRenderers + Scene::AddRenderer / RemoveRenderer, as far as a script can see them.
	private static void Flush()
	{
		for (int i = _nodes.Count - 1; i >= 0; i--)
		{
			Renderer r = _nodes[i];
			if (r != null && r.enabled && _gos[i] != null && _gos[i].activeInHierarchy) continue;
			_index.Remove(_nodeIds[i]);
			int last = _nodes.Count - 1;
			if (i != last)   // the last node into the hole
			{
				_nodes[i] = _nodes[last]; _gos[i] = _gos[last]; _order[i] = _order[last]; _nodeIds[i] = _nodeIds[last]; _batch[i] = _batch[last]; _fudge[i] = _fudge[last];
				_index[_nodeIds[i]] = i;
			}
			_nodes.RemoveAt(last); _gos.RemoveAt(last); _order.RemoveAt(last); _nodeIds.RemoveAt(last); _batch.RemoveAt(last); _fudge.RemoveAt(last);
		}
		_freshN = 0;
		Scan();   // D: fills _freshIds / _freshR with the scanned renderers not in the array and enabled
		if (_freshN == 0) { s_Loaded.Clear(); return; }
		// C: newest first = ascending instance ID (Unity 6 gives newer run-time objects lower IDs); IDs are unique, so the order is v2's
		System.Array.Sort(_freshIds, _freshR, 0, _freshN);
		if (s_Loaded.Count > 0
			) LoadEntriesLast();
		s_Loaded.Clear();
		for (int k = 0; k < _freshN; k++)
		{
			Renderer r = _freshR[k];
			int id = _freshIds[k]; _index[id] = _nodes.Count;
			_nodes.Add(r); _gos.Add(r.gameObject); _order.Add(int.MinValue); _nodeIds.Add(id); _batch.Add(StaticBatchIndex(r));
			ParticleSystemRenderer psr = r as ParticleSystemRenderer;
			_fudge.Add(psr != null ? psr.sortingFudge : 0f);
			_freshR[k] = null;
		}
	}

	// v4.5: the entries of a just-loaded scene move behind the others, in descending instance ID (the fresh list is ascending)
	private static void LoadEntriesLast()
	{
		if (_ldIds.Length < _freshN) { _ldIds = new int[_freshIds.Length]; _ldR = new Renderer[_freshIds.Length]; }
		int keep = 0, m = 0;
		for (int i = 0; i < _freshN; i++)
		{
			if (_freshIds[i] > 0 && s_Loaded.Contains(_freshR[i].gameObject.scene.handle)) { _ldIds[m] = _freshIds[i]; _ldR[m] = _freshR[i]; m++; }
			else { _freshIds[keep] = _freshIds[i]; _freshR[keep] = _freshR[i]; keep++; }
		}
		for (int j = 0; j < m; j++) { _freshIds[keep + j] = _ldIds[m - 1 - j]; _freshR[keep + j] = _ldR[m - 1 - j]; _ldR[m - 1 - j] = null; }
	}

	private static readonly List<Renderer> _scanTmp = new List<Renderer>();
	private static readonly List<GameObject> _roots = new List<GameObject>();
	private static GameObject _anchor;   // in the DontDestroyOnLoad scene, which the scene list does not contain
	private static void Scan()
	{
		for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++) AddScene(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i));
		if (_anchor == null) { _anchor = new GameObject("EW2U4RenderOrderAnchor"); _anchor.hideFlags = HideFlags.HideInHierarchy; Object.DontDestroyOnLoad(_anchor); }
		AddScene(_anchor.scene);
	}
	private static void AddScene(UnityEngine.SceneManagement.Scene sc)
	{
		if (!sc.IsValid() || !sc.isLoaded) return;
		sc.GetRootGameObjects(_roots);
		for (int i = 0; i < _roots.Count; i++)
		{
			if (!_roots[i].activeSelf) continue;
			_roots[i].GetComponentsInChildren<Renderer>(false, _scanTmp);
			for (int k = 0; k < _scanTmp.Count; k++)
			{
				Renderer r = _scanTmp[k];
				int id = r.GetInstanceID();
				if (_index.ContainsKey(id)) continue;
				if (s_ProxyIds.Count > 0 && s_ProxyIds.Contains(id)) continue;   // v4: a proxy is never a node
				if (!r.enabled) continue;
				if (_freshN == _freshIds.Length) { System.Array.Resize(ref _freshIds, _freshN * 2); System.Array.Resize(ref _freshR, _freshN * 2); }
				_freshIds[_freshN] = id; _freshR[_freshN] = r; _freshN++;
			}
		}
		_scanTmp.Clear();
	}

	// MeshRenderer::GetStaticBatchIndex: the combined mesh's instance ID when part of a static batch, else 0.
	private static int StaticBatchIndex(Renderer r)
	{
		if (!r.isPartOfStaticBatch) return 0;
		MeshFilter mf = r.GetComponent<MeshFilter>();
		return mf != null && mf.sharedMesh != null ? mf.sharedMesh.GetInstanceID() : 0;
	}

	private struct MatInfo { public int queue, shader; }
	private static MatInfo Mat(Material mt)
	{
		MatInfo mi;
		// v4.1: both keys live (see the header); v3 cached the shader per material instance
		Shader sh = mt.shader;
		mi.shader = sh != null ? sh.GetInstanceID() : 0;
		// second review 2026-12-02 (S3): the queue is read live (the game writes queues at run time: ActionController.SetRenderQueue)
		mi.queue = mt.renderQueue;
		return mi;
	}

	// E: the material keys and the layer of every node, in node order (v2's first camera read them in this order)
	private static void Snapshot()
	{
		_snapEpoch = s_Epoch;
		int n = _nodes.Count;
		while (_snOk.Count < n) { _snOk.Add(false); _snQueue.Add(0); _snShader.Add(0); _snMid.Add(0); _snLayer.Add(0); }
		for (int i = 0; i < n; i++)
		{
			_snOk[i] = false;
			Renderer r = _nodes[i];
			if (r == null) continue;
			Material mt = r.sharedMaterial;
			if (mt == null) continue;
			// v4.3 (2026-12-10, final audit c-1): the queue first; the shader and the material ID are read (live, as v4.1) only for a
			// node Rank() can rank (queue > TransparentAbove), their only reader. Opaque nodes no longer pay for them every frame.
			int queue = mt.renderQueue;
			bool ranked = queue > TransparentAbove;
			MatInfo mi = ranked ? Mat(mt) : new MatInfo { queue = queue, shader = 0 };
			_snOk[i] = true; _snMid[i] = ranked ? mt.GetInstanceID() : 0; _snQueue[i] = mi.queue; _snShader[i] = mi.shader;
			_snLayer[i] = ranked ? _gos[i].layer : 0;
			// v4.2: an opaque node carries no rank (int.MinValue: entered since, its order not yet read)
			if (mi.queue <= TransparentAbove && _order[i] != 0)
			{
				{
					if (_order[i] != int.MinValue || r.sortingOrder != 0)
					{
						r.sortingOrder = 0;
					}
					// v4.4 (2026-12-11, L26 L1): a CD-017 proxy drew at its source's rank (:457); it loses it with its source (plant P_noReset)
					Renderer pxr;
					if (s_Proxy.TryGetValue(_nodeIds[i], out pxr) && pxr != null && pxr.sortingOrder != 0) pxr.sortingOrder = 0;
					_order[i] = 0;
				}
			}
		}
	}

	// RenderObjectSorter (transparent) for ONE camera, the keys a script can see; rank -> sortingOrder. Only this camera's
	// renderers are ranked; the ranks of a renderer that other cameras also see are rewritten before each of those cameras culls.
	private static List<Key> Rank(Camera cam)
	{
		int next = OrderBase;
		Matrix4x4 m = cam.worldToCameraMatrix;
		int mask = cam.cullingMask;
		// 4.2.1 RenderLoop camera setup (0x1377FC): TransparencySortMode Orthographic, or Default with an orthographic camera
		bool ortho = cam.transparencySortMode == TransparencySortMode.Orthographic
			|| (cam.transparencySortMode == TransparencySortMode.Default && cam.orthographic);
		Vector3 cp = cam.transform.position;
		_keys.Clear();
		bool nan = false;
		for (int i = 0; i < _nodes.Count; i++)
		{
			if (!_snOk[i]) continue;
			if (_snQueue[i] <= TransparentAbove) continue;
			if ((mask & (1 << _snLayer[i])) == 0) continue;
			Renderer r = _nodes[i];
			Vector3 p;
			{
				Renderer px;
				p = UseProxies() && s_Proxy.TryGetValue(_nodeIds[i], out px) && px != null ? px.bounds.center : r.bounds.center;   // v4
			}
			Key k;
			k.r = r; k.queue = _snQueue[i]; k.node = i; k.batch = _batch[i]; k.shader = _snShader[i]; k.material = _snMid[i]; k.id = _nodeIds[i];
			float d;
			if (ortho)
			{
				d = (float)((float)((float)((float)(p.y * m.m21) + (float)(p.x * m.m20)) + (float)(p.z * m.m22)) + m.m23);   // ((y m6 + x m2) + z m10) + m14
			}
			else
			{
				float dx = (float)(p.x - cp.x), dy = (float)(p.y - cp.y), dz = (float)(p.z - cp.z);
				d = -(float)((float)((float)(dy * dy) + (float)(dx * dx)) + (float)(dz * dz));
			}
			k.depth = (float)(d - _fudge[i]);
			if (float.IsNaN(k.depth)) nan = true;
			_keys.Add(k);
		}
		List<Key> sorted = Order(cam, nan);
		bool proxies = UseProxies();   // audit 2026-12-17: once per pass, not per item (nothing in the loop adds or removes proxies)
		for (int i = 0; i < sorted.Count && next < short.MaxValue; i++, next++)
		{
			int node = sorted[i].node;
			if (proxies)   // v4: the proxy draws at its source's rank
			{
				Renderer px;
				if (s_Proxy.TryGetValue(sorted[i].id, out px) && px != null && px.sortingOrder != next) px.sortingOrder = next;
			}
			if (_order[node] != next)
			{
				sorted[i].r.sortingOrder = next; _order[node] = next;
			}
		}
		RankedCount = next - OrderBase;
		return sorted;
	}

	// A, B: the sorted order of _keys, the same as v2's _keys.Sort(KeyOrder)
	private static List<Key> Order(Camera cam, bool nan)
	{
		int cid = cam.GetInstanceID();
		CamCache c;
		if (!_cams.TryGetValue(cid, out c))
		{
			if (_cams.Count > 32) Prune();
			c = new CamCache(); _cams[cid] = c;
		}
		c.usedFrame = Time.frameCount;
		int n = _keys.Count;
		// A: the same input as last time (field by field; depth as raw bits) -> the same output
		if (SameInput(c.input, _keys))
		{
			return c.sorted;
		}
		c.input.Clear(); c.input.AddRange(_keys);
		bool ok = false;
		if (!nan && c.sorted.Count > 0) ok = Insertion(c);
		if (!ok)
		{
			_keys.Sort(KeyOrder);   // v2's sort, on the node-order list
			c.sorted.Clear(); c.sorted.AddRange(_keys);
		}
		return c.sorted;
	}

	private static bool SameInput(List<Key> a, List<Key> b)
	{
		if (a.Count != b.Count) return false;
		for (int i = 0; i < a.Count; i++)
		{
			Key x = a[i], y = b[i];
			if (!ReferenceEquals(x.r, y.r) || x.node != y.node || x.queue != y.queue || x.batch != y.batch || x.shader != y.shader || x.material != y.material
				|| System.BitConverter.SingleToInt32Bits(x.depth) != System.BitConverter.SingleToInt32Bits(y.depth)) return false;
		}
		return true;
	}

	// B: the previous sorted order, each renderer with its CURRENT key (matched by instance ID), new keys appended in node order,
	// then insertion-sorted with Compare. Gives up (false) after 4n + 64 element moves.
	private static bool Insertion(CamCache c)
	{
		int n = _keys.Count;
		int nodes = _nodes.Count;
		if (_posByNode.Length < nodes) { _posByNode = new int[nodes * 2]; }
		if (_used.Length < n) _used = new bool[n * 2];
		for (int i = 0; i < nodes; i++) _posByNode[i] = -1;
		for (int i = 0; i < n; i++) { _posByNode[_keys[i].node] = i; _used[i] = false; }
		_work.Clear();
		for (int i = 0; i < c.sorted.Count; i++)
		{
			Key old = c.sorted[i];
			int node;
			if (!_index.TryGetValue(old.id, out node)) continue;   // left the array
			int p = node < nodes ? _posByNode[node] : -1;
			if (p < 0 || _used[p]) continue;                        // not ranked by this camera now
			_work.Add(_keys[p]); _used[p] = true;
		}
		for (int i = 0; i < n; i++) if (!_used[i]) _work.Add(_keys[i]);
		int limit = 4 * n + 64, moves = 0;
		for (int i = 1; i < _work.Count; i++)
		{
			Key k = _work[i];
			int j = i - 1;
			while (j >= 0 && Compare(_work[j], k) > 0)
			{
				_work[j + 1] = _work[j];
				j--;
				if (++moves > limit) return false;
			}
			_work[j + 1] = k;
		}
		c.sorted.Clear(); c.sorted.AddRange(_work);
		return true;
	}

	private static readonly List<int> _prune = new List<int>();
	private static void Prune()
	{
		_prune.Clear();
		foreach (KeyValuePair<int, CamCache> kv in _cams) if (Time.frameCount - kv.Value.usedFrame > 300) _prune.Add(kv.Key);
		foreach (int k in _prune) _cams.Remove(k);
	}

	private static readonly System.Comparison<Key> KeyOrder = Compare;

	private static int Compare(Key a, Key b)
	{
		if (a.queue != b.queue) return a.queue < b.queue ? -1 : 1;
		if (a.depth != b.depth) return a.depth < b.depth ? -1 : 1;              // lower (farther) first
		if (a.batch != b.batch) return a.batch > b.batch ? -1 : 1;              // static batch index: higher first
		if (a.shader != b.shader) return a.shader < b.shader ? -1 : 1;
		if (a.material != b.material) return a.material < b.material ? -1 : 1;
		return a.node.CompareTo(b.node);                                         // roIndex
	}

}
