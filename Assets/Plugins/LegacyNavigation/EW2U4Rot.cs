// EW2U4Rot v1.6 (EW2, 2026-12-03, CD-056; v1.6: no heap allocation: the 3x3 and quaternion scratch arrays are stackalloc spans
//   (same arithmetic, final audit S2 #1), Version tied to this line (S2 #4: the const said v1.3 through v1.5); v1.5 2026-11-26: v1.5: LookAtWorld, the world rotation before SetRotationSafe, for child transforms; v1.4: public Normalized (Vector3.Normalize, for EW2U4Xf v1.1); v1.3: the C runtime's NaN / domain rules as 4.2.1 has them, on every runtime): Unity 4.2.1f4's rotation math, ported to C# so that it gives the same float BITS as the
// Unity 4.2.1 Windows editor. Two sources:
//  - managed: UnityEngine.dll 4.2.1f4 (IL read with ildump). That IL ran on Mono 2.6's x86 JIT, which evaluates float expressions
//    in double and rounds to float only at a store (stloc / stfld / stelem), at a call argument and at a newobj argument
//    (Inventory/probes/float421/README.md). Here: explicit double arithmetic, F() = (float) at exactly those points.
//  - native: Unity.exe 4.2.1f4 Windows editor (read in a disassembler), read from the ASM, not the decompiler. The SSE2
//    code widens every float operand to double (cvtps2pd), keeps whole expressions in double and rounds at cvtsd2ss / cvtpd2ps;
//    the x87 parts (sin / cos / acos / asin / atan2 through the CRT, at 53-bit precision) round at every fstp to a float slot.
// Every F() below stands for one rounding point in 4.2.1's code; every product and sum between two F()s is in double, in 4.2.1's
// order. sin / cos / acos / asin / atan2 are System.Math (the CRT's double functions in 4.2.1); see ROT_PORT_NOTES.md.
// What each function reproduces (address = Unity.exe 4.2.1f4 editor, IL = UnityEngine.dll 4.2.1f4):
//   Euler(x, y, z) / Euler(v)     IL Quaternion.Euler (v * 0.0174532924f) -> 0xA96820 -> EulerToQuaternion 0x769810
//   LookRotation(f[, up])         IL (up = Vector3.up) -> 0xA96DB0 -> LookRotationToQuaternion 0x76A260 (LookRotationToMatrix
//                                 0x764CE0, MatrixToQuaternion 0x769ED0); fallback Matrix3x3f::SetFromToRotation 0x764C60
//                                 (fromToRotation 0x7643F0)
//   Slerp(a, b, t)                0xA96F20 (t clamped to [0, 1]) -> Slerp 0x769B00 (operator/ 0x412340)
//   RotateTowards(a, b, deg)      IL: Angle, Min(1, deg / angle), UnclampedSlerp 0xA967A0 -> Slerp 0x769B00
//   FromToRotation(d, e)          0xA96770 -> FromToQuaternionSafe 0x76AA50 -> 0x764C60, 0x769ED0
//   Angle(q, q)                   IL Quaternion.Angle (Dot, Abs, Min, Acos, * 2 * 57.29578f)
//   Angle(v, v)                   IL Vector3.Angle (normalized, Dot, Clamp, Acos, * 57.29578f)
//   Mul(q, q) / Mul(q, v)         IL Quaternion.op_Multiply (both overloads)
//   Inverse(q)                    0xA967D0
//   AngleAxis(deg, axis)          0xA96D60 (deg / 360 * 2 * PI) -> AxisAngleToQuaternionSafe 0xA96C20
//   Lerp(a, b, t)                 0xA97120 (t clamped, sign by dot, normalised)
//   EulerAngles(q)                IL Quaternion.eulerAngles -> 0xA96FA0 (normalise) -> QuaternionToEuler 0x76AC30
//                                 (QuaternionToMatrix 0x76A310, MatrixToEuler 0x7641D0), then IL * 57.29578f
//   SetRotation(q, current)       transform.rotation = q on a ROOT transform: 0xABECC0 -> Transform::SetRotationSafe 0x714C50
//                                 (normalise; 0 length -> identity; NaN / inf -> no change) -> SetLocalRotation 0x714580
//   SetLocalRotation(q, current)  transform.localRotation = q: 0xABEDA0 -> SetLocalRotationSafe 0x7149C0 -> 0x714580
//   Forward(rotation)             IL Transform.forward = get_rotation (0xABEC40 -> GetRotation 0x70EE60) * Vector3.forward,
//                                 by the managed Quaternion * Vector3; pass the STORED rotation (what SetRotation returned)
//   TransformDirection(rot, v)    0xABF3A0 -> Transform::TransformDirection 0x710550
//   Rotate(local, world, axis, deg) IL Transform.Rotate(axis, deg) (Space.Self): TransformDirection(axis), deg * 0.0174532924f,
//                                 0xABF100 -> Transform::RotateAroundSafe 0x715E30 (AxisAngleToQuaternion 0x59D880); returns
//                                 the new LOCAL rotation. world = what GetRotation returns; for a root transform (all EW2
//                                 needs) local == world and the new world rotation is the returned value.
//   RotateEuler(local, eulers)    IL Transform.Rotate(Vector3) / Rotate(x, y, z) (Space.Self): localRotation * Euler(eulers),
//                                 then set_localRotation (SetLocalRotationSafe 0x7149C0)
//   LookAt(pos, target, up, cur)  IL Transform.LookAt(Vector3[, up]) -> 0xABF180 on a ROOT transform (position = pos, rotation
//                                 = cur): LookRotationToQuaternion of (target - pos), fallback FromTo(z, dir), SetRotationSafe
// Parent chains are EW2U4Xf's (v1.5: LookAtWorld gives a child's world rotation before SetRotationSafe). Not ported: Space.World Rotate.
// KB search: py -u "<KB>\tools\kb.py" search Quaternion LookRotation RotateTowards Unity 4 bits --engine unity -> none (EW2RotProbe
// header, 2026-11-25). Checked offline by Inventory/probes/float421/RotCheckCli.cs against rot_u421.txt / rot2_u421.txt.
// C# 9, no Mathf: it compiles in Unity (using UnityEngine) and standalone with RotCheckCli's stand-ins.
using System;
using UnityEngine;

