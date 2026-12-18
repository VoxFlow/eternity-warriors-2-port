// CD-006 corridor port, phase 5b-1 (2026-11-24): the path half of the Unity 4.2.1 dtCrowd::update before steering (sections A-F of
// Reports/P3n/corridor/PHASE5B_PLAN.md), read from the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA / idalib):
// dtCrowd::update 0xA550C0 up to 0xA5607B, dtProximityGrid (init 0xA5BA40, resetCellSize 0xA5B3D0, addItem 0xA5B450, queryItems
// 0xA5B700), dtCrowd::CollectNeighbourObstacles 0xA543A0 with addNeighbour 0xA54220, dtLocalBoundary (reset 0xA58900, addSegment
// 0xA58930, update 0xA58A50), dtNavMeshQuery::findLocalNeighbourhood 0xA50390 (the 64-node tiny pool, dtOverlapPolyPoly2D
// 0xA47020), getPolyWallSegments 0xA4D350 (insertInterval 0xA4D2E0), dtCrowd::TryResizeProximityGrid 0xA53F10. Not used by the
// game yet (steering 5b-2, avoidance 5b-3, the rest of the update 5b-4).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5b1.sh against the 4.2.1 editor (phase5b1_compare.py, port mutants).
//
// The 4.2.1 rules (the binary is the authority; 4.3.3 restructured this into job functions):
//  - the agent list: the active agents in slot order (m_activeAgents is rebuilt every update); updateMoveRequest, then
//    updateTopologyOptimization;
//  - the grid: cell size = the largest (float)(2|vel.x| + 2 radius) and (float)(2|vel.z| + 2 radius) over the agents (and the
//    active simple obstacles: none in EW2); every agent is inserted with its velocity-swept box (npos, npos + 2 vel, +- radius) as
//    item = its list index; cells are (int)floor((float)(b * invCellSize)); a cell's items are a hash bucket list (73856093 x ^
//    19349663 y, newest first); the item pool is 4 x (agents before the last ReserveAgents + 4 simple obstacles) long, so a full
//    pool drops the rest of an agent's cells and every later agent (4.2.1 behaviour);
//  - neighbours (agents not off-mesh with DT_CROWD_OBSTACLE_AVOIDANCE): the grid items overlapping the agent's swept box (64,
//    first-seen order, no repeats), not itself, priority >= its own, vertical overlap; distance 0 when the gap (center distance
//    - both radii) is below 1e-5, else gap * distance / (relative velocity . offset), kept only when 0..2; sorted by it (8);
//  - the local boundary: reset when the corridor's first and last polygons are the same or the first corner is an end /
//    off-mesh corner; else updated from the agent's first polygon when the agent is a quarter of (2 |vel| + radius) from its
//    center: findLocalNeighbourhood (16), each polygon's wall segments (18) that have no passable neighbour, kept within range,
//    sorted by distance (8);
//  - corners (walking agents): findCorners (4); with DT_CROWD_OPTIMIZE_VIS, one corner -> optimizePathVisibility toward it; two or
//    more -> only when a simpleRaycast to corner 1 reaches it (t = 1) and the costs to corner 0 plus corner 0 -> corner 1 exceed
//    the direct cost (Unity's, not in 4.3.3), toward corner 1; the range is the 2D distance;
//  - validateLocalPath for every agent; the off-mesh trigger (EW2 has no off-mesh links: an agent in state 3 returns to 1).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public const int CrowdMaxNeis = 8, BoundaryMaxSegs = 8, ProxMaxIds = 64, LocalMaxPolys = 16, WallMaxSegs = 18;
	public const uint DT_CROWD_OBSTACLE_AVOIDANCE = 2u, DT_CROWD_OPTIMIZE_VIS = 8u;
	public const int CrowdMaxSimpleObstacles = 4;

	public partial class CrowdAgent
	{
		public float Radius, Height, MaxAcceleration, MaxSpeed;
		public int Priority;
		public byte ObstacleAvoidanceType;
		public float VelX, VelY, VelZ;
		public readonly int[] NeiIdx = new int[CrowdMaxNeis];
		public readonly float[] NeiDist = new float[CrowdMaxNeis];
		public int NNeis;
		public float BCX = float.MaxValue, BCY = float.MaxValue, BCZ = float.MaxValue;   // dtLocalBoundary m_center
		public readonly float[] BSeg = new float[BoundaryMaxSegs * 6];
		public readonly float[] BSegD = new float[BoundaryMaxSegs];
		public int BNSegs;

		public void ResetBoundary() { BCX = BCY = BCZ = float.MaxValue; BNSegs = 0; }
	}

	// 4.2.1 dtProximityGrid
	public sealed class ProximityGrid
	{
		public float InvX = 1f, InvY = 1f;
		public ushort[] Buckets;
		public int BucketsSize, PoolHead, PoolSize;
		public ushort[] ItemId, ItemNext;
		public short[] ItemX, ItemY;
		public int B0 = 0xFFFF, B1 = 0xFFFF, B2 = -65535, B3 = -65535;

		public bool Init(int poolSize)
		{
			uint v = (uint)(poolSize - 1);
			v |= v >> 1; v |= v >> 2; v |= v >> 4; v |= v >> 8; v |= v >> 16;
			BucketsSize = (int)v + 1;
			Buckets = new ushort[BucketsSize];
			PoolSize = poolSize;
			ItemId = new ushort[poolSize]; ItemNext = new ushort[poolSize]; ItemX = new short[poolSize]; ItemY = new short[poolSize];
			for (int i = 0; i < BucketsSize; i++) Buckets[i] = 0xFFFF;
			B0 = 0xFFFF; B1 = 0xFFFF; B2 = -65535; B3 = -65535;
			PoolHead = 0; InvX = 1f; InvY = 1f;
			return true;
		}

		public void ResetCellSize(float sizeX, float sizeY)
		{
			for (int i = 0; i < BucketsSize; i++) Buckets[i] = 0xFFFF;
			InvX = (float)(1.0 / sizeX);
			B0 = 0xFFFF; B1 = 0xFFFF; PoolHead = 0; B2 = -65535; B3 = -65535;
			InvY = (float)(1.0 / sizeY);
		}

		static int Cell(float b, float inv) { return (int)System.Math.Floor((double)(float)((double)b * inv)); }
		int Hash(int x, int y) { return (BucketsSize - 1) & unchecked(73856093 * x ^ 19349663 * y); }

		public void AddItem(ushort id, float[] b)
		{
			int minx = Cell(b[0], InvX), miny = Cell(b[1], InvY), maxx = Cell(b[2], InvX), maxy = Cell(b[3], InvY);
			if (B0 >= minx) B0 = minx;
			if (B1 >= miny) B1 = miny;
			if (B2 <= maxx) B2 = maxx;
			if (B3 <= maxy) B3 = maxy;
			for (int y = miny; y <= maxy; ++y)
				for (int x = minx; x <= maxx; ++x)
				{
					if (PoolHead >= PoolSize) return;
					int h = Hash(x, y);
					ushort idx = (ushort)PoolHead++;
					ItemId[idx] = id; ItemX[idx] = (short)x; ItemY[idx] = (short)y;
					ItemNext[idx] = Buckets[h];
					Buckets[h] = idx;
				}
		}

		public int QueryItems(float[] b, ushort[] ids, int maxIds)
		{
			int minx = System.Math.Max(Cell(b[0], InvX), B0), miny = System.Math.Max(Cell(b[1], InvY), B1);
			int maxx = System.Math.Min(Cell(b[2], InvX), B2), maxy = System.Math.Min(Cell(b[3], InvY), B3);
			int n = 0;
			for (int y = miny; y <= maxy; ++y)
				for (int x = minx; x <= maxx; ++x)
				{
					ushort idx = Buckets[Hash(x, y)];
					while (idx != 0xFFFF)
					{
						ushort cur = idx;
						idx = ItemNext[cur];
						if (ItemX[cur] == x && ItemY[cur] == y)
						{
							ushort id = ItemId[cur];
							int i = 0;
							while (i < n && ids[i] != id) i++;
							if (i == n)
							{
								ids[n++] = id;
								if (n == maxIds) return n;
							}
						}
					}
				}
			return n;
		}
	}

	// addNeighbour (0xA54220): sorted by dist, a new one before equal ones, at most maxNeis
	static int AddNeighbour(int idx, float dist, int[] neiIdx, float[] neiDist, int nneis, int maxNeis)
	{
		int slot;
		if (nneis == 0) slot = 0;
		else if ((double)dist < (double)neiDist[nneis - 1])
		{
			int i = 0;
			while (i < nneis && !((double)neiDist[i] >= (double)dist)) i++;
			int n = System.Math.Min(nneis - i, maxNeis - (i + 1));
			for (int k = n - 1; k >= 0; k--) { neiIdx[i + 1 + k] = neiIdx[i + k]; neiDist[i + 1 + k] = neiDist[i + k]; }
			slot = i;
		}
		else
		{
			if (nneis >= maxNeis) return maxNeis;
			slot = nneis;
		}
		neiIdx[slot] = idx; neiDist[slot] = dist;
		return nneis + 1 < maxNeis ? nneis + 1 : maxNeis;
	}

	static float SweptMin(float p, float v, float r) { float e = (float)((double)v * 2.0 + p); float m = (double)e <= (double)p ? e : p; return (float)((double)m - r); }
	static float SweptMax(float p, float v, float r) { float e = (float)((double)v * 2.0 + p); float m = (double)p <= (double)e ? e : p; return (float)((double)r + m); }

	// dtOverlapPolyPoly2D (0xA47020), verts as x,y,z triples
	static bool OverlapPolyPoly2D(float[] a, int na, float[] b, int nb)
	{
		for (int pass = 0; pass < 2; pass++)
		{
			float[] e = pass == 0 ? a : b;
			int ne = pass == 0 ? na : nb;
			for (int i = 0, j = ne - 1; i < ne; j = i++)
			{
				float nx = (float)((double)e[i * 3 + 2] - e[j * 3 + 2]);
				float nz = -(float)((double)e[i * 3] - e[j * 3]);
				float amin, amax, bmin, bmax;
				Project(a, na, nx, nz, out amin, out amax);
				Project(b, nb, nx, nz, out bmin, out bmax);
				if ((double)amin + (double)0.0001f > bmax || (double)bmin > (double)amax - (double)0.0001f) return false;
			}
		}
		return true;
	}

	static void Project(float[] p, int n, float nx, float nz, out float mn, out float mx)
	{
		mn = mx = (float)((double)p[0] * nx + (double)p[2] * nz);
		for (int i = 1; i < n; i++)
		{
			float d = (float)((double)p[i * 3] * nx + (double)p[i * 3 + 2] * nz);
			if ((double)d <= (double)mn) mn = d;
			if ((double)mx <= (double)d) mx = d;
		}
	}

	static readonly int[] s_LnStack = new int[48];
	static readonly float[] s_LnPa = new float[MaxVerts * 3], s_LnPb = new float[MaxVerts * 3];

	// 4.2.1 dtNavMeshQuery::findLocalNeighbourhood (0xA50390), resultParent null
	static int FindLocalNeighbourhood(Mesh m, int startRef, Vector3 c, float radius, QueryFilter filter, int[] result, int maxResult)
	{
		if (startRef < 0 || startRef >= m.np) return 0;
		EnsureLinks(m);
		s_TinyCount = 0;   // dtNodePool::clear of the query's tiny pool (64, shared with moveAlongSurface)
		int s0 = TinyGetNode(startRef);
		s_TinyClosed[s0] = true;
		int nstack = 1;
		s_LnStack[0] = s0;
		float radiusSqr = (float)((double)radius * radius);
		int n = 0;
		if (maxResult > 0) { result[0] = startRef; n = 1; }
		while (true)
		{
			int curNode = s_LnStack[0];
			for (int k = 1; k < nstack; k++) s_LnStack[k - 1] = s_LnStack[k];
			nstack--;
			int cur = s_TinyId[curNode];
			for (int e = 0; e < m.nv[cur]; e++)   // the links of an internal-only tile, in edge order (EnsureLinks)
			{
				ushort nei = m.nei[cur * MaxVerts + e];
				if (nei == 0 || (nei & 0x8000) != 0) continue;
				int nb = nei - 1;
				int node = TinyGetNode(nb);
				if (node < 0 || s_TinyClosed[node]) continue;
				if ((m.area[nb] & 0xC0) == 0x40 || (m.flags[nb] & filter.IncludeFlags) == 0) continue;
				Vector3 va, vb;
				byte tt;
				if (!GetPortalPoints(m, cur, nb, out va, out vb, out tt)) continue;
				float ts;
				if (!((double)DistPtSegSqr2D(c, va, vb, out ts) <= (double)radiusSqr)) continue;
				s_TinyClosed[node] = true;
				int npa = CollectVertices(m, nb, s_LnPa);
				bool overlap = false;
				for (int k = 0; k < n && !overlap; k++)
				{
					if (Linked(m, cur, result[k])) continue;
					int npb = CollectVertices(m, result[k], s_LnPb);
					if (OverlapPolyPoly2D(s_LnPa, npa, s_LnPb, npb)) overlap = true;
				}
				if (overlap) continue;
				if (n < maxResult) result[n++] = nb;
				if (nstack < 48) s_LnStack[nstack++] = node;
			}
			if (nstack == 0) break;
		}
		return n;
	}

	static readonly float[] s_WSeg = new float[WallMaxSegs * 6];
	static readonly int[] s_WRef = new int[WallMaxSegs];

	// 4.2.1 dtNavMeshQuery::getPolyWallSegments (0xA4D350) with segmentRefs (storePortals): every edge; an internal edge as it is
	// (its neighbour, or -1); a tile-border edge (0x8000, no links on a one-tile mesh) as the interval 0..255 of the edge
	static int GetPolyWallSegments(Mesh m, int p, float[] segs, int[] refs, int maxSegs)
	{
		int n = 0, nv = m.nv[p];
		for (int i = 0, j = nv - 1; i < nv; j = i++)
		{
			ushort nei = m.nei[p * MaxVerts + j];
			Vector3 vj = PV(m, p, j), vi = PV(m, p, i);
			if ((nei & 0x8000) == 0)
			{
				if (n >= maxSegs) continue;
				segs[n * 6] = vj.x; segs[n * 6 + 1] = vj.y; segs[n * 6 + 2] = vj.z;
				segs[n * 6 + 3] = vi.x; segs[n * 6 + 4] = vi.y; segs[n * 6 + 5] = vi.z;
				refs[n++] = nei != 0 ? nei - 1 : NullRef;
				continue;
			}
			// the sentinels (-1, 0) and (255, 256): one wall from tmax 0 to tmin 255
			if (n >= maxSegs) continue;
			Lerp(vj, vi, (float)(0.0 / 255.0), segs, n * 6);
			Lerp(vj, vi, (float)(255.0 / 255.0), segs, n * 6 + 3);
			refs[n++] = NullRef;
		}
		return n;
	}

	static void Lerp(Vector3 a, Vector3 b, float t, float[] dst, int o)
	{
		dst[o] = (float)(((double)b.x - a.x) * t + a.x);
		dst[o + 1] = (float)(((double)b.y - a.y) * t + a.y);
		dst[o + 2] = (float)(((double)b.z - a.z) * t + a.z);
	}

	// dtLocalBoundary::addSegment (0xA58930)
	static void AddBoundarySegment(CrowdAgent ag, float dist, float[] s, int o)
	{
		int slot;
		int n = ag.BNSegs;
		if (n == 0) slot = 0;
		else if ((double)dist >= (double)ag.BSegD[n - 1])
		{
			if (n >= BoundaryMaxSegs) return;
			slot = n;
		}
		else
		{
			int i = 0;
			while (i < n && !((double)ag.BSegD[i] >= (double)dist)) i++;
			if (i == n) return;
			int cnt = System.Math.Min(n - i, BoundaryMaxSegs - (i + 1));
			for (int k = cnt - 1; k >= 0; k--)
			{
				ag.BSegD[i + 1 + k] = ag.BSegD[i + k];
				System.Array.Copy(ag.BSeg, (i + k) * 6, ag.BSeg, (i + 1 + k) * 6, 6);
			}
			slot = i;
		}
		ag.BSegD[slot] = dist;
		System.Array.Copy(s, o, ag.BSeg, slot * 6, 6);
		if (ag.BNSegs < BoundaryMaxSegs) ag.BNSegs++;
	}

	static readonly int[] s_Locals = new int[LocalMaxPolys];

	// 4.2.1 dtLocalBoundary::update (0xA58A50)
	static void UpdateBoundary(CrowdAgent ag, int r, Vector3 pos, float range)
	{
		if (r == NullRef) { ag.ResetBoundary(); return; }
		Mesh m = Ensure();
		ag.BCX = pos.x; ag.BCY = pos.y; ag.BCZ = pos.z;
		int nlocals = FindLocalNeighbourhood(m, r, pos, range, ag.Filter, s_Locals, LocalMaxPolys);
		ag.BNSegs = 0;
		float range2 = (float)((double)range * range);
		for (int j = 0; j < nlocals; j++)
		{
			int nsegs = GetPolyWallSegments(m, s_Locals[j], s_WSeg, s_WRef, WallMaxSegs);
			for (int k = 0; k < nsegs; k++)
			{
				int nr = s_WRef[k];
				if (nr != NullRef && PassFilter(m, nr, ag.Filter)) continue;
				float t;
				float d = DistPtSegSqr2D(pos, new Vector3(s_WSeg[k * 6], s_WSeg[k * 6 + 1], s_WSeg[k * 6 + 2]),
					new Vector3(s_WSeg[k * 6 + 3], s_WSeg[k * 6 + 4], s_WSeg[k * 6 + 5]), out t);
				if ((double)d <= (double)range2) AddBoundarySegment(ag, d, s_WSeg, k * 6);
			}
		}
	}

	public sealed partial class CrowdPath
	{
		public ProximityGrid Grid;
		public CrowdAgent[] ActiveAgents = new CrowdAgent[0];
		public int ActiveAgentCount;
		static readonly float[] s_B = new float[4];
		static readonly ushort[] s_Ids = new ushort[ProxMaxIds];
		static readonly float[] s_Norm = new float[3];

		// dtCrowd::TryResizeProximityGrid (0xA53F10), called by ReserveAgents before m_maxAgents grows
		void ResizeGrid(int oldMaxAgents)
		{
			var g = new ProximityGrid();
			if (g.Init(4 * (oldMaxAgents + CrowdMaxSimpleObstacles))) Grid = g;
		}

		// dtCrowd::CollectNeighbourObstacles (0xA543A0)
		void CollectNeighbours(CrowdAgent ag, int activeCount)
		{
			s_B[0] = SweptMin(ag.NPosX, ag.VelX, ag.Radius); s_B[1] = SweptMin(ag.NPosZ, ag.VelZ, ag.Radius);
			s_B[2] = SweptMax(ag.NPosX, ag.VelX, ag.Radius); s_B[3] = SweptMax(ag.NPosZ, ag.VelZ, ag.Radius);
			int nids = Grid.QueryItems(s_B, s_Ids, ProxMaxIds);
			float maxH = (float)((double)ag.Height + ag.NPosY);
			int n = 0;
			for (int i = 0; i < nids; i++)
			{
				int id = s_Ids[i];
				if (id >= activeCount) continue;   // simple obstacles: none active in EW2
				CrowdAgent o = ActiveAgents[id];
				if (o == ag || o.Priority < ag.Priority) continue;
				float oy = o.NPosY, top = (float)((double)oy + o.Height);
				if ((double)oy > (double)maxH || (double)ag.NPosY > (double)top) continue;
				float dx = (float)((double)ag.NPosX - o.NPosX), dz = (float)((double)ag.NPosZ - o.NPosZ);
				float d = (float)System.Math.Sqrt((double)(float)((double)dx * dx + (double)dz * dz));
				float gap = (float)((double)d - o.Radius - ag.Radius);
				float dist;
				if ((double)gap >= (double)0.00001f)
				{
					float ox = (float)((double)o.NPosX - ag.NPosX), oz = (float)((double)o.NPosZ - ag.NPosZ);
					float rvz = (float)((double)ag.VelZ - o.VelZ), rvx = (float)((double)ag.VelX - o.VelX);
					float den = (float)((double)rvz * oz + (double)rvx * ox);
					dist = (float)((double)gap * d / den);
					if ((double)dist < 0.0 || (double)dist > 2.0) continue;
				}
				else dist = 0f;
				n = AddNeighbour(id, dist, ag.NeiIdx, ag.NeiDist, n, CrowdMaxNeis);
			}
			ag.NNeis = n;
		}

		// dtCrowd::update (0xA550C0) sections A-F, up to 0xA5607B (before steering)
		public void UpdatePathHalf(float dt)
		{
			int count = 0;
			if (ActiveAgents.Length < MaxAgents) ActiveAgents = new CrowdAgent[MaxAgents];
			for (int i = 0; i < MaxAgents; i++) if (Agents[i].Active && count < MaxAgents) ActiveAgents[count++] = Agents[i];
			ActiveAgentCount = count;
			if (count == 0) return;
			UpdateMoveRequest(dt);
			UpdateTopologyOptimization(ActiveAgents, count, dt, NavQuery);
			// B: the grid
			int nag = System.Math.Min(count, 0xFFFF);
			float sx = 0f, sy = 0f;
			for (int i = 0; i < nag; i++)
			{
				CrowdAgent a = ActiveAgents[i];
				double r2 = (double)a.Radius * 2.0;
				float cx = (float)((double)System.Math.Abs(a.VelX) * 2.0 + r2), cy = (float)((double)System.Math.Abs(a.VelZ) * 2.0 + r2);
				if ((double)sx <= (double)cx) sx = cx;
				if ((double)sy <= (double)cy) sy = cy;
			}
			Grid.ResetCellSize(sx, sy);
			for (int i = 0; i < nag; i++)
			{
				CrowdAgent a = ActiveAgents[i];
				s_B[0] = SweptMin(a.NPosX, a.VelX, a.Radius); s_B[1] = SweptMin(a.NPosZ, a.VelZ, a.Radius);
				s_B[2] = SweptMax(a.NPosX, a.VelX, a.Radius); s_B[3] = SweptMax(a.NPosZ, a.VelZ, a.Radius);
				Grid.AddItem((ushort)i, s_B);
			}
			// C: neighbours, then the local boundary
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				if (a.State != CrowdStateOffMesh && (a.UpdateFlags & DT_CROWD_OBSTACLE_AVOIDANCE) != 0) CollectNeighbours(a, count);
			}
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				if (a.State == CrowdStateOffMesh || (a.UpdateFlags & DT_CROWD_OBSTACLE_AVOIDANCE) == 0) continue;
				PathCorridor c = a.Corridor;
				int last = c.NPath != 0 ? c.Path[c.NPath - 1] : NullRef, first = c.NPath != 0 ? c.Path[0] : NullRef;
				if (last == first || (a.NCorners != 0 && (a.CornerFlags[0] & 6) != 0)) { a.ResetBoundary(); continue; }
				float speed = (float)System.Math.Sqrt((double)(float)((double)a.VelX * a.VelX + (double)a.VelY * a.VelY + (double)a.VelZ * a.VelZ));
				float range = (float)((double)speed * 2.0 + a.Radius);
				float q = (float)((double)range * 0.25);
				float ddx = (float)((double)a.BCX - a.NPosX), ddz = (float)((double)a.BCZ - a.NPosZ);
				if ((double)(float)((double)q * q) <= (double)(float)((double)ddx * ddx + (double)ddz * ddz))
					UpdateBoundary(a, first, new Vector3(a.NPosX, a.NPosY, a.NPosZ), range);
			}
			// D: corners and visibility
			float t = 0f, cDirect = 0f, c0 = 0f, c01 = 0f;
			uint fl = 0;
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				if (a.State != CrowdStateWalking) continue;
				PathCorridor c = a.Corridor;
				int nc = c.FindCorners(a.CornerVerts, a.CornerFlags, a.CornerPolys, MaxCorners);
				a.NCorners = nc;
				if (nc == 0 || (a.UpdateFlags & DT_CROWD_OPTIMIZE_VIS) == 0) continue;
				int w = 0;
				Vector3 pos = new Vector3(c.PosX, c.PosY, c.PosZ);
				Vector3 v0 = new Vector3(a.CornerVerts[0], a.CornerVerts[1], a.CornerVerts[2]);
				if (nc > 1)
				{
					w = 3;
					Vector3 v1 = new Vector3(a.CornerVerts[3], a.CornerVerts[4], a.CornerVerts[5]);
					SimpleRaycast(c.Path[0], pos, v1, a.Filter, ref t, s_Norm, ref fl, ref cDirect);
					if ((double)t != 1.0) continue;
					SimpleRaycast(c.Path[0], pos, v0, a.Filter, ref t, s_Norm, ref fl, ref c0);
					SimpleRaycast(a.CornerPolys[0], v0, v1, a.Filter, ref t, s_Norm, ref fl, ref c01);
					if ((double)(float)((double)c01 + c0) <= (double)cDirect) continue;
				}
				float tx = a.CornerVerts[w], tz = a.CornerVerts[w + 2];
				float dx = (float)((double)tx - c.PosX), dz = (float)((double)tz - c.PosZ);
				c.OptimizePathVisibility(new Vector3(tx, a.CornerVerts[w + 1], tz),
					(float)System.Math.Sqrt((double)(float)((double)dx * dx + (double)dz * dz)), a.Filter);
			}
			// E: validateLocalPath; F: no off-mesh links in EW2 (state 3 -> 1)
			for (int k = 0; k < count; k++) ValidateLocalPath(ActiveAgents[k]);
			for (int k = 0; k < count; k++) if (ActiveAgents[k].State == 3) ActiveAgents[k].State = CrowdStateWalking;
		}
	}
}
