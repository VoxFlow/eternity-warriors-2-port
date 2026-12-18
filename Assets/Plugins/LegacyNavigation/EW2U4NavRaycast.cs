// CD-006 corridor port, phase 4c (2026-11-19): the Unity 4.2.1 raycasts and the corridor's visibility optimisation, read from the
// 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA): dtIntersectSegmentPoly2D (0xA46870), dtNavMeshQuery::raycast
// (0xA4FC70), dtNavMeshQuery::simpleRaycast (0xA4F400, Unity's own: NavMesh.Raycast and dtCrowd::update call it),
// dtMergeCorridorStartShortcut (0xA5A900) and dtPathCorridor::optimizePathVisibility (0xA5A9C0). Not used by the game yet.
//
// Where 4.2.1 differs from the 4.3.3 source (the binary is the authority):
//  - raycast takes a hitPos (Unity's): on a wall hit, x and z are start + (end - start) * t and y is interpolated along the hit
//    edge: vj.y + proj * (vk.y - vj.y) / |edge| with proj the 2D projection of (hit - vj) on the unit edge;
//  - raycast continues when dtIntersectSegmentPoly2D fails with segMax == -1 (no leaving edge found yet: the segment starts
//    outside the polygon): t = max(t, tmax), the polygon is added and, since segMax == -1, t = FLT_MAX ("reached the end");
//    4.3.3 returns there with the old t and without the polygon. A failure with segMax != -1 returns as 4.3.3 (old t, the
//    normal zeroed, hitPos untouched);
//  - raycast's neighbour across segMax: the first link on that edge whose polygon is not an off-mesh connection and passes the
//    include flags; EW2's one-tile meshes have one internal link (side 0xFF) per edge at most, so the partial-portal test of
//    external links is not ported (unreachable: no external links);
//  - simpleRaycast (not in 4.3.3): per polygon, the polygon's vertices relative to the start; an edge j -> i is crossed (the ray
//    leaves) when side(vj) > 0.0001 and side(vi) <= 0, or side(vj) >= 0 and side(vi) < -0.0001, side(v) = dir.x * v.z -
//    dir.z * v.x; its fraction ((a * side(vj) - b * side(vi)) / (side(vj) - side(vi))) / |dir|^2 with a, b the dots of vi, vj on
//    dir; the smallest fraction wins (an equal one only while no neighbour is found); the neighbour is the link on edge j (no
//    filter: the next polygon is checked at the top of the loop); the cost adds areaCost[area] * the segment length in the
//    polygon; t > 0.9999 ends with t = 1 and a zero normal; t is clamped at 0; no neighbour or a polygon the filter rejects
//    (hitPolyFlags = its flags) ends with the normal (vi.z - vj.z, 0, vj.x - vi.x) normalised (the caller's buffer as it is,
//    when the start polygon is the rejected one);
//  - optimizePathVisibility and dtMergeCorridorStartShortcut: as 4.3.3 (dist < 0.01 skips; goal at min(range, dist + 0.01);
//    32 polygons from the raycast; merged when nres > 1 and t > 0.99).
// Precision: the editor's own instructions, as the rest of this port (float differences, products and sums in double, rounded to
// float at each assignment; comparisons in double against float constants widened to double). Specifics:
//  - dtIntersectSegmentPoly2D: n = (float)((double)ez * dx - (double)dz * ex), d = (float)((double)dirz * ex - (double)ez * dirx),
//    |d| < 1e-8f is parallel, t = (float)((double)n / d);
//  - raycast's normal: len = (float)sqrt((double)(float)(B + A)), A = (float)(dz * dz), B = (float)(dx * dx), inv = (float)(1 / len);
//    hitPos.y: the edge length from the UNROUNDED squares (float)sqrt((double)(float)(dx*dx + 0 + dz*dz)) and (vk.y - vj.y) NOT
//    rounded to float;
//  - simpleRaycast: |dir|^2 = (float)(dz*dz + dx*dx) and the ray length (float)sqrt((double)(float)(0 + dx*dx + dz*dz)) from
//    unrounded squares; the numerator and the denominator of the fraction are not rounded before the division.
// Refs are polygon indices; -1 stands for the null reference 0.
// Judged against the editor by Inventory/probes/nav_emu/phase4c_* (every case, every output bit).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	const double INTERSECT_EPS = (double)0.00000001f;     // 0x322BCC77
	const double SIDE_EPS = (double)0.0001f;              // 0x3F1A36E2E0000000
	const double SIMPLE_END = (double)0.9999f;            // 0x3FEFFF2E48E90000
	const double VISIBLE_T = (double)0.99f;               // 0x3FEFAE1480000000
	const float FLT_MAX = 3.40282347e38f;                 // 0x7F7FFFFF
	public const int OptimizeVisMaxRes = 32;

	static readonly float[] s_RayVerts = new float[MaxVerts * 3];

	static int CollectVertices(Mesh m, int p, float[] verts)
	{
		int nv = m.nv[p];
		for (int k = 0; k < nv; k++)
		{
			Vector3 v = PV(m, p, k);
			verts[k * 3] = v.x; verts[k * 3 + 1] = v.y; verts[k * 3 + 2] = v.z;
		}
		return nv;
	}

	// 4.2.1 dtIntersectSegmentPoly2D: false as soon as the segment is found outside; tmin / tmax / segMin / segMax always written
	static bool IntersectSegmentPoly2D(float p0x, float p0z, float p1x, float p1z, float[] verts, int nverts,
		out float tmin, out float tmax, out int segMin, out int segMax)
	{
		float ttmin = 0f, ttmax = 1f;
		int smin = -1, smax = -1;
		float dirx = (float)((double)p1x - p0x), dirz = (float)((double)p1z - p0z);
		bool ok = true;
		for (int i = 0, j = nverts - 1; i < nverts; j = i++)
		{
			float ex = (float)((double)verts[i * 3] - verts[j * 3]), ez = (float)((double)verts[i * 3 + 2] - verts[j * 3 + 2]);
			float dx = (float)((double)p0x - verts[j * 3]), dz = (float)((double)p0z - verts[j * 3 + 2]);
			float n = (float)((double)ez * dx - (double)dz * ex);
			float d = (float)((double)dirz * ex - (double)ez * dirx);
			if ((float)System.Math.Abs((double)d) < INTERSECT_EPS)
			{
				if (n < 0f) { ok = false; break; }   // parallel and outside
				continue;
			}
			float t = (float)((double)n / d);
			if (d < 0f)
			{
				if ((double)t > ttmin) { ttmin = t; smin = j; if ((double)ttmin > ttmax) { ok = false; break; } }   // entering
			}
			else if ((double)ttmax > t) { ttmax = t; smax = j; if ((double)ttmin > ttmax) { ok = false; break; } }   // leaving
		}
		tmin = ttmin; tmax = ttmax; segMin = smin; segMax = smax;
		return ok;
	}

	static bool ValidRef(Mesh m, int r) { return m != null && r >= 0 && r < m.np; }

	// 4.2.1 dtNavMeshQuery::raycast. t and pathCount always written; hitNormal zeroed once the start is valid; hitPos written only
	// on a wall hit; path gets pathCount refs.
	public static uint Raycast(int startRef, Vector3 startPos, Vector3 endPos, QueryFilter filter, out float t, float[] hitPos,
		float[] hitNormal, int[] path, out int pathCount, int maxPath)
	{
		t = 0f;
		pathCount = 0;
		Mesh m = Ensure();
		if (!ValidRef(m, startRef)) return DT_FAILURE | DT_INVALID_PARAM;
		hitNormal[0] = 0f; hitNormal[1] = 0f; hitNormal[2] = 0f;
		uint status = DT_SUCCESS;
		int n = 0, cur = startRef, nv, segMax;
		float[] verts = s_RayVerts;
		while (true)
		{
			nv = CollectVertices(m, cur, verts);
			float tmin, tmax;
			int segMin;
			if (!IntersectSegmentPoly2D(startPos.x, startPos.z, endPos.x, endPos.z, verts, nv, out tmin, out tmax, out segMin, out segMax)
				&& segMax != -1)
			{
				pathCount = n;   // could not hit the polygon: keep the old t, report a hit
				return status;
			}
			if ((double)tmax > t) t = tmax;
			if (n < maxPath) path[n++] = cur;
			else status |= DT_BUFFER_TOO_SMALL;
			if (segMax == -1)
			{
				t = FLT_MAX;     // reached the end
				pathCount = n;
				return status;
			}
			int next = -1;
			ushort nei = m.nei[cur * MaxVerts + segMax];
			if (nei != 0 && (nei & 0x8000) == 0)
			{
				int q = nei - 1;
				if ((m.area[q] & 0xC0) != 0x40 && (m.flags[q] & filter.IncludeFlags) != 0) next = q;
			}
			if (next < 0) break;
			cur = next;
		}
		// hit a wall
		int k = segMax + 1 >= nv ? 0 : segMax + 1;
		float vjx = verts[segMax * 3], vjy = verts[segMax * 3 + 1], vjz = verts[segMax * 3 + 2];
		float vkx = verts[k * 3], vky = verts[k * 3 + 1], vkz = verts[k * 3 + 2];
		float dx = (float)((double)vkx - vjx), dz = (float)((double)vkz - vjz);
		float a2 = (float)((double)dz * dz), b2 = (float)((double)dx * dx), c2 = (float)(0.0 * 0.0);
		float len = (float)System.Math.Sqrt((double)(float)((double)b2 + ((double)a2 + c2)));
		float inv = (float)(1.0 / len);
		hitNormal[0] = (float)((double)inv * dz);
		hitNormal[1] = (float)((double)inv * 0.0);
		hitNormal[2] = (float)((double)inv * -dx);
		hitPos[0] = (float)(((double)endPos.x - startPos.x) * t + startPos.x);
		hitPos[1] = (float)(((double)endPos.y - startPos.y) * t + startPos.y);
		hitPos[2] = (float)(((double)endPos.z - startPos.z) * t + startPos.z);
		// Unity's height on the hit edge
		float l1 = (float)System.Math.Sqrt((double)(float)((double)b2 + c2 + a2));
		float inv2 = (float)(1.0 / l1);
		float ux = (float)((double)inv2 * dx), uz = (float)((double)inv2 * dz);
		float px = (float)((double)hitPos[0] - vjx), pz = (float)((double)hitPos[2] - vjz);
		float proj = (float)((double)pz * uz + (double)px * ux);
		float elen = (float)System.Math.Sqrt((double)(float)((double)dx * dx + 0.0 + (double)dz * dz));
		hitPos[1] = (float)((double)proj * ((double)vky - vjy) / elen + vjy);
		pathCount = n;
		return status;
	}

	static readonly float[] s_SimpleVerts = new float[MaxVerts * 3];

	// 4.2.1 dtNavMeshQuery::simpleRaycast (Unity's). On an invalid start nothing is written.
	public static uint SimpleRaycast(int startRef, Vector3 startPos, Vector3 endPos, QueryFilter filter, ref float t,
		float[] hitNormal, ref uint hitPolyFlags, ref float totalCost)
	{
		Mesh m = Ensure();
		if (!ValidRef(m, startRef)) return DT_FAILURE | DT_INVALID_PARAM;
		t = 0f;
		totalCost = 0f;
		float dirx = (float)((double)endPos.x - startPos.x), dirz = (float)((double)endPos.z - startPos.z);
		double dx2 = (double)dirx * dirx, dz2 = (double)dirz * dirz;
		float rayLength = (float)System.Math.Sqrt((double)(float)(0.0 * 0.0 + dx2 + dz2));
		float nrm = -dirz;
		float sx = startPos.x, sy = startPos.y, sz = startPos.z;
		hitPolyFlags = 0;
		float[] pv = s_SimpleVerts;
		int cur = startRef;
		while (true)
		{
			if (!PassFilter(m, cur, filter)) { hitPolyFlags = m.flags[cur]; break; }
			float t0 = t;
			float segLength = (float)((1.0 - (double)t0) * rayLength);
			int nextRef = -1;
			float minFraction = 1f;
			int nv = m.nv[cur];
			for (int k = 0; k < nv; k++)
			{
				Vector3 v = PV(m, cur, k);
				pv[k * 3] = (float)((double)v.x - sx); pv[k * 3 + 1] = (float)((double)v.y - sy); pv[k * 3 + 2] = (float)((double)v.z - sz);
			}
			float prevSide = (float)((double)pv[(nv - 1) * 3 + 2] * dirx + (double)nrm * pv[(nv - 1) * 3]);
			for (int i = 0, j = nv - 1; i < nv; j = i++)
			{
				float side = (float)((double)pv[i * 3] * nrm + (double)pv[i * 3 + 2] * dirx);
				if (((double)prevSide > SIDE_EPS && 0f >= side) || (prevSide >= 0f && -SIDE_EPS > (double)side))
				{
					float a = (float)((double)pv[i * 3] * dirx + (double)pv[i * 3 + 2] * dirz);
					float b = (float)((double)pv[j * 3 + 2] * dirz + (double)pv[j * 3] * dirx);
					float q = (float)(((double)a * prevSide - (double)b * side) / ((double)prevSide - side));
					float frac = (float)((double)q / (double)(float)(dz2 + dx2));
					if ((double)minFraction > frac || (nextRef < 0 && frac == minFraction))
					{
						minFraction = frac;
						nextRef = -1;
						ushort nei = m.nei[cur * MaxVerts + j];
						if (nei != 0 && (nei & 0x8000) == 0) nextRef = nei - 1;
						hitNormal[0] = (float)((double)pv[i * 3 + 2] - pv[j * 3 + 2]);
						hitNormal[1] = 0f;
						hitNormal[2] = (float)((double)pv[j * 3] - pv[i * 3]);
						segLength = (float)(((double)frac - t0) * rayLength);
					}
				}
				prevSide = side;
			}
			totalCost = (float)((double)filter.AreaCost[m.area[cur] & 0x3F] * segLength + totalCost);
			if ((double)minFraction > SIMPLE_END)
			{
				t = 1f;
				hitNormal[0] = 0f; hitNormal[1] = 0f; hitNormal[2] = 0f;
				return DT_SUCCESS;
			}
			if (0f > minFraction) minFraction = 0f;
			t = minFraction;
			if (nextRef < 0) break;
			cur = nextRef;
		}
		float hx = hitNormal[0], hy = hitNormal[1], hz = hitNormal[2];
		double s = (double)(float)((double)hy * hy) + (double)(float)((double)hx * hx);
		s += (double)(float)((double)hz * hz);
		float hl = (float)System.Math.Sqrt((double)(float)s);
		float hinv = (float)(1.0 / hl);
		hitNormal[0] = (float)((double)hx * hinv);
		hitNormal[1] = (float)((double)hy * hinv);
		hitNormal[2] = (float)((double)hz * hinv);
		return DT_SUCCESS;
	}

	public static int MergeCorridorStartShortcut(int[] path, int npath, int maxPath, int[] visited, int nvisited)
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
		int req = furthestVisited;
		if (req <= 0) return npath;
		int orig = furthestPath;
		int size = System.Math.Max(0, npath - orig);
		if (req + size > maxPath) size = maxPath - req;
		if (size != 0) System.Array.Copy(path, orig, path, req, size);
		for (int i = 0; i < req; ++i) path[i] = visited[i];
		return req + size;
	}

	static readonly int[] s_VisRes = new int[OptimizeVisMaxRes];
	static readonly float[] s_VisHitPos = new float[3], s_VisNorm = new float[3];

	public sealed partial class PathCorridor
	{
		// 4.2.1 dtPathCorridor::optimizePathVisibility
		public void OptimizePathVisibility(Vector3 next, float pathOptimizationRange, QueryFilter filter)
		{
			float dx = (float)((double)next.x - PosX), dz = (float)((double)next.z - PosZ);
			float dist = (float)System.Math.Sqrt((double)(float)((double)dx * dx + (double)dz * dz));
			if ((double)0.01f > dist) return;
			float d = (float)((double)dist + (double)0.01f);
			if (!((double)pathOptimizationRange > d)) d = pathOptimizationRange;
			float scale = (float)((double)pathOptimizationRange / d);
			float dy = (float)((double)next.y - PosY);
			Vector3 goal = new Vector3((float)((double)dx * scale + PosX), (float)((double)dy * scale + PosY),
				(float)((double)dz * scale + PosZ));
			float t;
			int nres;
			Raycast(Path[0], new Vector3(PosX, PosY, PosZ), goal, filter, out t, s_VisHitPos, s_VisNorm, s_VisRes, out nres,
				OptimizeVisMaxRes);
			if (nres > 1 && (double)t > VISIBLE_T)
				NPath = MergeCorridorStartShortcut(Path, NPath, MaxPath, s_VisRes, nres);
		}
	}
}
