// CD-006 corridor port, phase 5c-3 (2026-11-25, the re-audit REAUDIT_20261125/code.md M1, measured): Unity 4.2.1's
// Transform::GetWorldScaleLossy, which NavMeshAgent::FillAgentParams reads (CalculateDimensionScales) when an agent joins the crowd
// and on a scale write. For a rotated transform it is not the scale set: diag(inverse(worldRotation) * worldRotationAndScale) in
// float, so a turned agent re-activated from EW2's pool gets a radius an ulp off (glue probe v1.5: 91 agent-frames). Unity 6's
// Transform.lossyScale is its own code; this is 4.2.1's, read from the Windows editor binary (IDA):
//  - Transform::GetRotation 0x70EE60: the local rotation times each ancestor's, R = P * R, each component four products summed in
//    double and rounded once (the order below);
//  - QuaternionToMatrix 0x76A310: the doubled components and the nine products as float operations; the diagonal entries
//    1 - (a + b) in double, rounded once; the others float operations;
//  - Transform::GetWorldRotationAndScale 0x70E2D0: (parent's RS) * QuaternionToMatrix(local rotation) * diag(local scale);
//  - Matrix3x3f::operator*= 0x763E00: each entry three products summed in double, rounded once (k order 1, 0, 2 for columns 0
//    and 1; 0, 1, 2 for column 2);
//  - Transform::GetWorldScale 0x714210 / GetWorldScaleLossy 0x7142D0: QuaternionToMatrix(conjugate of the world rotation) times
//    the world RS; the diagonal.
// Inputs are the stored localRotation and localScale of the agent and its ancestors (bits as the game set them).
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006); judged by run_glue6.sh (glue probe v1.6's Q lines: this
// formula's value against the 4.2.1 editor's own GetWorldScaleLossy on the same rotation, bit for bit; LossyCheckCli: 24 / 24 of
// the editor's values). Judged on yaw-only rotations (EW2's agents turn about y only): the diagonal's double rounding and the
// products' term order give the same bits there, so they follow the asm but are not proven by a value.
using UnityEngine;

public static class EW2U4NavLossy
{
	struct Q { public float x, y, z, w; }

	static float F(double d) { return (float)d; }

	// v1.1: the local rotation read for the chain. EW2U4Xf (the game's 4.2.1 rotation shadow) installs its LocalRot here at load, so
	// the lossy scale sees the 4.2.1 rotation the game wrote; the offline checkers (LossyCheckCli) keep the plain read.
	public static System.Func<Transform, Quaternion> LocalRotation = t => t.localRotation;

	// Transform::GetRotation: R = P * R up the chain
	static Q WorldRotation(Transform t)
	{
		Quaternion l = LocalRotation(t);
		Q r; r.x = l.x; r.y = l.y; r.z = l.z; r.w = l.w;
		for (Transform p = t.parent; p != null; p = p.parent)
		{
			Quaternion pq = LocalRotation(p);
			double px = pq.x, py = pq.y, pz = pq.z, pw = pq.w, rx = r.x, ry = r.y, rz = r.z, rw = r.w;
			Q n;
			n.x = F(rx * pw + px * rw + rz * py - ry * pz);
			n.y = F(py * rw + ry * pw + pz * rx - rz * px);
			n.z = F(rz * pw + pz * rw + ry * px - py * rx);
			n.w = F(rw * pw - px * rx - ry * py - pz * rz);
			r = n;
		}
		return r;
	}

	// QuaternionToMatrix (column-major m[row + 3 col])
	// 2026-11-26 (review Reports/P27/cc/audit_20261126.md K3): written into caller-owned buffers, no allocation per call (the
	// CharacterController emulation calls Of for every box in reach on every move); main thread only (static buffers).
	static void ToMatrix(Q q, float[] m)
	{
		float x2 = F((double)q.x * 2.0), y2 = F((double)q.y * 2.0), z2 = F((double)q.z * 2.0);
		float xx = F((double)q.x * x2), yy = F((double)q.y * y2), zz = F((double)q.z * z2);
		float xy = F((double)q.x * y2), xz = F((double)q.x * z2), yz = F((double)q.y * z2);
		float wx = F((double)q.w * x2), wy = F((double)q.w * y2), wz = F((double)q.w * z2);
		m[0] = F(1.0 - ((double)zz + yy));
		m[1] = F((double)wz + xy);
		m[2] = F((double)xz - wy);
		m[3] = F((double)xy - wz);
		m[4] = F(1.0 - ((double)zz + xx));
		m[5] = F((double)wx + yz);
		m[6] = F((double)wy + xz);
		m[7] = F((double)yz - wx);
		m[8] = F(1.0 - ((double)yy + xx));
	}

	// Matrix3x3f::operator*=: a = a * b
	static void MulInto(float[] a, float[] b)
	{
		for (int r = 0; r < 3; r++)
		{
			double a0 = a[r], a1 = a[r + 3], a2 = a[r + 6];
			float c0 = F((double)b[1] * a1 + (double)b[0] * a0 + (double)b[2] * a2);
			float c1 = F((double)b[4] * a1 + a0 * (double)b[3] + (double)b[5] * a2);
			float c2 = F((double)b[6] * a0 + (double)b[7] * a1 + a2 * (double)b[8]);
			a[r] = c0; a[r + 3] = c1; a[r + 6] = c2;
		}
	}

	static readonly float[] sRot = new float[9], sScale = new float[9], sRes = new float[9], sG = new float[9];

	// Transform::GetWorldRotationAndScale into res: (parent's RS) * QuaternionToMatrix(local rotation) * diag(local scale), the same
	// operations in the same order as the recursive form it replaces (the parent's RS first, then this level's rotation, then scale)
	static void WorldRS(Transform t, float[] res)
	{
		Quaternion l = LocalRotation(t);
		Q q; q.x = l.x; q.y = l.y; q.z = l.z; q.w = l.w;
		if (t.parent != null) { WorldRS(t.parent, res); ToMatrix(q, sRot); MulInto(res, sRot); }
		else ToMatrix(q, res);
		Vector3 s = t.localScale;
		sScale[0] = s.x; sScale[1] = 0f; sScale[2] = 0f; sScale[3] = 0f; sScale[4] = s.y; sScale[5] = 0f; sScale[6] = 0f; sScale[7] = 0f; sScale[8] = s.z;
		MulInto(res, sScale);
	}

	// Transform::GetWorldScaleLossy
	public static Vector3 Of(Transform t)
	{
		Q w = WorldRotation(t);
		Q inv; inv.x = -w.x; inv.y = -w.y; inv.z = -w.z; inv.w = w.w;
		ToMatrix(inv, sG);
		WorldRS(t, sRes);
		MulInto(sG, sRes);
		return new Vector3(sG[0], sG[4], sG[8]);
	}
}
