// CD-017 (COMPAT_DEBT.md, UG6 censuses item 6, Reports/UG6/apply_fixes.md fix C), SOURCE_FAITHFUL: Unity 4.x TrailRenderer
// behaviour on Unity 6 (topic 27 L-SYS-11). Put it next to a TrailRenderer. That TrailRenderer stays the component the game
// toggles and configures (enabled, material, time); its own drawing is switched off and this component draws the Unity 4 mesh.
// EW2 user: PawSlide (the run-time paw trail of the dragon legs, PawSlide.cs Start), which also calls ApplyUnity4Defaults so the
// TrailRenderer it adds carries Unity 4's AddComponent defaults (tail key alpha 0).
//
// PROVENANCE (port, not a new derivation): copied 2026-11-04 from the KB reference shim (read-only)
//   <KB>/engines/unity/tools/reference_shims/SW2U4Trail.cs (sha256 fb51fcad7276dabd..., KB commit 67a1edc; Star Warfare 2 CD-009,
//   4.5.4f1 editor PDB + shipped 4.7.2 armv7 libunity; width <= 1 px, colour <= 1 LSB vs 4.5 players).
//   EW2 changes: (1) gradient position constant 262143 (Unity 4.2.1f4, see below; the KB file's default is 4.7.2's 262140);
//   (2) TrailRenderer.time written by the game after Awake is taken over (PawSlide.Enable sets time = _lifeTime on the
//   TrailRenderer; the KB shim read it once in Awake and zeroed it); the TrailRenderer keeps the value the game wrote, its own
//   emission is off instead (emitting = false, widthMultiplier 0); (3) ApplyUnity4Defaults; (4) name EW2U4Trail, no version guard;
//   (5) a TrailRenderer disabled in the frame it was added keeps updating its points (not drawn) until it is first enabled
//   (found by the EW2 probe: Unity 4.5.4f1 drew a segment from the frame-1 position at the first enable, frame 3; the frame-1 and
//   frame-2 points expired at frames 20 and 21 exactly as stamped points; a trail that has been enabled froze while disabled).
// v2 (2026-11-20, user "Yes, build it"; Reports/LSYS56/README.md "The dragon trail and CD-043"): the mesh is drawn by a hidden
//   MeshRenderer placed at the camera's camera-to-world pose (the same matrix Graphics.DrawMesh used), registered with CD-043 as the
//   TrailRenderer's proxy (EW2U4RenderOrder.SetProxy), so the trail sorts among the transparent renderers at the TrailRenderer's
//   own node with 4.2.1's key, instead of DrawMesh's sortingOrder 0 after all of them. Its bounds are 4.2.1's trail box (4.3.3
//   TrailRenderer.cpp / LineBuilder.cpp: the last drawn frame's points, current position included, widened by half the larger
//   width; between draws, UpdateRenderer encapsulates the new position's box), set in LateUpdate so every camera of a frame sorts
//   and culls with the same box, as 4.2.1 did.
// v2.1 (2026-12-11, L31 / K42): the box starts as 4.2.1's constructor box, the zero-size box at the world origin
//   (TrailRenderer::TrailRenderer sets m_AABB min = max = Vector3f::zero; UpdateRenderer only Encapsulates; only Render replaces it;
//   4.2.1f4 editor IDB, Reports/P27/trail_origin/README.md). So the origin stays in the box until the first draw: PawSlide's trail,
//   disabled from its creation frame, is culled and sorted in its first enabled frame with a box from the origin to the paw's path
//   (measured on 4.2.1, case D of TrailOriginProbe v1). Was v2's "Not emulated" item. Also: the box is replaced only by a draw that
//   happens (the box in the camera's frustum; v2 replaced it on every camera's pre-cull, on screen or not) and also for a trail
//   without a material (4.2.1 ran Render for it; v2 skipped the replacement).
// v2.2 (2026-12-11, what's-left L26 L2): a camera that does not draw the trail's layer also moves the proxy to the trail's layer, so
//   a layer change between two draws cannot leave the proxy drawable with another camera's mesh. Test: Reports/P27/render_writes/
//   l26_probe (real CD-017 + CD-043 in a Unity 6 player; proxy draws after the layer change 0, with this line planted out 13).
// v2.3 (2026-12-17, fresh-context shim audit): OnDestroy clears the CD-043 proxy entry by the TrailRenderer's instance id taken in
//   Awake, so a TrailRenderer destroyed before this component no longer leaves the entry (and CD-043's proxy pass) on for good.
//   Residual, not emulated (audit M4): the shadow camera (projectCamera, depth -1, replacement tag ShadowCaster) culls layer 0, so
//   this file builds the dragon paw trail's box for it too; 4.2.1 skipped Render for a renderer the replacement shader does not
//   match (Mobile-Particle-Add has no ShadowCaster tag; INFERRED, not probed), so the main camera there culls and sorts with the
//   previous frame's box, here with the box from the same frame's positions: one frame of box age, below the LP13-31 bar.
// Verification: Inventory/probes/ug6_trail (Unity 4.5.4f1 player vs Unity 6 player, 4 paths incl. PawSlide's create-disabled /
//   enable / disable / enable cycle, 24 frames): this file pixel-identical to Unity 4.5 in 24/24 frames (0 coverage mismatches,
//   0 channel difference in u, alpha, v); Unity 6's own TrailRenderer and this file without ApplyUnity4Defaults differ in 24/24.
//
// Unity 4 rules (4.5.4f1 editor PDB, the same in 4.0.1 (Monster Blade sub_18A7F4 / sub_18B4E0) and the shipped 4.7.2 armv7 libunity):
//   TrailRenderer::UpdateRenderer, once per frame after LateUpdate, only while the renderer is enabled and its GameObject active
//     (otherwise the trail is frozen, timestamps included):
//     1. drop the oldest point while  now > stamp(oldest) + m_Time  (whole points; the tail is never interpolated)
//     2. if the transform changed: add transform.position with stamp = now when the list is empty or
//        |position - newest|^2 > m_MinVertexDistance^2   (now = Time.time)
//     3. >= 2 points -> wasRendered = true; else if m_Autodestruct && wasRendered && playing -> destroy the GameObject
//   TrailRenderer::Render, once per camera: points newest first, point 0 replaced by the current transform.position; nothing
//     drawn below 2 points; Build3DLine in the camera's world-to-camera space, drawn with cameraToWorld as the world matrix, as a
//     2n-vertex triangle strip:
//       u_i = i / (n-1)                     (index, not distance; i = 0 at the head)
//       halfWidth_i = ((1-u) startWidth + u endWidth) * 0.5
//       d_i = p_i - p_(i+1) (camera space); the last point reuses d_(n-2)
//       dif = normalize2D(p.y d.z - p.z d.y,  p.z d.x - p.x d.z) * halfWidth   (zero when the 2D length is 0)
//       v(2i) = (p.x - dif.x, p.y - dif.y, p.z), uv (u, 1);  v(2i+1) = (p.x + dif.x, p.y + dif.y, p.z), uv (u, 0)
//       colour = GradientDeprecated<5>::GetFixed(trunc(u * K)): segment = pos >> 16, f = (pos >> 8) & 255,
//         c = a + floor((b - a) f / 256) per byte (packed 8-bit lerp), the 5 m_Colors at 0, 1/4, 1/2, 3/4, 1
//     There are no normals or tangents. Unity 4 had no texture mode: u is always the stretch-by-index value above.
//   K for Unity 4.2.1f4 (EW2's engine): the shipped libunity.so (Original_extract/obb/assets/libs/armeabi-v7a, md5 837ed78d...)
//     has exactly one such sequence, at file offset 0x1baa20: movw r0,#0xffc0; movt r0,#0x487f (= 262143.0f); vmov s8,r0;
//     vmul; vcvt.u32.f32; lsr #16; add #1; ubfx #8,#8; two word loads indexed by the segment (static, SUPPORTED: pattern-matched,
//     not decompiled). 262140.0f (4.7.2 armv7, 4.0.1) is absent from the file; 4.5.4 editor: 262143.
//   Unity 4 AddComponent<TrailRenderer> defaults (4.5.4f1 SerializedObject dump, Inventory/probes/ug6c_lines; SUPPORTED for
//     4.2.1): time 5, start/end width 1, minVertexDistance 0.1, autodestruct off, m_Colors[0..3] white alpha 1, m_Colors[4]
//     white alpha 0 (the tail fades out). Unity 6's AddComponent gradient is white alpha 1 -> 1.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[DefaultExecutionOrder(32000)]
[DisallowMultipleComponent]
public sealed class EW2U4Trail : MonoBehaviour
{
	const float GradientScale = 262143f;   // Unity 4.2.1f4 shipped libunity.so (header)

