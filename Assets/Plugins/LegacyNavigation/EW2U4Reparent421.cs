// CD-039 v2 (COMPAT_DEBT.md), SOURCE_FAITHFUL, 2026-11-26: the local position, rotation and scale Unity 4.2.1 stores when a
// transform is re-parented from script (`t.parent = p`, p null included). Read from the 4.2.1f4 Windows editor (IDA):
//   Transform_Set_Custom_PropParent 0xABEF70 -> Transform::SetParent 0x7172E0 (options 1: keep the world pose). Before the relink it
//   reads GetPosition 0x70EAA0, GetRotation 0x70EE60 and GetWorldRotationAndScale 0x70E2D0; after it, SetRotationSafe 0x714C50,
//   SetPosition 0x7151E0 (the new parent's InverseTransformPoint 0x710A30) and SetWorldRotationAndScale 0x715AB0: local scale 1,
//   inverse(new world RS) (Matrix3x3f::Invert 0x763D60: InvertMatrix4x4_Full 0x767350) times the old world RS, the diagonal.
//   A turned transform therefore gets a local scale an ulp or two off its old one (1 -> 3f7ffffe on one axis; glue probe frame
//   210); Unity 6 keeps the local scale (and its own position / rotation arithmetic).
// Arithmetic: the editor's MSVC SSE2 code evaluates each float expression in double and rounds at a float variable or store; F()
// marks those points, every other operation is in double (explicit casts: Unity 6's Mono would otherwise keep float locals wide,
// CD-032 B83). Term orders are the editor's.
// Pure C# (no UnityEngine): the game's wrapper is EW2U4Parent.Set; the oracle Inventory/probes/reparent421 compiles this file under
// .NET and judges it against the editor's own functions in x86emu.
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-039); judged by Inventory/probes/reparent421/reparent421.py.
using System;

public static class EW2U4Reparent421
{
	// chain layout: 10 floats per level (local position 3, local rotation x y z w, local scale 3), level 0 the transform itself,
	// then its parent, up to the root
	public const int Stride = 10;

	static float F(double d) { return (float)d; }

	static readonly float[] sOldRS = new float[9], sNewRS = new float[9], sTmp = new float[9], sScale = new float[9];
	static readonly float[] s44 = new float[16], s44o = new float[16], sW = new float[32];

	// Transform::RecalculateTransformType 0x70BE90 (the scale part): 0 = kNoScaleTransform. NaN (2026-12-01, the editor's branches:
	// comisd eps, d; jbe -> scaled, so a NaN difference counts as scaled; comisd 0, y*x*z; jbe -> 2, so a NaN product is 2; comiss 0, x;
	// jbe -> 1, so a NaN x is 1): every test is written as the binary's ordered 'less than', negated where it jumps on 'not below'
	public static int TransformType(float x, float y, float z)
	{
		float d = F((double)x - y); if (d < 0f) d = -d;
		float e = F((double)y - z); if (e < 0f) e = -e;
		if (!(d < 9.99999974737875e-05f) || !(e < 9.99999974737875e-05f)) return 0.0 > (double)y * x * z ? 6 : 2;
		float f = F((double)x - 1.0); if (f < 0f) f = -f;
		if (!(f < 9.99999974737875e-05f)) return 0f > x ? 6 : 1;
		return 0;
	}

	// Transform::GetRotation 0x70EE60: R = P * R up the chain, four products summed in double, rounded once
	static void WorldRotation(float[] c, int b, int n, out float rx, out float ry, out float rz, out float rw)
	{
		rx = c[b + 3]; ry = c[b + 4]; rz = c[b + 5]; rw = c[b + 6];
		for (int i = 1; i < n; i++)
		{
			int o = b + Stride * i;
			double px = c[o + 3], py = c[o + 4], pz = c[o + 5], pw = c[o + 6], x = rx, y = ry, z = rz, w = rw;
			rx = F(x * pw + px * w + z * py - y * pz);
			ry = F(py * w + y * pw + pz * x - z * px);
			rz = F(z * pw + pz * w + y * px - py * x);
			rw = F(w * pw - px * x - y * py - pz * z);
		}
	}

