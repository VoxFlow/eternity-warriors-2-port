// CD-006 corridor port, phase 3 (2026-11-18): the Unity 4.2.1 route search (Detour's sliced A*), ported from the 4.3.3 source and
// checked against the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA), on the shipped navmesh data held by EW2U4NavPolys.
// Not used by the game yet: phases 4-6 build the corridor, the crowd state and the switch on top of it (Reports/P3n/corridor/).
//
// Where 4.2.1 differs from the 4.3.3 source (the binary is the authority):
//  - updateSlicedFindPath has the neighbour update inline (4.3.3's updateNeighbourLink) and no dynamic off-mesh links;
//  - a failed getPortalPoints returns DT_FAILURE from the update at once, without changing the query status (4.3.3 skips the
//    neighbour); a parent polygon that no longer resolves sets DT_FAILURE;
//  - cost = GetCost(best pos, neighbour pos, best poly) + best cost, and for the goal + GetCost(neighbour pos, goal pos, neighbour
//    poly): GetCost = dtVdist * the filter's area cost of that poly (off-mesh cost modifiers: none in EW2);
//  - internal links (connectIntLinks): each polygon's chain runs in ascending edge order (edges walked down, each prepended).
// Precision (the editor's own instructions, read in updateSlicedFindPath, dtVdist, GetCost): every expression evaluated in double,
// rounded to float at each assignment and at each float return; comparisons in double against float constants widened to double
// (0.0001f, 0.05f, 0.95f, H_SCALE 0.999f). dtVdist: the squared length summed in double, rounded to float, square root, float.
// The dot product adds y, then x, then z, as the binary does. Written out with explicit (double) / (float) casts so Unity's Mono
// (wide float intermediates) and an IL2CPP player (float32) compute the same bits as the editor. Every float local is assigned
// through an explicit (float) cast: C#'s conv.r4 always narrows, while Unity's Mono may keep a plain float local double-wide.
// Judged against the editor by Inventory/probes/nav_emu/phase3_*.py (every node of every search, bit for bit).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public const uint DT_FAILURE = 0x80000000u, DT_SUCCESS = 0x40000000u, DT_IN_PROGRESS = 0x20000000u;
	public const uint DT_STATUS_DETAIL_MASK = 0x00ffffffu, DT_INVALID_PARAM = 0x8u, DT_BUFFER_TOO_SMALL = 0x10u;
	public const uint DT_OUT_OF_NODES = 0x20u, DT_PARTIAL_RESULT = 0x40u;
	const uint NODE_OPEN = 1, NODE_CLOSED = 2;
	const double H_SCALE = (double)0.999f;

	// connectIntLinks order: per polygon, its internal neighbours in ascending edge order (link chain of the 4.2.1 tile)
	static int[][] s_LinkTo, s_LinkEdge;
	static Mesh s_LinkMesh;

	static void EnsureLinks(Mesh m)
	{
		if (s_LinkMesh == m) return;
		s_LinkTo = new int[m.np][]; s_LinkEdge = new int[m.np][];
		for (int p = 0; p < m.np; p++)
		{
			int n = 0;
			int[] to = new int[MaxVerts], ed = new int[MaxVerts];
			if ((m.area[p] >> 6) != 1)
				for (int j = 0; j < m.nv[p]; j++)
				{
					ushort nei = m.nei[p * MaxVerts + j];
					if (nei != 0 && (nei & 0x8000) == 0) { to[n] = nei - 1; ed[n] = j; n++; }
				}
			System.Array.Resize(ref to, n); System.Array.Resize(ref ed, n);
			s_LinkTo[p] = to; s_LinkEdge[p] = ed;
		}
		s_LinkMesh = m;
	}

	// dtVdist as the editor computes it
	static float Vdist(float ax, float ay, float az, float bx, float by, float bz)
	{
		float dx = (float)(bx - ax), dy = (float)(by - ay), dz = (float)(bz - az);
		float s = (float)((double)dx * dx + (double)dy * dy + (double)dz * dz);
		return (float)System.Math.Sqrt(s);
	}

	// the 4.2.1 query filter (dtQueryFilter: area costs, include flags)
	public sealed class QueryFilter
	{
		public readonly float[] AreaCost = new float[32];
		public uint IncludeFlags = 0xffffffffu;
		public QueryFilter() { for (int i = 0; i < 32; i++) AreaCost[i] = 1f; }
	}

	// dtNavMeshQuery's node pool, open list and sliced find-path state (no allocation per search)
	public sealed class RouteQuery
	{
		readonly int m_MaxNodes;
		// dtNode: pos, cost, total, pidx (1-based, 0 = none), flags, id (polygon index)
		public readonly float[] PosX, PosY, PosZ, Cost, Total;
		public readonly int[] Pidx, Id;
		public readonly byte[] Flags;
		public int NodeCount;
		int[] m_NodeOfPoly = new int[0]; // dtNodePool lookup: polygon -> node index or -1 (stands for the hash table)
		readonly int[] m_Heap;
		int m_Size;
		Mesh m_Mesh;
		QueryFilter m_Filter;
		uint m_Status;
		int m_StartRef = -1, m_EndRef = -1, m_LastBest = -1;
		float m_LastBestCost, m_EndX, m_EndY, m_EndZ;

		public RouteQuery(int maxNodes)
		{
			m_MaxNodes = maxNodes;
			PosX = new float[maxNodes]; PosY = new float[maxNodes]; PosZ = new float[maxNodes];
			Cost = new float[maxNodes]; Total = new float[maxNodes];
			Pidx = new int[maxNodes]; Id = new int[maxNodes]; Flags = new byte[maxNodes];
			m_Heap = new int[maxNodes + 1];
		}

		void ClearPool(Mesh m)
		{
			if (m_NodeOfPoly.Length < m.np) m_NodeOfPoly = new int[m.np];
			for (int i = 0; i < m_NodeOfPoly.Length; i++) m_NodeOfPoly[i] = -1;
			NodeCount = 0;
		}

		int FindNode(int id) { return id >= 0 && id < m_NodeOfPoly.Length ? m_NodeOfPoly[id] : -1; }

		int GetNode(int id)
		{
			int i = m_NodeOfPoly[id];
			if (i >= 0) return i;
			if (NodeCount >= m_MaxNodes) return -1;
			i = NodeCount++;
			Id[i] = id; Cost[i] = 0f; Total[i] = 0f; Pidx[i] = 0; Flags[i] = 0;
			m_NodeOfPoly[id] = i;
			return i;
		}

		// dtNodeQueue (binary heap on total; comparisons as the editor: (double) of float totals)
		void BubbleUp(int i, int node)
		{
			int parent = (i - 1) / 2;
			while (i > 0 && (double)Total[m_Heap[parent]] > (double)Total[node])
			{
				m_Heap[i] = m_Heap[parent];
				i = parent;
				parent = (i - 1) / 2;
			}
			m_Heap[i] = node;
		}

		void TrickleDown(int i, int node)
		{
			int child = i * 2 + 1;
			while (child < m_Size)
			{
				if (child + 1 < m_Size && (double)Total[m_Heap[child]] > (double)Total[m_Heap[child + 1]]) child++;
				m_Heap[i] = m_Heap[child];
				i = child;
				child = i * 2 + 1;
			}
			BubbleUp(i, node);
		}

		int Pop() { int r = m_Heap[0]; m_Size--; TrickleDown(0, m_Heap[m_Size]); return r; }
		void Push(int node) { m_Size++; BubbleUp(m_Size - 1, node); }
		void Modify(int node) { for (int i = 0; i < m_Size; i++) if (m_Heap[i] == node) { BubbleUp(i, node); return; } }

		bool Valid(int p) { return m_Mesh != null && p >= 0 && p < m_Mesh.np; }
		bool PassPoly(int p) { return (m_Mesh.flags[p] & m_Filter.IncludeFlags) != 0 && (m_Mesh.area[p] >> 6) != 1; }
		float AreaCost(int p) { return m_Filter.AreaCost[m_Mesh.area[p] & 0x3f]; }

		// GetCost: dtVdist * the area cost of the polygon the segment lies in
		float GetCost(float ax, float ay, float az, float bx, float by, float bz, int poly)
		{
			return (float)((double)Vdist(ax, ay, az, bx, by, bz) * AreaCost(poly));
		}

		float Heuristic(int poly)
		{
			Vector3 c = ClosestPointOnPoly(m_Mesh, poly, new Vector3(m_EndX, m_EndY, m_EndZ));
			return (float)((double)Vdist(c.x, c.y, c.z, m_EndX, m_EndY, m_EndZ) * H_SCALE);
		}

		public uint InitSlicedFindPath(int startRef, int endRef, Vector3 startPos, Vector3 endPos, QueryFilter filter)
		{
			m_Status = DT_FAILURE; m_StartRef = startRef; m_EndRef = endRef; m_LastBest = -1; m_LastBestCost = 0f;
			m_EndX = endPos.x; m_EndY = endPos.y; m_EndZ = endPos.z; m_Filter = filter;
			m_Mesh = Ensure();
			if (m_Mesh == null || !Valid(startRef) || !Valid(endRef)) return DT_FAILURE | DT_INVALID_PARAM;
			EnsureLinks(m_Mesh);
			if (!PassPoly(startRef)) return DT_FAILURE;
			if (startRef == endRef) { m_Status = DT_SUCCESS; return DT_SUCCESS; }
			ClearPool(m_Mesh);
			m_Size = 0;
			float h = Heuristic(startRef);
			int s = GetNode(startRef);
			PosX[s] = startPos.x; PosY[s] = startPos.y; PosZ[s] = startPos.z;
			Cost[s] = 0f; Id[s] = startRef; Pidx[s] = 0; Flags[s] = (byte)NODE_OPEN; Total[s] = h;
			Push(s);
			m_LastBest = s; m_LastBestCost = h;
			m_Status = DT_IN_PROGRESS;
			return m_Status;
		}

		public uint UpdateSlicedFindPath(int maxIter, out int doneIters)
		{
			doneIters = 0;
			if ((m_Status & DT_IN_PROGRESS) == 0) return m_Status;
			if (m_Mesh != Ensure() || !Valid(m_StartRef) || !Valid(m_EndRef)) { m_Status = DT_FAILURE; return DT_FAILURE; }
			int iter = 0;
			while (iter < maxIter && m_Size > 0)
			{
				iter++;
				int best = Pop();
				Flags[best] = (byte)((Flags[best] & ~NODE_OPEN) | NODE_CLOSED);
				int bestRef = Id[best];
				if (bestRef == m_EndRef)
				{
					m_LastBest = best;
					m_Status = DT_SUCCESS | (m_Status & DT_STATUS_DETAIL_MASK);
					doneIters = iter;
					return m_Status;
				}
				int parentRef = -1;
				if (Pidx[best] != 0)
				{
					parentRef = Id[Pidx[best] - 1];
					if (!Valid(parentRef)) { m_Status = DT_FAILURE; doneIters = iter; return m_Status; }
				}
				int[] to = s_LinkTo[bestRef], ed = s_LinkEdge[bestRef];
				for (int li = 0; li < to.Length; li++)
				{
					int nref = to[li];
					if (nref == parentRef) continue;
					if (!PassPoly(nref)) continue;
					int nn = GetNode(nref);
					if (nn < 0) { m_Status |= DT_OUT_OF_NODES; continue; }
					if (Flags[nn] == 0)
					{
						// getPortalPoints of an internal link: the FIRST link of the chain that reaches nref (not necessarily
						// this one, if two edges join the same polygons), edge from vertex ed to vertex ed + 1 of the best polygon
						int first = 0;
						while (to[first] != nref) first++;
						int e = ed[first], e1 = e + 1 == m_Mesh.nv[bestRef] ? 0 : e + 1;
						Vector3 l = PV(m_Mesh, bestRef, e), r = PV(m_Mesh, bestRef, e1);
						float dlx = (float)(r.x - l.x), dly = (float)(r.y - l.y), dlz = (float)(r.z - l.z);
						float ddl = (float)((double)dlx * dlx + (double)dly * dly + (double)dlz * dlz);
						if ((double)ddl > (double)0.0001f)
						{
							float dpx = (float)(PosX[best] - l.x), dpy = (float)(PosY[best] - l.y), dpz = (float)(PosZ[best] - l.z);
							float dot = (float)((double)dpy * dly + (double)dpx * dlx + (double)dpz * dlz);
							float t = (float)((double)dot / ddl);
							if ((double)0.05f > (double)t) t = 0.05f;
							else if ((double)t > (double)0.95f) t = 0.95f;
							PosX[nn] = (float)((double)dlx * t + l.x);
							PosY[nn] = (float)((double)dly * t + l.y);
							PosZ[nn] = (float)((double)dlz * t + l.z);
						}
						else { PosX[nn] = l.x; PosY[nn] = l.y; PosZ[nn] = l.z; }
					}
					float heuristic = 0f;
					float cost = (float)((double)GetCost(PosX[best], PosY[best], PosZ[best], PosX[nn], PosY[nn], PosZ[nn], bestRef) + Cost[best]);
					if (nref == m_EndRef)
						cost = (float)((double)GetCost(PosX[nn], PosY[nn], PosZ[nn], m_EndX, m_EndY, m_EndZ, nref) + cost);
					else
						heuristic = Heuristic(nref);
					if ((double)m_LastBestCost > (double)heuristic) { m_LastBestCost = heuristic; m_LastBest = nn; }
					float total = (float)((double)cost + heuristic);
					uint f = Flags[nn];
					if ((f & NODE_OPEN) != 0 && !((double)total < (double)Total[nn])) continue;
					if ((f & NODE_CLOSED) != 0 && !((double)total < (double)Total[nn])) continue;
					Pidx[nn] = best + 1;
					Id[nn] = nref;
					f &= NODE_OPEN;
					Cost[nn] = cost;
					Total[nn] = total;
					if ((f & NODE_OPEN) != 0) { Flags[nn] = (byte)f; Modify(nn); }
					else { Flags[nn] = (byte)(f | NODE_OPEN); Push(nn); }
				}
			}
			if (m_Size == 0) m_Status = DT_SUCCESS | (m_Status & DT_STATUS_DETAIL_MASK);
			doneIters = iter;
			return m_Status;
		}

		// finalizeSlicedFindPath: reverses the parent links of the best node's chain in place (as the engine does), then stores it
		public uint FinalizeSlicedFindPath(int[] path, out int pathCount, int maxPath)
		{
			pathCount = 0;
			if ((m_Status & DT_FAILURE) != 0) { Reset(); return DT_FAILURE; }
			int n = 0;
			if (m_StartRef == m_EndRef) path[n++] = m_StartRef;
			else
			{
				if (Id[m_LastBest] != m_EndRef) m_Status |= DT_PARTIAL_RESULT;
				n = StoreReversed(m_LastBest, path, maxPath);
			}
			uint details = m_Status & DT_STATUS_DETAIL_MASK;
			Reset();
			pathCount = n;
			return DT_SUCCESS | details;
		}

		// finalizeSlicedFindPathPartial: the route to the furthest polygon of 'existing' the search visited
		public uint FinalizeSlicedFindPathPartial(int[] existing, int existingSize, int[] path, out int pathCount, int maxPath)
		{
			pathCount = 0;
			if (existingSize == 0) return DT_FAILURE;
			if ((m_Status & DT_FAILURE) != 0) { Reset(); return DT_FAILURE; }
			int n = 0;
			if (m_StartRef == m_EndRef) path[n++] = m_StartRef;
			else
			{
				int node = -1;
				for (int i = existingSize - 1; i >= 0; i--) { node = FindNode(existing[i]); if (node >= 0) break; }
				if (node < 0) return DT_FAILURE;
				n = StoreReversed(node, path, maxPath);
			}
			uint details = m_Status & DT_STATUS_DETAIL_MASK;
			Reset();
			pathCount = n;
			return DT_SUCCESS | details;
		}

		int StoreReversed(int node, int[] path, int maxPath)
		{
			int prev = -1;
			do { int next = Pidx[node] - 1; Pidx[node] = prev + 1; prev = node; node = next; } while (node >= 0);
			int n = 0;
			node = prev;
			do
			{
				path[n++] = Id[node];
				if (n >= maxPath) { m_Status |= DT_BUFFER_TOO_SMALL; break; }
				node = Pidx[node] - 1;
			} while (node >= 0);
			return n;
		}

		void Reset() { m_Status = 0; m_StartRef = m_EndRef = m_LastBest = -1; m_LastBestCost = 0f; m_Filter = null; }
	}
}