public static class EW2U4Rot
{
	public const string Version = "EW2U4Rot v1.6";   // keep equal to the header's first line
	const float Eps = 1e-5f;            // Vector3f::epsilon (0x1602068 = 3727c5ac)
	const float Eps6 = 1e-6f;           // 0x358637bd
	const float Deg2Rad = 0.0174532924f; // IL ldc.r4 3c8efa35
	const float Rad2Deg = 57.29578f;    // IL ldc.r4 42652ee1
	const float FPi = 3.14159274f;      // 0x400921fb60000000 = (double)PI as float
	const float F2Pi = 6.28318548f;     // 0x401921fb60000000
	const float F2PiLow = 6.2831f;      // 0x401921e120000000
	const float NegSmall = -0.0001f;    // 0xbf1a36e2e0000000

	static float F(double d) { return (float)d; }
	static Quaternion Q(float x, float y, float z, float w) { return new Quaternion(x, y, z, w); }
	static readonly Quaternion Identity = new Quaternion(0f, 0f, 0f, 1f);
	static bool Finite(float f) { return !float.IsNaN(f) && !float.IsInfinity(f); }

	// v1.3: the C runtime's special values, as 4.2.1 has them, made independent of the library underneath (Mono x86 / msvcrt,
	// .NET 8, Android bionic under IL2CPP). Measured on the editor's own CRT (libm_compare v1.1, x86emu; LIBM_ANDROID.md):
	//  - a NaN argument passes through (quieted, its sign and payload kept); for two NaNs (atan2), x87 fpatan keeps the one with
	//    the larger significand, a tie the positive one;
	//  - a domain error returns the x86 indefinite NaN fff8...: asin / acos of |x| > 1 (inf included), sin / cos of +-inf,
	//    atan2(+-inf, +-inf);
	//  - otherwise the library's double result (bionic and .NET equal the editor's to float on every finite input judged).
	// The libraries differ exactly there: bionic gives a positive NaN on a domain error and +-pi/4 for atan2(inf, inf); .NET 8 does
	// not pass a NaN argument through. (v1.1 / v1.2 mapped every NaN result to the positive one: right on the oracle cases, where the
	// NaN reaching atan2 was positive, wrong for a negative NaN argument.) Not modelled: |x| >= 2^63 for sin / cos, where 4.2.1
	// falls back to the x87 fsin / fcos (far outside the game's angles).
	static readonly double X86NaN = BitConverter.Int64BitsToDouble(unchecked((long)0xFFF8000000000000UL));
	static readonly double PosNaN = BitConverter.Int64BitsToDouble(0x7FF8000000000000L);
	static double Quiet(double x) { return BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(x) | 0x0008000000000000L); }
	static double CSin(double x) { return double.IsNaN(x) ? Quiet(x) : double.IsInfinity(x) ? X86NaN : Math.Sin(x); }
	static double CCos(double x) { return double.IsNaN(x) ? Quiet(x) : double.IsInfinity(x) ? X86NaN : Math.Cos(x); }
	static double CAsin(double x) { return double.IsNaN(x) ? Quiet(x) : (x > 1.0 || x < -1.0) ? X86NaN : Math.Asin(x); }
	static double CAcos(double x) { return double.IsNaN(x) ? Quiet(x) : (x > 1.0 || x < -1.0) ? X86NaN : Math.Acos(x); }
	static double CAtan2(double y, double x)
	{
		bool ny = double.IsNaN(y), nx = double.IsNaN(x);
		if (ny && nx)
		{
			long by = BitConverter.DoubleToInt64Bits(y), bx = BitConverter.DoubleToInt64Bits(x);
			long my = by & 0x000FFFFFFFFFFFFFL, mx = bx & 0x000FFFFFFFFFFFFFL;
			if (my != mx) return Quiet(my > mx ? y : x);
			return Quiet(BitConverter.Int64BitsToDouble((by < 0 && bx < 0) ? by : (by >= 0 ? by : bx)));
		}
		if (ny) return Quiet(y);
		if (nx) return Quiet(x);
		if (double.IsInfinity(y) && double.IsInfinity(x)) return X86NaN;
		return Math.Atan2(y, x);
	}
	// the MANAGED Mathf.Acos (Vector3.Angle, Quaternion.Angle): 4.2.1's Mono 2.6 icall (mono.dll 0x10079B24) returns 7fc00000
	// for x outside [-1, 1] and otherwise calls its own static acos, which passes a NaN argument through
	static double MAcos(double x) { return double.IsNaN(x) ? Quiet(x) : (x > 1.0 || x < -1.0) ? PosNaN : Math.Acos(x); }

	// ------------------------------------------------------------------------------------------------ native helpers
	// operator/(Quaternionf, float) 0x412340: each component (double) / (double) s, rounded
	static Quaternion Div(Quaternion q, float s)
	{
		double d = s;
		return Q(F(q.x / d), F(q.y / d), F(q.z / d), F(q.w / d));
	}
	// the inline Magnitude(q) used before operator/: sqrt of the float-rounded double sum x^2 + y^2 + z^2 + w^2
	static float QMag(Quaternion q)
	{
		double x = q.x, y = q.y, z = q.z, w = q.w;
		return F(Math.Sqrt(F(x * x + y * y + z * z + w * w)));
	}
	static float VMag(float x, float y, float z)
	{
		double a = x, b = y, c = z;
		return F(Math.Sqrt(F(a * a + b * b + c * c)));
	}
	// NormalizeSafe as inlined in SetRotationSafe 0x714C50 (root branch) / SetLocalRotationSafe 0x7149C0: Eps > mag -> identity
	static Quaternion NormalizeSafe(Quaternion q)
	{
		float m = QMag(q);
		if ((double)Eps > m) return Identity;
		return Div(q, m);
	}
	// RotateVectorByQuat as inlined in TransformDirection 0x710550 and RotateAroundSafe 0x715E30
	static Vector3 RotVec(float qx, float qy, float qz, float qw, Vector3 v)
	{
		float x2 = F(qx * 2.0), y2 = F(qy * 2.0), z2 = F(qz * 2.0);
		float xx = F((double)qx * x2), yy = F((double)qy * y2), zz = F((double)qz * z2);
		float xy = F((double)qx * y2), xz = F((double)qx * z2), yz = F((double)qy * z2);
		float wx = F((double)qw * x2), wy = F((double)qw * y2), wz = F((double)qw * z2);
		double a0 = v.x, a1 = v.y, a2 = v.z;
		float rx = F((1.0 - ((double)zz + yy)) * a0 + ((double)xy - wz) * a1 + ((double)wy + xz) * a2);
		float ry = F((1.0 - ((double)zz + xx)) * a1 + ((double)wz + xy) * a0 + ((double)yz - wx) * a2);
		float rz = F(((double)wx + yz) * a1 + ((double)xz - wy) * a0 + (1.0 - ((double)yy + xx)) * a2);
		return new Vector3(rx, ry, rz);
	}
	// Quaternionf operator* as inlined in RotateAroundSafe 0x715E30 (l = local, q = the axis-angle rotation)
	static Quaternion MulNative(Quaternion l, Quaternion q)
	{
		double lx = l.x, ly = l.y, lz = l.z, lw = l.w, qx = q.x, qy = q.y, qz = q.z, qw = q.w;
		return Q(F(lw * qx + lx * qw + ly * qz - lz * qy),
		         F(ly * qw + lw * qy + lz * qx - lx * qz),
		         F(lz * qw + lw * qz + lx * qy - ly * qx),
		         F(lw * qw - lx * qx - ly * qy - lz * qz));
	}
	// AxisAngleToQuaternion 0x59D880 (x87): half = f(rad * 0.5), s = f(sin), c = f(cos), x/y/z = f(axis * s)
	static Quaternion AxisAngleRad(Vector3 axis, float rad)
	{
		float h = F(rad * 0.5);
		float s = F(CSin(h));
		float c = F(CCos(h));
		return Q(F((double)axis.x * s), F((double)axis.y * s), F((double)axis.z * s), c);
	}

	// Matrix3x3f: m[r + 3 c] (column-major m_Data)
	// LookRotationToMatrix 0x764CE0
	static bool LookRotationToMatrix(Vector3 view, Vector3 up, Span<float> m)
	{
		double vx = view.x, vy = view.y, vz = view.z;
		float mag = F(Math.Sqrt(F(vx * vx + vy * vy + vz * vz)));
		if ((double)Eps > mag) { SetIdentity(m); return false; }
		float zx = F(vx / mag), zy = F(vy / mag), zz = F(vz / mag);
		double ux = up.x, uy = up.y, uz = up.z;
		float xx = F(uy * zz - uz * zy);
		float xy = F(uz * zx - ux * zz);
		float xz = F(ux * zy - uy * zx);
		float len = F(Math.Sqrt(F((double)xx * xx + (double)xy * xy + (double)xz * xz)));
		if ((double)Eps > len) { SetIdentity(m); return false; }
		float nx = F(xx / (double)len), ny = F(xy / (double)len), nz = F(xz / (double)len);
		float yx = F((double)nz * zy - (double)ny * zz);
		float yy = F((double)nx * zz - (double)nz * zx);
		float yz = F((double)ny * zx - (double)nx * zy);
		float chk = F(F((double)yx * yx + (double)yy * yy + (double)yz * yz) - 1.0);
		if (0f > chk) chk = -chk;
		if (!(Eps6 > chk)) return false;   // m left untouched; the caller's fallback runs
		m[0] = nx; m[1] = ny; m[2] = nz; m[3] = yx; m[4] = yy; m[5] = yz; m[6] = zx; m[7] = zy; m[8] = zz;
		return true;
	}
	static void SetIdentity(Span<float> m)
	{
		m[0] = 1f; m[1] = 0f; m[2] = 0f; m[3] = 0f; m[4] = 1f; m[5] = 0f; m[6] = 0f; m[7] = 0f; m[8] = 1f;
	}
	// MatrixToQuaternion 0x769ED0 (the determinant check only logs)
	static Quaternion MatrixToQuaternion(Span<float> m)
	{
		Span<float> q = stackalloc float[4]; // x, y, z, w (every element written below)
		float trace = F((double)m[0] + m[4] + m[8]);
		if (trace > 0f)
		{
			float root = F(Math.Sqrt(F(trace + 1.0)));
			q[3] = F(root * 0.5);
			float inv = F(0.5 / root);
			q[0] = F(((double)m[5] - m[7]) * inv);
			q[1] = F(((double)m[6] - m[2]) * inv);
			q[2] = F(((double)m[1] - m[3]) * inv);
		}
		else
		{
			int i = 0;
			if ((double)m[4] > m[0]) i = 1;
			if ((double)m[8] > m[4 * i]) i = 2;
			int j = (i + 1) % 3, k = (j + 1) % 3;
			float root = F(Math.Sqrt(F(((double)m[4 * i] - m[4 * j]) - m[4 * k] + 1.0)));
			q[i] = F(root * 0.5);
			float inv = F(0.5 / root);
			q[3] = F(((double)m[3 * j + k] - m[3 * k + j]) * inv);
			q[j] = F(((double)m[3 * i + j] + m[3 * j + i]) * inv);
			q[k] = F(((double)m[3 * i + k] + m[3 * k + i]) * inv);
		}
		Quaternion r = Q(q[0], q[1], q[2], q[3]);
		return Div(r, QMag(r));
	}
	// fromToRotation 0x7643F0 (Moller & Hughes) + the transpose of Matrix3x3f::SetFromToRotation 0x764C60; from, to unit
	static void FromToMatrix(Vector3 from, Vector3 to, Span<float> m)
	{
		double f0 = from.x, f1 = from.y, f2 = from.z, t0 = to.x, t1 = to.y, t2 = to.z;
		float v0 = F(t2 * f1 - t1 * f2);
		float v1 = F(t0 * f2 - f0 * t2);
		float v2 = F(f0 * t1 - t0 * f1);
		float e = F(f0 * t0 + t1 * f1 + f2 * t2);
		Span<float> x = stackalloc float[9];   // row-major x[r * 3 + c], zeroed (the identity branch sets the diagonal only)
		if ((double)e > 0.999999)   // 0x3feffffde7210be9 = 0.999999 (double)
		{
			x[0] = 1f; x[4] = 1f; x[8] = 1f;
		}
		else if (-0.999999 > (double)e)
		{
			// left = (0, f2, -f1); if |left|^2 < 1e-6 (double) left = (-f2, 0, f0)
			float l0 = 0f, l1 = from.z, l2 = -from.y;
			double dd = (double)l1 * l1 + 0.0 * 0.0 + (double)l2 * l2;
			if (1e-6 > dd) { l0 = -from.z; l1 = 0f; l2 = from.x; }
			float len = F(Math.Sqrt(F((double)l0 * l0 + (double)l1 * l1 + (double)l2 * l2)));
			float inv = F(1.0 / len);
			float left0 = F((double)inv * l0), left1 = F((double)inv * l1), left2 = F((double)inv * l2);
			float up0 = F(f2 * left1 - f1 * left2);
			float up1 = F(f0 * left2 - f2 * left0);
			float up2 = F(f1 * left0 - f0 * left1);
			float nf0 = -from.x, nf1 = -from.y, nl0 = -left0, nl1 = -left1, nl2 = -left2;
			float fyy = F((double)nf1 * f1), fzz = F((double)(-from.z) * f2);
			float fxy = F((double)nf0 * f1), fxz = F((double)nf0 * f2), fyz = F((double)nf1 * f2);
			float fxx = F((double)nf0 * f0);
			x[0] = F((double)fxx + F((double)up0 * up0) + F((double)nl0 * left0));
			float m01 = F((double)F((double)up1 * up0) + fxy + F((double)nl0 * left1));
			x[1] = m01; x[3] = m01;
			float m02 = F((double)F((double)up2 * up0) + fxz + F((double)nl0 * left2));
			x[2] = m02; x[6] = m02;
			x[4] = F((double)F((double)up1 * up1) + fyy + F((double)nl1 * left1));
			float m12 = F((double)F((double)up2 * up1) + fyz + F((double)nl1 * left2));
			x[5] = m12; x[7] = m12;
			x[8] = F((double)F((double)up2 * up2) + fzz + F((double)nl2 * left2));
		}
		else
		{
			double d0 = v0, d1 = v1, d2 = v2;
			float h = F((1.0 - e) / (d0 * d0 + d1 * d1 + d2 * d2));
			float hvx = F((double)h * v0), hvz = F((double)h * v2);
			float hvxy = F((double)hvx * v1), hvxz = F((double)hvx * v2), hvyz = F((double)hvz * v1);
			x[0] = F((double)hvx * v0 + e);
			x[1] = F((double)hvxy - v2);
			x[2] = F((double)hvxz + v1);
			x[3] = F((double)hvxy + v2);
			x[4] = F((double)h * v1 * v1 + e);
			x[5] = F((double)hvyz - v0);
			x[6] = F((double)hvxz - v1);
			x[7] = F((double)hvyz + v0);
			x[8] = F((double)hvz * v2 + e);
		}
		for (int r = 0; r < 3; r++) for (int c = 0; c < 3; c++) m[r + 3 * c] = x[r * 3 + c];
	}
	// QuaternionToMatrix 0x76A310 (the unit-length check only logs)
	static void QuaternionToMatrix(Quaternion q, Span<float> m)
	{
		double x = q.x, y = q.y, z = q.z, w = q.w;
		float x2 = F(x * 2.0), y2 = F(y * 2.0), z2 = F(z * 2.0);
		float xx = F(x * x2), yy = F(y * y2), zz = F(z * z2);
		float xy = F(x * y2), xz = F(x * z2), yz = F(y * z2);
		float wx = F(w * x2), wy = F(w * y2), wz = F(w * z2);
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
	static float Wrap2Pi(float a)
	{
		if ((double)NegSmall > a) return F(a + (double)F2Pi);
		if ((double)a > F2PiLow) return F(a - (double)F2Pi);
		return a;
	}
	// MatrixToEuler 0x7641D0 (radians)
	static Vector3 MatrixToEuler(Span<float> m)
	{
		const double Lim = 0.99900001287460327; // 0x3feff7cee0000000 = (double)0.999f
		float m7 = m[7];
		if (Lim > m7)
		{
			if ((double)m7 > -Lim)
			{
				float x = F(CAsin(-m7));
				float y = F(CAtan2(m[6], m[8]));
				float z = F(CAtan2(m[1], m[4]));
				return new Vector3(Wrap2Pi(x), Wrap2Pi(y), Wrap2Pi(z));
			}
			float y2 = F(CAtan2(m[3], m[0]));
			return new Vector3(1.57079637f, Wrap2Pi(y2), 0f);
		}
		float y3 = F(CAtan2(-m[3], m[0]));
		return new Vector3(4.71238899f, Wrap2Pi(y3), 0f);
	}
	// Slerp 0x769B00 (unclamped t)
	static Quaternion SlerpNative(Quaternion q1, Quaternion q2, float t)
	{
		double x1 = q1.x, y1 = q1.y, z1 = q1.z, w1 = q1.w;
		float dot = F((double)q2.x * x1 + (double)q2.y * y1 + (double)q2.z * z1 + (double)q2.w * w1);
		float tx = q2.x, ty = q2.y, tz = q2.z, tw = q2.w;
		if (0f > dot) { dot = -dot; tx = -tx; ty = -ty; tz = -tz; tw = -tw; }
		if (0.949999988079071 > (double)dot)
		{
			float a = F(CAcos(dot));
			float sa = F(CSin(a));
			float inv = F(1.0 / sa);
			float st = F((double)a * t);
			st = F(CSin(st));
			float s1 = F((1.0 - t) * a);
			s1 = F(CSin(s1));
			return Q(F((x1 * s1 + (double)tx * st) * inv), F((y1 * s1 + (double)ty * st) * inv),
			         F((z1 * s1 + (double)tz * st) * inv), F((w1 * s1 + (double)tw * st) * inv));
		}
		float d2 = F(x1 * tx + y1 * ty + z1 * tz + w1 * tw);
		if (0f > d2) { tx = -tx; ty = -ty; tz = -tz; tw = -tw; }
		double dt = t;
		Quaternion r = Q(F(((double)tx - x1) * dt + x1), F(((double)ty - y1) * dt + y1),
		                 F(((double)tz - z1) * dt + z1), F(((double)tw - w1) * dt + w1));
		return Div(r, QMag(r));
	}
	static float Clamp01Native(float t)
	{
		if (0f > t) return 0f;
		if (t > 1f) return 1f;
		return t;
	}

	// ------------------------------------------------------------------------------------------------ managed (Mono 2.6 x86) helpers
	// Mathf.Min(a, b): a < b ? a : b (bge.un)
	static float Min(float a, float b) { return a < b ? a : b; }
	// Vector3.Normalize(v): mag = Magnitude(v) (= Mathf.Sqrt(f(sum)), stloc), mag > 1e-5 ? v / mag (newobj rounds) : zero
	static Vector3 NormalizeManaged(Vector3 v)
	{
		double x = v.x, y = v.y, z = v.z;
		float mag = F(Math.Sqrt(F(x * x + y * y + z * z)));
		if (mag > Eps) return new Vector3(F(x / mag), F(y / mag), F(z / mag));
		return new Vector3(0f, 0f, 0f);
	}

	// ------------------------------------------------------------------------------------------------ public API
	// v1.4 (2026-11-26): Vector3.Normalize / .normalized (IL: Magnitude, > 1e-5, op_Division), for EW2U4Xf.Normalize
	public static Vector3 Normalized(Vector3 v) { return NormalizeManaged(v); }
	public static Quaternion Euler(float x, float y, float z)
	{
		// IL: newobj Vector3(x, y, z) * 0.0174532924f (op_Multiply: newobj rounds each product) -> Internal_FromEulerRad
		return EulerRad(F((double)x * Deg2Rad), F((double)y * Deg2Rad), F((double)z * Deg2Rad));
	}
	public static Quaternion Euler(Vector3 e) { return Euler(e.x, e.y, e.z); }
	// EulerToQuaternion 0x769810: P = qY * qX, result P * qZ; zero terms kept (they decide signed zeros)
	static Quaternion EulerRad(float ex, float ey, float ez)
	{
		float hx = F(ex * 0.5), hy = F(ey * 0.5), hz = F(ez * 0.5);
		double sx = F(CSin(hx)), cx = F(CCos(hx));
		double sy = F(CSin(hy)), cy = F(CCos(hy));
		double sz = F(CSin(hz)), cz = F(CCos(hz));
		const double o = 0.0;
		double A = F(cy * sx + cx * o + sy * o - o * o);
		double B = F(sy * cx + cy * o + sx * o - o * o);
		double C = F((cy * o + cx * o) + o - sy * sx);
		double D = F(cy * cx - sx * o - sy * o - o);
		return Q(F(cz * A + D * o + B * sz - C * o),
		         F(B * cz + D * o + C * o - sz * A),
		         F(C * cz + D * sz + A * o - B * o),
		         F(D * cz - A * o - B * o - C * sz));
	}

	public static Quaternion LookRotation(Vector3 forward) { return LookRotation(forward, new Vector3(0f, 1f, 0f)); }
	// 0xA96DB0
	public static Quaternion LookRotation(Vector3 forward, Vector3 up)
	{
		Span<float> m = stackalloc float[9];
		if (LookRotationToMatrix(forward, up, m)) return MatrixToQuaternion(m);
		float mag = VMag(forward.x, forward.y, forward.z);
		if (mag > Eps)
		{
			Vector3 to = new Vector3(F(forward.x / (double)mag), F(forward.y / (double)mag), F(forward.z / (double)mag));
			FromToMatrix(new Vector3(0f, 0f, 1f), to, m);
			return MatrixToQuaternion(m);
		}
		return Identity; // "Look rotation viewing vector is zero"
	}

	public static Quaternion Slerp(Quaternion a, Quaternion b, float t) { return SlerpNative(a, b, Clamp01Native(t)); }

	// IL Quaternion.RotateTowards
	public static Quaternion RotateTowards(Quaternion from, Quaternion to, float maxDegreesDelta)
	{
		float angle = Angle(from, to);                       // stloc.0
		if (angle == 0f) return to;
		float t = Min(1f, F((double)maxDegreesDelta / angle)); // call argument, then stloc.1
		return SlerpNative(from, to, t);                     // UnclampedSlerp 0xA967A0
	}

	// 0xA96770 -> FromToQuaternionSafe 0x76AA50
	public static Quaternion FromToRotation(Vector3 from, Vector3 to)
	{
		float l1 = VMag(from.x, from.y, from.z);
		float l2 = VMag(to.x, to.y, to.z);
		if ((double)Eps > l1 || (double)Eps > l2) return Identity;
		Vector3 t = new Vector3(F(to.x / (double)l2), F(to.y / (double)l2), F(to.z / (double)l2));
		Vector3 f = new Vector3(F(from.x / (double)l1), F(from.y / (double)l1), F(from.z / (double)l1));
		Span<float> m = stackalloc float[9];
		FromToMatrix(f, t, m);
		return MatrixToQuaternion(m);
	}

	// IL Quaternion.Angle: dot (stloc.0), Abs, Min(.., 1), Acos (conv.r4), * 2 * 57.29578 in double; the caller's store rounds
	public static float Angle(Quaternion a, Quaternion b)
	{
		float dot = F((double)a.x * b.x + (double)a.y * b.y + (double)a.z * b.z + (double)a.w * b.w);
		float m = Min(Math.Abs(dot), 1f);
		float ac = F(MAcos(m));   // managed Mathf.Acos (Mono 2.6 icall): see MAcos
		return F((double)ac * 2.0 * Rad2Deg);
	}

	// IL Vector3.Angle: Dot(a.normalized, b.normalized) (call argument), Clamp(-1, 1), Acos, * 57.29578
	public static float Angle(Vector3 from, Vector3 to)
	{
		Vector3 a = NormalizeManaged(from), b = NormalizeManaged(to);
		float dot = F((double)a.x * b.x + (double)a.y * b.y + (double)a.z * b.z);
		if (dot < -1f) dot = -1f; else if (dot > 1f) dot = 1f;
		float ac = F(MAcos(dot));   // managed, as above
		return F((double)ac * Rad2Deg);
	}

	// IL Quaternion.op_Multiply(Quaternion, Quaternion): each component one double expression, rounded at newobj
	public static Quaternion Mul(Quaternion l, Quaternion r)
	{
		double lx = l.x, ly = l.y, lz = l.z, lw = l.w, rx = r.x, ry = r.y, rz = r.z, rw = r.w;
		return Q(F(lw * rx + lx * rw + ly * rz - lz * ry),
		         F(lw * ry + ly * rw + lz * rx - lx * rz),
		         F(lw * rz + lz * rw + lx * ry - ly * rx),
		         F(lw * rw - lx * rx - ly * ry - lz * rz));
	}

	// IL Quaternion.op_Multiply(Quaternion, Vector3): the twelve products stored to float locals, each component one expression
	public static Vector3 Mul(Quaternion q, Vector3 v)
	{
		float num = F(q.x * 2.0), num2 = F(q.y * 2.0), num3 = F(q.z * 2.0);
		float num4 = F((double)q.x * num), num5 = F((double)q.y * num2), num6 = F((double)q.z * num3);
		float num7 = F((double)q.x * num2), num8 = F((double)q.x * num3), num9 = F((double)q.y * num3);
		float num10 = F((double)q.w * num), num11 = F((double)q.w * num2), num12 = F((double)q.w * num3);
		double vx = v.x, vy = v.y, vz = v.z;
		return new Vector3(
			F((1.0 - ((double)num5 + num6)) * vx + ((double)num7 - num12) * vy + ((double)num8 + num11) * vz),
			F(((double)num7 + num12) * vx + (1.0 - ((double)num4 + num6)) * vy + ((double)num9 - num10) * vz),
			F(((double)num8 - num11) * vx + ((double)num9 + num10) * vy + (1.0 - ((double)num4 + num5)) * vz));
	}

	// 0xA967D0: w copied, x / y / z sign-flipped
	public static Quaternion Inverse(Quaternion q) { return Q(-q.x, -q.y, -q.z, q.w); }

	// 0xA96D60 -> AxisAngleToQuaternionSafe 0xA96C20
	public static Quaternion AngleAxis(float degrees, Vector3 axis)
	{
		float rad = F((double)degrees / 360.0 * 2.0 * FPi);
		float mag = VMag(axis.x, axis.y, axis.z);
		if (!(mag > Eps6)) return Identity;
		float h = F(rad * 0.5);
		float c = F(CCos(h));
		float s = F(CSin(h));
		s = F((double)s / mag);
		return Q(F((double)axis.x * s), F((double)axis.y * s), F((double)axis.z * s), c);
	}

	// 0xA97120
	public static Quaternion Lerp(Quaternion a, Quaternion b, float t)
	{
		double tt = Clamp01Native(t);
		float dot = F((double)a.y * b.y + (double)b.x * a.x + (double)a.z * b.z + (double)a.w * b.w);
		float bx = b.x, by = b.y, bz = b.z, bw = b.w;
		if (0f > dot) { bx = -bx; by = -by; bz = -bz; bw = -bw; }
		Quaternion r = Q(F(((double)bx - a.x) * tt + a.x), F(((double)by - a.y) * tt + a.y),
		                 F(((double)bz - a.z) * tt + a.z), F(((double)bw - a.w) * tt + a.w));
		return Div(r, QMag(r));
	}

	// IL Quaternion.eulerAngles: Internal_ToEulerRad 0xA96FA0 (normalise; Eps > mag -> identity), QuaternionToEuler 0x76AC30,
	// then Vector3 * 57.29578f (newobj rounds each product)
	public static Vector3 EulerAngles(Quaternion q)
	{
		float mag = QMag(q);
		Quaternion n = (double)Eps > mag ? Identity : Div(q, mag);
		Span<float> m = stackalloc float[9];
		QuaternionToMatrix(n, m);
		Vector3 r = MatrixToEuler(m);
		return new Vector3(F((double)r.x * Rad2Deg), F((double)r.y * Rad2Deg), F((double)r.z * Rad2Deg));
	}

	// transform.rotation = q on a root transform (SetRotationSafe 0x714C50); returns the stored rotation (= rotation and
	// localRotation read back). current = the transform's rotation before, kept when q has a NaN / inf component.
	public static Quaternion SetRotation(Quaternion q, Quaternion current)
	{
		if (!(Finite(q.x) && Finite(q.y) && Finite(q.z) && Finite(q.w))) return current;
		return SetLocalRotation(q, current);
	}
	// transform.localRotation = q (SetLocalRotationSafe 0x7149C0 -> SetLocalRotation 0x714580, which rejects NaN / inf)
	public static Quaternion SetLocalRotation(Quaternion q, Quaternion current)
	{
		Quaternion n = NormalizeSafe(q);
		if (!(Finite(n.x) && Finite(n.y) && Finite(n.z) && Finite(n.w))) return current;
		return n;
	}

	// transform.forward: the managed Quaternion * Vector3.forward on get_rotation; pass the stored rotation
	public static Vector3 Forward(Quaternion rotation) { return Mul(rotation, new Vector3(0f, 0f, 1f)); }

	// transform.TransformDirection(v) (0x710550); rotation = the transform's world rotation
	public static Vector3 TransformDirection(Quaternion rotation, Vector3 v) { return RotVec(rotation.x, rotation.y, rotation.z, rotation.w, v); }

	// transform.Rotate(axis, degrees) in Space.Self; returns the new local rotation. Root: local == world.
	public static Quaternion Rotate(Quaternion localRotation, Quaternion worldRotation, Vector3 axis, float degrees)
	{
		Vector3 worldAxis = TransformDirection(worldRotation, axis);           // IL callvirt TransformDirection
		float rad = F((double)degrees * Deg2Rad);                               // call argument
		// RotateAroundSafe 0x715E30: local axis = Inverse(world) * worldAxis
		Vector3 la = RotVec(-worldRotation.x, -worldRotation.y, -worldRotation.z, worldRotation.w, worldAxis);
		double ax = la.x, ay = la.y, az = la.z;
		float lenSq = F(ax * ax + ay * ay + az * az);
		if (!((double)lenSq > Eps)) return localRotation;
		float len = F(Math.Sqrt(lenSq));
		Vector3 n = new Vector3(F(ax / len), F(ay / len), F(az / len));
		Quaternion r = MulNative(localRotation, AxisAngleRad(n, rad));
		return Div(r, QMag(r));
	}

	// transform.Rotate(eulers) / Rotate(x, y, z) in Space.Self: localRotation * Euler(eulers), set_localRotation
	public static Quaternion RotateEuler(Quaternion localRotation, Vector3 eulers)
	{
		Quaternion q = Euler(eulers.x, eulers.y, eulers.z);   // stloc.0
		return SetLocalRotation(Mul(localRotation, q), localRotation);
	}

	// transform.LookAt(target, up) on a root transform at position, rotation current; returns the new rotation
	public static Quaternion LookAt(Vector3 position, Vector3 target, Vector3 up, Quaternion current)
	{
		Quaternion q;
		if (!LookAtWorld(position, target, up, out q)) return current;
		return SetRotation(q, current);
	}
	// v1.5 (2026-11-26, CD-056 child transforms): the WORLD rotation LookAt 0xABF180 hands to SetRotationSafe (position = the
	// transform's 4.2.1 world position, GetPosition 0x70EAA0); false = a zero direction (4.2.1 returns without a write)
	public static bool LookAtWorld(Vector3 position, Vector3 target, Vector3 up, out Quaternion q)
	{
		Vector3 fwd = new Vector3(F((double)target.x - position.x), F((double)target.y - position.y), F((double)target.z - position.z));
		Span<float> m = stackalloc float[9];
		if (LookRotationToMatrix(fwd, up, m)) { q = MatrixToQuaternion(m); return true; }
		float mag = VMag(fwd.x, fwd.y, fwd.z);
		q = Identity;
		if (!(mag > Eps)) return false;
		Vector3 to = new Vector3(F(fwd.x / (double)mag), F(fwd.y / (double)mag), F(fwd.z / (double)mag));
		FromToMatrix(new Vector3(0f, 0f, 1f), to, m);
		q = MatrixToQuaternion(m);
		return true;
	}
	public static Quaternion LookAt(Vector3 position, Vector3 target, Quaternion current) { return LookAt(position, target, new Vector3(0f, 1f, 0f), current); }
}