	// QuaternionToMatrix 0x76A310 (column-major, m[row + 3 col])
	static void ToMatrix(double qx, double qy, double qz, double qw, float[] m)
	{
		float x2 = F(qx * 2.0), y2 = F(qy * 2.0), z2 = F(qz * 2.0);
		float xx = F(qx * x2), yy = F(qy * y2), zz = F(qz * z2);
		float xy = F(qx * y2), xz = F(qx * z2), yz = F(qy * z2);
		float wx = F(qw * x2), wy = F(qw * y2), wz = F(qw * z2);
		m[0] = F(1.0 - ((double)zz + yy)); m[1] = F((double)wz + xy); m[2] = F((double)xz - wy);
		m[3] = F((double)xy - wz); m[4] = F(1.0 - ((double)zz + xx)); m[5] = F((double)wx + yz);
		m[6] = F((double)wy + xz); m[7] = F((double)yz - wx); m[8] = F(1.0 - ((double)yy + xx));
	}

	// Matrix3x3f::operator*= 0x763E00: a = a * b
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

	// Transform::GetWorldRotationAndScale 0x70E2D0: (parent's RS) * QuaternionToMatrix(local rotation) * diag(local scale)
	static void WorldRS(float[] c, int b, int n, float[] res)
	{
		if (n > 1) { WorldRS(c, b + Stride, n - 1, res); ToMatrix(c[b + 3], c[b + 4], c[b + 5], c[b + 6], sTmp); MulInto(res, sTmp); }
		else ToMatrix(c[b + 3], c[b + 4], c[b + 5], c[b + 6], res);
		sScale[0] = c[b + 7]; sScale[1] = 0f; sScale[2] = 0f; sScale[3] = 0f; sScale[4] = c[b + 8]; sScale[5] = 0f;
		sScale[6] = 0f; sScale[7] = 0f; sScale[8] = c[b + 9];
		MulInto(res, sScale);
	}

	// RotateVectorByQuat as inlined in GetPosition 0x70EAA0 / InverseTransformPoint 0x710A30 (each component one double expression)
	static void RotVec(double qx, double qy, double qz, double qw, double vx, double vy, double vz, out float ox, out float oy, out float oz)
	{
		float x2 = F(qx * 2.0), y2 = F(qy * 2.0), z2 = F(qz * 2.0);
		float xx = F(qx * x2), yy = F(qy * y2), zz = F(qz * z2);
		float xy = F(qx * y2), xz = F(qx * z2), yz = F(qy * z2);
		float wx = F(qw * x2), wy = F(qw * y2), wz = F(qw * z2);
		ox = F((1.0 - ((double)zz + yy)) * vx + ((double)xy - wz) * vy + ((double)wy + xz) * vz);
		oy = F((1.0 - ((double)zz + xx)) * vy + ((double)wz + xy) * vx + ((double)yz - wx) * vz);
		oz = F(((double)wx + yz) * vy + ((double)xz - wy) * vx + (1.0 - ((double)yy + xx)) * vz);
	}

	// Transform::GetPosition 0x70EAA0: local position, then per ancestor scale (float products), rotate, translate (float adds)
	static void WorldPosition(float[] c, int b, int n, out float px, out float py, out float pz)
	{
		px = c[b]; py = c[b + 1]; pz = c[b + 2];
		for (int i = 1; i < n; i++)
		{
			int o = b + Stride * i;
			float sx = F((double)px * c[o + 7]), sy = F((double)c[o + 8] * py), sz = F((double)c[o + 9] * pz);
			float rx, ry, rz;
			RotVec(c[o + 3], c[o + 4], c[o + 5], c[o + 6], sx, sy, sz, out rx, out ry, out rz);
			px = F((double)c[o] + rx); py = F((double)c[o + 1] + ry); pz = F((double)c[o + 2] + rz);
		}
	}

