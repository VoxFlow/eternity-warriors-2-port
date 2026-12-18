// CD-006 corridor port, phase 5b-3 (2026-11-24): the avoidance of the Unity 4.2.1 dtCrowd::update (section H of
// Reports/P3n/corridor/PHASE5B_PLAN.md), read from the 4.2.1 WINDOWS EDITOR binary (Unity.exe + Unity.pdb, IDA / idalib, the
// decompile and the disassembly for every rounding): dtCrowd::update 0xA56BAF to 0xA56EBC, dtObstacleAvoidanceQuery (reset
// 0xA58D00, addCircle 0xA58D10, addSegment 0xA58D90, prepare 0xA58E10, processSample 0xA590C0, sampleVelocityAdaptive 0xA59E20),
// the parameters of dtCrowd::init 0xA584B0 and NavMeshManager::Initialize 0xA3F440. Not used by the game yet (5b-4).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/nav_emu/run_phase5b3.sh against the 4.2.1 editor (phase5b3_compare.py, port mutants).
//
// The 4.2.1 rules (the binary is the authority; this is Unity's own sampler, not Detour's 4.3.3 one):
//  - parameters: dtCrowd::init sets all 8 types to velBias 0.7, weights desVel 0.2 / curVel 0.1 / side 0.8 / toi 1 / PLE 0,
//    horizTime 2, grid 0, adaptive 7 divs x 3 rings x depth 3; NavMeshManager::Initialize then sets types 1..4 (Low .. High)
//    to 5x2 depth 1, 5x2 depth 2, 7x2 depth 3, 7x3 depth 3. EW2's agents are all type 4;
//  - per agent of the list not off-mesh: with DT_CROWD_OBSTACLE_AVOIDANCE, a circle per neighbour (its npos, radius, vel,
//    dvel, weight 0.5 same priority / 1 the neighbour's higher / 0 lower), a segment per boundary segment the agent is on the
//    inner side of (cross (p - npos, q - npos) >= 0), the target corner 0 (or the corridor target), then the sampler with the
//    agent's npos, radius, desired speed, vel and dvel -> nvel; without the flag nvel = dvel;
//  - prepare: each circle's dp = normalised (p - pos) (x = 1 under 1e-5) and its side normal np from the sign of
//    dp x (circle dvel - dvel) against 0.01; each segment touches when its 2D distance squared is under 1e-4;
//  - sampleVelocityAdaptive: no obstacle -> dvel; a desired speed under 1e-5 -> 0; a pattern of 1 + rings x divs points (each
//    ring offset half a step on odd rings, from atan2(dvel.z, dvel.x)), refined depth times around velBias x dvel with the
//    radius (1 - velBias) vmax halved each time; candidates beyond (vmax + 0.001)^2 skipped; the lowest penalty wins (the first
//    on a tie);
//  - processSample: per circle the side term clamp(min(dp . (vcand - vab) / 2 + 1/2, 2 np . (vcand - vab)), 0, 1) with
//    vab = vel + (circle vel - vel) x weight, and the time to impact of vcand - vab against the radius sum (inside: half the
//    exit time); per segment, a touched one ends the search with 0 when vcand points into it, else the ray time; toi capped by
//    twice that; penalty = curVel + desVel + side + toi (+ PLE when its weight is above 0: no 4.2.1 type has it).
// Precision: as the binary, every expression in double, rounded to float at each float variable, compared in double, the float
// compares marked; cos / sin / atan2 through System.Math (the editor's are the C runtime's SSE2 cos / sin and x87 fpatan; their
// float-rounded results are checked by run_phase5b3.sh).
using UnityEngine;

public static partial class EW2U4NavPolys
{
	public sealed class AvoidanceParams
	{
		public float VelBias, WeightDesVel, WeightCurVel, WeightSide, WeightToi, WeightPLE, HorizTime;
		public byte GridSize, AdaptiveDivs, AdaptiveRings, AdaptiveDepth;

