// CD-006 corridor port, phase 5c-1 (2026-11-25): the rest of the Unity 4.2.1 dtCrowd API the NavMeshAgent glue calls, read from
// the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA / idalib): updateAgentVelocity 0xA532B0, updateAgentParameters
// 0xA54AB0, removeAgent 0xA54D50 (completeOffMeshLink 0xA535C0), initializeAgentFilter 0xA54DE0, CalculateRemainingPath 0xA54360
// with getRemainingDistance 0xA54050. Not used by the game yet (5c-2 / 5c-3).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5c1.sh against the 4.2.1 editor (phase5c1_compare.py, port mutants).
//
// The 4.2.1 rules:
//  - updateAgentVelocity: vel = the given velocity (an index outside the agents is ignored);
//  - updateAgentParameters: the parameters copied; a new includeFlags also goes into the agent's filter and marks its path stale;
//  - removeAgent: completeOffMeshLink (no off-mesh links in EW2), the agent inactive (its slot is reused by the next addAgent);
//  - initializeAgentFilter: the first min(count, 32) area costs into the agent's filter;
//  - CalculateRemainingPath: +inf off-mesh; findCorners (4) into LOCAL arrays; no corner: the 3D distance npos -> corridor
//    target when the corridor is one polygon, else +inf; a last corner without DT_STRAIGHTPATH_END: +inf; else the 3D length
//    from npos through the agent's STORED corners (cornerVerts as the last update left them) to the count findCorners gave
//    (4.2.1 reads the stored corners, not the ones it just found).
// Precision: as the binary, every expression in double, rounded to float at each float variable.
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public sealed partial class CrowdPath
	{
		static readonly float[] s_RemVerts = new float[MaxCorners * 3];
		static readonly byte[] s_RemFlags = new byte[MaxCorners];
		static readonly int[] s_RemPolys = new int[MaxCorners];

		public void UpdateAgentVelocity(int idx, Vector3 vel)
		{
			if (!Valid(idx)) return;
			Agents[idx].VelX = vel.x; Agents[idx].VelY = vel.y; Agents[idx].VelZ = vel.z;
		}

		public void UpdateAgentParameters(int idx, float radius, float height, float maxAccel, float maxSpeed, int priority, byte avoidType,
			uint includeFlags, uint updateFlags)
		{
			if (!Valid(idx)) return;
			CrowdAgent ag = Agents[idx];
			ag.Radius = radius; ag.Height = height; ag.MaxAcceleration = maxAccel; ag.MaxSpeed = maxSpeed;
			ag.Priority = priority; ag.ObstacleAvoidanceType = avoidType; ag.UpdateFlags = updateFlags;
			if (ag.Filter.IncludeFlags != includeFlags) { ag.Filter.IncludeFlags = includeFlags; MarkPathStale(idx); }
		}

		public void RemoveAgent(int idx)
		{
			if (!Valid(idx)) return;
			Agents[idx].Active = false;
		}

		public void InitializeAgentFilter(int idx, float[] layerCost, int layerCount)
		{
			if (!Valid(idx)) return;
			int n = layerCount > 32 ? 32 : layerCount;
			for (int i = 0; i < n; i++) Agents[idx].Filter.AreaCost[i] = layerCost[i];
		}

		public float CalculateRemainingPath(int idx)
		{
			CrowdAgent ag = Agents[idx];
			if (ag.State == CrowdStateOffMesh) return float.PositiveInfinity;
			PathCorridor c = ag.Corridor;
			int n = c.FindCorners(s_RemVerts, s_RemFlags, s_RemPolys, MaxCorners);
			if (n == 0)
			{
				if (c.NPath != 1) return float.PositiveInfinity;
				float dx = (float)((double)c.TargetX - ag.NPosX), dy = (float)((double)c.TargetY - ag.NPosY), dz = (float)((double)c.TargetZ - ag.NPosZ);
				return (float)System.Math.Sqrt((double)(float)((double)dx * dx + (double)dy * dy + (double)dz * dz));
			}
			if ((s_RemFlags[n - 1] & 2) == 0) return float.PositiveInfinity;
			float sum = 0f, px = ag.NPosX, py = ag.NPosY, pz = ag.NPosZ;
			for (int k = 0; k < n; k++)
			{
				float cx = ag.CornerVerts[3 * k], cy = ag.CornerVerts[3 * k + 1], cz = ag.CornerVerts[3 * k + 2];
				float dx = (float)((double)px - cx), dy = (float)((double)py - cy), dz = (float)((double)pz - cz);
				float d = (float)System.Math.Sqrt((double)(float)((double)dx * dx + (double)dy * dy + (double)dz * dz));
				sum = (float)((double)d + sum);
				px = cx; py = cy; pz = cz;
			}
			return sum;
		}
	}
}