	// Transform::InverseTransformPoint 0x710A30 (recursive: the father first)
	static void InversePoint(float[] c, int b, int n, float vx, float vy, float vz, out float ox, out float oy, out float oz)
	{
		if (n > 1) InversePoint(c, b + Stride, n - 1, vx, vy, vz, out vx, out vy, out vz);
		float dx = F((double)vx - c[b]), dy = F((double)vy - c[b + 1]), dz = F((double)vz - c[b + 2]);
		RotVec(-c[b + 3], -c[b + 4], -c[b + 5], c[b + 6], dx, dy, dz, out ox, out oy, out oz);
		if (TransformType(c[b + 7], c[b + 8], c[b + 9]) != 0)
		{
			ox = F((double)ox * InvScale(c[b + 7])); oy = F((double)oy * InvScale(c[b + 8])); oz = F((double)oz * InvScale(c[b + 9]));
		}
	}

	// InverseTransformPoint 0x710A30: comisd |s|, eps; jbe -> 0 (a NaN scale gives 0, 2026-12-01)
	static float InvScale(float s) { float a = s < 0f ? -s : s; return a > 9.99999974737875e-06f ? F(1.0 / s) : 0f; }

	static bool Finite(float f) { return !float.IsNaN(f) && !float.IsInfinity(f); }

