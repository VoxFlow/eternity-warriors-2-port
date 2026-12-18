// EW2U4Xf v1.3 (EW2, 2026-11-26; v1.3: SetRot / LookAt on a CHILD transform ported (4.2.1's SetRotationSafe child branch, read for
// CD-039 v2: EW2U4Reparent421.RotationSafe; LookAt from the 4.2.1 world position, GetPosition), Chain for EW2U4Parent; v1.2: StoreLocal, for EW2U4Parent v2's re-parent; v1.1: Normalize / Normalized, 4.2.1 managed Vector3.Normalize for the 43 game call sites; v1.0 2026-11-25, CD-006 rotation): the game's rotation calls, routed to 4.2.1's math (EW2U4Rot) and to a 4.2.1
// copy of each rotation the game writes.
// Why the copy: Unity 6 renormalises a rotation when it stores it, with its own arithmetic. 4.2.1's SetRotationSafe has already
// normalised the value, and Unity 6 still changes 55 of 500 such values (EW2RotStoreProbe v1.0, rotstore_u6.txt). A per-frame turn
// read back through the transform drifts: 30 frames of Rotate(up, deg) give 4.2.1's bits in 162 of 500 chains through the
// transform and 500 of 500 when the 4.2.1 value is kept here.
// The copy (the "shadow"): per transform, the 4.2.1 LOCAL rotation last written through this class, and the bits Unity 6 kept for
// it. A read returns the 4.2.1 value while the transform still holds exactly those bits. Any other write (an animation, a raw
// assignment, the pool, the network) changes the bits, and the shadow is dropped: the engine value is used from then on.
// World rotation = 4.2.1's Transform::GetRotation 0x70EE60 over the chain (each local from the shadow where valid), as in
// EW2U4NavLossy.
// Child transforms (v1.3): SetRot / SetForward / LookAt store inverse(parent's 4.2.1 world rotation) * q normalised, as
// SetRotationSafe 0x714C50 does (Transform_CUSTOM_INTERNAL_set_rotation 0xABECC0 and INTERNAL_CALL_LookAt 0xABF180 both end in
// it); LookAt's direction starts at the 4.2.1 world position (GetPosition 0x70EAA0 over the chain). Judged by
// Inventory/probes/reparent421 (x86emu) and EW2XfProbe v1.2 against EW2RotProbe4 (the 4.2.1 editor). ChildWrites counts them
// (v1.0 to v1.2 it counted the writes that fell back to Unity 6). Rotate / RotateEuler / SetLocalRot work in local space.
// Off switch (A/B and the mutant runs): Enabled = false, or the environment variable EW2_ROT421=0 at start; every call then does
// exactly what the original game line did in Unity 6.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class EW2U4Xf
{
	static float[] sChain = new float[40];
	static readonly float[] sLR = new float[4];

	struct Entry { public Quaternion U4; public uint X, Y, Z, W; }
	static readonly Dictionary<Transform, Entry> s_Local = new Dictionary<Transform, Entry>();
	static int s_SincePrune;

	[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
	struct Bits { [System.Runtime.InteropServices.FieldOffset(0)] public float F; [System.Runtime.InteropServices.FieldOffset(0)] public uint U; }
	static uint B(float f) { Bits b = default(Bits); b.F = f; return b.U; }   // no allocation (reads happen many times a frame)
	static float F(double d) { return (float)d; }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
	static void Install() { EW2U4NavLossy.LocalRotation = LocalRot; }

	// ---- the shadow ----

	// the 4.2.1 local rotation of t
	public static Quaternion LocalRot(Transform t)
	{
		Quaternion e = t.localRotation;
		Entry en;
		if (s_Local.TryGetValue(t, out en))
		{
			if (B(e.x) == en.X && B(e.y) == en.Y && B(e.z) == en.Z && B(e.w) == en.W) return en.U4;
			s_Local.Remove(t);   // written by someone else since
		}
		return e;
	}

	// the 4.2.1 world rotation of t (Transform::GetRotation 0x70EE60: R = P * R up the chain, each component four products summed
	// in double, rounded once)
	public static Quaternion Rot(Transform t)
	{
		Quaternion r = LocalRot(t);
		for (Transform p = t.parent; p != null; p = p.parent)
		{
			Quaternion pq = LocalRot(p);
			double px = pq.x, py = pq.y, pz = pq.z, pw = pq.w, rx = r.x, ry = r.y, rz = r.z, rw = r.w;
			r = new Quaternion(
				F(rx * pw + px * rw + rz * py - ry * pz),
				F(py * rw + ry * pw + pz * rx - rz * px),
				F(rz * pw + pz * rw + ry * px - py * rx),
				F(rw * pw - px * rx - ry * py - pz * rz));
		}
		return r;
	}

	// store an already 4.2.1-normalised local rotation and remember what Unity 6 kept
	static void Store(Transform t, Quaternion u4)
	{
		t.localRotation = u4;
		Quaternion k = t.localRotation;
		Entry en;
		en.U4 = u4; en.X = B(k.x); en.Y = B(k.y); en.Z = B(k.z); en.W = B(k.w);
		s_Local[t] = en;
		if (++s_SincePrune >= 1024)
		{
			s_SincePrune = 0;
			if (s_Local.Count > 512) Prune();
		}
	}

	static readonly List<Transform> s_Dead = new List<Transform>();
	static void Prune()
	{
		foreach (Transform k in s_Local.Keys) if (k == null) s_Dead.Add(k);
		foreach (Transform k in s_Dead) s_Local.Remove(k);
		s_Dead.Clear();
	}

	// ---- transform writes ----

	// transform.rotation = q
	public static void SetRot(Transform t, Quaternion q)
	{
		if (t.parent != null) { SetChild(t, q); return; }
		Store(t, EW2U4Rot.SetRotation(q, LocalRot(t)));
	}

	// v1.2 (2026-11-26, CD-039 v2): a local rotation 4.2.1 has already computed and would store as is (EW2U4Parent.Set: the
	// re-parent's SetRotationSafe result); kept in the shadow like every write through this class
	public static void StoreLocal(Transform t, Quaternion u4)
	{
		Store(t, u4);
	}

	// transform.localRotation = q
	public static void SetLocalRot(Transform t, Quaternion q)
	{
		Store(t, EW2U4Rot.SetLocalRotation(q, LocalRot(t)));
	}

	// transform.forward = v: IL Transform.set_forward = set_rotation(Quaternion.LookRotation(v)) (up = Vector3.up)
	public static void SetForward(Transform t, Vector3 v)
	{
		SetRot(t, EW2U4Rot.LookRotation(v));
	}

	// transform.Rotate(axis, degrees) (Space.Self)
	public static void Rotate(Transform t, Vector3 axis, float degrees)
	{
		Store(t, EW2U4Rot.Rotate(LocalRot(t), Rot(t), axis, degrees));
	}

	// transform.Rotate(eulers) / Rotate(x, y, z) (Space.Self)
	public static void Rotate(Transform t, Vector3 eulers)
	{
		Store(t, EW2U4Rot.RotateEuler(LocalRot(t), eulers));
	}
	public static void Rotate(Transform t, float x, float y, float z) { Rotate(t, new Vector3(x, y, z)); }

	// transform.LookAt(target) (world up); root transforms (see the header)
	public static void LookAt(Transform t, Vector3 target)
	{
		if (t.parent != null)
		{
			int n = Chain(t, ref sChain);
			float px, py, pz;
			EW2U4Reparent421.WorldPosition(sChain, n, out px, out py, out pz);
			Quaternion w;
			if (EW2U4Rot.LookAtWorld(new Vector3(px, py, pz), target, new Vector3(0f, 1f, 0f), out w)) SetChild(t, w);
			return;
		}
		Store(t, EW2U4Rot.LookAt(t.position, target, LocalRot(t)));
	}

	// SetRotationSafe 0x714C50's child branch: the parent's chain from level 1 of t's chain; refused (NaN / inf) = no write
	static void SetChild(Transform t, Quaternion q)
	{
		int n = Chain(t.parent, ref sChain);
		Quaternion cur = LocalRot(t);
		sLR[0] = cur.x; sLR[1] = cur.y; sLR[2] = cur.z; sLR[3] = cur.w;
		if (EW2U4Reparent421.RotationSafe(sChain, n, q.x, q.y, q.z, q.w, sLR)) Store(t, new Quaternion(sLR[0], sLR[1], sLR[2], sLR[3]));
	}

	// t and its ancestors as EW2U4Reparent421's chain (10 floats per level: local position, the 4.2.1 local rotation, local scale)
	public static int Chain(Transform t, ref float[] buf)
	{
		int n = 0;
		for (Transform p = t; p != null; p = p.parent) n++;
		if (buf.Length < EW2U4Reparent421.Stride * n) buf = new float[EW2U4Reparent421.Stride * n];
		int o = 0;
		for (Transform p = t; p != null; p = p.parent, o += EW2U4Reparent421.Stride)
		{
			Vector3 lp = p.localPosition, ls = p.localScale;
			Quaternion lq = LocalRot(p);
			buf[o] = lp.x; buf[o + 1] = lp.y; buf[o + 2] = lp.z;
			buf[o + 3] = lq.x; buf[o + 4] = lq.y; buf[o + 5] = lq.z; buf[o + 6] = lq.w;
			buf[o + 7] = ls.x; buf[o + 8] = ls.y; buf[o + 9] = ls.z;
		}
		return n;
	}

	// ---- transform reads ----

	public static Vector3 Forward(Transform t) { return EW2U4Rot.Mul(Rot(t), new Vector3(0f, 0f, 1f)); }
	public static Vector3 Right(Transform t) { return EW2U4Rot.Mul(Rot(t), new Vector3(1f, 0f, 0f)); }
	public static Vector3 Up(Transform t) { return EW2U4Rot.Mul(Rot(t), new Vector3(0f, 1f, 0f)); }
	public static Vector3 TransformDirection(Transform t, Vector3 v) { return EW2U4Rot.TransformDirection(Rot(t), v); }
	public static Vector3 EulerAngles(Transform t) { return EW2U4Rot.EulerAngles(Rot(t)); }

	// ---- the math (pure functions) ----

	public static Quaternion Euler(float x, float y, float z) { return EW2U4Rot.Euler(x, y, z); }
	public static Quaternion Euler(Vector3 e) { return EW2U4Rot.Euler(e); }
	public static Quaternion LookRotation(Vector3 f) { return EW2U4Rot.LookRotation(f); }
	public static Quaternion LookRotation(Vector3 f, Vector3 up) { return EW2U4Rot.LookRotation(f, up); }
	public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { return EW2U4Rot.Slerp(a, b, t); }
	public static Quaternion Lerp(Quaternion a, Quaternion b, float t) { return EW2U4Rot.Lerp(a, b, t); }
	public static Quaternion RotateTowards(Quaternion a, Quaternion b, float d) { return EW2U4Rot.RotateTowards(a, b, d); }
	public static Quaternion FromToRotation(Vector3 a, Vector3 b) { return EW2U4Rot.FromToRotation(a, b); }
	public static Quaternion AngleAxis(float deg, Vector3 axis) { return EW2U4Rot.AngleAxis(deg, axis); }
	public static float Angle(Quaternion a, Quaternion b) { return EW2U4Rot.Angle(a, b); }
	public static float Angle(Vector3 a, Vector3 b) { return EW2U4Rot.Angle(a, b); }
	public static Vector3 EulerAngles(Quaternion q) { return EW2U4Rot.EulerAngles(q); }
	// v1.1 (2026-11-26, CD-032 / glue probe u6cm): Vector3.Normalize / .normalized as 4.2.1's managed code computes them (Mono 2.6
	// x86: the squared sum in double, rounded to float, Math.Sqrt rounded to float, each component / magnitude rounded; > 1e-5 else
	// zero). Unity 6 sums float products in float and differs by an ulp often enough to move a controller (u6c 7,037 vs u6cm 3,742
	// differing agent-frames); measured bit-equal to 4.2.1 on all 14,820 glue-probe moves with equal inputs (EW2MOTION logs).
	public static void Normalize(ref Vector3 v) { v = EW2U4Rot.Normalized(v); }
	public static Vector3 Normalized(Vector3 v) { return EW2U4Rot.Normalized(v); }
	public static Vector3 Mul(Quaternion q, Vector3 v) { return EW2U4Rot.Mul(q, v); }
	public static Quaternion Mul(Quaternion a, Quaternion b) { return EW2U4Rot.Mul(a, b); }
}