		public void CopyFrom(AvoidanceParams o)
		{
			VelBias = o.VelBias; WeightDesVel = o.WeightDesVel; WeightCurVel = o.WeightCurVel; WeightSide = o.WeightSide;
			WeightToi = o.WeightToi; WeightPLE = o.WeightPLE; HorizTime = o.HorizTime; GridSize = o.GridSize;
			AdaptiveDivs = o.AdaptiveDivs; AdaptiveRings = o.AdaptiveRings; AdaptiveDepth = o.AdaptiveDepth;
		}
	}

	// 4.2.1 dtObstacleAvoidanceQuery (8 circles, 8 segments as dtCrowd::init makes it)
	public sealed class ObstacleAvoidanceQuery
	{
		public const int MaxCircles = 8, MaxSegments = 8;
		public readonly AvoidanceParams P = new AvoidanceParams();
		public float InvHorizTime, InvVmax;
		public int NCircles, NSegments;
		// circle: p, vel, rad, weight, dvel, dp, np (np.y is never written)
		public readonly float[] CP = new float[MaxCircles * 3], CVel = new float[MaxCircles * 3], CDvel = new float[MaxCircles * 3];
		public readonly float[] CDp = new float[MaxCircles * 3], CNp = new float[MaxCircles * 3];
		public readonly float[] CRad = new float[MaxCircles], CWeight = new float[MaxCircles];
		public readonly float[] SP = new float[MaxSegments * 3], SQ = new float[MaxSegments * 3];
		public readonly bool[] STouch = new bool[MaxSegments];

		public void Reset() { NCircles = 0; NSegments = 0; }

		public void AddCircle(float px, float py, float pz, float rad, float weight, float vx, float vy, float vz, float dx, float dy, float dz)
		{
			if (NCircles >= MaxCircles) return;
			int i = NCircles++, o = 3 * i;
			CP[o] = px; CP[o + 1] = py; CP[o + 2] = pz; CRad[i] = rad; CWeight[i] = weight;
			CVel[o] = vx; CVel[o + 1] = vy; CVel[o + 2] = vz; CDvel[o] = dx; CDvel[o + 1] = dy; CDvel[o + 2] = dz;
		}

		public void AddSegment(float[] seg, int s)
		{
			if (NSegments >= MaxSegments) return;
			int o = 3 * NSegments++;
			SP[o] = seg[s]; SP[o + 1] = seg[s + 1]; SP[o + 2] = seg[s + 2]; SQ[o] = seg[s + 3]; SQ[o + 1] = seg[s + 4]; SQ[o + 2] = seg[s + 5];
		}

		void Prepare(float posx, float posy, float posz, float dvx, float dvz)
		{
			for (int i = 0; i < NCircles; i++)
			{
				int o = 3 * i;
				CDp[o] = (float)((double)CP[o] - posx); CDp[o + 1] = (float)((double)CP[o + 1] - posy); CDp[o + 2] = (float)((double)CP[o + 2] - posz);
				float ddx = (float)((double)CDvel[o] - dvx), ddz = (float)((double)CDvel[o + 2] - dvz);
				float l2 = (float)((double)CDp[o] * CDp[o] + (double)CDp[o + 1] * CDp[o + 1] + (double)CDp[o + 2] * CDp[o + 2]);
				if (1e-5f > l2) CDp[o] = 1f;   // a float compare in the binary
				float x = CDp[o], y = CDp[o + 1], z = CDp[o + 2];
				// dtVnormalize: dtSqr returns float
				float n2 = (float)((double)(float)((double)x * x) + (double)(float)((double)y * y) + (double)(float)((double)z * z));
				float inv = (float)(1.0 / (double)(float)System.Math.Sqrt((double)n2));
				CDp[o] = (float)((double)x * inv); CDp[o + 1] = (float)((double)y * inv); CDp[o + 2] = (float)((double)z * inv);
				float side = (float)((double)CDp[o + 2] * ddx - (double)CDp[o] * ddz);
				if (0.01f > side) { CNp[o] = -CDp[o + 2]; CNp[o + 2] = CDp[o]; }   // a float compare in the binary
				else { CNp[o] = CDp[o + 2]; CNp[o + 2] = -CDp[o]; }
			}
			Vector3 pos = new Vector3(posx, posy, posz);
			for (int i = 0; i < NSegments; i++)
			{
				int o = 3 * i;
				float t;
				float d = DistPtSegSqr2D(pos, new Vector3(SP[o], SP[o + 1], SP[o + 2]), new Vector3(SQ[o], SQ[o + 1], SQ[o + 2]), out t);
				STouch[i] = (double)0.0001f > (double)d;
			}
		}