	// InvertMatrix4x4_Full 0x767350 (Mesa's invert_matrix_general: partial pivoting on a 4 x 8 work array); false = singular (out 0)
	static bool Invert44(float[] m, float[] o)
	{
		float[] w = sW;
		for (int r = 0; r < 4; r++)
		{
			int k = 8 * r;
			w[k] = m[r]; w[k + 1] = m[4 + r]; w[k + 2] = m[8 + r]; w[k + 3] = m[12 + r];
			w[k + 4] = r == 0 ? 1f : 0f; w[k + 5] = r == 1 ? 1f : 0f; w[k + 6] = r == 2 ? 1f : 0f; w[k + 7] = r == 3 ? 1f : 0f;
		}
		int r0 = 0, r1 = 8, r2 = 16, r3 = 24, t;
		if (Math.Abs((double)w[r3]) > Math.Abs((double)w[r2])) { t = r3; r3 = r2; r2 = t; }
		if (Math.Abs((double)w[r2]) > Math.Abs((double)w[r1])) { t = r2; r2 = r1; r1 = t; }
		if (Math.Abs((double)w[r1]) > Math.Abs((double)w[r0])) { t = r1; r1 = r0; r0 = t; }
		if (w[r0] == 0f) { Array.Clear(o, 0, 16); return false; }
		float m1 = F((double)w[r1] / w[r0]), m2 = F((double)w[r2] / w[r0]), m3 = F((double)w[r3] / w[r0]), s;
		for (int j = 1; j < 8; j++)
		{
			s = w[r0 + j];
			if (j >= 4 && s == 0f) continue;
			w[r1 + j] = F((double)w[r1 + j] - (double)s * m1); w[r2 + j] = F((double)w[r2 + j] - (double)s * m2); w[r3 + j] = F((double)w[r3 + j] - (double)s * m3);
		}
		if (Math.Abs((double)w[r3 + 1]) > Math.Abs((double)w[r2 + 1])) { t = r3; r3 = r2; r2 = t; }
		if (Math.Abs((double)w[r2 + 1]) > Math.Abs((double)w[r1 + 1])) { t = r2; r2 = r1; r1 = t; }
		if (w[r1 + 1] == 0f) { Array.Clear(o, 0, 16); return false; }
		m2 = F((double)w[r2 + 1] / w[r1 + 1]); m3 = F((double)w[r3 + 1] / w[r1 + 1]);
		for (int j = 2; j < 8; j++)
		{
			s = w[r1 + j];
			if (j >= 4 && s == 0f) continue;
			w[r2 + j] = F((double)w[r2 + j] - (double)m2 * s); w[r3 + j] = F((double)w[r3 + j] - (double)m3 * s);
		}
		if (Math.Abs((double)w[r3 + 2]) > Math.Abs((double)w[r2 + 2])) { t = r3; r3 = r2; r2 = t; }
		if (w[r2 + 2] == 0f) { Array.Clear(o, 0, 16); return false; }
		m3 = F((double)w[r3 + 2] / w[r2 + 2]);
		for (int j = 3; j < 8; j++) w[r3 + j] = F((double)w[r3 + j] - (double)m3 * w[r2 + j]);
		if (w[r3 + 3] == 0f) { Array.Clear(o, 0, 16); return false; }
		s = F(1.0 / w[r3 + 3]);
		for (int j = 4; j < 8; j++) w[r3 + j] = F((double)w[r3 + j] * s);
		m2 = w[r2 + 3]; s = F(1.0 / w[r2 + 2]);
		for (int j = 4; j < 8; j++) w[r2 + j] = F(((double)w[r2 + j] - (double)w[r3 + j] * m2) * s);
		m1 = w[r1 + 3];
		for (int j = 4; j < 8; j++) w[r1 + j] = F((double)w[r1 + j] - (double)w[r3 + j] * m1);
		float m0 = w[r0 + 3];
		for (int j = 4; j < 8; j++) w[r0 + j] = F((double)w[r0 + j] - (double)w[r3 + j] * m0);
		m1 = w[r1 + 2]; s = F(1.0 / w[r1 + 1]);
		for (int j = 4; j < 8; j++) w[r1 + j] = F(((double)w[r1 + j] - (double)w[r2 + j] * m1) * s);
		m0 = w[r0 + 2];
		for (int j = 4; j < 8; j++) w[r0 + j] = F((double)w[r0 + j] - (double)w[r2 + j] * m0);
		m0 = w[r0 + 1]; s = F(1.0 / w[r0]);
		for (int j = 4; j < 8; j++) w[r0 + j] = F(((double)w[r0 + j] - (double)w[r1 + j] * m0) * s);
		int[] rows = sRows; rows[0] = r0; rows[1] = r1; rows[2] = r2; rows[3] = r3;
		for (int r = 0; r < 4; r++)
			for (int c = 0; c < 4; c++) o[4 * c + r] = w[rows[r] + 4 + c];
		return true;
	}
	static readonly int[] sRows = new int[4];

	// Matrix3x3f::Invert 0x763D60: through Matrix4x4f (0x765160) and InvertMatrix4x4_Full, the 3 x 3 part copied back
	static void Invert33(float[] a)
	{
		for (int i = 0; i < 16; i++) s44[i] = 0f;
		s44[0] = a[0]; s44[1] = a[1]; s44[2] = a[2]; s44[4] = a[3]; s44[5] = a[4]; s44[6] = a[5]; s44[8] = a[6]; s44[9] = a[7];
		s44[10] = a[8]; s44[15] = 1f;
		Invert44(s44, s44o);
		a[0] = s44o[0]; a[1] = s44o[1]; a[2] = s44o[2]; a[3] = s44o[4]; a[4] = s44o[5]; a[5] = s44o[6]; a[6] = s44o[8];
		a[7] = s44o[9]; a[8] = s44o[10];
	}

	static readonly float[] sLR = new float[4];

