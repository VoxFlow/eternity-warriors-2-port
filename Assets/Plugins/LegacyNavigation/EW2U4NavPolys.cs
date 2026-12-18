// CD-006 v5.3 (2026-11-10): the shipped Unity 4.2.1f4 navmesh POLYGONS at runtime, and the Detour queries 4.2.1's crowd runs on
// them, ported from the binary (OBB libunity.so, IDA) where they differ from the 4.3.3 source:
//  - closestPointOnPoly (sub_4062CC): inside the polygon (2D) the point itself, else the 2D-nearest point on the polygon's
//    edges (dtDistancePtPolyEdgesSqr + lerp along that edge); then the height from the detail mesh (getPolyHeight). 4.3.3 and
//    Unity 6 instead take the 3D-nearest point on the detail triangles, which on a slope lands elsewhere (off6: 9 cm).
//  - findNearestPoly (sub_406940 / sub_4064A4): the passable polygon whose closest point is nearest in 3D, strictly smaller wins.
//  - dtLocalBoundary::update (sub_40ABDC): findLocalNeighbourhood from the agent's polygon (breadth first over links in edge
//    order, portal within range, no 2D overlap with a non-connected polygon already taken, at most 16), getPolyWallSegments
//    (edges without a passable neighbour, from vertex j to vertex i), each within range kept by addSegment (sub_409DC4: sorted
//    by distance, the nearest 8).
// Data: Resources/EW2NavPolys/<asset>.bytes + index.txt (scene -> asset), written by Inventory/tools/p3n_navpolys_export.py
// from the legacy NavMesh assets (PROVEN equal to the shipped data, Reports/P3n/navmesh_census.tsv). Every EW2 navmesh is
// one tile without off-mesh links, so links are the internal neighbours only and tile-border edges are walls.
using System.Collections.Generic;
using UnityEngine;
#if UNITY_5_3_OR_NEWER
using UnityEngine.SceneManagement;
#endif

public static partial class EW2U4NavPolys
{
	const int MaxVerts = 6;

	sealed class Mesh
	{
		public Vector3[] v, dv;
		public int np;
		public byte[] nv, area;
		public uint[] flags;
		public ushort[] pv, nei, dt;
		public uint[] dvb, dtb;
		public ushort[] dvc, dtc;
		public Vector3[] bmin, bmax;
		// format 2: the tile's BV tree (null for a format 1 file)
		public Vector3 tbmin, tbmax;
		public float bvq;
		// format 3: the tile header's walkable values (0 for older files)
		public float walkableHeight, walkableRadius, walkableClimb;
		public ushort[] bv;   // per node bmin[3], bmax[3]
		public int[] bvi;     // per node: >= 0 a leaf (the polygon), < 0 the escape offset
	}

	static Mesh s_Mesh;
	static bool s_Tried, s_Hooked;
	static Dictionary<string, string> s_Index;
	public static string LoadedName; // probe / log: the asset in use
	// format 3: the loaded mesh's walkableRadius (NavMeshManager::Initialize: the crowd's query range = 10 x it); -1 without a mesh
	public static float LoadedWalkableRadius { get { Mesh m = Ensure(); return m == null ? -1f : m.walkableRadius; } }

	public static bool Available { get { return Ensure() != null; } }

	// CD-006 phase 5c (review AUDIT_5C_20261125 K1/K2): the 4.2.1 port's host pins the mesh of its crowd's scene (4.2.1: each
	// scene's NavMeshSettings initialises the NavMesh manager with its own navmesh), so the crowd and every query use one mesh; a
	// pinned mesh survives the scene events until the host pins another. Off (no pin): the mesh of the first loaded scene, as v5.
	static string s_PinnedScene;

	static void LoadIndex()
	{
		if (s_Index != null) return;
		s_Index = new Dictionary<string, string>();
		TextAsset idx = Resources.Load<TextAsset>("EW2NavPolys/index");
		if (idx != null)
			foreach (string line in idx.text.Split('\n'))
			{
				string[] t = line.Trim().Split('\t');
				if (t.Length == 2) s_Index[t[0]] = t[1];
			}
	}

	// v3 host (re-audit H1): does the scene own a navmesh (an index entry)? No parsing
	public static bool HasNavMesh(string sceneName) { LoadIndex(); return s_Index.ContainsKey(sceneName); }