		float ProcessSample(float vcx, float vcz, float posx, float posz, float rad, float velx, float velz, float dvx, float dvy, float dvz,
			float tx, float tz)
		{
			float toi = P.HorizTime, side = 0f;
			int nc = NCircles;
			for (int i = 0; i < nc; i++)
			{
				int o = 3 * i;
				float w = CWeight[i];
				float vabx = (float)(((double)CVel[o] - velx) * w + velx), vabz = (float)(((double)CVel[o + 2] - velz) * w + velz);
				float vx = (float)((double)vcx - vabx), vz = (float)((double)vcz - vabz);
				float s1 = (float)((double)(float)((double)CDp[o] * vx + (double)CDp[o + 2] * vz) * 0.5 + 0.5);
				float s2 = (float)((double)(float)((double)CNp[o + 2] * vz + (double)CNp[o] * vx) * 2.0);
				float s = (double)s2 > (double)s1 ? s1 : s2;
				float sv = 0f;
				if (!(0f > s)) sv = s > 1f ? 1f : s;   // float compares in the binary
				side = (float)((double)sv + side);
				// sweepCircleCircle against the relative velocity
				float dx = (float)((double)CP[o] - posx), dz = (float)((double)CP[o + 2] - posz);
				float r = (float)((double)CRad[i] + rad);
				float a = (float)((double)vz * vz + (double)vx * vx);
				if ((double)0.0001f > (double)a) continue;
				float b = (float)((double)vz * dz + (double)dx * vx);
				float c = (float)((double)(float)((double)dx * dx + (double)dz * dz) - (double)r * r);
				float d = (float)((double)b * b - (double)c * a);
				if (0f > d) continue;   // a float compare in the binary
				float inva = (float)(1.0 / a), rd = (float)System.Math.Sqrt((double)d);
				float tmin = (float)(((double)b - rd) * inva), tmax = (float)(((double)rd + b) * inva);
				if (0f > tmin && tmax > 0f) tmin = (float)((double)(-tmin) * 0.5);   // float compares in the binary
				if ((double)toi > (double)tmin && tmin >= 0f) toi = tmin;
			}
			if (nc != 0) side = (float)((double)side / (double)(float)nc);
			float htmin = P.HorizTime;
			for (int i = 0; i < NSegments; i++)
			{
				int o = 3 * i;
				if (STouch[i])
				{
					float sx = (float)((double)SQ[o] - SP[o]), sz = (float)((double)SQ[o + 2] - SP[o + 2]);
					float v = (float)((double)vcx * sz - (double)vcz * sx);
					if (v > 0f) continue;   // a float compare in the binary
					htmin = 0f;
					break;
				}
				float rsx = (float)((double)SQ[o] - SP[o]), rsz = (float)((double)SQ[o + 2] - SP[o + 2]);
				float wx = (float)((double)posx - SP[o]), wz = (float)((double)posz - SP[o + 2]);
				float dd = (float)((double)rsx * vcz - (double)rsz * vcx);
				float t = float.MaxValue;
				if (!(1e-6f > (float)System.Math.Abs((double)dd)))   // a float compare in the binary
				{
					float invd = (float)(1.0 / dd);
					float tt = (float)((double)(float)((double)rsz * wx - (double)wz * rsx) * invd);
					if (!(0f > tt))
					{
						float ss = (float)((double)(float)((double)wx * vcz - (double)wz * vcx) * invd);
						if (!(0f > ss) && !(ss > 1f)) t = tt;
					}
				}
				if ((double)htmin > (double)t) htmin = t;
			}
			float h2 = (float)((double)htmin * 2.0);
			if ((double)toi > (double)h2) toi = h2;
			float pen = 0f;
			if (P.WeightPLE > 0f)
			{
				float dl = (float)System.Math.Sqrt((double)(float)((double)dvx * dvx + (double)dvy * dvy + (double)dvz * dvz));
				float t0x = (float)((double)tx - posx), t0z = (float)((double)tz - posz);
				float d0 = (float)System.Math.Sqrt((double)(float)((double)t0z * t0z + (double)t0x * t0x));
				if (dl > 0.001f && (double)d0 > (double)P.HorizTime * dl)   // the first a float compare in the binary
				{
					float hT = P.HorizTime;
					float dl2 = (float)((double)dl * dl);
					float px = (float)((double)vcx * hT + posx), pz = (float)((double)vcz * hT + posz);
					float ex = (float)((double)tx - px), ez = (float)((double)tz - pz);
					float len = (float)System.Math.Sqrt((double)(float)((double)ex * ex + (double)ez * ez));
					float invdl2 = (float)(1.0 / dl2);
					double k = (double)invdl2 * dl2 + 1.0;
					float term1 = (float)((double)(float)((double)len / dl) * k);
					float vc2 = (float)((double)vcz * vcz + (double)vcx * vcx);
					float term2 = (float)(((double)vc2 * invdl2 + 1.0) * hT);
					double num = ((double)term1 + term2) * P.WeightPLE;
					float den = (float)((double)(float)((double)d0 / dl) * k);
					pen = (float)(num / den);
				}
			}
			float ax = (float)((double)dvx - vcx), az = (float)((double)dvz - vcz);
			float vpen = (float)((double)(float)System.Math.Sqrt((double)(float)((double)ax * ax + (double)az * az)) * InvVmax * P.WeightDesVel);
			float cx = (float)((double)velx - vcx), cz = (float)((double)velz - vcz);
			float vcpen = (float)((double)(float)System.Math.Sqrt((double)(float)((double)cx * cx + (double)cz * cz)) * InvVmax * P.WeightCurVel);
			float spen = (float)((double)P.WeightSide * side);
			float tpen = (float)(1.0 / ((double)InvHorizTime * toi + (double)0.1f) * P.WeightToi);
			return (float)((double)vcpen + vpen + spen + tpen + pen);
		}