	TrailRenderer m_Trail;
	int m_TrailId;   // v2.3: for OnDestroy after the TrailRenderer is gone
	float m_Time, m_StartWidth, m_EndWidth, m_MinVertexDistance, m_SeenTime;
	bool m_Autodestruct, m_WasRendered, m_HasLast, m_EverEnabled;
	readonly uint[] m_Colors = new uint[5];
	Vector3 m_LastPosition;

	// ring buffer: m_Start = oldest, newest at (m_Start + m_Count - 1) % capacity
	Vector3[] m_Pos = new Vector3[64];
	float[] m_Stamp = new float[64];
	int m_Start, m_Count;

	// scratch (never reallocated per frame once grown)
	Vector3[] m_Cam = new Vector3[64];
	readonly List<Vector3> m_V = new List<Vector3>(128);
	readonly List<Color32> m_C = new List<Color32>(128);
	readonly List<Vector2> m_UV = new List<Vector2>(128);
	readonly List<int> m_I = new List<int>(384);
	readonly Dictionary<Camera, Mesh> m_Meshes = new Dictionary<Camera, Mesh>();
	// v2: the hidden renderer that draws the mesh (CD-043 proxy) and 4.2.1's trail box
	GameObject m_ProxyGO;
	MeshRenderer m_Proxy;
	MeshFilter m_ProxyFilter;
	Bounds m_Box;
	bool m_HasBox;
	static readonly List<EW2U4Trail> s_All = new List<EW2U4Trail>();
	static bool s_Hooked;

