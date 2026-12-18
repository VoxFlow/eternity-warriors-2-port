// CD-006 corridor port, phase 4d (2026-11-24): the Unity 4.2.1 corridor topology optimisation, read from the 4.2.1 WINDOWS EDITOR
// binary (Unity.exe + Unity.pdb, IDA): dtPathCorridor::optimizePathTopology (0xA5AB90), dtCrowd::updateTopologyOptimization
// (0xA54FE0) and its helper addToOptQueue (0xA54E90). Not used by the game yet (the crowd switch is phases 5 and 6).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase4d.sh against the 4.2.1 editor (phase4d_compare.py, port mutants).
//
// optimizePathTopology: as 4.3.3 (8 search iterations from the corridor's first to last polygon, between its position and target;
// a status without DT_FAILURE runs the update; only DT_SUCCESS finalises, partially, against the corridor, into 8 polygons;
// success with at least one polygon merges them at the corridor start with dtMergeCorridorStartShortcut and returns true).
// Where 4.2.1 differs from the 4.3.3 source (the binary is the authority):
//  - updateTopologyOptimization walks the agent list dtCrowd::update built this frame (the active agents in slot order), not
//    m_activeAgentIDs;
//  - an agent takes part only when its state is WALKING (1), its updateFlags have DT_CROWD_OPTIMIZE_TOPO (0x10) and its corridor
//    has 3 polygons or more (4.3.3 has no flag test; NavMeshAgent::FillAgentParams sets updateFlags 28 or 30, so every EW2 agent
//    has it);
//  - its topologyOptTime grows by dt (a float add) and it is queued when the sum is >= 0.5 (4.3.3: > the best time so far,
//    starting at 0.5): the queue (addToOptQueue, maxAgents 1) keeps the agent with the largest time, the first one on a tie;
//  - the queued agent's corridor is optimised with the crowd's query and that agent's filter, then its time is set to 0. The time
//    is written nowhere else but dtCrowd::addAgent (0): a new destination does not reset it.
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public const int TopologyMaxIter = 8, TopologyMaxRes = 8;
	public const float TopologyOptTimeThr = 0.5f;
	public const uint DT_CROWD_OPTIMIZE_TOPO = 0x10u;
	public const byte CrowdStateWalking = 1;
	static readonly int[] s_TopoRes = new int[TopologyMaxRes];

	public sealed partial class PathCorridor
	{
		// 4.2.1 dtPathCorridor::optimizePathTopology (0xA5AB90)
		public bool OptimizePathTopology(RouteQuery query, QueryFilter filter)
		{
			if (NPath < 3) return false;
			int nres = 0;
			uint st = query.InitSlicedFindPath(Path[0], Path[NPath - 1], new Vector3(PosX, PosY, PosZ),
				new Vector3(TargetX, TargetY, TargetZ), filter);
			if ((st & DT_FAILURE) == 0)
			{
				int done;
				st = query.UpdateSlicedFindPath(TopologyMaxIter, out done);
			}
			if ((st & DT_SUCCESS) != 0)
				st = query.FinalizeSlicedFindPathPartial(Path, NPath, s_TopoRes, out nres, TopologyMaxRes);
			if ((st & DT_SUCCESS) == 0 || nres <= 0) return false;
			NPath = MergeCorridorStartShortcut(Path, NPath, MaxPath, s_TopoRes, nres);
			return true;
		}
	}

	// the dtCrowdAgent fields the topology optimisation reads and writes (phase 5's crowd agent carries them)
	public class TopologyAgent
	{
		public byte State;
		public uint UpdateFlags;
		public float TopologyOptTime;
		public PathCorridor Corridor;
		public QueryFilter Filter;
	}

	static readonly TopologyAgent[] s_OptQueue = new TopologyAgent[1];

	// 4.2.1 dtCrowd::updateTopologyOptimization (0xA54FE0): agents = the list dtCrowd::update built this frame
	public static void UpdateTopologyOptimization(TopologyAgent[] agents, int nagents, float dt, RouteQuery query)
	{
		if (nagents == 0) return;
		int nqueue = 0;
		for (int i = 0; i < nagents; i++)
		{
			TopologyAgent ag = agents[i];
			if (ag.State != CrowdStateWalking || (ag.UpdateFlags & DT_CROWD_OPTIMIZE_TOPO) == 0 || ag.Corridor.NPath < 3) continue;
			ag.TopologyOptTime = (float)((double)ag.TopologyOptTime + dt);
			if ((double)ag.TopologyOptTime >= (double)TopologyOptTimeThr) nqueue = AddToOptQueue(ag, s_OptQueue, nqueue, 1);
		}
		for (int i = 0; i < nqueue; i++)
		{
			TopologyAgent ag = s_OptQueue[i];
			ag.Corridor.OptimizePathTopology(query, ag.Filter);
			ag.TopologyOptTime = 0f;
		}
	}

	// 4.2.1 addToOptQueue (0xA54E90): sorted by topologyOptTime, largest first; an equal time goes after the queued ones
	static int AddToOptQueue(TopologyAgent newag, TopologyAgent[] agents, int nagents, int maxAgents)
	{
		int slot;
		if (nagents == 0) slot = 0;
		else if (!((double)agents[nagents - 1].TopologyOptTime < (double)newag.TopologyOptTime))
		{
			if (nagents >= maxAgents) return nagents;
			slot = nagents;
		}
		else
		{
			int i = 0;
			while (i < nagents && !((double)newag.TopologyOptTime >= (double)agents[i].TopologyOptTime)) i++;
			int tgt = i + 1, n = System.Math.Min(nagents - i, maxAgents - tgt);
			if (n > 0) System.Array.Copy(agents, i, agents, tgt, n);
			slot = i;
		}
		agents[slot] = newag;
		return nagents + 1 >= maxAgents ? maxAgents : nagents + 1;
	}
}