		static readonly float[] s_Pat = new float[(32 * 4 + 1) * 2];

		// 4.2.1 sampleVelocityAdaptive; returns the samples taken; nvel x, z out (nvel.y is 0, or dvel.y without obstacles)
		public int SampleVelocityAdaptive(float posx, float posy, float posz, float rad, float vmax, float velx, float velz,
			float dvx, float dvy, float dvz, float tx, float tz, AvoidanceParams prm, out float nx, out float ny, out float nz)
		{
			if (NSegments == 0 && NCircles == 0) { nx = dvx; ny = dvy; nz = dvz; return 0; }
			nx = ny = nz = 0f;
			if (1e-5f > vmax) return 0;   // a float compare in the binary
			Prepare(posx, posy, posz, dvx, dvz);
			P.CopyFrom(prm);
			InvHorizTime = (float)(1.0 / P.HorizTime);
			InvVmax = (float)(1.0 / vmax);
			int nd = P.AdaptiveDivs < 1 ? 1 : (P.AdaptiveDivs > 32 ? 32 : P.AdaptiveDivs);
			int nr = P.AdaptiveRings < 1 ? 1 : (P.AdaptiveRings > 4 ? 4 : P.AdaptiveRings);
			float da = (float)((double)6.2831855f / (double)(float)nd);
			float dang = (float)System.Math.Atan2((double)dvz, (double)dvx);
			int npat = 1;
			s_Pat[0] = 0f; s_Pat[1] = 0f;
			float fnr = (float)nr;
			for (int j = 0, ns = nr; j < nr; j++, ns--)
			{
				float r = (float)((double)(float)ns / (double)fnr);
				float a = (float)((double)(float)(j & 1) * 0.5 * da + dang);
				for (int k = 0; k < nd; k++)
				{
					float c = (float)System.Math.Cos((double)a), s = (float)System.Math.Sin((double)a);
					s_Pat[2 * npat] = (float)((double)c * r);
					s_Pat[2 * npat + 1] = (float)((double)s * r);
					npat++;
					a = (float)((double)a + da);
				}
			}
			float cr = (float)((1.0 - (double)P.VelBias) * vmax);
			float resx = (float)((double)P.VelBias * dvx), resz = (float)((double)P.VelBias * dvz);
			float vmaxSqr = (float)((double)(float)((double)vmax + (double)0.001f) * (double)(float)((double)vmax + (double)0.001f));
			int nsamples = 0;
			for (int depth = P.AdaptiveDepth; depth > 0; depth--)
			{
				float minPenalty = float.MaxValue, bx = 0f, bz = 0f;
				for (int i = 0; i < npat; i++)
				{
					float vcx = (float)((double)s_Pat[2 * i] * cr + resx), vcz = (float)((double)s_Pat[2 * i + 1] * cr + resz);
					if ((double)(float)((double)vcx * vcx + (double)vcz * vcz) > (double)vmaxSqr) continue;
					float pen = ProcessSample(vcx, vcz, posx, posz, rad, velx, velz, dvx, dvy, dvz, tx, tz);
					if ((double)minPenalty > (double)pen) { minPenalty = pen; bx = vcx; bz = vcz; }
					nsamples++;
				}
				resx = bx; resz = bz;
				cr = (float)((double)cr * 0.5);
			}
			nx = resx; ny = 0f; nz = resz;
			return nsamples;
		}
	}