	// Transform::SetRotationSafe 0x714C50 for `transform.rotation = q` (and LookAt 0xABF180, which ends in it): the local rotation
	// 4.2.1 stores. parentCh / nPar: the transform's parent and its ancestors (nPar 0 = a root). lr (4 floats): in, the current
	// local rotation; out, the stored one. false = refused (a NaN / inf input or result: lr keeps the current rotation).
	public static bool RotationSafe(float[] parentCh, int nPar, float qx, float qy, float qz, float qw, float[] lr)
	{
		if (!(Finite(qx) && Finite(qy) && Finite(qz) && Finite(qw))) return false;
		float ax = qx, ay = qy, az = qz, aw = qw, lx, ly, lz, lw;
		if (nPar > 0)
		{
			float rx, ry, rz, rw;
			WorldRotation(parentCh, 0, nPar, out rx, out ry, out rz, out rw);
			double ix = -(double)rx, iy = -(double)ry, iz = -(double)rz, iw = rw, x = qx, y = qy, z = qz, w = qw;
			ax = F(iw * x + ix * w + iy * z - iz * y);
			ay = F(iw * y + iy * w + iz * x - ix * z);
			az = F(iw * z + iz * w + ix * y - iy * x);
			aw = F(iw * w - ix * x - iy * y - iz * z);
			float mag = F(Math.Sqrt(F((double)ay * ay + (double)ax * ax + (double)az * az + (double)aw * aw)));
			if (!(mag < 9.99999974737875e-06f)) { double d = mag; lx = F(ax / d); ly = F(ay / d); lz = F(az / d); lw = F(aw / d); }
			else { lx = 0f; ly = 0f; lz = 0f; lw = 1f; }
		}
		else
		{
			float mag = F(Math.Sqrt(F((double)ay * ay + (double)ax * ax + (double)az * az + (double)aw * aw)));
			if (!(mag < 9.99999974737875e-06f)) { double d = mag; lx = F(ax / d); ly = F(ay / d); lz = F(az / d); lw = F(aw / d); }
			else { lx = 0f; ly = 0f; lz = 0f; lw = 1f; }
		}
		// (SetRotationSafe 0x714C50: comisd eps, mag; jbe -> divide: a NaN magnitude divides, giving a NaN rotation, 2026-12-01)
		// SetLocalRotation 0x714580 stores it as is (NaN / inf refused)
		if (!(Finite(lx) && Finite(ly) && Finite(lz) && Finite(lw))) return false;
		lr[0] = lx; lr[1] = ly; lr[2] = lz; lr[3] = lw;
		return true;
	}

	// Transform::GetPosition 0x70EAA0 of the chain's level 0 (the world position LookAt 0xABF180 starts from)
	public static void WorldPosition(float[] c, int n, out float px, out float py, out float pz) { WorldPosition(c, 0, n, out px, out py, out pz); }

	// Transform::GetRotation 0x70EE60 of the chain's level 0
	public static void WorldRotation(float[] c, int n, out float rx, out float ry, out float rz, out float rw) { WorldRotation(c, 0, n, out rx, out ry, out rz, out rw); }