	public int PointCount { get { return m_Count; } }

	// Unity 4's AddComponent<TrailRenderer> values (header). Unity 6 differs only in the gradient (tail alpha 1 instead of 0);
	// the others are written too so a later Unity default change cannot move them.
	public static void ApplyUnity4Defaults(TrailRenderer tr)
	{
		if (tr == null) return;
		tr.time = 5f;
		tr.minVertexDistance = 0.1f;
		tr.autodestruct = false;
		tr.widthMultiplier = 1f;
		tr.widthCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
		var g = new Gradient();
		g.mode = GradientMode.Blend;
		g.SetKeys(
			new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 0.25f), new GradientColorKey(Color.white, 0.5f),
			        new GradientColorKey(Color.white, 0.75f), new GradientColorKey(Color.white, 1f) },
			new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.5f),
			        new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
		tr.colorGradient = g;
	}

	void Awake()
	{
		m_Trail = GetComponent<TrailRenderer>();
		if (m_Trail == null) { enabled = false; return; }
		m_TrailId = m_Trail.GetInstanceID();
		ReadSettings();
		// keep the TrailRenderer as the toggled component and parameter store, but let it draw nothing and never self-destruct
		m_Trail.emitting = false;
		m_Trail.Clear();
		m_Trail.widthMultiplier = 0f;
		m_Trail.autodestruct = false;
		m_Box = new Bounds(Vector3.zero, Vector3.zero); m_HasBox = true;   // v2.1: 4.2.1's constructor box (the world origin)
		EnsureProxy();   // v2: registered with CD-043 from the first frame
	}

	// Reads the Unity 4 values from the TrailRenderer.
	public void ReadSettings()
	{
		m_Time = m_SeenTime = m_Trail.time;
		m_MinVertexDistance = m_Trail.minVertexDistance;
		m_Autodestruct = m_Trail.autodestruct;
		Keyframe[] k = m_Trail.widthCurve.keys;
		float mul = m_Trail.widthMultiplier;
		m_StartWidth = k.Length > 0 ? k[0].value * mul : 0f;
		m_EndWidth = k.Length > 0 ? k[k.Length - 1].value * mul : 0f;
		Gradient g = m_Trail.colorGradient;
		GradientColorKey[] ck = g.colorKeys;
		GradientAlphaKey[] ak = g.alphaKeys;
		for (int i = 0; i < 5; i++)
		{
			Color c;
			if (ck.Length == 5 && ak.Length == 5) { c = ck[i].color; c.a = ak[i].alpha; }
			else c = g.Evaluate(i / 4f);
			m_Colors[i] = (uint)Mathf.RoundToInt(Mathf.Clamp01(c.r) * 255f) | ((uint)Mathf.RoundToInt(Mathf.Clamp01(c.g) * 255f) << 8)
				| ((uint)Mathf.RoundToInt(Mathf.Clamp01(c.b) * 255f) << 16) | ((uint)Mathf.RoundToInt(Mathf.Clamp01(c.a) * 255f) << 24);
		}
	}

	public float time { get { return m_Time; } set { m_Time = value; } }
	public float startWidth { get { return m_StartWidth; } set { m_StartWidth = value; } }
	public float endWidth { get { return m_EndWidth; } set { m_EndWidth = value; } }

	// Unity 4 TrailRenderer had no Clear(); provided for game code that needs it.
	public void Clear() { m_Start = 0; m_Count = 0; m_HasLast = false; }

	void OnEnable()
	{
		s_All.Add(this);
		if (!s_Hooked) { Camera.onPreCull += OnAnyPreCull; s_Hooked = true; }
	}

	void OnDisable() { s_All.Remove(this); if (m_Proxy != null) m_Proxy.enabled = false; }

	void OnDestroy()
	{
		if (m_TrailId != 0) EW2U4RenderOrder.ClearProxyId(m_TrailId);   // v2.3: by id, also when the TrailRenderer is already destroyed
		if (m_ProxyGO != null) Destroy(m_ProxyGO);
		foreach (KeyValuePair<Camera, Mesh> kv in m_Meshes) if (kv.Value != null) Destroy(kv.Value);
		m_Meshes.Clear();
	}

	int Idx(int i) { return (m_Start + i) % m_Pos.Length; }   // i = 0 oldest

	void Grow()
	{
		int n = m_Pos.Length * 2;
		Vector3[] p = new Vector3[n];
		float[] s = new float[n];
		for (int i = 0; i < m_Count; i++) { p[i] = m_Pos[Idx(i)]; s[i] = m_Stamp[Idx(i)]; }
		m_Pos = p; m_Stamp = s; m_Start = 0;
		m_Cam = new Vector3[n];
	}

	void LateUpdate()
	{
		if (m_Trail == null) return;
		// EW2: the game writes TrailRenderer.time (PawSlide.Enable); Unity 4 used the new value from the next update on
		float t = m_Trail.time;
		if (t != m_SeenTime) { m_Time = m_SeenTime = t; }
		// Unity 4: no update while the renderer is disabled (frozen) -- once it has been enabled. A TrailRenderer disabled in the
		// frame it was added (PawSlide.Start) kept adding and expiring points (not drawn) until it was first enabled (EW2 probe,
		// header; mechanism INFERRED: the disable came before the trail joined the update list).
		if (m_Trail.enabled) m_EverEnabled = true;
		else if (m_EverEnabled) return;
		float now = Time.time;
		while (m_Count > 0 && now > m_Stamp[m_Start] + m_Time)
		{
			m_Start = (m_Start + 1) % m_Pos.Length;
			m_Count--;
		}
		Vector3 pos = transform.position;
		bool changed = !m_HasLast || pos != m_LastPosition;
		if (changed)
		{
			bool add = m_Count == 0;
			if (!add)
			{
				Vector3 d = m_Pos[Idx(m_Count - 1)] - pos;
				add = d.x * d.x + d.y * d.y + d.z * d.z > m_MinVertexDistance * m_MinVertexDistance;
			}
			if (add)
			{
				if (m_Count == m_Pos.Length) Grow();
				int w = Idx(m_Count);
				m_Pos[w] = pos;
				m_Stamp[w] = now;
				m_Count++;
			}
		}
		// v2: 4.2.1 UpdateRenderer: when the transform changed, the new position's box (half the larger width) joins the box of the
		// last draw; the renderers sort and cull with it this frame
		if (changed)
		{
			float hw = Mathf.Max(m_StartWidth, m_EndWidth) * 0.5f;
			Bounds b = new Bounds(pos, new Vector3(2f * hw, 2f * hw, 2f * hw));
			if (m_HasBox) m_Box.Encapsulate(b); else { m_Box = b; m_HasBox = true; }
		}
		if (m_Proxy != null && m_HasBox) m_Proxy.bounds = m_Box;
		m_LastPosition = pos;
		m_HasLast = true;
		if (m_Count >= 2) m_WasRendered = true;
		else if (m_Autodestruct && m_WasRendered && Application.isPlaying) Destroy(gameObject);
	}

	static void OnAnyPreCull(Camera cam)
	{
		for (int i = 0; i < s_All.Count; i++) s_All[i].Draw(cam);
	}

	static uint Uxtb16(uint x) { return (x & 0xFFu) | (x & 0xFF0000u); }

	// GradientDeprecated<5>::GetFixed, packed two-lane 8-bit lerp (KB shim form, armv7 inline)
	Color32 GradientFixed(float u)
	{
		uint pos = (uint)(u * GradientScale);
		uint seg = pos >> 16;
		if (seg > 3) seg = 3;
		uint f = (pos >> 8) & 0xFFu;
		uint a = m_Colors[seg], b = m_Colors[seg + 1];
		uint r0 = Uxtb16(b >> 8);
		uint v75 = r0 - ((a & 0xFF00FF00u) >> 8);
		uint v77 = (a & 0xFF00FF00u) + v75 * f;
		uint ua = Uxtb16(a);
		uint v78 = (Uxtb16(b) - ua) * f;
		uint v61 = ua + (v78 >> 8);
		return new Color32((byte)v61, (byte)(v77 >> 8), (byte)(v61 >> 16), (byte)(v77 >> 24));
	}

	void EnsureProxy()
	{
		if (m_Proxy != null) return;
		m_ProxyGO = new GameObject("EW2U4TrailDraw " + name);
		m_ProxyGO.hideFlags = HideFlags.HideInHierarchy | HideFlags.DontSave;
		if (gameObject.scene.IsValid()) UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(m_ProxyGO, gameObject.scene);
		m_ProxyFilter = m_ProxyGO.AddComponent<MeshFilter>();
		m_Proxy = m_ProxyGO.AddComponent<MeshRenderer>();
		m_Proxy.lightProbeUsage = LightProbeUsage.Off;
		m_Proxy.reflectionProbeUsage = ReflectionProbeUsage.Off;
		m_Proxy.enabled = false;   // nothing to draw until the first Draw
		if (m_HasBox) m_Proxy.bounds = m_Box;
		EW2U4RenderOrder.SetProxy(m_Trail, m_Proxy);
	}

	void Draw(Camera cam)
	{
		if (m_Trail == null || !m_Trail.enabled || m_Count < 2 || !gameObject.activeInHierarchy)
		{
			if (m_Proxy != null && m_Proxy.enabled) m_Proxy.enabled = false;
			return;
		}
		if ((cam.cullingMask & (1 << gameObject.layer)) == 0)
		{
			// v2.2 (L26 L2): the proxy stays enabled for the cameras that draw it; it follows the trail's layer, so this camera cannot
			// draw it (a layer change between two draws would otherwise leave it on the old layer with another camera's mesh)
			if (m_ProxyGO != null && m_ProxyGO.layer != gameObject.layer) m_ProxyGO.layer = gameObject.layer;
			return;
		}
		int n = m_Count;
		// 4.2.1 Render: the box becomes this draw's points (current position first) widened by half the larger width. v2.1: only when
		// this camera draws the trail, i.e. the box it culls with is in its frustum (4.2.1 renders culled-visible renderers only; off
		// screen the box keeps growing); also without a material (4.2.1 still ran Render: TrailOriginProbe case C); and at once, as
		// 4.2.1's Render replaced m_AABB (BoundsChanged): this camera culls with the box from before its draw, later cameras of the
		// frame and the next UpdateRenderer start from the new one (v2 applied it in the next LateUpdate, one frame late)
		Bounds cullBox = m_Box;
		if (m_HasBox)
		{
			GeometryUtility.CalculateFrustumPlanes(cam, s_Planes);
			if (GeometryUtility.TestPlanesAABB(s_Planes, m_Box))
			{
				float hw2 = Mathf.Max(m_StartWidth, m_EndWidth) * 0.5f;
				Bounds nb = new Bounds(transform.position, Vector3.zero);
				for (int i = 0; i < n - 1; i++) nb.Encapsulate(m_Pos[Idx(i)]);
				nb.Expand(2f * hw2);
				m_Box = nb;
			}
		}
		Matrix4x4 w2c = cam.worldToCameraMatrix;
		// newest first; point 0 = current transform position
		m_Cam[0] = w2c.MultiplyPoint3x4(transform.position);
		for (int i = 1; i < n; i++) m_Cam[i] = w2c.MultiplyPoint3x4(m_Pos[Idx(n - 1 - i)]);
		m_V.Clear(); m_C.Clear(); m_UV.Clear(); m_I.Clear();
		Vector3 d = m_Cam[0] - m_Cam[1];
		float last = n - 1;
		for (int i = 0; i < n; i++)
		{
			Vector3 p = m_Cam[i];
			if (i + 1 < n) d = p - m_Cam[i + 1];
			float u = i / last;
			float hw = ((1f - u) * m_StartWidth + u * m_EndWidth) * 0.5f;
			float dx = p.y * d.z - p.z * d.y;
			float dy = p.z * d.x - p.x * d.z;
			float l = dx * dx + dy * dy;
			if (l != 0f) l = 1f / Mathf.Sqrt(l);
			dx *= l * hw; dy *= l * hw;
			Color32 c = GradientFixed(u);
			m_V.Add(new Vector3(p.x - dx, p.y - dy, p.z)); m_C.Add(c); m_UV.Add(new Vector2(u, 1f));
			m_V.Add(new Vector3(p.x + dx, p.y + dy, p.z)); m_C.Add(c); m_UV.Add(new Vector2(u, 0f));
		}
		for (int k = 0; k + 2 < 2 * n; k++)
		{
			// triangle strip: even k (k, k+1, k+2), odd k (k+1, k, k+2)
			if ((k & 1) == 0) { m_I.Add(k); m_I.Add(k + 1); m_I.Add(k + 2); }
			else { m_I.Add(k + 1); m_I.Add(k); m_I.Add(k + 2); }
		}
		Mesh mesh;
		if (!m_Meshes.TryGetValue(cam, out mesh) || mesh == null)
		{
			mesh = new Mesh();
			mesh.name = "EW2U4Trail";
			mesh.hideFlags = HideFlags.DontSave;
			mesh.MarkDynamic();
			m_Meshes[cam] = mesh;
		}
		mesh.Clear(true);
		mesh.SetVertices(m_V);
		mesh.SetColors(m_C);
		mesh.SetUVs(0, m_UV);
		mesh.SetTriangles(m_I, 0, true);
		Matrix4x4 c2w = cam.cameraToWorldMatrix;
		Material m0 = m_Trail.sharedMaterial;
		EnsureProxy();
		if (m0 == null) { m_Proxy.enabled = false; return; }
		// v2: the hidden renderer at the camera-to-world pose (camera space has z flipped: scale z negative), drawn by this camera
		Vector3 cx = c2w.GetColumn(0), cy = c2w.GetColumn(1), cz = c2w.GetColumn(2);
		Transform pt = m_ProxyGO.transform;
		pt.SetPositionAndRotation(c2w.GetColumn(3), Quaternion.LookRotation(-cz, cy));
		pt.localScale = new Vector3(cx.magnitude, cy.magnitude, -cz.magnitude);
		m_ProxyGO.layer = gameObject.layer;
		m_ProxyFilter.sharedMesh = mesh;
		if (m_Proxy.sharedMaterial != m0) m_Proxy.sharedMaterial = m0;
		m_Proxy.shadowCastingMode = m_Trail.shadowCastingMode;
		m_Proxy.receiveShadows = m_Trail.receiveShadows;
		if (m_HasBox) m_Proxy.bounds = cullBox;   // the box this camera culls with (from before its draw); a mesh change must not reset it
		if (!m_Proxy.enabled) m_Proxy.enabled = true;
	}
	static readonly Plane[] s_Planes = new Plane[6];
}
