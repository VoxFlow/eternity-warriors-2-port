// CD-006 corridor port, phase 5b-2 (2026-11-24): the steering of the Unity 4.2.1 dtCrowd::update (section G of
// Reports/P3n/corridor/PHASE5B_PLAN.md), read from the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA / idalib):
// dtCrowd::update 0xA56090 (the agent loop after the path half) to 0xA56B84 (the avoidance timer). Not used by the game yet
// (avoidance 5b-3, the rest of the update 5b-4).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5b2.sh against the 4.2.1 editor (phase5b2_compare.py, port mutants).
//
// The 4.2.1 rules (the binary is the authority; it is not 4.3.3's calcSmoothSteerDirection / calcStraightSteerDirection):
//  - every agent of the list: braking = false; agents in state 0 or 2 are skipped (dvel kept);
//  - the direction: with DT_CROWD_ANTICIPATE_TURNS (1) and corners, the smooth direction from corner 0 and corner min(n - 1, 1)
//    (no zero test: a zero length gives 1/0 as in the binary); else a walking agent with corners: corner 0 - npos; else a walking
//    agent with a corridor: the corridor target - npos; else 0. The straight direction is x, z only and normalised unless its float
//    length squared is 0;
//  - the desired speed: 0 when stopping or in state 3, else maxSpeed;
//  - braking (0x40, Unity's autoBraking): range = 2 radius, cut to the 2D distance to the end (the last corner when n >= 2 and it
//    is DT_STRAIGHTPATH_END, the corridor target when n < 2; no cut for n >= 2 without the end flag). With speed = |vel| and
//    step = speed * dt: step + 1e-4 > range and range < 2 radius, or step > 2 radius and step > the distance to the end (that
//    distance is the step itself without the end flag) -> setToEnd: desired speed 0, npos = the corridor's position, vel 0;
//    else range < 2 radius and speed * 2 radius > maxSpeed * range -> desired speed = speed - speed^2 dt / (2 range). Either
//    way the local boundary is reset and braking = true;
//  - dvel = desired speed * direction; separation (4): every neighbour below the active count within 2.5 radius (distance
//    squared >= 1e-5), weight (1 - (d / 2.5r)^2) * 0.7, times 2 x (0.5 same priority, 1 the neighbour's higher, 0 lower),
//    divided by d; the mean is added and, when |dvel|^2 > desired^2, dvel is scaled by desired^2 / |dvel|^2 (the binary's ratio
//    of squares, not its square root).
// Precision: as the binary, every expression in double, rounded to float at each float variable, compared in double (the float
// compares marked).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public const uint DT_CROWD_ANTICIPATE_TURNS = 1u, DT_CROWD_SEPARATION = 4u, DT_CROWD_BRAKING = 0x40u;
	public const byte CrowdStateWaiting = 3;

	public partial class CrowdAgent
	{
		public float DesiredSpeed;
		public bool Braking;
	}

	public sealed partial class CrowdPath
	{
		// the distance used by the braking: from npos to the end (n >= 2 needs the end flag on the last corner)
		static bool EndDistance(CrowdAgent a, out float d)
		{
			int nc = a.NCorners;
			float dx, dz;
			if (nc >= 2)
			{
				if ((a.CornerFlags[nc - 1] & 2) == 0) { d = 0f; return false; }
				dx = (float)((double)a.CornerVerts[3 * (nc - 1)] - a.NPosX);
				dz = (float)((double)a.CornerVerts[3 * (nc - 1) + 2] - a.NPosZ);
			}
			else
			{
				dx = (float)((double)a.Corridor.TargetX - a.NPosX);
				dz = (float)((double)a.Corridor.TargetZ - a.NPosZ);
			}
			d = (float)System.Math.Sqrt((double)(float)((double)dx * dx + (double)dz * dz));
			return true;
		}

		// 4.2.1 dtCrowd::update section G, over the list UpdatePathHalf built
		public void UpdateSteering(float dt)
		{
			int count = ActiveAgentCount;
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				byte st = a.State;
				a.Braking = false;
				if (st == CrowdStateOffMesh || st == CrowdStateInvalid) continue;
				uint fl = a.UpdateFlags;
				float sx, sy, sz;
				if ((fl & DT_CROWD_ANTICIPATE_TURNS) != 0 && a.NCorners != 0)
				{
					int ip = a.NCorners - 1; if (ip > 1) ip = 1;
					float d0x = (float)((double)a.CornerVerts[0] - a.NPosX), d0z = (float)((double)a.CornerVerts[2] - a.NPosZ);
					float d1x = (float)((double)a.CornerVerts[3 * ip] - a.NPosX), d1z = (float)((double)a.CornerVerts[3 * ip + 2] - a.NPosZ);
					float len0sq = (float)((double)d0x * d0x + 0.0 * 0.0 + (double)d0z * d0z);
					float len1 = (float)System.Math.Sqrt((double)(float)((double)d1x * d1x + 0.0 * 0.0 + (double)d1z * d1z));
					float len0 = (float)System.Math.Sqrt((double)len0sq);
					if (len1 > 0.001f)   // a float compare in the binary
					{
						float inv = (float)(1.0 / len1);
						d1x = (float)((double)d1x * inv); d1z = (float)((double)d1z * inv);
					}
					float vx = (float)((double)d0x - (double)d1x * len0 * 0.5);
					float vz = (float)((double)d0z - (double)d1z * len0 * 0.5);
					float l2 = (float)((double)(float)((double)(float)((double)vx * vx) + 0.0 * 0.0) + (double)(float)((double)vz * vz));
					float invl = (float)(1.0 / (double)(float)System.Math.Sqrt((double)l2));
					sx = (float)((double)invl * vx); sy = (float)((double)invl * 0.0); sz = (float)((double)invl * vz);
				}
				else
				{
					bool have = false;
					sx = sz = 0f;
					if ((fl & DT_CROWD_ANTICIPATE_TURNS) == 0 && st == CrowdStateWalking && a.NCorners != 0)
					{
						sx = (float)((double)a.CornerVerts[0] - a.NPosX); sz = (float)((double)a.CornerVerts[2] - a.NPosZ); have = true;
					}
					else if ((fl & DT_CROWD_ANTICIPATE_TURNS) == 0 && st == CrowdStateWalking && a.Corridor.NPath > 0)
					{
						sx = (float)((double)a.Corridor.TargetX - a.NPosX); sz = (float)((double)a.Corridor.TargetZ - a.NPosZ); have = true;
					}
					sy = 0f;
					if (have)
					{
						float l2 = (float)((double)sx * sx + 0.0 * 0.0 + (double)sz * sz);
						if (l2 != 0f)   // ucomiss in the binary
						{
							float inv = (float)(1.0 / (double)(float)System.Math.Sqrt((double)l2));
							sx = (float)((double)inv * sx); sz = (float)((double)inv * sz);
						}
					}
				}
				a.DesiredSpeed = (a.Stopping || st == CrowdStateWaiting) ? 0f : a.MaxSpeed;
				if ((fl & DT_CROWD_BRAKING) != 0)
				{
					float r2 = (float)((double)a.Radius * 2.0);
					float range = r2;
					float dEnd;
					if (EndDistance(a, out dEnd) && (double)r2 > (double)dEnd) range = dEnd;
					float speedSqr = (float)((double)a.VelX * a.VelX + (double)a.VelY * a.VelY + (double)a.VelZ * a.VelZ);
					float speed = (float)System.Math.Sqrt((double)speedSqr);
					float step = (float)((double)speed * dt);
					bool toEnd = false, brake = false;
					if ((double)step + (double)0.0001f > (double)range && (double)r2 > (double)range) toEnd = true;
					else if ((double)step > (double)r2)
					{
						float d2 = EndDistance(a, out dEnd) ? dEnd : step;
						if ((double)step > (double)d2) toEnd = true;
					}
					if (toEnd)
					{
						a.DesiredSpeed = 0f;
						a.Corridor.SetToEnd();
						a.NPosX = a.Corridor.PosX; a.NPosY = a.Corridor.PosY; a.NPosZ = a.Corridor.PosZ;
						a.VelX = a.VelY = a.VelZ = 0f;
						brake = true;
					}
					else if ((double)r2 > (double)range && (double)speed * r2 > (double)a.MaxSpeed * range)
					{
						a.DesiredSpeed = (float)((double)speed - (double)speedSqr * dt / ((double)range * 2.0));
						brake = true;
					}
					if (brake) { a.ResetBoundary(); a.Braking = true; }
				}
				float ds = a.DesiredSpeed;
				float dvx = (float)((double)ds * sx), dvy = (float)((double)ds * sy), dvz = (float)((double)ds * sz);
				if ((a.UpdateFlags & DT_CROWD_SEPARATION) != 0)
				{
					float sep = (float)((double)a.Radius * 2.5);
					float w = (float)(1.0 / sep);
					float cnt = 0f, ax = 0f, ay = 0f, az = 0f;
					for (int j = 0; j < a.NNeis; j++)
					{
						int ni = a.NeiIdx[j];
						if (ni >= count) continue;
						CrowdAgent o = ActiveAgents[ni];
						float dx = (float)((double)a.NPosX - o.NPosX), dz = (float)((double)a.NPosZ - o.NPosZ);
						float dsq = (float)((double)dx * dx + 0.0 * 0.0 + (double)dz * dz);
						if (1e-5f > dsq) continue;   // a float compare in the binary
						if ((double)dsq > (double)(float)((double)sep * sep)) continue;
						float d = (float)System.Math.Sqrt((double)dsq);
						float t = (float)((double)d * w);
						float wt = (float)((1.0 - (double)(float)((double)t * t)) * (double)0.7f);
						float pf = o.Priority == a.Priority ? 0.5f : (o.Priority > a.Priority ? 1f : 0f);
						float f = (float)((double)(float)((double)pf * 2.0) * wt / d);
						ax = (float)((double)dx * f + ax);
						ay = (float)((double)f * 0.0 + ay);
						az = (float)((double)dz * f + az);
						cnt = (float)((double)cnt + 1.0);
					}
					if ((double)cnt > (double)0.0001f)
					{
						float inv = (float)(1.0 / cnt);
						dvx = (float)((double)ax * inv + dvx);
						dvy = (float)((double)ay * inv + dvy);
						dvz = (float)((double)az * inv + dvz);
						float sq = (float)((double)dvy * dvy + (double)dvx * dvx + (double)dvz * dvz);
						float dsq2 = (float)((double)a.DesiredSpeed * a.DesiredSpeed);
						if ((double)sq > (double)dsq2)
						{
							float r = (float)((double)dsq2 / sq);
							dvx = (float)((double)r * dvx); dvy = (float)((double)r * dvy); dvz = (float)((double)r * dvz);
						}
					}
				}
				a.DVelX = dvx; a.DVelY = dvy; a.DVelZ = dvz;
			}
		}
	}
}
