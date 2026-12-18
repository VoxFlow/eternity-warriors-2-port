// CD-006 corridor port, phase 4b (2026-11-19): the Unity 4.2.1 corridor moves, read from the 4.2.1 WINDOWS EDITOR binary
// (Unity.exe + Unity.pdb, IDA): dtNavMeshQuery::moveAlongSurface (0xA4E960), dtPathCorridor::movePosition (0xA5AC60) /
// moveTargetPosition (0xA5AD90), dtMergeCorridorStartMoved (0xA5A790) / dtMergeCorridorEndMoved (0xA5A860), and the height
// step movePosition takes (getPolyHeight 0xA4DEC0 -> getDetailMeshPolyHeight 0xA4CD20). Not used by the game yet.
//
// Where 4.2.1 differs from the 4.3.3 source (the binary is the authority):
//  - movePosition does nothing when the 2D move is exactly zero ((float)(dx*dx + dz*dz) == 0, dx = (float)(pos.x - npos.x));
//    4.3.3 always runs moveAlongSurface;
//  - movePosition's height: getPolyHeight on the new first polygon, starting from the old height, which stays when no detail
//    triangle contains the point (getDetailMeshPolyHeight: the FIRST containing triangle, since EW2's tile header flag 1 is 0
//    in every asset; no height provider is installed for EW2);
//  - moveAlongSurface's point-in-polygon test (dtPointInPolygon 0xA46460) is a convex same-side test: outside as soon as
//    (double)(vi.x - vj.x) * (pt.z - vj.z) > (double)(vi.z - vj.z) * (pt.x - vj.x) for an edge vj -> vi (differences rounded
//    to float, products in double); 4.3.3 counts crossings;
//  - moveAlongSurface's search: a 64-node pool (a neighbour's node is taken even when it is then not pushed; a full pool skips
//    the neighbour), a 48-entry stack, edges walked from (n-1 -> 0), then (0 -> 1), ...; per edge the polygon's internal
//    neighbour if it passes the filter (EW2 has one tile: border edges have no links).
// Precision: the editor's own instructions, as the rest of this port: float differences, products and sums in double, rounded
// to float at each assignment; searchPos = (float)(((double)e - s) * 0.5 + s) with the difference NOT rounded first; the search
// radius (float)((double)(float)sqrt((float)(dx*dx + dy*dy + dz*dz)) * 0.5 + (double)0.001f), squared and rounded; the edge
// lerp (float)(((double)vi - vj) * t + vj); comparisons in double.
// Judged against the editor by Inventory/probes/nav_emu/phase4b_* (every case, every buffer entry and state, bit for bit).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	const int TinyPoolNodes = 64, MoveStack = 48;
	static readonly int[] s_TinyId = new int[TinyPoolNodes], s_TinyPidx = new int[TinyPoolNodes];
	static readonly bool[] s_TinyClosed = new bool[TinyPoolNodes];
	static int s_TinyCount;
	static readonly int[] s_MoveStack = new int[MoveStack], s_MoveNeis = new int[8];

	static int TinyGetNode(int id)
	{
		for (int i = 0; i < s_TinyCount; i++) if (s_TinyId[i] == id) return i;
		if (s_TinyCount >= TinyPoolNodes) return -1;
		int n = s_TinyCount++;
		s_TinyId[n] = id; s_TinyPidx[n] = 0; s_TinyClosed[n] = false;
		return n;
	}

	// PassPolyRef / the inlined neighbour filter (0xA4C880): include flags, and an off-mesh polygon only with bit 0 of the word at
	// dtPoly + 12 (verts[4]); EW2 has no off-mesh polygons
	static bool PassFilter(Mesh m, int p, QueryFilter f)
	{
		return (m.flags[p] & f.IncludeFlags) != 0 && ((m.area[p] & 0xC0) != 0x40 || (m.pv[p * MaxVerts + 4] & 1) != 0);
	}

	static bool PointInPolygonConvex(Mesh m, int p, float px, float pz)
	{
		int n = m.nv[p];
		for (int i = 0, j = n - 1; i < n; j = i++)
		{
			Vector3 vi = PV(m, p, i), vj = PV(m, p, j);
			float ez = (float)((double)vi.z - vj.z), dx = (float)((double)px - vj.x);
			float ex = (float)((double)vi.x - vj.x), dz = (float)((double)pz - vj.z);
			if ((double)ex * dz > (double)ez * dx) return false;
		}
		return true;
	}

	// 4.2.1 dtNavMeshQuery::moveAlongSurface. resultPos (3 floats) is written only on success; visited gets visitedCount refs.
	public static uint MoveAlongSurface(int startRef, Vector3 startPos, Vector3 endPos, QueryFilter filter, float[] resultPos,
		int[] visited, out int visitedCount, int maxVisitedSize)
	{
		visitedCount = 0;
		Mesh m = Ensure();
		if (m == null || startRef < 0 || startRef >= m.np) return DT_FAILURE | DT_INVALID_PARAM;
		if (!PassFilter(m, startRef, filter)) return DT_FAILURE;
		uint status = DT_SUCCESS;
		s_TinyCount = 0;
		int s0 = TinyGetNode(startRef);
		s_TinyClosed[s0] = true;
		float bestDist = float.MaxValue;
		float bx = startPos.x, by = startPos.y, bz = startPos.z;
		double ddx = (double)endPos.x - startPos.x, ddy = (double)endPos.y - startPos.y, ddz = (double)endPos.z - startPos.z;
		Vector3 searchPos = new Vector3((float)(ddx * 0.5 + startPos.x), (float)(ddy * 0.5 + startPos.y), (float)(ddz * 0.5 + startPos.z));
		float fdx = (float)ddx, fdy = (float)ddy, fdz = (float)ddz;
		float len = (float)System.Math.Sqrt((float)((double)fdx * fdx + (double)fdy * fdy + (double)fdz * fdz));
		float rad = (float)((double)len * 0.5 + (double)0.001f);
		float searchRadSqr = (float)((double)rad * rad);
		s_MoveStack[0] = s0;
		int nstack = 1, bestNode = -1;
		bool found = false;
		while (nstack > 0)
		{
			int cur = s_MoveStack[0];
			for (int k = 0; k + 1 < nstack; k++) s_MoveStack[k] = s_MoveStack[k + 1];
			nstack--;
			int p = s_TinyId[cur];
			if (PointInPolygonConvex(m, p, endPos.x, endPos.z)) { bestNode = cur; found = true; break; }
			int nv = m.nv[p];
			for (int i = 0, j = nv - 1; i < nv; j = i++)
			{
				int nneis = 0;
				ushort nei = m.nei[p * MaxVerts + j];
				if ((nei & 0x8000) == 0 && nei != 0 && PassFilter(m, nei - 1, filter)) s_MoveNeis[nneis++] = nei - 1;
				Vector3 vj = PV(m, p, j), vi = PV(m, p, i);
				float tseg;
				float d = DistPtSegSqr2D(endPos, vj, vi, out tseg);
				if ((double)bestDist > (double)d)
				{
					bx = (float)(((double)vi.x - vj.x) * tseg + vj.x);
					by = (float)(((double)vi.y - vj.y) * tseg + vj.y);
					bz = (float)(((double)vi.z - vj.z) * tseg + vj.z);
					bestDist = d;
					bestNode = cur;
				}
				for (int k = 0; k < nneis; k++)
				{
					int nn = TinyGetNode(s_MoveNeis[k]);
					if (nn < 0 || s_TinyClosed[nn]) continue;
					float t;
					if ((double)DistPtSegSqr2D(searchPos, vj, vi, out t) > (double)searchRadSqr) continue;
					if (nstack < MoveStack)
					{
						s_TinyPidx[nn] = cur + 1;
						s_TinyClosed[nn] = true;
						s_MoveStack[nstack++] = nn;
					}
				}
			}
		}
		if (found) { bx = endPos.x; by = endPos.y; bz = endPos.z; }
		int n = 0;
		if (bestNode >= 0)
		{
			int prev = -1, node = bestNode;
			do { int next = s_TinyPidx[node] - 1; s_TinyPidx[node] = prev + 1; prev = node; node = next; } while (node >= 0);
			node = prev;
			do
			{
				visited[n++] = s_TinyId[node];
				if (n >= maxVisitedSize) { status |= DT_BUFFER_TOO_SMALL; break; }
				node = s_TinyPidx[node] - 1;
			} while (node >= 0);
		}
		resultPos[0] = bx; resultPos[1] = by; resultPos[2] = bz;
		visitedCount = n;
		return status;
	}

	public static int MergeCorridorStartMoved(int[] path, int npath, int maxPath, int[] visited, int nvisited)
	{
		int furthestPath = -1, furthestVisited = -1;
		for (int i = npath - 1; i >= 0; --i)
		{
			bool found = false;
			for (int j = nvisited - 1; j >= 0; --j)
				if (path[i] == visited[j]) { furthestPath = i; furthestVisited = j; found = true; }
			if (found) break;
		}
		if (furthestPath == -1 || furthestVisited == -1) return npath;
		int req = nvisited - furthestVisited;
		int orig = System.Math.Min(furthestPath + 1, npath);
		int size = System.Math.Max(0, npath - orig);
		if (req + size > maxPath) size = maxPath - req;
		if (size != 0) System.Array.Copy(path, orig, path, req, size);
		for (int i = 0; i < req; ++i) path[i] = visited[(nvisited - 1) - i];
		return req + size;
	}

	public static int MergeCorridorEndMoved(int[] path, int npath, int maxPath, int[] visited, int nvisited)
	{
		int furthestPath = -1, furthestVisited = -1;
		for (int i = 0; i < npath; ++i)
		{
			bool found = false;
			for (int j = nvisited - 1; j >= 0; --j)
				if (path[i] == visited[j]) { furthestPath = i; furthestVisited = j; found = true; }
			if (found) break;
		}
		if (furthestPath == -1 || furthestVisited == -1) return npath;
		int ppos = furthestPath + 1, vpos = furthestVisited + 1;
		int count = System.Math.Min(nvisited - vpos, maxPath - ppos);
		if (count != 0) System.Array.Copy(visited, vpos, path, ppos, count);
		return ppos + count;
	}

	static readonly float[] s_MoveResult = new float[3];
	static readonly int[] s_MoveVisited = new int[16];

	// getPolyHeight for EW2's polygons (no off-mesh, no height provider): the first detail triangle containing the point;
	// false (height unchanged) for an invalid reference or no containing triangle
	static bool PolyHeight(Mesh m, int p, Vector3 pos, ref float h)
	{
		if (p < 0 || p >= m.np) return false;
		float hh;
		if (!GetPolyHeight(m, p, pos, out hh)) return false;
		h = hh;
		return true;
	}

	public sealed partial class PathCorridor
	{
		// 4.2.1 dtPathCorridor::movePosition
		public void MovePosition(Vector3 npos, QueryFilter filter)
		{
			float dx = (float)((double)PosX - npos.x), dz = (float)((double)PosZ - npos.z);
			float s = (float)((double)dx * dx + (double)dz * dz);
			if (s == 0f) return;
			int nvisited;
			uint st = MoveAlongSurface(Path[0], new Vector3(PosX, PosY, PosZ), npos, filter, s_MoveResult, s_MoveVisited, out nvisited, 16);
			if ((st & DT_FAILURE) == 0)
			{
				NPath = MergeCorridorStartMoved(Path, NPath, MaxPath, s_MoveVisited, nvisited);
				float h = PosY;
				Mesh m = Ensure();
				if (m != null) PolyHeight(m, Path[0], new Vector3(s_MoveResult[0], s_MoveResult[1], s_MoveResult[2]), ref h);
				PosX = s_MoveResult[0]; PosY = h; PosZ = s_MoveResult[2];
			}
			else StateFlags = (byte)(StateFlags & ~StateValid);   // movePosition failed
		}

		// 4.2.1 dtPathCorridor::moveTargetPosition (no height step)
		public void MoveTargetPosition(Vector3 npos, QueryFilter filter)
		{
			int nvisited;
			uint st = MoveAlongSurface(Path[NPath - 1], new Vector3(TargetX, TargetY, TargetZ), npos, filter, s_MoveResult, s_MoveVisited,
				out nvisited, 16);
			if ((st & DT_FAILURE) == 0)
			{
				NPath = MergeCorridorEndMoved(Path, NPath, MaxPath, s_MoveVisited, nvisited);
				TargetX = s_MoveResult[0]; TargetY = s_MoveResult[1]; TargetZ = s_MoveResult[2];
			}
			else StateFlags = (byte)(StateFlags & ~StateValid);   // moveTargetPosition failed
		}
	}
}