	public static bool PinForScene(string sceneName)
	{
		LoadIndex();
		s_PinnedScene = sceneName;
		s_Tried = true;
		s_Mesh = null;
		LoadedName = null;
		string name;
		if (!s_Index.TryGetValue(sceneName, out name)) return false;
		TextAsset b = Resources.Load<TextAsset>("EW2NavPolys/" + name);
		// re-audit L5: a scene in the index whose polygon file is missing or refused is an error, not "no navmesh"
		if (b == null) return false;
		s_Mesh = Parse(b.bytes);
		LoadedName = s_Mesh != null ? name : null;
		return s_Mesh != null;
	}

	static Mesh Ensure()
	{
		if (s_Mesh != null || s_Tried) return s_Mesh;
#if UNITY_5_3_OR_NEWER
		if (!s_Hooked)
		{
			s_Hooked = true;
			SceneManager.sceneLoaded += (sc, mode) => Reset();
			SceneManager.sceneUnloaded += sc => Reset();
		}
		s_Tried = true;
		LoadIndex();
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			string name;
			if (!s_Index.TryGetValue(SceneManager.GetSceneAt(i).name, out name)) continue;
			TextAsset b = Resources.Load<TextAsset>("EW2NavPolys/" + name);
			if (b == null) continue;
			s_Mesh = Parse(b.bytes);
			LoadedName = name;
			break;
		}
#endif
		return s_Mesh;
	}

	static void Reset()
	{
		if (s_PinnedScene != null) return;   // the host's mesh: changed only by its next PinForScene
		s_Mesh = null;
		s_Tried = false;
		LoadedName = null;
	}

	static Mesh Parse(byte[] b)
	{
		int o = 4;
		System.Func<uint> U32 = () => { uint x = System.BitConverter.ToUInt32(b, o); o += 4; return x; };
		System.Func<ushort> U16 = () => { ushort x = System.BitConverter.ToUInt16(b, o); o += 2; return x; };
		System.Func<float> F = () => { float x = System.BitConverter.ToSingle(b, o); o += 4; return x; };
		if (b.Length < 24 || b[0] != 'E' || b[1] != 'W' || b[2] != 'N' || b[3] != 'P') return null;
		uint version = U32();
		if (version < 1 || version > 3) return null;
		Mesh m = new Mesh();
		int nvert = (int)U32(), np = (int)U32(), ndv = (int)U32(), ndt = (int)U32();
		m.np = np;
		m.v = new Vector3[nvert];
		for (int i = 0; i < nvert; i++) m.v[i] = new Vector3(F(), F(), F());
		m.nv = new byte[np]; m.area = new byte[np]; m.flags = new uint[np];
		m.pv = new ushort[np * MaxVerts]; m.nei = new ushort[np * MaxVerts];
		for (int i = 0; i < np; i++)
		{
			m.nv[i] = b[o]; m.area[i] = b[o + 1]; o += 4;
			m.flags[i] = U32();
			for (int k = 0; k < MaxVerts; k++) m.pv[i * MaxVerts + k] = U16();
			for (int k = 0; k < MaxVerts; k++) m.nei[i * MaxVerts + k] = U16();
		}
		m.dvb = new uint[np]; m.dtb = new uint[np]; m.dvc = new ushort[np]; m.dtc = new ushort[np];
		for (int i = 0; i < np; i++) { m.dvb[i] = U32(); m.dtb[i] = U32(); m.dvc[i] = U16(); m.dtc[i] = U16(); }
		m.dv = new Vector3[ndv];
		for (int i = 0; i < ndv; i++) m.dv[i] = new Vector3(F(), F(), F());
		m.dt = new ushort[ndt * 4];
		for (int i = 0; i < ndt * 4; i++) m.dt[i] = U16();
		m.bmin = new Vector3[np]; m.bmax = new Vector3[np];
		for (int i = 0; i < np; i++)
		{
			Vector3 lo = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue), hi = -lo;
			for (int k = 0; k < m.nv[i]; k++) { lo = Vector3.Min(lo, m.v[m.pv[i * MaxVerts + k]]); hi = Vector3.Max(hi, m.v[m.pv[i * MaxVerts + k]]); }
			for (int k = 0; k < m.dvc[i]; k++) { lo = Vector3.Min(lo, m.dv[m.dvb[i] + k]); hi = Vector3.Max(hi, m.dv[m.dvb[i] + k]); }
			m.bmin[i] = lo; m.bmax[i] = hi;
		}
		// format 2 (p3n_navpolys_export v3, 2026-11-24): the tile header's bounds and quantisation and its BV tree
		if (version >= 2)
		{
			m.tbmin = new Vector3(F(), F(), F());
			m.tbmax = new Vector3(F(), F(), F());
			m.bvq = F();
			int nbv = (int)U32();
			m.bv = new ushort[nbv * 6];
			m.bvi = new int[nbv];
			for (int i = 0; i < nbv; i++)
			{
				for (int k = 0; k < 6; k++) m.bv[i * 6 + k] = U16();
				m.bvi[i] = (int)U32();
			}
		}
		// format 3 (p3n_navpolys_export v4, 2026-11-25): the tile header's walkable values (the crowd's query range: 10 x radius)
		if (version >= 3) { m.walkableHeight = F(); m.walkableRadius = F(); m.walkableClimb = F(); }
		return m;
	}

	static Vector3 PV(Mesh m, int p, int k) { return m.v[m.pv[p * MaxVerts + k]]; }

	static bool Pass(Mesh m, int p, int areaMask)
	{
		return (m.area[p] >> 6) != 1 && (m.flags[p] & (uint)areaMask) != 0; // offmesh-type polys never (none in EW2)
	}

	// ----------------------------------------------------------------------------------------------- Detour common (2D x/z)
	// v6 (2026-11-18, CD-006 corridor port phase 3): the editor's precision written out (Inventory/probes/nav_emu/editor_model.py,
	// equal to the 4.2.1 editor's own code on 53,288 points): every expression in double, rounded to float at each assignment and
	// return (explicit (float): conv.r4 always narrows), comparisons in double against widened float constants. Unity's Mono gave
	// these bits already (wide intermediates). IL2CPP: the same arithmetic is written out, but no nav case has run on ARM;
	// the only ARM evidence is CD-056's static FMA scan of APK rot_android2 and its rotation-math run (final audit S2 #3).
	static float DistPtSegSqr2D(Vector3 pt, Vector3 s1, Vector3 s2, out float t)
	{
		float dsx = (float)((double)s2.x - s1.x), dsz = (float)((double)s2.z - s1.z);
		float dpx = (float)((double)pt.x - s1.x), dpz = (float)((double)pt.z - s1.z);
		float den = (float)((double)dsx * dsx + (double)dsz * dsz);
		if ((double)den == 0.0) { t = 0f; return (float)((double)dpx * dpx + (double)dpz * dpz); }
		float tt = (float)(((double)dsx * dpx + (double)dsz * dpz) / den);
		tt = tt < 0f ? 0f : (tt > 1f ? 1f : tt);
		float x = (float)((double)tt * dsx - dpx), z = (float)((double)tt * dsz - dpz);
		t = tt;
		return (float)((double)x * x + (double)z * z);
	}

	static bool ClosestHeightPointTriangle(Vector3 p, Vector3 a, Vector3 b, Vector3 c, out float h)
	{
		float v0x = (float)((double)c.x - a.x), v0y = (float)((double)c.y - a.y), v0z = (float)((double)c.z - a.z);
		float v1x = (float)((double)b.x - a.x), v1y = (float)((double)b.y - a.y), v1z = (float)((double)b.z - a.z);
		float v2x = (float)((double)p.x - a.x), v2z = (float)((double)p.z - a.z);
		float dot00 = (float)((double)v0x * v0x + (double)v0z * v0z), dot01 = (float)((double)v0x * v1x + (double)v0z * v1z);
		float dot02 = (float)((double)v0x * v2x + (double)v0z * v2z), dot11 = (float)((double)v1x * v1x + (double)v1z * v1z);
		float dot12 = (float)((double)v1x * v2x + (double)v1z * v2z);
		float inv = (float)(1.0 / ((double)dot00 * dot11 - (double)dot01 * dot01));
		float u = (float)(((double)dot11 * dot02 - (double)dot01 * dot12) * inv);
		float w = (float)(((double)dot00 * dot12 - (double)dot01 * dot02) * inv);
		const double EPS = (double)1e-4f;
		if ((double)u >= -EPS && (double)w >= -EPS && (double)u + w <= 1.0 + EPS)
		{
			h = (float)((double)a.y + (double)v0y * u + (double)v1y * w);
			return true;
		}
		h = 0f;
		return false;
	}

	static bool GetPolyHeight(Mesh m, int p, Vector3 pos, out float h)
	{
		for (int j = 0; j < m.dtc[p]; j++)
		{
			int ti = (int)(m.dtb[p] + j) * 4;
			Vector3 a = DVert(m, p, m.dt[ti]), b = DVert(m, p, m.dt[ti + 1]), c = DVert(m, p, m.dt[ti + 2]);
			if (ClosestHeightPointTriangle(pos, a, b, c, out h)) return true;
		}
		h = 0f;
		return false;
	}

	static Vector3 DVert(Mesh m, int p, int k) { return k < m.nv[p] ? PV(m, p, k) : m.dv[m.dvb[p] + (k - m.nv[p])]; }

	static readonly float[] s_Ed = new float[MaxVerts], s_Et = new float[MaxVerts];

	// 4.2.1 closestPointOnPoly (sub_4062CC): the boundary point, then the detail height
	static Vector3 ClosestPointOnPoly(Mesh m, int p, Vector3 pos)
	{
		Vector3 r = ClosestPointOnPolyBoundary(m, p, pos);
		float h;
		if (GetPolyHeight(m, p, r, out h)) r.y = h;
		return r;
	}

	// v7 (2026-11-19, phase 4a): split out of closestPointOnPoly unchanged; it is also the editor's
	// dtNavMeshQuery::closestPointOnPolyBoundary (Unity.exe 0xA4CAF0: dtDistancePtPolyEdgesSqr, the strictly smallest edge in
	// index order, compared in double, then the lerp ((double)v1 - v0) * t + v0 rounded to float), used by findStraightPath
	static Vector3 ClosestPointOnPolyBoundary(Mesh m, int p, Vector3 pos)
	{
		int n = m.nv[p];
		bool inside = false;
		// dtDistancePtPolyEdgesSqr: ed[j] / et[j] for the edge from v[j] to v[j+1] (t from v[j])
		for (int i = 0, j = n - 1; i < n; j = i++)
		{
			Vector3 vi = PV(m, p, i), vj = PV(m, p, j);
			if (((vi.z > pos.z) != (vj.z > pos.z)) && ((double)pos.x < ((double)vj.x - vi.x) * ((double)pos.z - vi.z) / ((double)vj.z - vi.z) + vi.x)) inside = !inside;
			s_Ed[j] = DistPtSegSqr2D(pos, vj, vi, out s_Et[j]);
		}
		Vector3 r = pos;
		if (!inside)
		{
			// the smallest ed in index order (strictly smaller wins), then lerp along v[imin] -> v[imin+1]
			int imin = -1;
			float dmin = float.MaxValue;
			for (int j = 0; j < n; j++) if (s_Ed[j] < dmin) { dmin = s_Ed[j]; imin = j; }
			Vector3 va = PV(m, p, imin), vb = PV(m, p, imin + 1 == n ? 0 : imin + 1);
			double tt = s_Et[imin];
			r = new Vector3((float)((double)va.x + ((double)vb.x - va.x) * tt), (float)((double)va.y + ((double)vb.y - va.y) * tt),
				(float)((double)va.z + ((double)vb.z - va.z) * tt)); // dtVlerp
		}
		return r;
	}

	// 4.2.1 findNearestPoly. Format 2 data (v8, 2026-11-24, CD-006 phase 5a): the editor's dtNearestPolyQuery (Unity.exe
	// ProcessTilesAt 0xA52620): the query box center -+ ext clamped to the tile bounds and quantised ((int)(d * factor) & 0xFFFE,
	// (int)(d * factor + 1.0) | 1, in double), the BV tree walked in node order (a leaf is tested when its box overlaps; a node
	// that does not overlap skips by its escape offset), each passable polygon's closest point, its squared distance
	// (float)(dx*dx + dy*dy + dz*dz) from float-rounded differences, and a polygon wins only when strictly nearer: on a tie the
	// first in BV order stays (the index-order loop below picked the lower index: NavMesh_4, phase 5a case 39). Format 1 data
	// keeps the old loop (polygons in index order whose exact bounds overlap).
	public static int FindNearestPoly(Vector3 center, Vector3 ext, int areaMask, out Vector3 nearest)
	{
		nearest = center;
		Mesh m = Ensure();
		if (m == null) return -1;
		if (m.bv != null) return FindNearestPolyBV(m, center, ext, areaMask, out nearest);
		Vector3 lo = center - ext, hi = center + ext;
		int best = -1;
		float bestD = float.MaxValue;
		for (int p = 0; p < m.np; p++)
		{
			if (m.bmin[p].x > hi.x || m.bmax[p].x < lo.x || m.bmin[p].y > hi.y || m.bmax[p].y < lo.y || m.bmin[p].z > hi.z || m.bmax[p].z < lo.z) continue;
			if (!Pass(m, p, areaMask)) continue;
			Vector3 c = ClosestPointOnPoly(m, p, center);
			float d = (c - center).sqrMagnitude;
			if (d < bestD) { bestD = d; best = p; nearest = c; }
		}
		return best;
	}

	static float ClampF(float v, float lo, float hi) { return !((double)lo <= v) ? lo : ((double)v <= hi ? v : hi); }

	static int FindNearestPolyBV(Mesh m, Vector3 center, Vector3 ext, int areaMask, out Vector3 nearest)
	{
		nearest = center;
		float minx = (float)((double)center.x - ext.x), miny = (float)((double)center.y - ext.y), minz = (float)((double)center.z - ext.z);
		float maxx = (float)((double)center.x + ext.x), maxy = (float)((double)center.y + ext.y), maxz = (float)((double)center.z + ext.z);
		double f = m.bvq;
		float rminx = (float)((double)ClampF(minx, m.tbmin.x, m.tbmax.x) - m.tbmin.x), rmaxx = (float)((double)ClampF(maxx, m.tbmin.x, m.tbmax.x) - m.tbmin.x);
		float rminy = (float)((double)ClampF(miny, m.tbmin.y, m.tbmax.y) - m.tbmin.y), rmaxy = (float)((double)ClampF(maxy, m.tbmin.y, m.tbmax.y) - m.tbmin.y);
		float rminz = (float)((double)ClampF(minz, m.tbmin.z, m.tbmax.z) - m.tbmin.z), rmaxz = (float)((double)ClampF(maxz, m.tbmin.z, m.tbmax.z) - m.tbmin.z);
		ushort q0 = (ushort)((int)((double)rminx * f) & 0xFFFE), q1 = (ushort)((int)((double)rminy * f) & 0xFFFE), q2 = (ushort)((int)((double)rminz * f) & 0xFFFE);
		ushort p0 = (ushort)((int)((double)rmaxx * f + 1.0) | 1), p1 = (ushort)((int)((double)rmaxy * f + 1.0) | 1), p2 = (ushort)((int)((double)rmaxz * f + 1.0) | 1);
		int best = -1;
		float bestD = float.MaxValue;
		int nbv = m.bvi.Length, i = 0;
		while (i < nbv)
		{
			int o = i * 6;
			bool overlap = !(q0 > m.bv[o + 3] || p0 < m.bv[o]) && !(q1 > m.bv[o + 4] || p1 < m.bv[o + 1]) && !(q2 > m.bv[o + 5] || p2 < m.bv[o + 2]);
			int bi = m.bvi[i];
			if (bi >= 0 && overlap && Pass(m, bi, areaMask))
			{
				Vector3 c = ClosestPointOnPoly(m, bi, center);
				float dx = (float)((double)c.x - center.x), dy = (float)((double)c.y - center.y), dz = (float)((double)c.z - center.z);
				float d = (float)((double)dx * dx + (double)dy * dy + (double)dz * dz);
				if ((double)bestD > d) { bestD = d; best = bi; nearest = c; }
			}
			if (overlap || bi >= 0) i++; else i -= bi;
		}
		return best;
	}

	// 4.2.1 closest point on a given polygon (findStraightPath's end on the last corridor polygon, the destination mapping)
	public static Vector3 ClosestPointOnPoly(int p, Vector3 pos)
	{
		Mesh m = Ensure();
		return m == null || p < 0 ? pos : ClosestPointOnPoly(m, p, pos);
	}

	// shared with the game's 4.2.1 crowd (EW2U4NavCrowdProx, the same partial class): outside the guard below
	static bool Linked(Mesh m, int a, int b)
	{
		for (int k = 0; k < m.nv[a]; k++) if (m.nei[a * MaxVerts + k] != 0 && (m.nei[a * MaxVerts + k] & 0x8000) == 0 && m.nei[a * MaxVerts + k] - 1 == b) return true;
		return false;
	}

}
