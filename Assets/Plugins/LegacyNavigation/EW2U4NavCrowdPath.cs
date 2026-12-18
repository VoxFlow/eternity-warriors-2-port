// CD-006 corridor port, phase 5a (2026-11-24): the Unity 4.2.1 crowd's path state, read from the 4.2.1 WINDOWS EDITOR binary
// (Unity.exe + Unity.pdb, IDA): dtPathQueue (constructor 0xA5B290, init 0xA5AF00, request 0xA5B0B0, update 0xA5AF90,
// getRequestStatus 0xA5B160, getPathResult 0xA5B320, setStaleInProgress 0xA5B1A0) and dtCrowd's move requests and agent path
// calls (requestMoveTarget 0xA532F0, adjustMoveTarget 0xA533E0, updateMoveRequest 0xA53900, resetAgentPath 0xA53620,
// setAgentPath 0xA536A0, markPathStale 0xA53DA0, validateLocalPath 0xA53E20, moveAgent 0xA534F0, updateAgentPosition 0xA53270,
// stopAgent / resumeAgent 0xA53560 / 0xA53590). Not used by the game yet (dtCrowd::update's path half is phase 5b, the
// NavMeshAgent glue 5c).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5a.sh against the 4.2.1 editor (phase5a_compare.py, port mutants).
//
// Where 4.2.1 differs from the 4.3.3 source (the binary is the authority):
//  - the path queue has 8 slots; a slot keeps a finished result for 2 more updates (keepAlive > 2 frees it); a slot's time stamp
//    is the navmesh's when its search starts, and setStaleInProgress (Unity's) zeroes it for an unfinished one; request takes
//    the first free slot in index order; handles run from 1 (0xFFFFFFFF is handed out once, then 1 again);
//  - update walks the 8 slots from queueHead; an unstarted slot inits its search, a running one gets the iterations left, a
//    successful one finalises with the full variant; it stops, without advancing queueHead, when the iterations run out;
//  - updateMoveRequest (Unity's rewrite): an adjust on a pending request moves its own target along the surface from its last
//    temp polygon (16 polygons) and merges them into temp (32); a requesting agent asks the queue for a path from its corridor's
//    first polygon and corridor position, and on a handle its corridor becomes that one polygon with the target at its position;
//    an adjust request (state 4) moves the corridor's target (moveTargetPosition) and is valid at once. After the queue update a
//    waiting request reads its status: a failure (or no slot) invalidates the corridor; a success takes the path (256), sets the
//    corridor's time stamp from the slot, merges temp when it has more than 1 polygon, and is valid only when the path starts at
//    the corridor's last polygon; the corridor's polygons before it are prefixed (the total capped at 256); the target is the
//    request's position, or its closest point on the last polygon when the path ends elsewhere; partial when the status has
//    DT_PARTIAL_RESULT. A request that is valid or failed (state <= 1) is removed, in order;
//  - setAgentPath (Unity's): see SetAgentPath; resetAgentPath keeps the move request in the list (pendingRequest false: the next
//    update drops it); markPathStale (Unity's) marks the corridor stale only when it has corners, more than 1 polygon or a partial
//    path, and the agent's queued search stale; validateLocalPath (Unity's) re-checks the corridor's polygons up to the first
//    corner's polygon (or the 2nd polygon) and sets the valid flag to the result.
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public const int PathQueueSlots = 8, PathQueueMaxPath = 256, PathQueueNodes = 4096, CrowdQueryNodes = 512;
	public const int CrowdMaxItersPerUpdate = 100, CrowdMaxPathResult = 256, MoveRequestMaxTemp = 32, MaxCorners = 4;
	public const byte MR_NONE = 0, MR_VALID = 1, MR_REQUESTING = 2, MR_WAITING = 3, MR_ADJUST = 4;
	public const byte CrowdStateInvalid = 0, CrowdStateOffMesh = 2;

	public sealed class PathQuery
	{
		public uint Ref;
		public float SX, SY, SZ, EX, EY, EZ;
		public int StartRef = NullRef, EndRef = NullRef;
		public int[] Path;
		public int NPath;
		public uint Status;
		public int KeepAlive;
		public uint TimeStamp;
		public readonly QueryFilter Filter = new QueryFilter();
	}

	// 4.2.1 dtPathQueue
	public sealed class PathQueue
	{
		public readonly PathQuery[] Queue = new PathQuery[PathQueueSlots];
		public uint NextHandle = 1;
		public int MaxPathSize;
		public uint QueueHead;
		public RouteQuery Query;

		public PathQueue() { for (int i = 0; i < PathQueueSlots; i++) Queue[i] = new PathQuery(); }

		public bool Init(int maxPathSize, int maxSearchNodeCount)
		{
			Query = new RouteQuery(maxSearchNodeCount);
			MaxPathSize = maxPathSize;
			for (int i = 0; i < PathQueueSlots; i++) { Queue[i].Ref = 0; Queue[i].Path = new int[maxPathSize]; }
			QueueHead = 0;
			return true;
		}

		public uint Request(int startRef, int endRef, Vector3 startPos, Vector3 endPos, QueryFilter filter)
		{
			int slot = -1;
			for (int i = 0; i < PathQueueSlots; i++) if (Queue[i].Ref == 0) { slot = i; break; }
			if (slot == -1) return 0;
			uint r = NextHandle++;
			if (r == 0xFFFFFFFFu) NextHandle = 1;
			PathQuery q = Queue[slot];
			q.Ref = r;
			q.SX = startPos.x; q.SY = startPos.y; q.SZ = startPos.z; q.StartRef = startRef;
			q.EX = endPos.x; q.EY = endPos.y; q.EZ = endPos.z; q.EndRef = endRef;
			q.Status = 0; q.NPath = 0;
			System.Array.Copy(filter.AreaCost, q.Filter.AreaCost, 32);
			q.Filter.IncludeFlags = filter.IncludeFlags;
			q.KeepAlive = 0;
			return r;
		}

		public void Update(int maxIters)
		{
			int iterCount = maxIters;
			for (int i = 0; i < PathQueueSlots; ++i)
			{
				PathQuery q = Queue[QueueHead & 7];
				if (q.Ref != 0)
				{
					if ((q.Status & DT_SUCCESS) != 0 || (q.Status & DT_FAILURE) != 0)
					{
						if (++q.KeepAlive > 2) { q.Ref = 0; q.Status = 0; }
					}
					else
					{
						if (q.Status == 0)
						{
							q.Status = Query.InitSlicedFindPath(q.StartRef, q.EndRef, new Vector3(q.SX, q.SY, q.SZ), new Vector3(q.EX, q.EY, q.EZ),
								q.Filter);
							q.TimeStamp = PathCorridor.MeshTimeStamp;
						}
						if ((q.Status & DT_IN_PROGRESS) != 0)
						{
							int done;
							q.Status = Query.UpdateSlicedFindPath(iterCount, out done);
							iterCount -= done;
						}
						if ((q.Status & DT_SUCCESS) != 0)
							q.Status = Query.FinalizeSlicedFindPath(q.Path, out q.NPath, MaxPathSize);
						if (iterCount <= 0) break;
					}
				}
				QueueHead++;
			}
		}

		public uint GetRequestStatus(uint r)
		{
			for (int i = 0; i < PathQueueSlots; i++) if (Queue[i].Ref == r) return Queue[i].Status;
			return DT_FAILURE;
		}

		public uint GetPathResult(uint r, int[] path, out int pathSize, out uint timeStamp, int maxPath)
		{
			pathSize = 0; timeStamp = 0;
			for (int i = 0; i < PathQueueSlots; i++)
			{
				PathQuery q = Queue[i];
				if (q.Ref != r) continue;
				q.Ref = 0; q.Status = 0;
				int n = System.Math.Min(q.NPath, maxPath);
				System.Array.Copy(q.Path, path, n);
				pathSize = n;
				timeStamp = q.TimeStamp;
				return DT_SUCCESS;
			}
			return DT_FAILURE;
		}

		public void SetStaleInProgress(uint r)
		{
			for (int i = 0; i < PathQueueSlots; i++)
				if (Queue[i].Ref == r && (Queue[i].Status & DT_IN_PROGRESS) != 0) Queue[i].TimeStamp = 0;
		}
	}

	public sealed class MoveRequest
	{
		public byte State;
		public int Idx, Ref = NullRef;
		public float PX, PY, PZ;
		public uint PathqRef;
		public int ARef = NullRef;
		public float AX, AY, AZ;
		public readonly int[] Temp = new int[MoveRequestMaxTemp];
		public int NTemp;

		public void Clear()
		{
			State = 0; Idx = 0; Ref = NullRef; PX = PY = PZ = 0f; PathqRef = 0; ARef = NullRef; AX = AY = AZ = 0f; NTemp = 0;
			for (int i = 0; i < MoveRequestMaxTemp; i++) Temp[i] = NullRef;
		}

		public void CopyFrom(MoveRequest o)
		{
			State = o.State; Idx = o.Idx; Ref = o.Ref; PX = o.PX; PY = o.PY; PZ = o.PZ; PathqRef = o.PathqRef; ARef = o.ARef;
			AX = o.AX; AY = o.AY; AZ = o.AZ; NTemp = o.NTemp; System.Array.Copy(o.Temp, Temp, MoveRequestMaxTemp);
		}
	}

	// the dtCrowdAgent fields of the path state (the topology fields come from TopologyAgent)
	public partial class CrowdAgent : TopologyAgent
	{
		public bool Active, PendingRequest, Stopping;
		public int NCorners;
		public readonly float[] CornerVerts = new float[MaxCorners * 3];
		public readonly byte[] CornerFlags = new byte[MaxCorners];
		public readonly int[] CornerPolys = new int[MaxCorners];
		public float NPosX, NPosY, NPosZ, DVelX, DVelY, DVelZ;
	}

	// the 4.2.1 dtCrowd's path state: agents, move requests, the path queue and the crowd's own query
	public sealed partial class CrowdPath
	{
		public CrowdAgent[] Agents = new CrowdAgent[0];
		public MoveRequest[] MoveRequests = new MoveRequest[0];
		public int MoveRequestCount, MaxAgents;
		public readonly PathQueue Pathq = new PathQueue();
		public RouteQuery NavQuery;
		public readonly int[] PathResult = new int[CrowdMaxPathResult];
		public int MaxItersPerUpdate;
		static readonly int[] s_ReqPath = new int[16];

		public bool Init(int maxAgents, int maxItersPerUpdate)
		{
			MaxItersPerUpdate = maxItersPerUpdate;
			ResetObstacleAvoidanceParams();   // 5b-3: dtCrowd::init sets every type
			if (!Pathq.Init(PathQueueMaxPath, PathQueueNodes)) return false;
			NavQuery = new RouteQuery(CrowdQueryNodes);
			MoveRequestCount = 0;
			Reserve(maxAgents);
			return true;
		}

		// dtCrowd::ReserveAgents: grows the arrays; new agents inactive
		public void Reserve(int n)
		{
			if (n <= MaxAgents) return;
			ResizeGrid(MaxAgents);   // dtCrowd::TryResizeProximityGrid: 4 x (the agents before this reserve + 4) items
			CrowdAgent[] a = new CrowdAgent[n];
			MoveRequest[] r = new MoveRequest[n];
			for (int i = 0; i < n; i++)
			{
				a[i] = i < MaxAgents ? Agents[i] : new CrowdAgent { Corridor = new PathCorridor(), Filter = new QueryFilter() };
				if (i < MaxAgents) r[i] = MoveRequests[i]; else { r[i] = new MoveRequest(); r[i].Clear(); }
			}
			Agents = a; MoveRequests = r; MaxAgents = n;
		}

		bool Valid(int idx) { return idx >= 0 && idx < MaxAgents; }

		public float ExtX, ExtY, ExtZ;   // dtCrowd::init: queryRange * (2, 1.5, 2)

		public void SetQueryRange(float queryRange)
		{
			ExtX = (float)((double)queryRange * 2.0); ExtY = (float)((double)queryRange * 1.5); ExtZ = ExtX;
		}

		// dtCrowd::addAgent (0xA54B20) for the path state: the first inactive slot (the arrays doubled when full), the nearest
		// polygon within the query extents, a corridor of 256 there; updateAgentParameters marks the path stale when the include
		// flags change. Returns the index or -1.
		public int AddAgent(Vector3 pos, uint includeFlags, uint updateFlags)
		{
			return AddAgent(pos, 0.5f, 2f, 8f, 1f, 49, 4, includeFlags, updateFlags);
		}

		// dtCrowd::addAgent with the dtCrowdAgentParams (updateAgentParameters copies them; priority = 99 - avoidancePriority)
		public int AddAgent(Vector3 pos, float radius, float height, float maxAccel, float maxSpeed, int priority, byte avoidType,
			uint includeFlags, uint updateFlags)
		{
			int idx = -1;
			for (int i = 0; i < MaxAgents; i++) if (!Agents[i].Active) { idx = i; break; }
			if (idx < 0) { idx = MaxAgents; Reserve(2 * MaxAgents); }
			CrowdAgent ag = Agents[idx];
			Vector3 nearest;
			int r = FindNearestPoly(pos, new Vector3(ExtX, ExtY, ExtZ), unchecked((int)includeFlags), out nearest);
			if (r == NullRef) return -1;
			ag.Corridor.Init(256);
			ag.Corridor.Reset(r, nearest);
			ag.ResetBoundary();
			ag.Radius = radius; ag.Height = height; ag.MaxAcceleration = maxAccel; ag.MaxSpeed = maxSpeed;
			ag.Priority = priority; ag.ObstacleAvoidanceType = avoidType;
			ag.UpdateFlags = updateFlags;
			ag.NNeis = 0; ag.VelX = ag.VelY = ag.VelZ = 0f;
			if (ag.Filter.IncludeFlags != includeFlags) { ag.Filter.IncludeFlags = includeFlags; MarkPathStale(idx); }
			ag.NCorners = 0;
			ag.DVelX = ag.DVelY = ag.DVelZ = 0f;
			ag.NVelX = ag.NVelY = ag.NVelZ = 0f; ag.AVelX = ag.AVelY = ag.AVelZ = 0f; ag.DesiredSpeed = 0f; ag.Braking = false;   // 5b-3: as addAgent
			ag.NPosX = nearest.x; ag.NPosY = nearest.y; ag.NPosZ = nearest.z;
			ag.PendingRequest = false;
			ag.TopologyOptTime = 0f;
			ag.State = CrowdStateInvalid; ag.Active = true; ag.Stopping = false;
			return idx;
		}

		int FindRequest(int idx)
		{
			for (int i = 0; i < MoveRequestCount; i++) if (MoveRequests[i].Idx == idx) return i;
			return -1;
		}

		// dtCrowd::requestMoveTarget (0xA532F0)
		public bool RequestMoveTarget(int idx, int r, Vector3 pos)
		{
			if (!Valid(idx) || r == NullRef) return false;
			int k = FindRequest(idx);
			MoveRequest req;
			if (k < 0)
			{
				if (MoveRequestCount >= MaxAgents) return false;
				req = MoveRequests[MoveRequestCount++];
				req.Clear();
			}
			else req = MoveRequests[k];
			req.Idx = idx; req.Ref = r; req.PX = pos.x; req.PY = pos.y; req.PZ = pos.z;
			req.PathqRef = 0; req.State = MR_REQUESTING;
			req.Temp[0] = r; req.NTemp = 1;
			CrowdAgent ag = Agents[idx];
			if (ag.State != CrowdStateOffMesh) ag.State = CrowdStateWalking;
			ag.PendingRequest = true;
			return true;
		}

		// dtCrowd::adjustMoveTarget (0xA533E0)
		public bool AdjustMoveTarget(int idx, int r, Vector3 pos)
		{
			if (!Valid(idx) || r == NullRef) return false;
			int k = FindRequest(idx);
			MoveRequest req;
			if (k < 0)
			{
				if (MoveRequestCount >= MaxAgents) return false;
				req = MoveRequests[MoveRequestCount++];
				req.Clear();
				req.State = MR_ADJUST; req.Idx = idx;
			}
			else req = MoveRequests[k];
			req.ARef = r; req.AX = pos.x; req.AY = pos.y; req.AZ = pos.z;
			CrowdAgent ag = Agents[idx];
			if (ag.State != CrowdStateOffMesh) ag.State = CrowdStateWalking;
			ag.PendingRequest = true;
			return true;
		}

		void RemoveRequest(ref int i)
		{
			Agents[MoveRequests[i].Idx].PendingRequest = false;
			MoveRequestCount--;
			if (i != MoveRequestCount)
			{
				// the engine's memmove of the requests after i one place down; the slots past the count are never read before a
				// request clears them, so the freed object just moves to the end
				MoveRequest freed = MoveRequests[i];
				for (int j = i; j < MoveRequestCount; j++) MoveRequests[j] = MoveRequests[j + 1];
				MoveRequests[MoveRequestCount] = freed;
			}
			--i;
		}

		// dtCrowd::updateMoveRequest (0xA53900); dt is not read
		public void UpdateMoveRequest(float dt)
		{
			for (int i = 0; i < MoveRequestCount; i++)
			{
				MoveRequest req = MoveRequests[i];
				CrowdAgent ag = Agents[req.Idx];
				if (!ag.Active || !ag.PendingRequest) { req.State = MR_NONE; continue; }
				if (req.ARef != NullRef && req.State == MR_ADJUST)
				{
					ag.Corridor.MoveTargetPosition(new Vector3(req.AX, req.AY, req.AZ), ag.Filter);
					req.State = MR_VALID;
					continue;
				}
				if (req.ARef != NullRef)
				{
					int npath;
					MoveAlongSurface(req.Temp[req.NTemp - 1], new Vector3(req.PX, req.PY, req.PZ), new Vector3(req.AX, req.AY, req.AZ),
						ag.Filter, s_Near, s_ReqPath, out npath, 16);
					req.NTemp = MergeCorridorEndMoved(req.Temp, req.NTemp, MoveRequestMaxTemp, s_ReqPath, npath);
					req.PX = s_Near[0]; req.PY = s_Near[1]; req.PZ = s_Near[2];
					req.AX = req.AY = req.AZ = 0f; req.ARef = NullRef;
				}
				if (req.State == MR_REQUESTING)
				{
					PathCorridor c = ag.Corridor;
					Vector3 tp = new Vector3(c.PosX, c.PosY, c.PosZ);
					s_One[0] = c.Path[0];
					req.PathqRef = Pathq.Request(s_One[0], req.Ref, tp, new Vector3(req.PX, req.PY, req.PZ), ag.Filter);
					if (req.PathqRef != 0)
					{
						c.SetCorridor(tp, s_One, 1, false);
						req.State = MR_WAITING;
					}
				}
			}

			Pathq.Update(MaxItersPerUpdate);

			for (int i = 0; i < MoveRequestCount; i++)
			{
				MoveRequest req = MoveRequests[i];
				CrowdAgent ag = Agents[req.Idx];
				if (req.State == MR_WAITING)
				{
					uint st = Pathq.GetRequestStatus(req.PathqRef);
					if ((st & DT_FAILURE) != 0)
					{
						req.PathqRef = 0; req.State = MR_NONE;
						ag.Corridor.SetPathValid(false);
					}
					else if ((st & DT_SUCCESS) != 0)
					{
						PathCorridor c = ag.Corridor;
						int[] path = c.Path;
						int npath = c.NPath, nres;
						Vector3 target = new Vector3(req.PX, req.PY, req.PZ);
						uint ts;
						bool valid = true;
						uint rs = Pathq.GetPathResult(req.PathqRef, PathResult, out nres, out ts, CrowdMaxPathResult);
						if ((rs & DT_FAILURE) != 0 || nres == 0) valid = false;
						c.TimeStamp = ts;
						if (req.NTemp > 1) nres = MergeCorridorEndMoved(PathResult, nres, CrowdMaxPathResult, req.Temp, req.NTemp);
						if (valid && path[npath - 1] == PathResult[0])
						{
							if (npath > 1)
							{
								if (nres + npath - 1 > CrowdMaxPathResult) nres = CrowdMaxPathResult + 1 - npath;
								System.Array.Copy(PathResult, 0, PathResult, npath - 1, nres);
								System.Array.Copy(path, 0, PathResult, 0, npath - 1);
								nres += npath - 1;
							}
							bool ok = true;
							if (PathResult[nres - 1] != req.Ref)
							{
								if (PathResult[nres - 1] >= 0) target = ClosestPointOnPoly(PathResult[nres - 1], target);
								else ok = false;
							}
							if (ok)
							{
								c.SetCorridor(target, PathResult, nres, (st & DT_PARTIAL_RESULT) != 0);
								req.State = MR_VALID;
							}
							else req.State = MR_NONE;
						}
						else req.State = MR_NONE;
						RemoveRequest(ref i);
						continue;
					}
				}
				if (req.State <= MR_VALID) RemoveRequest(ref i);
			}
		}

		static readonly float[] s_Near = new float[3];
		static readonly int[] s_One = new int[1];

		// dtCrowd::resetAgentPath (0xA53620); completeOffMeshLink is a no-op (no off-mesh links in EW2)
		public void ResetAgentPath(int idx)
		{
			if (!Valid(idx)) return;
			CrowdAgent ag = Agents[idx];
			ag.NCorners = 0;
			ag.PendingRequest = false;
			int r = ag.Corridor.NPath != 0 ? ag.Corridor.Path[0] : NullRef;
			ag.Corridor.Reset(r, new Vector3(ag.NPosX, ag.NPosY, ag.NPosZ));
			ag.State = CrowdStateInvalid;
			ag.DVelX = ag.DVelY = ag.DVelZ = 0f;
		}

		// dtCrowd::setAgentPath (0xA536A0, Unity's): a path the caller computed
		public void SetAgentPath(int idx, Vector3 sourcePos, Vector3 targetPos, int[] polygons, int polygonCount, bool partialPath)
		{
			if (!Valid(idx)) return;
			CrowdAgent ag = Agents[idx];
			PathCorridor c = ag.Corridor;
			ag.NCorners = 0;
			int currentPoly = c.NPath != 0 ? c.Path[0] : NullRef;
			Vector3 currentPos = new Vector3(ag.NPosX, ag.NPosY, ag.NPosZ);
			if (polygonCount == 0)
			{
				c.Reset(currentPoly, currentPos);
				c.SetPathValid(false); ag.State = CrowdStateInvalid;
				return;
			}
			int matching = 0;
			if (currentPoly != NullRef && polygonCount > 0)
			{
				while (matching < polygonCount && polygons[matching] != currentPoly) matching++;
			}
			Mesh m = Ensure();
			if (matching < polygonCount)
			{
				for (int i = matching; i < polygonCount; i++)
				{
					if (!PassFilter(m, polygons[i], ag.Filter))
					{
						c.Reset(currentPoly, currentPos);
						c.SetPathValid(false); ag.State = CrowdStateInvalid;
						return;
					}
				}
				int[] sub = new int[polygonCount - matching];
				System.Array.Copy(polygons, matching, sub, 0, sub.Length);
				c.SetCorridor(targetPos, sub, sub.Length, partialPath);
				ag.NCorners = c.FindCorners(ag.CornerVerts, ag.CornerFlags, ag.CornerPolys, MaxCorners);
				ag.State = CrowdStateWalking;
				return;
			}
			c.SetCorridor(targetPos, polygons, polygonCount, partialPath);
			c.PosX = sourcePos.x; c.PosY = sourcePos.y; c.PosZ = sourcePos.z;
			c.MovePosition(currentPos, ag.Filter);
			int first = c.NPath != 0 ? c.Path[0] : NullRef;
			if (first != currentPoly)
			{
				c.Reset(currentPoly, currentPos);
				c.SetPathValid(false); ag.State = CrowdStateInvalid;
				return;
			}
			ag.NCorners = c.FindCorners(ag.CornerVerts, ag.CornerFlags, ag.CornerPolys, MaxCorners);
			ag.State = CrowdStateWalking;
		}

		// dtCrowd::markPathStale (0xA53DA0, Unity's)
		public void MarkPathStale(int idx)
		{
			if (!Valid(idx)) return;
			CrowdAgent ag = Agents[idx];
			if (ag.NCorners > 0 || ag.Corridor.NPath > 1 || (ag.Corridor.StateFlags & PathCorridor.StatePartial) != 0)
				ag.Corridor.SetPathStale(true);
			if (!ag.PendingRequest) return;
			int k = FindRequest(idx);
			if (k >= 0) Pathq.SetStaleInProgress(MoveRequests[k].PathqRef);
		}

		// dtCrowd::validateLocalPath (0xA53E20, Unity's)
		public void ValidateLocalPath(CrowdAgent ag)
		{
			PathCorridor c = ag.Corridor;
			int last = ag.NCorners != 0 ? ag.CornerPolys[0] : NullRef;
			if (last == NullRef) last = c.NPath <= 1 ? c.Path[0] : c.Path[1];
			if (last == NullRef) return;
			bool valid = true;
			Mesh m = Ensure();
			for (int i = 0; i < c.NPath; i++)
			{
				int p = c.Path[i];
				if (p < 0 || p >= m.np || !PassFilter(m, p, ag.Filter)) { valid = false; break; }
				if (p == last) break;
			}
			if (valid != ((c.StateFlags & PathCorridor.StateValid) != 0)) c.SetPathValid(valid);
		}

		// dtCrowd::moveAgent (0xA534F0)
		public void MoveAgent(int idx, Vector3 pos)
		{
			if (!Valid(idx)) return;
			CrowdAgent ag = Agents[idx];
			ag.Corridor.MovePosition(pos, ag.Filter);
			ag.NPosX = ag.Corridor.PosX; ag.NPosY = ag.Corridor.PosY; ag.NPosZ = ag.Corridor.PosZ;
		}

		// dtCrowd::updateAgentPosition (0xA53270), stopAgent / resumeAgent (0xA53560 / 0xA53590)
		public void UpdateAgentPosition(int idx, Vector3 pos) { if (Valid(idx)) { Agents[idx].NPosX = pos.x; Agents[idx].NPosY = pos.y; Agents[idx].NPosZ = pos.z; } }
		public void StopAgent(int idx) { if (Valid(idx)) Agents[idx].Stopping = true; }
		public void ResumeAgent(int idx) { if (Valid(idx)) Agents[idx].Stopping = false; }
	}
}