	// The re-parent. oldCh: the transform and its current ancestors (nOld >= 1); newCh: the new parent and its ancestors (nNew 0 =
	// no parent). o (10 floats): the new local position, rotation, scale. Returns false when 4.2.1 would keep the rotation (a NaN /
	// inf world rotation: SetRotationSafe refuses it; o then holds the old local rotation) - the position and scale are still set.
	public static bool Compute(float[] oldCh, int nOld, float[] newCh, int nNew, float[] o)
	{
		float px, py, pz, qx, qy, qz, qw;
		WorldPosition(oldCh, 0, nOld, out px, out py, out pz);
		WorldRotation(oldCh, 0, nOld, out qx, out qy, out qz, out qw);
		WorldRS(oldCh, 0, nOld, sOldRS);
		// SetRotationSafe 0x714C50 (the new parent's chain), then SetLocalRotation stores the result
		sLR[0] = oldCh[3]; sLR[1] = oldCh[4]; sLR[2] = oldCh[5]; sLR[3] = oldCh[6];
		bool rotOk = RotationSafe(newCh, nNew, qx, qy, qz, qw, sLR);
		float lx = sLR[0], ly = sLR[1], lz = sLR[2], lw = sLR[3];
		o[3] = lx; o[4] = ly; o[5] = lz; o[6] = lw;
		// SetPosition 0x7151E0: refuses a NaN / inf world position (any component's exponent all ones); SetLocalPosition 0x714320
		// refuses a NaN / inf local result the same way; either keeps the old local position (2026-12-01, CD-039 NaN / inf item)
		o[0] = oldCh[0]; o[1] = oldCh[1]; o[2] = oldCh[2];
		if (Finite(px) && Finite(py) && Finite(pz))
		{
			if (nNew > 0) InversePoint(newCh, 0, nNew, px, py, pz, out px, out py, out pz);
			if (Finite(px) && Finite(py) && Finite(pz)) { o[0] = px; o[1] = py; o[2] = pz; }
		}
		// SetWorldRotationAndScale 0x715AB0: local scale 1, new world RS, inverted, times the old world RS
		if (nNew > 0) { WorldRS(newCh, 0, nNew, sNewRS); ToMatrix(lx, ly, lz, lw, sTmp); MulInto(sNewRS, sTmp); }
		else ToMatrix(lx, ly, lz, lw, sNewRS);
		sScale[0] = 1f; sScale[1] = 0f; sScale[2] = 0f; sScale[3] = 0f; sScale[4] = 1f; sScale[5] = 0f; sScale[6] = 0f; sScale[7] = 0f; sScale[8] = 1f;
		MulInto(sNewRS, sScale);
		Invert33(sNewRS);
		MulInto(sNewRS, sOldRS);
		o[7] = sNewRS[0]; o[8] = sNewRS[4]; o[9] = sNewRS[8];
		return rotOk;
	}

	static byte[] sA = new byte[64], sB = new byte[64];

	// SemiNumericCompare 0x92EA90 on the names' UTF-8 bytes (Object::GetName): a digit run is one value (its number + '0', int
	// arithmetic as the x86 code wraps), a byte from ':' up is its lower-case form + 0x7FFFFEFF, a byte below '0' is itself; at
	// the end of both strings the result is the difference of the bytes consumed (str2 - str1)
	public static int SemiNumericCompare(string a, string b)
	{
		int na = Utf8(a, ref sA), nb = Utf8(b, ref sB);
		int i = 0, j = 0;
		unchecked
		{
			while (true)
			{
				int c1 = Next(sA, na, ref i), c2 = Next(sB, nb, ref j);
				if (c1 != c2) return c1 - c2;
				if (c1 == 0) return j - i;
			}
		}
	}

	static int Next(byte[] s, int n, ref int i)
	{
		unchecked
		{
			int c = i < n ? s[i] : 0;
			if (c >= 0x30 && c <= 0x39)
			{
				int v = 0;
				while (true)
				{
					sbyte sc = (sbyte)(i < n ? s[i] : 0);
					if (sc > 57) break;
					v = sc + 10 * v - 48;
					i++;
					sc = (sbyte)(i < n ? s[i] : 0);
					if (sc < 48) break;
				}
				return v + 48;
			}
			i++;
			if (c >= 0x30)
			{
				if ((byte)(c - 65) <= 25) c |= 0x20;
				return c + 2147483391;
			}
			return c;
		}
	}

	static int Utf8(string s, ref byte[] buf)
	{
		int n = 0;
		bool ascii = true;
		for (int k = 0; k < s.Length; k++) if (s[k] >= 0x80) { ascii = false; break; }
		if (ascii)
		{
			if (buf.Length < s.Length) buf = new byte[s.Length * 2];
			for (int k = 0; k < s.Length; k++) buf[n++] = (byte)s[k];
			return n;
		}
		int len = System.Text.Encoding.UTF8.GetByteCount(s);
		if (buf.Length < len) buf = new byte[len * 2];
		return System.Text.Encoding.UTF8.GetBytes(s, 0, s.Length, buf, 0);
	}
}