	public partial class CrowdAgent
	{
		public float NVelX, NVelY, NVelZ, AVelX, AVelY, AVelZ;
	}

	public sealed partial class CrowdPath
	{
		public readonly AvoidanceParams[] ObstacleQueryParams = NewAvoidanceParams();
		public readonly ObstacleAvoidanceQuery ObstacleQuery = new ObstacleAvoidanceQuery();
		public int VelocitySampleCount;

		static AvoidanceParams[] NewAvoidanceParams()
		{
			var a = new AvoidanceParams[8];
			for (int i = 0; i < 8; i++) a[i] = new AvoidanceParams();
			return a;
		}

		// dtCrowd::init's parameters (every type alike)
		public void ResetObstacleAvoidanceParams()
		{
			for (int i = 0; i < 8; i++)
			{
				var p = ObstacleQueryParams[i];
				p.VelBias = 0.7f; p.WeightDesVel = 0.2f; p.WeightCurVel = 0.1f; p.WeightSide = 0.8f; p.WeightToi = 1f; p.WeightPLE = 0f;
				p.HorizTime = 2f; p.GridSize = 0; p.AdaptiveDivs = 7; p.AdaptiveRings = 3; p.AdaptiveDepth = 3;
			}
		}

		public void SetObstacleAvoidanceParams(int idx, AvoidanceParams p) { if (idx >= 0 && idx <= 7) ObstacleQueryParams[idx].CopyFrom(p); }

