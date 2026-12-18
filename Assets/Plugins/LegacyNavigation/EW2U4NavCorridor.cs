// CD-006 corridor port, phase 4a (2026-11-19): the Unity 4.2.1 string pulling (dtNavMeshQuery::findStraightPath, Unity.exe
// 0xA51CE0) and the path corridor's state and corner query (dtPathCorridor init / reset / setToEnd / setCorridor / SetPathValid /
// SetPathStale / findCorners, 0xA5A4A0..0xA5AE50), read from the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA) on the
// navmesh data held by EW2U4NavPolys. Not used by the game yet: phases 4b-6 add the corridor's moves and optimisations, the crowd
// state and the switch (Reports/P3n/corridor/).
//
// Where 4.2.1's findStraightPath differs from the 4.3.3 source (the binary is the authority):
//  - the start and end points are used as given (4.3.3 first moves them onto the boundary of the first / last polygon);
//  - a portal that cannot be resolved (two path polygons not linked, or an invalid reference): the closest point on the boundary
//    of path[i] to the end is written at index n (flags 0, ref path[i]), the status is DT_SUCCESS and the count stays 0
//    (4.3.3 counts it and adds DT_PARTIAL_RESULT); an invalid path[i] there gives DT_FAILURE | DT_INVALID_PARAM, count 0;
//  - path[0] == 0 (no polygon) gives DT_FAILURE | DT_INVALID_PARAM; maxStraightPath is not checked before the start is written;
//  - the end: if the last point equals the end (dtVequal) it is dropped, then the end is added if there is room (flags END, ref 0);
//    status DT_SUCCESS, | DT_BUFFER_TOO_SMALL when the count reached maxStraightPath (also on the early returns);
//  - a new apex equal to the last point (dtVequal) only rewrites that point's flags and ref, and then never ends the walk, even on
//    an END flag (the walk ends on END or a full buffer only after appending).
// findCorners: as 4.3.3 (prune the leading corners within 0.01 m in 2D of the position, stopping at an off-mesh corner; the count
// up to and including the first off-mesh corner), the prune one corner at a time.
//
// Precision (the editor's own instructions): every difference of two floats rounded to float, products and sums in double,
// rounded to float at each assignment and float return; comparisons in double against float constants widened to double.
//  - dtTriArea2D (0xA32E80, x87 at 53 bits; inlined twice in findStraightPath with SSE2 in the same order):
//    (float)((double)acx * abz - (double)abx * acz) on float differences;
//  - dtVequal (0xA4DD90, inlined three times): (double)thr > (double)(float)(dx*dx + dy*dy + dz*dz), thr = (1/16384)^2;
//  - the first-portal test: dtDistancePtSegSqr2D(apex, left, right) < 0.001f * 0.001f (0x358637BE);
//  - findCorners: (double)(float)((double)dx * dx + (double)dz * dz) > (double)0.0001f, dx = (float)(pos.x - corner.x).
// Refs are polygon indices; -1 stands for the null reference 0 (the END point's ref, a missing neighbour).
// Judged against the editor by Inventory/probes/nav_emu/phase4_* (every case, every output buffer entry, bit for bit).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public const byte DT_STRAIGHTPATH_START = 1, DT_STRAIGHTPATH_END = 2, DT_STRAIGHTPATH_OFFMESH_CONNECTION = 4;
	const byte DT_POLYTYPE_OFFMESH_CONNECTION = 1;
	public const int NullRef = -1;
	const double VEQUAL_THR = (double)(float)(1.0 / 268435456.0);   // dtSqr(1.0f / 16384.0f) = 0x31800000
	const double FIRST_PORTAL_EPS = (double)1.0000001e-6f;          // dtSqr(0.001f) = 0x358637BE
	const double MIN_TARGET_DIST_SQ = (double)0.0001f;

	static float TriArea2D(float ax, float az, float bx, float bz, float cx, float cz)
	{
		float abx = (float)((double)bx - ax), abz = (float)((double)bz - az);
		float acx = (float)((double)cx - ax), acz = (float)((double)cz - az);
		return (float)((double)acx * abz - (double)abx * acz);
	}

	static bool Vequal(float ax, float ay, float az, float bx, float by, float bz)
	{
		float dx = (float)((double)bx - ax), dy = (float)((double)by - ay), dz = (float)((double)bz - az);
		float d = (float)((double)dx * dx + (double)dy * dy + (double)dz * dz);
		return VEQUAL_THR > (double)d;
	}

	// getPortalPoints (0xA51300 / 0xA4F0C0) for EW2's one-tile meshes: the first link of from's chain that reaches to (ascending
	// edge order), left = vertex edge, right = vertex edge + 1; no tile-border clamping (no external links); toType = to's type
	static bool GetPortalPoints(Mesh m, int from, int to, out Vector3 left, out Vector3 right, out byte toType)
	{
		left = right = new Vector3(0f, 0f, 0f); toType = 0;
		if (from < 0 || from >= m.np || to < 0 || to >= m.np) return false;
		toType = (byte)(m.area[to] >> 6);
		int[] lt = s_LinkTo[from], le = s_LinkEdge[from];
		for (int k = 0; k < lt.Length; k++)
			if (lt[k] == to)
			{
				int e = le[k], e1 = e + 1 == m.nv[from] ? 0 : e + 1;
				left = PV(m, from, e); right = PV(m, from, e1);
				return true;
			}
		return false;
	}

	static void Put(float[] sp, byte[] flags, int[] refs, int n, float x, float y, float z, byte flag, int r)
	{
		sp[n * 3] = x; sp[n * 3 + 1] = y; sp[n * 3 + 2] = z;
		if (flags != null) flags[n] = flag;
		if (refs != null) refs[n] = r;
	}

	static uint Done(ref int count, int n, int max) { count = n; return DT_SUCCESS | (n >= max ? DT_BUFFER_TOO_SMALL : 0u); }

	// 4.2.1 dtNavMeshQuery::findStraightPath (flags / refs may be null, as in the engine)
	public static uint FindStraightPath(Vector3 startPos, Vector3 endPos, int[] path, int pathSize,
		float[] straightPath, byte[] straightPathFlags, int[] straightPathRefs, out int straightPathCount, int maxStraightPath)
	{
		straightPathCount = 0;
		Mesh m = Ensure();
		if (m == null || path[0] == NullRef) return DT_FAILURE | DT_INVALID_PARAM;
		EnsureLinks(m);
		float[] sp = straightPath;
		byte[] sf = straightPathFlags;
		int[] sr = straightPathRefs;
		Put(sp, sf, sr, 0, startPos.x, startPos.y, startPos.z, DT_STRAIGHTPATH_START, path[0]);
		float ex = endPos.x, ey = endPos.y, ez = endPos.z;   // closestEndPos: the end as given
		int n = 1;
		if (pathSize > 1)
		{
			float ax = startPos.x, ay = startPos.y, az = startPos.z;   // portalApex
			float lx = ax, ly = ay, lz = az, rx = ax, ry = ay, rz = az; // portalLeft / portalRight
			int leftIndex = 0, rightIndex = 0;
			byte leftPolyType = 0, rightPolyType = 0;
			int leftPolyRef = path[0], rightPolyRef = path[0];
			for (int i = 0; i < pathSize; ++i)
			{
				Vector3 left, right;
				byte toType;
				if (i + 1 < pathSize)
				{
					if (!GetPortalPoints(m, path[i], path[i + 1], out left, out right, out toType))
					{
						if (path[i] < 0 || path[i] >= m.np) return DT_FAILURE | DT_INVALID_PARAM;
						Vector3 c = ClosestPointOnPolyBoundary(m, path[i], endPos);
						Put(sp, sf, sr, n, c.x, c.y, c.z, 0, path[i]);
						return DT_SUCCESS;   // 4.2.1: the count is left at 0
					}
					if (i == 0)
					{
						float t;
						if ((double)DistPtSegSqr2D(new Vector3(ax, ay, az), left, right, out t) < FIRST_PORTAL_EPS) continue;
					}
				}
				else
				{
					left = right = new Vector3(ex, ey, ez);
					toType = 0;
				}

				// right vertex
				if ((double)TriArea2D(ax, az, rx, rz, right.x, right.z) <= 0.0)
				{
					if (Vequal(ax, ay, az, rx, ry, rz) || (double)TriArea2D(ax, az, lx, lz, right.x, right.z) > 0.0)
					{
						rx = right.x; ry = right.y; rz = right.z;
						rightPolyRef = i + 1 < pathSize ? path[i + 1] : NullRef;
						rightPolyType = toType;
						rightIndex = i;
					}
					else
					{
						ax = lx; ay = ly; az = lz;
						byte flag = 0;
						int r = leftPolyRef;
						if (leftPolyRef == NullRef) flag = DT_STRAIGHTPATH_END;
						else if (leftPolyType == DT_POLYTYPE_OFFMESH_CONNECTION) flag = DT_STRAIGHTPATH_OFFMESH_CONNECTION;
						if (!Vequal(sp[(n - 1) * 3], sp[(n - 1) * 3 + 1], sp[(n - 1) * 3 + 2], ax, ay, az))
						{
							Put(sp, sf, sr, n, ax, ay, az, flag, r);
							n++;
							if (flag == DT_STRAIGHTPATH_END || n >= maxStraightPath) return Done(ref straightPathCount, n, maxStraightPath);
						}
						else
						{
							if (sf != null) sf[n - 1] = flag;
							if (sr != null) sr[n - 1] = r;
						}
						rx = ax; ry = ay; rz = az;   // portalLeft is the apex already
						rightIndex = leftIndex;
						i = leftIndex;
						continue;
					}
				}

				// left vertex
				if ((double)TriArea2D(ax, az, lx, lz, left.x, left.z) >= 0.0)
				{
					if (Vequal(ax, ay, az, lx, ly, lz) || (double)TriArea2D(ax, az, rx, rz, left.x, left.z) < 0.0)
					{
						lx = left.x; ly = left.y; lz = left.z;
						leftPolyRef = i + 1 < pathSize ? path[i + 1] : NullRef;
						leftPolyType = toType;
						leftIndex = i;
					}
					else
					{
						ax = rx; ay = ry; az = rz;
						byte flag = 0;
						int r = rightPolyRef;
						if (rightPolyRef == NullRef) flag = DT_STRAIGHTPATH_END;
						else if (rightPolyType == DT_POLYTYPE_OFFMESH_CONNECTION) flag = DT_STRAIGHTPATH_OFFMESH_CONNECTION;
						if (!Vequal(sp[(n - 1) * 3], sp[(n - 1) * 3 + 1], sp[(n - 1) * 3 + 2], ax, ay, az))
						{
							Put(sp, sf, sr, n, ax, ay, az, flag, r);
							n++;
							if (flag == DT_STRAIGHTPATH_END || n >= maxStraightPath) return Done(ref straightPathCount, n, maxStraightPath);
						}
						else
						{
							if (sf != null) sf[n - 1] = flag;
							if (sr != null) sr[n - 1] = r;
						}
						lx = ax; ly = ay; lz = az;   // portalRight is the apex already
						leftIndex = rightIndex;
						i = rightIndex;
						continue;
					}
				}
			}
		}
		if (n > 0 && Vequal(sp[(n - 1) * 3], sp[(n - 1) * 3 + 1], sp[(n - 1) * 3 + 2], ex, ey, ez)) n--;
		if (n < maxStraightPath)
		{
			Put(sp, sf, sr, n, ex, ey, ez, DT_STRAIGHTPATH_END, NullRef);
			n++;
		}
		return Done(ref straightPathCount, n, maxStraightPath);
	}

	// 4.2.1 dtPathCorridor (fields as the engine's: m_pos, m_target, m_path / m_npath / m_maxPath, m_stateFlags bit 0 = path
	// valid, bit 1 = partial path; m_timeStamp 0 = stale, else the navmesh's time stamp, which never changes on EW2's static meshes)
	public sealed partial class PathCorridor
	{
		public const byte StateValid = 1, StatePartial = 2;
		public const uint MeshTimeStamp = 1;
		public float PosX, PosY, PosZ, TargetX, TargetY, TargetZ;
		public int[] Path = new int[0];
		public int NPath, MaxPath;
		public byte StateFlags;
		public uint TimeStamp;

		public bool Init(int maxPath)
		{
			Path = new int[maxPath];
			MaxPath = maxPath; NPath = 0; StateFlags = StateValid; TimeStamp = MeshTimeStamp;
			return true;
		}

		public void Reset(int r, Vector3 pos)
		{
			PosX = TargetX = pos.x; PosY = TargetY = pos.y; PosZ = TargetZ = pos.z;
			Path[0] = r; NPath = 1;
			StateFlags = StateValid; TimeStamp = MeshTimeStamp;
		}

		public void SetToEnd()
		{
			PosX = TargetX; PosY = TargetY; PosZ = TargetZ;
			Path[0] = Path[NPath - 1];
			NPath = 1;
		}

		// the engine copies npath entries without a bound (an overflow would corrupt memory there; here it throws)
		public void SetCorridor(Vector3 target, int[] path, int npath, bool partialPath)
		{
			TargetX = target.x; TargetY = target.y; TargetZ = target.z;
			System.Array.Copy(path, Path, npath);
			NPath = npath;
			StateFlags = (byte)((npath != 0 ? StateValid : 0) | (partialPath ? StatePartial : 0));
		}

		public void SetPathValid(bool v) { if (v) StateFlags |= StateValid; else StateFlags = (byte)(StateFlags & ~StateValid); }
		public void SetPathStale(bool v) { TimeStamp = v ? 0u : MeshTimeStamp; }

		public int FindCorners(float[] cornerVerts, byte[] cornerFlags, int[] cornerPolys, int maxCorners)
		{
			int ncorners;
			FindStraightPath(new Vector3(PosX, PosY, PosZ), new Vector3(TargetX, TargetY, TargetZ), Path, NPath,
				cornerVerts, cornerFlags, cornerPolys, out ncorners, maxCorners);
			while (ncorners != 0)
			{
				if ((cornerFlags[0] & DT_STRAIGHTPATH_OFFMESH_CONNECTION) != 0) break;
				float dx = (float)((double)PosX - cornerVerts[0]), dz = (float)((double)PosZ - cornerVerts[2]);
				if ((double)(float)((double)dx * dx + (double)dz * dz) > MIN_TARGET_DIST_SQ) break;
				ncorners--;
				if (ncorners == 0) break;
				System.Array.Copy(cornerFlags, 1, cornerFlags, 0, ncorners);
				System.Array.Copy(cornerPolys, 1, cornerPolys, 0, ncorners);
				System.Array.Copy(cornerVerts, 3, cornerVerts, 0, 3 * ncorners);
			}
			for (int i = 0; i < ncorners; i++)
				if ((cornerFlags[i] & DT_STRAIGHTPATH_OFFMESH_CONNECTION) != 0) return i + 1;
			return ncorners;
		}
	}
}
