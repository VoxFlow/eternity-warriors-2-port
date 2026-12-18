// CD-006 corridor port, phase 5b-4 (2026-11-25): the end of the Unity 4.2.1 dtCrowd::update (sections I to K of
// Reports/P3n/corridor/PHASE5B_PLAN.md: integrate, collisions, move, the tail), read from the 4.2.1 WINDOWS EDITOR binary
// (Unity.exe + Unity.pdb, IDA / idalib, the decompile and the disassembly for every rounding): dtCrowd::update 0xA56EE7 to its
// end, and CrowdPath.Update = the whole update (sections A to K in the binary's order). Not used by the game yet (5c, phase 6).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5b4.sh against the 4.2.1 editor (phase5b4_compare.py, port mutants).
//
// The 4.2.1 rules (Unity's order, not 4.3.3's):
//  - integrate, every agent of the list: avel = npos (the old position); not off-mesh: npos += vel x dt with the OLD vel, then
//    braking agents: when |dvel|^2 > |vel|^2, dvel moves by (dvel - vel) capped at maxAcceleration x dt, and nvel = vel = dvel;
//    others: vel += (nvel - vel) capped at maxAcceleration x dt;
//  - collisions, 4 passes: every agent not off-mesh sums, over its neighbours within the radius sum, the offset to the neighbour x
//    factor (0.5 same priority, 1 the neighbour's higher, 0 lower) x penetration x 0.7 / distance, or for a neighbour closer than
//    1e-4 0.01 x its own dvel turned a quarter (left when its slot index is the lower, right otherwise); averaged over those
//    neighbours; then every agent moves by its displacement;
//  - move: the off-mesh animation (no off-mesh links in EW2); every agent not off-mesh: corridor movePosition to npos, npos = the
//    corridor's position, findCorners (4);
//  - the tail: avel = (npos - avel) x (float)(1 / dt) for every agent of the list.
// Precision: as the binary, every expression in double, rounded to float at each float variable, compared in double.
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public partial class CrowdAgent
	{
		public float DispX, DispY, DispZ;
		public int Slot;
	}

	public sealed partial class CrowdPath
	{
		// the whole 4.2.1 dtCrowd::update
		public void Update(float dt)
		{
			UpdatePathHalf(dt);
			UpdateSteering(dt);
			UpdateAvoidance();
			UpdateIntegrateMove(dt);
		}

		// 4.2.1 dtCrowd::update sections I to K, over the list UpdatePathHalf built
		public void UpdateIntegrateMove(float dt)
		{
			int count = ActiveAgentCount;
			for (int i = 0; i < MaxAgents; i++) Agents[i].Slot = i;
			// I: integrate
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				a.AVelX = a.NPosX; a.AVelY = a.NPosY; a.AVelZ = a.NPosZ;
				if (a.State == CrowdStateOffMesh) continue;
				a.NPosX = (float)((double)dt * a.VelX + a.NPosX);
				a.NPosY = (float)((double)a.VelY * dt + a.NPosY);
				a.NPosZ = (float)((double)a.VelZ * dt + a.NPosZ);
				if (a.Braking)
				{
					float d2 = (float)((double)a.DVelX * a.DVelX + (double)a.DVelY * a.DVelY + (double)a.DVelZ * a.DVelZ);
					float v2 = (float)((double)a.VelX * a.VelX + (double)a.VelY * a.VelY + (double)a.VelZ * a.VelZ);
					if ((double)d2 > (double)v2)
					{
						float maxDelta = (float)((double)a.MaxAcceleration * dt);
						float dx = (float)((double)a.DVelX - a.VelX), dy = (float)((double)a.DVelY - a.VelY), dz = (float)((double)a.DVelZ - a.VelZ);
						float dd = (float)((double)dy * dy + (double)dx * dx + (double)dz * dz);
						if ((double)dd > (double)maxDelta * maxDelta)
						{
							float r = (float)((double)maxDelta / (double)(float)System.Math.Sqrt((double)dd));
							dx = (float)((double)dx * r); dy = (float)((double)dy * r); dz = (float)((double)dz * r);
						}
						a.DVelX = (float)((double)a.DVelX + dx); a.DVelY = (float)((double)dy + a.DVelY); a.DVelZ = (float)((double)dz + a.DVelZ);
					}
					a.NVelX = a.DVelX; a.NVelY = a.DVelY; a.NVelZ = a.DVelZ;
					a.VelX = a.DVelX; a.VelY = a.DVelY; a.VelZ = a.DVelZ;
				}
				else
				{
					float dx = (float)((double)a.NVelX - a.VelX), dz = (float)((double)a.NVelZ - a.VelZ), dy = (float)((double)a.NVelY - a.VelY);
					float maxDelta = (float)((double)a.MaxAcceleration * dt);
					float dd = (float)((double)dy * dy + (double)dx * dx + (double)dz * dz);
					if ((double)dd > (double)maxDelta * maxDelta)
					{
						float r = (float)((double)maxDelta / (double)(float)System.Math.Sqrt((double)dd));
						dx = (float)((double)dx * r); dy = (float)((double)dy * r); dz = (float)((double)dz * r);
					}
					a.VelX = (float)((double)a.VelX + dx); a.VelY = (float)((double)dy + a.VelY); a.VelZ = (float)((double)dz + a.VelZ);
				}
			}
			// collisions: 4 passes
			for (int pass = 0; pass < 4; pass++)
			{
				for (int k = 0; k < count; k++)
				{
					CrowdAgent a = ActiveAgents[k];
					if (a.State == CrowdStateOffMesh) continue;
					a.DispX = a.DispY = a.DispZ = 0f;
					float w = 0f;
					for (int j = 0; j < a.NNeis; j++)
					{
						int ni = a.NeiIdx[j];
						if (ni >= count) throw new System.NotSupportedException("simple obstacles (none in EW2)");
						CrowdAgent o = ActiveAgents[ni];
						float dx = (float)((double)a.NPosX - o.NPosX), dz = (float)((double)a.NPosZ - o.NPosZ);
						float dist2 = (float)((double)dx * dx + 0.0 * 0.0 + (double)dz * dz);
						float rr = (float)((double)a.Radius + o.Radius);
						if ((double)dist2 > (double)(float)((double)rr * rr)) continue;
						float dist = (float)System.Math.Sqrt((double)dist2);
						float pen = (float)((double)rr - dist);
						float f, ux, uz;
						if ((double)0.0001f > (double)dist)
						{
							ux = a.DVelZ; uz = a.DVelX;
							if (a.Slot <= o.Slot) uz = -uz; else ux = -ux;
							f = 0.01f;
						}
						else
						{
							float pf = o.Priority == a.Priority ? 0.5f : (o.Priority > a.Priority ? 1f : 0f);
							f = (float)((double)pf * pen * (double)0.7f / dist);
							ux = dx; uz = dz;
						}
						a.DispX = (float)((double)f * ux + a.DispX);
						a.DispY = (float)((double)f * 0.0 + a.DispY);
						a.DispZ = (float)((double)f * uz + a.DispZ);
						w = (float)((double)w + 1.0);
					}
					if ((double)w > (double)0.0001f)
					{
						float iw = (float)(1.0 / w);
						a.DispX = (float)((double)a.DispX * iw); a.DispY = (float)((double)iw * a.DispY); a.DispZ = (float)((double)iw * a.DispZ);
					}
				}
				for (int k = 0; k < count; k++)
				{
					CrowdAgent a = ActiveAgents[k];
					if (a.State == CrowdStateOffMesh) continue;
					a.NPosX = (float)((double)a.NPosX + a.DispX); a.NPosY = (float)((double)a.DispY + a.NPosY); a.NPosZ = (float)((double)a.DispZ + a.NPosZ);
				}
			}
			// J: the off-mesh animation (no off-mesh links in EW2: no agent has one); the move
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				if (a.State == CrowdStateOffMesh) continue;
				PathCorridor c = a.Corridor;
				c.MovePosition(new Vector3(a.NPosX, a.NPosY, a.NPosZ), a.Filter);
				a.NPosX = c.PosX; a.NPosY = c.PosY; a.NPosZ = c.PosZ;
				a.NCorners = c.FindCorners(a.CornerVerts, a.CornerFlags, a.CornerPolys, MaxCorners);
			}
			// K: the actual velocity
			if (count > 0)
			{
				float invDt = (float)(1.0 / (double)dt);
				for (int k = 0; k < count; k++)
				{
					CrowdAgent a = ActiveAgents[k];
					a.AVelX = (float)((double)a.NPosX - a.AVelX); a.AVelY = (float)((double)a.NPosY - a.AVelY); a.AVelZ = (float)((double)a.NPosZ - a.AVelZ);
					a.AVelX = (float)((double)invDt * a.AVelX); a.AVelY = (float)((double)invDt * a.AVelY); a.AVelZ = (float)((double)invDt * a.AVelZ);
				}
			}
		}
	}
}