		// NavMeshManager::Initialize: types 1..4 from type 0 with their adaptive pattern
		public void SetUnityAvoidanceQualities()
		{
			var p = new AvoidanceParams();
			p.CopyFrom(ObstacleQueryParams[0]);
			p.AdaptiveDivs = 5; p.AdaptiveRings = 2; p.AdaptiveDepth = 1; SetObstacleAvoidanceParams(1, p);
			p.AdaptiveDivs = 5; p.AdaptiveRings = 2; p.AdaptiveDepth = 2; SetObstacleAvoidanceParams(2, p);
			p.AdaptiveDivs = 7; p.AdaptiveRings = 2; p.AdaptiveDepth = 3; SetObstacleAvoidanceParams(3, p);
			p.AdaptiveDivs = 7; p.AdaptiveRings = 3; p.AdaptiveDepth = 3; SetObstacleAvoidanceParams(4, p);
		}

		// 4.2.1 dtCrowd::update section H, over the list UpdatePathHalf built (after UpdateSteering)
		public void UpdateAvoidance()
		{
			VelocitySampleCount = 0;   // 4.2.1 zeroes it first thing in dtCrowd::update; nothing before section H touches it
			int count = ActiveAgentCount;
			var q = ObstacleQuery;
			for (int k = 0; k < count; k++)
			{
				CrowdAgent a = ActiveAgents[k];
				if (a.State == CrowdStateOffMesh) continue;
				if ((a.UpdateFlags & DT_CROWD_OBSTACLE_AVOIDANCE) == 0) { a.NVelX = a.DVelX; a.NVelY = a.DVelY; a.NVelZ = a.DVelZ; continue; }
				q.Reset();
				for (int j = 0; j < a.NNeis; j++)
				{
					int ni = a.NeiIdx[j];
					if (ni >= count) throw new System.NotSupportedException("simple obstacles (none in EW2)");
					CrowdAgent o = ActiveAgents[ni];
					float wt = o.Priority == a.Priority ? 0.5f : (o.Priority > a.Priority ? 1f : 0f);
					q.AddCircle(o.NPosX, o.NPosY, o.NPosZ, o.Radius, wt, o.VelX, o.VelY, o.VelZ, o.DVelX, o.DVelY, o.DVelZ);
				}
				for (int j = 0; j < a.BNSegs; j++)
				{
					int s = 6 * j;
					float qx = (float)((double)a.BSeg[s + 3] - a.NPosX), pz = (float)((double)a.BSeg[s + 2] - a.NPosZ);
					float qz = (float)((double)a.BSeg[s + 5] - a.NPosZ), px = (float)((double)a.BSeg[s] - a.NPosX);
					float cr = (float)((double)qx * pz - (double)qz * px);
					if (cr >= 0f) q.AddSegment(a.BSeg, s);   // comiss / jb in the binary: a NaN skips
				}
				float tx, tz;
				if (a.NCorners > 0) { tx = a.CornerVerts[0]; tz = a.CornerVerts[2]; }
				else { tx = a.Corridor.TargetX; tz = a.Corridor.TargetZ; }
				if (a.ObstacleAvoidanceType > 7) throw new System.NotSupportedException("obstacle avoidance type > 7 (a null dereference in 4.2.1)");
				var prm = ObstacleQueryParams[a.ObstacleAvoidanceType];
				if (prm.GridSize != 0) throw new System.NotSupportedException("sampleVelocityGrid (no 4.2.1 avoidance type uses it)");
				float nx, ny, nz;
				VelocitySampleCount += q.SampleVelocityAdaptive(a.NPosX, a.NPosY, a.NPosZ, a.Radius, a.DesiredSpeed, a.VelX, a.VelZ,
					a.DVelX, a.DVelY, a.DVelZ, tx, tz, prm, out nx, out ny, out nz);
				a.NVelX = nx; a.NVelY = ny; a.NVelZ = nz;
			}
		}
	}
}
