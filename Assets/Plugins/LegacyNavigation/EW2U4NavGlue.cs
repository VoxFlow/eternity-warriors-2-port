// CD-006 corridor port, phase 5c-2 (2026-11-25): Unity 4.2.1's NavMeshManager and NavMeshAgent over the ported dtCrowd, read
// from the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA / idalib): NavMeshManager::Update 0xA3F110 / Initialize
// 0xA3F440, NavMeshAgent::UpdateAgent 0xA3BE40, StopOrResume 0xA38060, RepathIfStuck 0xA38100, UpdateTransformSilent 0xA3B450,
// SetDestination 0xA37E70, Stop 0xA3B700, SetVelocity 0xA384B0, SetUpdatePosition 0xA3B370, SetUpdateRotation 0xA3B3C0,
// TransformChanged 0xA3CF00, AddToCrowdSystem 0xA3BFE0 (FillAgentParams 0xA3BF00), RemoveFromCrowdSystem 0xA377D0, the reads
// (HasPath 0xA37950, GetDesiredVelocity 0xA37340, GetVelocity 0xA372E0, GetRemainingDistance 0xA37880, GetNextCorner 0xA3B2B0
// with dtCrowd::getSteerTarget 0xA53D50, PathPending 0xA37920, IsPathStale 0xA37A50, GetPathStatus 0xA379E0). The transform is
// the host's (5c-3: the game's GameObjects; 5c-2: a replayed trace): the host gives the ground position (TransformPoint(0,
// -baseOffset, 0)) and takes it back when updatePosition is on. Not used by the game yet (5c-3, phase 6).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5c2.sh against the 4.2.1 editor in play (glue_compare.py over the glue421 probe's trace).
//
// The 4.2.1 rules:
//  - the frame: NavMeshManager::Update runs before the scripts' Update; a frame with dt 0 does nothing; else dtCrowd::update(dt),
//    then UpdateAgent(dt) for every registered agent in the crowd, in registration order;
//  - UpdateAgent: StopOrResume(CalculateRemainingPath); RepathIfStuck (autoRepath); UpdateTransformSilent (the transform set
//    from npos only with updatePosition; the rotation only with updateRotation and updates not stopped; no TransformChanged);
//  - the flags: updatePosition 1, updateRotation 2, arrived 4, stopped 8, updates stopped 0x10. Stop(stopUpdates): stopped; with
//    stopUpdates also velocity 0 (a non-finite velocity is refused), updatePosition off, updates stopped. SetDestination (on
//    success) clears stopped only. StopOrResume: arrived = stoppingDistance > remaining with a destination and a path; updates
//    stopped cleared once not stopped; stopAgent when stopped or arrived, else resumeAgent;
//  - SetDestination: findNearestPoly(target, the crowd's extents, the agent's filter); a polygon other than the last accepted one
//    (or none accepted yet) -> requestMoveTarget, the same -> adjustMoveTarget; on success the destination (the nearest point) and
//    the polygon are kept. No polygon found: false;
//  - RepathIfStuck: the destination set again (the cached polygon forgotten) when the corridor is invalid, or not off-mesh,
//    partial, stale and within one radius of its end;
//  - reads: hasPath = a destination accepted and (corners or a corridor longer than 1); desiredVelocity = nvel; velocity = avel;
//    remainingDistance = CalculateRemainingPath; steeringTarget = corner 0 (the corridor target with no corner); pathPending =
//    a request pending; isPathStale; pathStatus (0 complete, 1 partial, 2 invalid);
//  - TransformChanged: a position change -> updateAgentPosition(the ground position); a rotation change -> the angle forgotten;
//    a scale change -> the parameters again; 4.2.1 sends it when the transform is set (the host forwards each move at once);
//  - AddToCrowdSystem: FillAgentParams (radius x scale.x and height x scale.y, at least 1e-5; priority 99 - avoidancePriority;
//    updateFlags 28 | 2 with avoidance | 0x20 autoTraverseOffMeshLink | 0x40 autoBraking), addAgent at the ground position, the
//    first corridor polygon as the cached polygon, the destination the corridor position, the layer costs into the filter.
// Not ported (EW2 does not use them; each throws): updateRotation's turning (EW2 turns updateRotation off), Resume, Warp, Move,
// SetPath, ResetPath, off-mesh links.
using System.Collections.Generic;
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public sealed class NavMeshAgent421
	{
		public const byte FUpdatePosition = 1, FUpdateRotation = 2, FArrived = 4, FStopped = 8, FUpdatesStopped = 0x10;
		public const int NoCachedPoly = int.MinValue;   // 4.2.1's m_CachedPolyRef == -1 (no destination accepted)

		public NavMeshManager421 Manager;
		public int Index = -1, CachedPolyRef = NoCachedPoly;
		public byte Flags = FUpdatePosition | FUpdateRotation;
		public Vector3 Destination;
		public float Radius = 0.5f, Height = 2f, Speed = 3.5f, Acceleration = 8f, AngularSpeed = 120f, StoppingDistance, BaseOffset;
		public int AvoidancePriority = 50;
		public byte ObstacleAvoidanceType = 4;
		public uint WalkableMask = 0xFFFFFFFFu;
		public bool AutoTraverseOffMeshLink = true, AutoBraking = true, AutoRepath = true;
		public float ScaleXZ = 1f, ScaleY = 1f;   // CalculateDimensionScales: max(|scale.x|, |scale.z|), |scale.y|
		public float Angle = float.PositiveInfinity;
		// the host's transform
		public System.Func<Vector3> GroundPosition;
		public System.Action<Vector3> SetGroundPosition;

		CrowdPath Crowd { get { return Manager.Crowd; } }
		CrowdAgent Agent { get { return Crowd.Agents[Index]; } }

		void Params(out float r, out float h, out int pri, out uint fl)
		{
			r = (float)((double)Radius * ScaleXZ); if ((double)r <= (double)0.00001f) r = 0.00001f;
			h = (float)((double)Height * ScaleY); if ((double)h <= (double)0.00001f) h = 0.00001f;
			pri = 99 - AvoidancePriority;
			fl = ObstacleAvoidanceType != 0 ? 30u : 28u;
			if (AutoTraverseOffMeshLink) fl |= 0x20u;
			if (AutoBraking) fl |= 0x40u;
		}

		public void AddToCrowdSystem()
		{
			float r, h; int pri; uint fl;
			Params(out r, out h, out pri, out fl);
			Index = Crowd.AddAgent(GroundPosition(), r, h, Acceleration, Speed, pri, ObstacleAvoidanceType, WalkableMask, fl);
			if (Index == -1) return;   // "Failed to create agent because it is not close enough to the NavMesh"
			PathCorridor c = Agent.Corridor;
			CachedPolyRef = c.NPath != 0 ? c.Path[0] : NullRef;
			Destination = new Vector3(c.PosX, c.PosY, c.PosZ);
			Angle = float.PositiveInfinity;
			Crowd.InitializeAgentFilter(Index, Manager.LayerCosts, 32);
		}

		public void RemoveFromCrowdSystem()
		{
			if (Index == -1) return;
			Crowd.RemoveAgent(Index);
			Index = -1;
			CachedPolyRef = NoCachedPoly;
		}

		public void UpdateParameters()
		{
			if (Index == -1) return;
			float r, h; int pri; uint fl;
			Params(out r, out h, out pri, out fl);
			Crowd.UpdateAgentParameters(Index, r, h, Acceleration, Speed, pri, ObstacleAvoidanceType, WalkableMask, fl);
		}

		public bool SetDestination(Vector3 target)
		{
			if (Index == -1) return false;   // "SetDestination can only be called on an active agent that has been placed on a NavMesh."
			// findNearestPoly fails only on bad arguments; no polygon in range is a success with poly 0 (NullRef here), which
			// requestMoveTarget refuses (as 4.2.1's does)
			Vector3 nearest;
			CrowdPath cr = Crowd;
			int poly = FindNearestPoly(target, new Vector3(cr.ExtX, cr.ExtY, cr.ExtZ), unchecked((int)Agent.Filter.IncludeFlags), out nearest);
			if (CachedPolyRef == NoCachedPoly || CachedPolyRef != poly)
			{
				if (!Crowd.RequestMoveTarget(Index, poly, nearest)) return false;
				Flags = (byte)(Flags & ~FStopped);
				Destination = nearest;
				CachedPolyRef = poly;
				return true;
			}
			if (!Crowd.AdjustMoveTarget(Index, CachedPolyRef, nearest)) return false;
			Flags = (byte)(Flags & ~FStopped);
			Destination = nearest;
			return true;
		}

		public void Stop(bool stopUpdates)
		{
			if (Index == -1) return;   // "Stop can only be called on an active agent that has been placed on a NavMesh."
			Flags |= FStopped;
			if (stopUpdates)
			{
				SetVelocity(new Vector3(0f, 0f, 0f));
				Flags = (byte)((Flags & 0xEE) | FUpdatesStopped);
			}
		}

		public void SetVelocity(Vector3 v)
		{
			if (Index == -1) return;
			if (float.IsInfinity(v.x) || float.IsNaN(v.x) || float.IsInfinity(v.y) || float.IsNaN(v.y) || float.IsInfinity(v.z) || float.IsNaN(v.z))
				return;   // 4.2.1 logs the refused velocity
			Crowd.UpdateAgentVelocity(Index, v);
		}

		public bool UpdatePosition
		{
			get { return (Flags & FUpdatePosition) != 0; }
			set
			{
				Flags = (byte)(value ? (Flags | FUpdatePosition) : (Flags & ~FUpdatePosition));
				if (value && Crowd != null) Crowd.UpdateAgentPosition(Index, GroundPosition());   // re-audit L9 (4.2.1: the crowd validates the index)
			}
		}

		public bool UpdateRotation
		{
			get { return (Flags & FUpdateRotation) != 0; }
			set
			{
				if (value) throw new System.NotSupportedException("updateRotation on (EW2 turns it off): UpdateRotation is not ported");
				Flags = (byte)(Flags & ~FUpdateRotation);
			}
		}

		// TransformChanged: mask 1 position, 2 rotation, 8 scale
		public void TransformChanged(int mask)
		{
			if (Index == -1) return;
			if ((mask & 1) != 0) Crowd.UpdateAgentPosition(Index, GroundPosition());
			if ((mask & 2) != 0) Angle = float.PositiveInfinity;
			if ((mask & 8) != 0) UpdateParameters();
		}

		void StopOrResume(float remaining)
		{
			bool arrived = false;
			if ((double)StoppingDistance > (double)remaining && Index != -1 && CachedPolyRef != NoCachedPoly)
			{
				CrowdAgent a = Agent;
				if (a.NCorners > 0 || a.Corridor.NPath > 1) arrived = true;
			}
			Flags = (byte)((Flags & ~FArrived) | (arrived ? FArrived : 0));
			if ((Flags & FStopped) == 0) Flags = (byte)(Flags & ~FUpdatesStopped);
			if ((Flags & (FStopped | FArrived)) != 0) Crowd.StopAgent(Index); else Crowd.ResumeAgent(Index);
		}

		void RepathIfStuck(float remaining)
		{
			CrowdAgent a = Agent;
			PathCorridor c = a.Corridor;
			bool valid = (c.StateFlags & 1) != 0, offMesh = a.State == CrowdStateOffMesh, partial = (c.StateFlags & 2) != 0;
			bool stale = c.TimeStamp == 0 || c.TimeStamp != PathCorridor.MeshTimeStamp;
			if (!valid || (!offMesh && partial && stale && (double)a.Radius >= (double)remaining))
			{
				CachedPolyRef = NoCachedPoly;
				SetDestination(Destination);
			}
		}

		public void UpdateAgent(float dt)
		{
			float remaining = Crowd.CalculateRemainingPath(Index);
			StopOrResume(remaining);
			if (AutoRepath) RepathIfStuck(remaining);
			// UpdateTransformSilent
			if ((Flags & FUpdatePosition) != 0)
			{
				CrowdAgent a = Agent;
				SetGroundPosition(new Vector3(a.NPosX, a.NPosY, a.NPosZ));
			}
			if ((Flags & FUpdateRotation) != 0 && (Flags & FUpdatesStopped) == 0)
				throw new System.NotSupportedException("updateRotation on (EW2 turns it off): UpdateRotation is not ported");
		}

		// the reads
		public bool HasPath
		{
			get
			{
				if (Index == -1 || CachedPolyRef == NoCachedPoly) return false;
				CrowdAgent a = Agent;
				return a.NCorners > 0 || a.Corridor.NPath > 1;
			}
		}
		public Vector3 DesiredVelocity { get { if (Index == -1) return new Vector3(0f, 0f, 0f); CrowdAgent a = Agent; return new Vector3(a.NVelX, a.NVelY, a.NVelZ); } }
		public Vector3 Velocity { get { if (Index == -1) return new Vector3(0f, 0f, 0f); CrowdAgent a = Agent; return new Vector3(a.AVelX, a.AVelY, a.AVelZ); } }
		public float RemainingDistance { get { return Index == -1 ? float.PositiveInfinity : Crowd.CalculateRemainingPath(Index); } }
		public Vector3 SteeringTarget
		{
			get
			{
				if (Index == -1) return GroundPosition();   // 4.2.1: the transform's position (EW2's base offset is 0)
				CrowdAgent a = Agent;
				if (a.NCorners <= 0) return new Vector3(a.Corridor.TargetX, a.Corridor.TargetY, a.Corridor.TargetZ);
				return new Vector3(a.CornerVerts[0], a.CornerVerts[1], a.CornerVerts[2]);
			}
		}
		public bool PathPending { get { return Index != -1 && Agent.PendingRequest; } }
		public bool IsPathStale { get { if (Index == -1) return false; PathCorridor c = Agent.Corridor; return c.TimeStamp == 0 || c.TimeStamp != PathCorridor.MeshTimeStamp; } }
		public int PathStatus { get { if (Index == -1) return 2; int f = Agent.Corridor.StateFlags; if ((f & 1) == 0) return 2; return (f & 2) != 0 ? 1 : 0; } }
	}

	// 4.2.1 NavMeshManager: the crowd, the registered agents, the frame's update
	public sealed class NavMeshManager421
	{
		public CrowdPath Crowd;
		public readonly List<NavMeshAgent421> Agents = new List<NavMeshAgent421>();
		public readonly float[] LayerCosts = new float[32];

		// NavMeshManager::Initialize: dtCrowd::init(4 agents, 10 x walkableRadius, 100 iterations), the avoidance qualities
		public void Initialize(float walkableRadius)
		{
			Crowd = new CrowdPath();
			Crowd.SetQueryRange((float)((double)walkableRadius * 10.0));
			Crowd.Init(4, CrowdMaxItersPerUpdate);
			Crowd.SetUnityAvoidanceQualities();
			foreach (NavMeshAgent421 a in Agents) if (a.Index == -1) a.AddToCrowdSystem();   // AddAgentsToCrowdSystem
		}

		// AddToManager: RegisterAgent, then AddToCrowdSystem
		public void Register(NavMeshAgent421 a)
		{
			a.Manager = this;
			Agents.Add(a);
			if (Crowd != null) a.AddToCrowdSystem();
		}

		// RemoveFromManager: UnregisterAgent (the last agent takes the freed handle), then removeAgent
		public void Unregister(NavMeshAgent421 a)
		{
			int i = Agents.IndexOf(a);
			if (i >= 0) { Agents[i] = Agents[Agents.Count - 1]; Agents.RemoveAt(Agents.Count - 1); }
			a.RemoveFromCrowdSystem();
		}

		public void Update(float dt)
		{
			if (Crowd == null || dt == 0f) return;
			Crowd.Update(dt);
			for (int i = 0; i < Agents.Count; i++) if (Agents[i].Index != -1) Agents[i].UpdateAgent(dt);
		}
	}
}
