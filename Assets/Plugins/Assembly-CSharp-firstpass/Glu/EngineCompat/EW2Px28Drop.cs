// EW2 CD-029 (2026-11-10, KB topic 27 L-SYS-01/02): Unity 4.2.1's loot-drop contact physics (PhysX 2.8.3), for ONE rotation-frozen
// dynamic box against one static box (the ground). Pure C# (no UnityEngine): the same file runs in the game (EW2U4LootDrop) and in the
// offline validator (Inventory/probes/drop_twoengine/emu), which replays the probe's 2,000 cases against the real PhysX 2.8.3 libraries.
// Rules: Chop Chop Caveman's device-proven PhysX 2.8 transcription (iOS Projects/Chop Chop Caveman, PhysX28World.cs: BoxBox7B3D3C =
// sub_7B3D3C + clipper sub_7B2D9C, EmitPatches / PrunePatches / WriteAnchors = sub_7E0E64 / sub_7E08C0, EmitRows = sub_7E389C, SolveBlock7
// = sub_7F8950 / sub_7F99BC, StepCore order, EnergySleep = sub_7FEE88); our own check of them: Reports/P27/drop/README.md.
// Narrowed to this case: the drop is shape0 (created after the level's statics: larger element id), its partners are static boxes (EW2's
// plane and airWall colliders are all BoxColliders), no joints, linear damping 0, rotation frozen. PhysX 2.8 applies a frozen rotation AFTER the integration (sub_7FF3BC: angular velocity zeroed, orientation
// rebuilt from the previous one; CCC FreezeAfter): the solver still uses the box's inverse inertia, so contact and friction rows have their
// angular terms and the step's angular velocity is dropped at its end. With the orientation constant, anchors are world offsets.
// v1.1 (2026-11-13, KB census lead F2): several static pairs (a drop on a seam between two ground boxes): the caller passes the pairs
// NEWEST-FIRST (EW2U4LootDropBody) and gravity is scaled by 1/n while n > 1 pairs keep touching (adaptive force); both MEASURED against the
// PC PhysX 2.8.3 libraries and 4.2.1 (Reports/P27/drop/README.md, "Several ground boxes").
// v1.2 (2026-11-17, KB L-SYS-31, Reports/LSYS31/drops_fix/README.md): a pair can be a KINEMATIC box (the player's BoxCollider on its
// kinematic Rigidbody): infinite mass and no velocity like a static box (Unity 4.2.1 moves a transform-driven kinematic body by teleport),
// but its anchors ride in its own frame. MEASURED: the real PhysX 2.8.3 libraries (physx283/kdrop.cpp) = 4.2.1 on the probe's three
// squeezed drops; this emulation vs those libraries on 2,000 squeeze cases (Inventory/probes/drop_twoengine/emu_k).
using System;
using System.Collections.Generic;

namespace Glu.EngineCompat
{
	public struct Px28V
	{
		public float x, y, z;
		public Px28V(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
		public static Px28V operator +(Px28V a, Px28V b) { return new Px28V((float)(a.x + b.x), (float)(a.y + b.y), (float)(a.z + b.z)); }
		public static Px28V operator -(Px28V a, Px28V b) { return new Px28V((float)(a.x - b.x), (float)(a.y - b.y), (float)(a.z - b.z)); }
		public static Px28V operator -(Px28V a) { return new Px28V(-a.x, -a.y, -a.z); }
		public static Px28V operator *(float s, Px28V a) { return new Px28V((float)(s * a.x), (float)(s * a.y), (float)(s * a.z)); }
		public static float Dot(Px28V a, Px28V b) { return (float)((float)((float)(a.x * b.x) + (float)(a.y * b.y)) + (float)(a.z * b.z)); }   // D3N: ((ax*bx + ay*by) + az*bz)
		public float this[int i] { get { return i == 0 ? x : i == 1 ? y : z; } }
	}

	// a box as the contact pose cache gives it: centre, half extents, axes (matrix columns)
	public struct Px28Box { public Px28V c, e, a0, a1, a2; }

	public sealed class Px28Drop
	{
		public const float ContactBeta = 0.8f, BounceThreshold = -2f, SleepEnergy = 0.005f;
		public static readonly float WakeDesc = BitConverter.ToSingle(BitConverter.GetBytes(0x3ECCCCCC), 0);   // body desc wake counter 0.39999998
		static readonly float SleepGate = BitConverter.ToSingle(BitConverter.GetBytes(0x3E4CCCCC), 0);
		static readonly float BbEps = BitConverter.ToSingle(BitConverter.GetBytes(0x358637BD), 0);
		static readonly float BbHyst = BitConverter.ToSingle(BitConverter.GetBytes(0x3F7FBE77), 0);
		static readonly float TanBranch = BitConverter.ToSingle(BitConverter.GetBytes(0x3F3504F3), 0);

		public float SkinSum = 0.02f;   // 2 x skin width (Unity: minPenetrationForPenalty 0.01)
		public int Iterations = 6;      // solverIterationCount

		// body state: x = mass-frame position (= the box centre for a single-box body), v = linear velocity
		public Px28V x, v;
		public Px28V a0, a1, a2, e;     // drop box axes (fixed: rotation frozen) and half extents
		public float invM = 1f;
		public float i00, i01, i02, i11, i12, i22;   // world inverse inertia (symmetric)
		Px28V w;                        // angular velocity inside a step (0 at its start and end: frozen rotation)

		// a single box of mass m with its centre at the mass centre: principal frame = the box axes (updateMassFromShapes(0, m))
		public void SetBoxMass(float m)
		{
			invM = (float)(1f / m);
			float sx = (float)(2f * e.x), sy = (float)(2f * e.y), sz = (float)(2f * e.z), k = (float)(m / 12f);
			float j0 = (float)(1f / ((float)(k * ((float)((float)(sy * sy) + (float)(sz * sz)))))), j1 = (float)(1f / ((float)(k * ((float)((float)(sx * sx) + (float)(sz * sz)))))), j2 = (float)(1f / ((float)(k * ((float)((float)(sx * sx) + (float)(sy * sy))))));
			Px28V[] A = { a0, a1, a2 }; float[] J = { j0, j1, j2 };
			i00 = i01 = i02 = i11 = i12 = i22 = 0f;
			for (int a = 0; a < 3; a++)
			{
				Px28V c = A[a]; float j = J[a];
				i00 =(float)(i00+((float)((float)(c.x * c.x) * j))); i01 =(float)(i01+((float)((float)(c.x * c.y) * j))); i02 =(float)(i02+((float)((float)(c.x * c.z) * j))); i11 =(float)(i11+((float)((float)(c.y * c.y) * j))); i12 =(float)(i12+((float)((float)(c.y * c.z) * j))); i22 =(float)(i22+((float)((float)(c.z * c.z) * j)));
			}
		}
		Px28V IMul(Px28V c) { return new Px28V((float)((float)((float)(c.x * i00) + (float)(c.y * i01)) + (float)(c.z * i02)), (float)((float)((float)(c.x * i01) + (float)(c.y * i11)) + (float)(c.z * i12)), (float)((float)((float)(c.x * i02) + (float)(c.y * i12)) + (float)(c.z * i22))); }
		static Px28V Cross(Px28V r, Px28V n) { return new Px28V((float)((float)(r.y * n.z) - (float)(r.z * n.y)), (float)((float)(r.z * n.x) - (float)(r.x * n.z)), (float)((float)(r.x * n.y) - (float)(r.y * n.x))); }
		public float sleepTimer = WakeDesc;
		public bool asleep;
		Px28V accLin;

		internal struct Contact { public Px28V p, n; public float sep; }
		internal sealed class Anchor { public Px28V l0, l1; }   // l0: offset from the body position (world; rotation frozen), l1: world point (static) or the point in the partner box's frame (kinematic)
		internal sealed class Patch { public Px28V n; public readonly List<Anchor> anchors = new List<Anchor>(); public int state; public bool reset; public readonly List<Contact> pts = new List<Contact>(); }

		// one static partner (its contact manager): the box as the pose cache gives it, the combined material, the generator's axis cache,
		// the patches. The caller keeps one per static collider and passes the pairs whose bounds overlap the drop's at this step.
		public sealed class Pair
		{
			public Px28Box box;
			public float mus = 0.6f, mud = 0.6f, bounce = 0f;
			public bool kinematic;   // v1.2: the partner is a kinematic box (anchors in its frame); the caller refreshes box every step
			internal int bbCache;
			internal bool points;
			internal readonly List<Patch> patches = new List<Patch>();
			public void Reset() { patches.Clear(); bbCache = 0; points = false; }   // the pair left the broadphase: its contact manager goes
			public int Patches { get { return patches.Count; } }
		}
		readonly List<Pair> _live = new List<Pair>();
		readonly List<Contact> _pts = new List<Contact>();
		readonly List<Contact> _runPts = new List<Contact>();

		public int Contacts;   // points generated at the last step (diagnostics)
		public int TouchingPairs;   // static pairs that generated points at the last step (adaptive force, diagnostics)

		public void Wake() { asleep = false; if (sleepTimer < WakeDesc) sleepTimer = WakeDesc; }

		// one simulate(dt) with the static pairs that exist at this step (bounds overlap), in the solver's row order
		public void Step(List<Pair> pairs, float dt, Px28V g)
		{
			// island pass (start of the step): a lone body whose counter reached 0 goes to sleep with its velocities cleared
			if (asleep) return;
			if (sleepTimer == 0f) { asleep = true; v = new Px28V(); accLin = new Px28V(); return; }
			foreach (Pair q in _live) if (!pairs.Contains(q)) q.Reset();
			_live.Clear(); _live.AddRange(pairs);
			// narrowphase on the poses at simulate start: per pair prune, generate, patches / anchors (a pair without points: prune only)
			Px28Box drop = new Px28Box { c = x, e = e, a0 = a0, a1 = a1, a2 = a2 };
			Contacts = 0;
			int touching = 0;
			foreach (Pair q in pairs)
			{
				bool was = q.points;
				Prune(q);
				_pts.Clear();
				q.points = BoxBox(drop, q.box, ref q.bbCache, _pts);
				if (q.points) { EmitPatches(q); Contacts += _pts.Count; if (was) touching++; }
			}
			// velocity update (sub_7F31E8): v = dt*a + v; linear damping 0
			// v1.1 (2026-11-13, KB census lead F2, MEASURED vs the PC PhysX 2.8.3 libraries and 4.2.1, two ground boxes at a seam): adaptive
			// force - gravity is scaled by 1/n when n > 1 static pairs touch at this step and touched at the previous one (topic 16 transferable
			// row 2); a pair whose contacts first appear this step does not count yet (step 0 keeps full gravity)
			float gs = touching > 1 ? (float)(1f / touching) : 1f;
			v = new Px28V((float)((float)(dt * ((float)(g.x * gs))) + v.x), (float)((float)(dt * ((float)(g.y * gs))) + v.y), (float)((float)(dt * ((float)(g.z * gs))) + v.z));
			// rows (sub_7E389C) for every live pair, then N biased passes (friction in the last), v_int, conclude. MEASURED (2026-11-10, 2,000
			// cases vs the PC 2.8.3 libraries): a pair without points this step still marks its patches unmatched (state 2: deleted at the next
			// prune); skipping the row builder for it, as CCC found on the iOS 3.5 build, gives 67 mismatching cases instead of 4
			_blks.Clear(); _blkUsed = 0; _rowUsed = 0;
			foreach (Pair q in pairs) BuildRows(q, dt);
			for (int it = 0; it < Iterations; it++) Solve(false, it == Iterations - 1);
			Px28V vInt = v;
			Solve(true, true);
			Px28V px = x;
			x = new Px28V((float)(x.x + (float)(dt * vInt.x)), (float)(x.y + (float)(dt * vInt.y)), (float)(x.z + (float)(dt * vInt.z)));
			w = new Px28V();   // frozen rotation (sub_7FF3BC): angular velocity 0, orientation back to the previous one
			EnergySleep(px, dt, pairs.Count);   // n = the body's contact interactions
			TouchingPairs = touching;
		}

		// ---- sub_7E0E64 prune: a patch goes when unmatched last step (state 2) or an anchor's normal gap reaches skinSum
		void Prune(Pair q)
		{
			List<Patch> _patches = q.patches;
			for (int i = 0; i < _patches.Count; )
			{
				Patch pa = _patches[i];
				bool kill = pa.state == 2;
				for (int k = 0; !kill && k < pa.anchors.Count && k < 2; k++)
				{
					Anchor an = pa.anchors[k];
					float gap = Px28V.Dot(an.l0 + x - L1(q, an), pa.n);
					if (Math.Abs(gap) >= SkinSum) kill = true;
				}
				if (kill) { _patches[i] = _patches[_patches.Count - 1]; _patches.RemoveAt(_patches.Count - 1); continue; }
				pa.pts.Clear(); i++;
			}
		}

		// ---- sub_7E0E64 regeneration: the generator's points share one normal (one run). sub_7E2458 groups them by up to 4 points, and each
		// group is HEAD-inserted into the patch: with more than 4 points the later group's rows come first (rows follow the patch's group list)
		void EmitPatches(Pair q0)
		{
			List<Patch> _patches = q0.patches;
			Px28V n = _pts[0].n;
			Patch pa = null;
			foreach (Patch q in _patches) if (Px28V.Dot(q.n, n) >= 0.999f) { pa = q; break; }
			if (pa == null) { pa = new Patch { n = n }; _patches.Add(pa); }
			pa.state = 1;
			int prevCount = pa.anchors.Count;
			bool slip = pa.reset;
			bool rebuild = prevCount == 0 || (prevCount == 1 && _pts.Count > 1) || slip;
			pa.reset = false;
			// audit 2026-12-17: the group inserted at the head point by point, last first (the same order as InsertRange of the group,
			// without GetRange's list per group)
			for (int g0 = 0; g0 < _pts.Count; g0 += 4)
				for (int k = Math.Min(4, _pts.Count - g0) - 1; k >= 0; k--) pa.pts.Insert(0, _pts[g0 + k]);
			if (!rebuild) return;
			_runPts.Clear(); int i0 = 0, i1 = -1; float dmax = 0f;
			foreach (Contact c in _pts)
			{
				_runPts.Add(c); int k = _runPts.Count - 1;
				if (k == 0) continue;
				if (k == 1) { i1 = 1; dmax = Dist2(_runPts[0].p, _runPts[1].p); continue; }
				float d0 = Dist2(_runPts[k].p, _runPts[i0].p);
				if (dmax < d0) { i1 = k; dmax = d0; continue; }
				float d1 = Dist2(_runPts[k].p, _runPts[i1].p);
				if (dmax < d1) { i0 = k; dmax = d1; }
			}
			// sub_7E08C0
			if (prevCount != 0 && i1 < 0 && !slip) return;
			pa.anchors.Clear();
			pa.anchors.Add(new Anchor { l0 = _runPts[i0].p - x, l1 = L1Of(q0, _runPts[i0].p) });
			if (i1 >= 0) pa.anchors.Add(new Anchor { l0 = _runPts[i1].p - x, l1 = L1Of(q0, _runPts[i1].p) });
		}
		static float Dist2(Px28V a, Px28V b) { Px28V d = a - b; return Px28V.Dot(d, d); }
		// v1.2: an anchor's partner point - static pairs keep the world point, kinematic pairs keep it in the partner box's frame
		static Px28V L1(Pair q, Anchor an)
		{
			if (!q.kinematic) return an.l1;
			Px28Box b = q.box;
			return b.c + an.l1.x * b.a0 + an.l1.y * b.a1 + an.l1.z * b.a2;
		}
		static Px28V L1Of(Pair q, Px28V p)
		{
			if (!q.kinematic) return p;
			Px28Box b = q.box; Px28V d = p - b.c;
			return new Px28V(Px28V.Dot(d, b.a0), Px28V.Dot(d, b.a1), Px28V.Dot(d, b.a2));
		}

		// ---- rows: per matched patch its normal rows, then 2 tangent rows per anchor (block type 7)
		sealed class Row { public Px28V n, c0, i0; public float e, lam, target, m; }
		sealed class Blk { public readonly List<Row> nrows = new List<Row>(), frows = new List<Row>(); public Patch owner; public float mua, mub; public bool slip; }
		readonly List<Blk> _blks = new List<Blk>();
		// audit 2026-12-17: blocks and rows live for one step (built here, solved, then dropped at the next _blks.Clear), so they are
		// reused from per-drop pools with every field written as the constructors left it (lam 0, slip false); no allocation per step
		readonly List<Blk> _blkPool = new List<Blk>();
		readonly List<Row> _rowPool = new List<Row>();
		int _blkUsed, _rowUsed;
		Blk NewBlk(Patch owner, float mua, float mub)
		{
			Blk k;
			if (_blkUsed < _blkPool.Count) k = _blkPool[_blkUsed]; else { k = new Blk(); _blkPool.Add(k); }
			_blkUsed++;
			k.nrows.Clear(); k.frows.Clear(); k.owner = owner; k.mua = mua; k.mub = mub; k.slip = false;
			return k;
		}
		Row NewRow(Px28V n, Px28V c0, Px28V i0, float e, float target, float m)
		{
			Row r;
			if (_rowUsed < _rowPool.Count) r = _rowPool[_rowUsed]; else { r = new Row(); _rowPool.Add(r); }
			_rowUsed++;
			r.n = n; r.c0 = c0; r.i0 = i0; r.e = e; r.lam = 0f; r.target = target; r.m = m;
			return r;
		}
		void BuildRows(Pair q0, float dt)
		{
			float invDt = (float)(1f / dt), mus = q0.mus, mud = q0.mud, bounce = q0.bounce;
			foreach (Patch pp in q0.patches)
			{
				if (pp.state != 1) { pp.state = 2; continue; }
				pp.state = 0;
				Blk blk = NewBlk(pp, mus, mud);
				foreach (Contact c in pp.pts)
				{
					Px28V n = c.n, c0 = Cross(c.p - x, n), ci0 = IMul(c0);
					float K = (float)(Px28V.Dot(c0, ci0) + (float)(Px28V.Dot(n, n) * invM)), m = K != 0f ? (float)(1f / K) : 0f;   // static side: 0
					float bb = (float)((float)(((float)(c.sep + SkinSum)) * invDt) * ((float)(m * ContactBeta))), vt = 0f;
					if (bounce > 0f)
					{
						float vn = Px28V.Dot(n, v);
						if (BounceThreshold > vn) { bb = 0f; vt = -((float)(vn * bounce)); }
					}
					blk.nrows.Add(NewRow(n, c0, ci0, bb, vt, m));
				}
				_blks.Add(blk);
				if ((mus <= 0f && mud <= 0f) || pp.anchors.Count == 0) continue;
				Px28V nw = pp.n, vr = v;
				float dn = Px28V.Dot(vr, nw);
				Px28V vtt = new Px28V((float)(vr.x - (float)(nw.x * dn)), (float)(vr.y - (float)(nw.y * dn)), (float)(vr.z - (float)(nw.z * dn))), t1, t2;
				float q = Px28V.Dot(vtt, vtt);
				if (q > 0.1f)
				{
					float inv = (float)(1f / (float)Math.Sqrt(q));
					t1 = inv * vtt;
					t2 = new Px28V((float)((float)(t1.y * nw.z) - (float)(t1.z * nw.y)), (float)((float)(t1.z * nw.x) - (float)(nw.z * t1.x)), (float)((float)(nw.y * t1.x) - (float)(t1.y * nw.x)));
				}
				else t1 = Tan(nw, out t2);
				foreach (Anchor an in pp.anchors)
				{
					Px28V P1 = L1(q0, an), P0 = an.l0 + x, d = P1 - P0;
					float sa = Px28V.Dot(d, t1), sb = Px28V.Dot(d, t2);
					Px28V Q = new Px28V((float)((float)(P1.x - (float)(t1.x * sa)) - (float)(t2.x * sb)), (float)((float)(P1.y - (float)(t1.y * sa)) - (float)(t2.y * sb)), (float)((float)(P1.z - (float)(t1.z * sa)) - (float)(t2.z * sb)));
					Px28V r0 = Q - x, u = (x + r0) - P1;
					for (int ti = 0; ti < 2; ti++)
					{
						Px28V tt = ti == 0 ? t1 : t2, c0 = Cross(r0, tt), ci0 = IMul(c0);
						float K = (float)(Px28V.Dot(c0, ci0) + (float)(Px28V.Dot(tt, tt) * invM));
						blk.frows.Add(NewRow(tt, c0, ci0, (float)(invDt * Px28V.Dot(tt, u)), 0f, K != 0f ? (float)(1f / K) : 0f));
					}
				}
			}
		}

		// sub_7E4BA8: tangents of a normal when the tangential velocity is small
		static Px28V Tan(Px28V n, out Px28V t2)
		{
			if (Math.Abs(n.z) > TanBranch)
			{
				float a = (float)((float)(n.y * n.y) + (float)(n.z * n.z)), i = (float)(1f / (float)Math.Sqrt(a));
				float t10 = -((float)(n.z * i)), t11 = (float)(n.y * i), t13 = (float)(a * i), t16 = -((float)(n.x * t11)), t17 = (float)(n.x * t10);
				float L = (float)((float)((float)(0f * 0f) + (float)(t10 * t10)) + (float)(t11 * t11)), j = (float)(1f / (float)Math.Sqrt(L));
				float L2 = (float)((float)((float)(t13 * t13) + (float)(t16 * t16)) + (float)(t17 * t17)), j2 = (float)(1f / (float)Math.Sqrt(L2));
				t2 = new Px28V((float)(t13 * j2), (float)(t16 * j2), (float)(t17 * j2));
				return new Px28V((float)(0f * j), (float)(t10 * j), (float)(t11 * j));
			}
			else
			{
				float a = (float)((float)(n.x * n.x) + (float)(n.y * n.y)), i = (float)(1f / (float)Math.Sqrt(a));
				float t10 = -((float)(n.y * i)), t11 = (float)(n.x * i), t14 = -((float)(n.z * t11)), t15 = (float)(n.z * t10), t17 = (float)(a * i);
				float L = (float)((float)((float)(t10 * t10) + (float)(t11 * t11)) + (float)(0f * 0f)), j = (float)(1f / (float)Math.Sqrt(L));
				float L2 = (float)((float)((float)(t14 * t14) + (float)(t15 * t15)) + (float)(t17 * t17)), j2 = (float)(1f / (float)Math.Sqrt(L2));
				t2 = new Px28V((float)(t14 * j2), (float)(t15 * j2), (float)(t17 * j2));
				return new Px28V((float)(t10 * j), (float)(t11 * j), (float)(0f * j));
			}
		}

		// ---- sub_7F8950 (biased) / sub_7F99BC (conclude): one pass over the blocks; the static side has no velocity and no mass
		void Solve(bool conclude, bool last)
		{
			foreach (Blk k in _blks)
			{
				if (conclude)
				{
					foreach (Row r in k.nrows) if (r.e < 0f) r.e = 0f;
					foreach (Row r in k.frows) r.e = 0f;
				}
				float imp = 0f;
				foreach (Row r in k.nrows)
				{
					float Jv = (float)(Px28V.Dot(v, r.n) + Px28V.Dot(w, r.c0));
					float uu = (float)(((float)(r.target - Jv)) * r.m);
					float D = (float)(uu - r.e), lold = r.lam, L = (float)(lold + D);
					if (!(L < 0f)) r.lam = L; else { r.lam = 0f; D = -lold; }
					v = v + ((float)(D * invM)) * r.n; w = w + D * r.i0;
					imp =(float)(imp+(r.lam));
				}
				if (last && imp != 0f)
				{
					foreach (Row r in k.frows)
					{
						float jb = (float)((float)(Px28V.Dot(v, r.n) + Px28V.Dot(w, r.c0)) + r.e);
						float D = -((float)(jb * r.m)), lim = (float)(imp * k.mua), lold = r.lam, L = (float)(lold + D);
						float aL = Math.Abs(L);
						if (aL > lim) { L = (float)(L * ((float)((float)(k.mub * imp) / aL))); D = (float)(L - lold); k.slip = true; }
						r.lam = L;
						v = v + ((float)(D * invM)) * r.n; w = w + D * r.i0;
					}
				}
				if (conclude && k.slip) k.owner.reset = true;   // anchors rebuilt at the next regeneration
			}
		}

		// ---- sub_7FEE88 energy sleep (after the integration): counter decremented by dt; an energy wake raises it
		void EnergySleep(Px28V px, float dt, int nInter)
		{
			float c = sleepTimer;
			if (c < SleepGate)
			{
				float invDt = dt > 0f ? (float)(1f / dt) : 0f;
				float f = (float)(nInter + 1f), T = (float)(f * SleepEnergy);
				accLin = new Px28V((float)(accLin.x + (float)(invDt * ((float)(x.x - px.x)))), (float)(accLin.y + (float)(invDt * ((float)(x.y - px.y)))), (float)(accLin.z + (float)(invDt * ((float)(x.z - px.z)))));
				float E = (float)(((float)(0f + Px28V.Dot(accLin, accLin))) * 0.5f);   // angular term 0 (rotation frozen)
				if (T < E)
				{
					float r = (float)(E / T); if (r >= 2f) r = 2f;
					float wake = (float)((float)((float)(r * 0.5f) * WakeDesc) + (float)(dt * f));
					if (sleepTimer < wake) sleepTimer = wake;
					accLin = new Px28V();
				}
				c = sleepTimer;
			}
			if (c == 0f || (float)(c - dt) <= 0f) { accLin = new Px28V(); c = 0f; }
			else c = (float)(c - dt);
			sleepTimer = c;
		}

		// ---- sub_7B3D3C box-box generator + clipper sub_7B2D9C: contacts pushing box0 (n from box1 to box0); false (cache 0) when separated
		// the float's bits (the same reinterpretation BitConverter.GetBytes / ToInt32 made, without a 4-byte array per call)
		[System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Explicit)]
		struct FBits { [System.Runtime.InteropServices.FieldOffset(0)] public float f; [System.Runtime.InteropServices.FieldOffset(0)] public int i; }
		static int Bits(float f) { FBits u = new FBits(); u.f = f; return u.i; }
		static bool SB(float f) { return Bits(f) < 0; }
		static bool AbsGt(float f, float lim) { return (uint)(Bits(f) & 0x7fffffff) > (uint)Bits(lim); }
		static readonly int[] BbEdges = { 0, 1, 1, 3, 3, 2, 2, 0, 4, 5, 5, 7, 7, 6, 6, 4, 0, 4, 1, 5, 2, 6, 3, 7 };
		static readonly int[] BbFaces = { 0, 1, 3, 2, 1, 5, 7, 3, 5, 4, 6, 7, 4, 0, 2, 6, 2, 3, 7, 6, 0, 4, 5, 1 };
		static float Vmls(float a, float b, float c) { return (float)(a - (float)(b * c)); }
		// second review 2026-12-02 (S8): BoxBox's working arrays and lists, reused (BoxBox runs on the main thread only, never re-entered);
		// every element is written before it is read in each call, the lists are cleared at its start. Same arithmetic, same order.
		static readonly Px28V[] s_A = new Px28V[3], s_B = new Px28V[3], s_v = new Px28V[8];
		static readonly float[,] s_Q = new float[3, 3], s_AQ = new float[3, 3];
		static readonly float[] s_TA = new float[3], s_TB = new float[3], s_ov = new float[6], s_cyv = new float[4], s_czv = new float[4];
		static readonly int[] s_p1 = { 1, 2, 0 }, s_p2 = { 2, 0, 1 }, s_cur4 = new int[4];
		static readonly bool[] s_pen = new bool[8], s_inn = new bool[8];
		static readonly List<Px28V> s_pts = new List<Px28V>();
		static readonly List<float> s_dep = new List<float>();
		static bool BoxBox(Px28Box b0, Px28Box b1, ref int cache, List<Contact> outp)
		{
			Px28V[] A = s_A, B = s_B;
			A[0] = b0.a0; A[1] = b0.a1; A[2] = b0.a2; B[0] = b1.a0; B[1] = b1.a1; B[2] = b1.a2;
			Px28V T = b1.c - b0.c;
			float[,] Q = s_Q, AQ = s_AQ; float[] TA = s_TA, TB = s_TB, ov = s_ov;
			for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { Q[i, j] = Px28V.Dot(A[i], B[j]); AQ[i, j] = (float)(Math.Abs(Q[i, j]) + BbEps); }
			for (int i = 0; i < 3; i++) { TA[i] = Px28V.Dot(T, A[i]); TB[i] = Px28V.Dot(T, B[i]); }
			Px28V e0 = b0.e, e1 = b1.e;
			for (int i = 0; i < 3; i++)
			{
				ov[i] = (float)((float)((float)((float)((float)(AQ[i, 0] * e1.x) + e0[i]) + (float)(AQ[i, 1] * e1.y)) + (float)(AQ[i, 2] * e1.z)) - Math.Abs(TA[i]));
				if (SB(ov[i])) { cache = 0; return false; }
			}
			for (int j = 0; j < 3; j++)
			{
				ov[3 + j] = (float)((float)((float)((float)((float)(AQ[0, j] * e0.x) + e1[j]) + (float)(AQ[1, j] * e0.y)) + (float)(AQ[2, j] * e0.z)) - Math.Abs(TB[j]));
				if (SB(ov[3 + j])) { cache = 0; return false; }
			}
			if (cache == 0)
			{
				int[] p1 = s_p1, p2 = s_p2;
				for (int i = 0; i < 3; i++)
					for (int j = 0; j < 3; j++)
					{
						int i1 = p1[i], i2 = p2[i], j1 = p1[j], j2 = p2[j];
						float lhs = Vmls((float)(Q[i1, j] * TA[i2]), TA[i1], Q[i2, j]);
						float rhs = (float)((float)((float)((float)(AQ[i2, j] * e0[i1]) + (float)(AQ[i1, j] * e0[i2])) + (float)(AQ[i, j2] * e1[j1])) + (float)(AQ[i, j1] * e1[j2]));
						if (AbsGt(lhs, rhs)) { cache = 0; return false; }
					}
			}
			if (cache != 0) ov[cache - 1] = (float)(ov[cache - 1] * BbHyst);
			int best = 0; float bv = float.MaxValue;
			for (int k = 0; k < 6; k++) { if (ov[k] < 0f) continue; if (ov[k] < bv) { bv = ov[k]; best = k; } }
			cache = best + 1;
			bool sg = SB(best < 3 ? TA[best] : TB[best - 3]);
			int ax = best % 3; Px28V[] R = best < 3 ? A : B; Px28V ee = best < 3 ? e0 : e1, cc = best < 3 ? b0.c : b1.c;
			Px28V N = R[ax], U = R[(ax + 1) % 3], V = R[(ax + 2) % 3]; float eN = ee[ax], a3 = ee[(ax + 1) % 3], a4 = ee[(ax + 2) % 3];
			Px28V n, X, Y, Z = V, O;
			Px28V Ofar = new Px28V(Vmls(cc.x, eN, N.x), Vmls(cc.y, eN, N.y), Vmls(cc.z, eN, N.z)), Onear = new Px28V((float)((float)(eN * N.x) + cc.x), (float)((float)(eN * N.y) + cc.y), (float)((float)(eN * N.z) + cc.z));
			if (best < 3) { if (sg) { n = N; X = N; Y = U; O = Ofar; } else { n = -N; X = -N; Y = -U; O = Onear; } }
			else { if (sg) { n = N; X = -N; Y = -U; O = Onear; } else { n = -N; X = N; Y = U; O = Ofar; } }
			Px28Box inc = best < 3 ? b1 : b0;
			float tX = Vmls(Vmls(-((float)(O.y * X.y)), O.x, X.x), O.z, X.z), tY = Vmls(Vmls(-((float)(O.y * Y.y)), O.x, Y.x), O.z, Y.z), tZ = Vmls(Vmls(-((float)(O.y * Z.y)), O.x, Z.x), O.z, Z.z);
			Px28V Ap = new Px28V(Px28V.Dot(inc.a0, X), Px28V.Dot(inc.a0, Y), Px28V.Dot(inc.a0, Z)), Bp = new Px28V(Px28V.Dot(inc.a1, X), Px28V.Dot(inc.a1, Y), Px28V.Dot(inc.a1, Z)), Cp = new Px28V(Px28V.Dot(inc.a2, X), Px28V.Dot(inc.a2, Y), Px28V.Dot(inc.a2, Z));
			Px28V P = new Px28V((float)(tX + Px28V.Dot(inc.c, X)), (float)(tY + Px28V.Dot(inc.c, Y)), (float)(tZ + Px28V.Dot(inc.c, Z)));
			Px28V ha = inc.e.x * Ap, hb = inc.e.y * Bp, hc = inc.e.z * Cp;
			Px28V m = P - ha, pp = ha + P, Sv = hb + hc, Dv = hb - hc;
			Px28V[] v = s_v;
			v[0] = m - Sv; v[1] = pp - Sv; v[2] = m + Dv; v[3] = pp + Dv; v[4] = m - Dv; v[5] = pp - Dv; v[6] = m + Sv; v[7] = pp + Sv;
			bool[] pen = s_pen, inn = s_inn;
			List<Px28V> pts = s_pts; List<float> dep = s_dep;
			pts.Clear(); dep.Clear();
			for (int k = 0; k < 8; k++)
			{
				pen[k] = !SB(v[k].x); inn[k] = pen[k] && !AbsGt(v[k].y, a3) && !AbsGt(v[k].z, a4);
				if (inn[k]) { pts.Add(v[k]); dep.Add(v[k].x); }
			}
			float na3 = -a3, na4 = -a4;
			for (int ed = 0; ed < 12; ed++)
			{
				int ip = BbEdges[2 * ed], iq = BbEdges[2 * ed + 1];
				if (!pen[ip] && !pen[iq]) continue;
				int lo = ip, hi = iq;
				if (!(inn[ip] && inn[iq]))
				{
					if (v[ip].y > v[iq].y) { lo = iq; hi = ip; }
					Px28V L = v[lo], H = v[hi];
					if (L.y < a3 && !(a3 > H.y))
					{
						float t = (float)(((float)(a3 - L.y)) / ((float)(H.y - L.y))), z = (float)(L.z + (float)(((float)(H.z - L.z)) * t));
						if (!(Math.Abs(z) > a4)) { float xx = (float)(L.x + (float)(((float)(H.x - L.x)) * t)); if (!(xx < 0f)) { pts.Add(new Px28V(xx, a3, z)); dep.Add(xx); } }
					}
					if (L.y < na3 && !(na3 > H.y))
					{
						float den = (float)(H.y - L.y), num = (float)(na3 - L.y), t = (float)(num / den), z = (float)(L.z + (float)(((float)(H.z - L.z)) * t)), xx = (float)(L.x + (float)(((float)(H.x - L.x)) * t));
						if (!(Math.Abs(z) > a4) && !(xx < 0f)) { pts.Add(new Px28V(xx, na3, z)); dep.Add(xx); }
					}
					if (v[lo].z > v[hi].z) { int tmp = lo; lo = hi; hi = tmp; }
					L = v[lo]; H = v[hi];
					if (L.z < a4 && !(a4 > H.z))
					{
						float t = (float)(((float)(a4 - L.z)) / ((float)(H.z - L.z))), y = (float)(L.y + (float)(((float)(H.y - L.y)) * t));
						if (!(Math.Abs(y) > a3)) { float xx = (float)(L.x + (float)(((float)(H.x - L.x)) * t)); if (!(xx < 0f)) { pts.Add(new Px28V(xx, y, a4)); dep.Add(xx); } }
					}
					if (L.z < na4 && !(na4 > H.z))
					{
						float t = (float)(((float)(na4 - L.z)) / ((float)(H.z - L.z))), y = (float)(L.y + (float)(((float)(H.y - L.y)) * t));
						if (!(Math.Abs(y) > a3)) { float xx = (float)(L.x + (float)(((float)(H.x - L.x)) * t)); if (!(xx < 0f)) { pts.Add(new Px28V(xx, y, na4)); dep.Add(xx); } }
					}
				}
				if ((!pen[lo] && !inn[hi]) || (!pen[hi] && !inn[lo]))
				{
					Px28V L = v[lo], H = v[hi];
					float t = (float)(-L.x / ((float)(H.x - L.x))), y = (float)(L.y + (float)(((float)(H.y - L.y)) * t));
					if (!(Math.Abs(y) > a3)) { float z = (float)(L.z + (float)(((float)(H.z - L.z)) * t)); if (!(Math.Abs(z) > a4)) { pts.Add(new Px28V(0f, y, z)); dep.Add(0f); } }
				}
			}
			int found = 0;
			float[] cyv = s_cyv, czv = s_czv;
			cyv[0] = -a3; cyv[1] = a3; cyv[2] = -a3; cyv[3] = a3; czv[0] = -a4; czv[1] = -a4; czv[2] = a4; czv[3] = a4;
			int[] cur4 = s_cur4;
			for (int f = 0; f < 6 && found != 15; f++)
			{
				int f0 = BbFaces[4 * f], f1 = BbFaces[4 * f + 1], f2 = BbFaces[4 * f + 2], f3 = BbFaces[4 * f + 3];
				if (!(pen[f0] && pen[f1] && pen[f2] && pen[f3])) continue;
				if (inn[f0] && inn[f1] && inn[f2] && inn[f3]) continue;
				cur4[0] = f0; cur4[1] = f1; cur4[2] = f2; cur4[3] = f3;
				for (int ci = 0; ci < 4; ci++)
				{
					int bit = 1 << ci; if ((found & bit) != 0) continue;
					float cy = cyv[ci], cz = czv[ci]; Px28V prev = v[f3]; bool inside = true;
					foreach (int cu in cur4)
					{
						Px28V c = v[cu];
						float val = Vmls((float)(((float)(c.y - prev.y)) * ((float)(cz - prev.z))), (float)(c.z - prev.z), (float)(cy - prev.y));
						if (val >= 0f) { inside = false; break; }
						prev = c;
					}
					if (!inside) continue;
					Px28V F0 = v[f0], F1 = v[f1], F3 = v[f3];
					float dz = (float)(cz - F0.z), dy = (float)(cy - F0.y), e3z = (float)(F3.z - F0.z), e1x = (float)(F1.x - F0.x), e1y = (float)(F1.y - F0.y), e3y = (float)(F3.y - F0.y), e1z = (float)(F1.z - F0.z), e3x = (float)(F3.x - F0.x);
					float n3 = (float)((float)(dy * e3y) + (float)(dz * e3z)), a3_ = (float)(e3x * n3), L3 = (float)((float)((float)(e3x * e3x) + (float)(e3y * e3y)) + (float)(e3z * e3z));
					float n1 = (float)((float)(dy * e1y) + (float)(dz * e1z)), term3 = (float)(a3_ / L3), b1v = (float)(e1x * n1), L1 = (float)((float)((float)(e1x * e1x) + (float)(e1y * e1y)) + (float)(e1z * e1z));
					float term1 = (float)(b1v / L1), xx = (float)(term3 + ((float)(term1 + F0.x)));
					if (!(xx < 0f)) { pts.Add(new Px28V(xx, cy, cz)); dep.Add(xx); found |= bit; }
				}
			}
			if (pts.Count == 0) { cache = 0; return false; }
			for (int i = 0; i < pts.Count && i < 16; i++)
			{
				Px28V q = pts[i];
				Px28V w = new Px28V((float)((float)((float)((float)(q.x * X.x) + (float)(q.y * Y.x)) + (float)(q.z * Z.x)) + O.x), (float)((float)((float)((float)(q.x * X.y) + (float)(q.y * Y.y)) + (float)(q.z * Z.y)) + O.y), (float)((float)((float)((float)(q.x * X.z) + (float)(q.y * Y.z)) + (float)(q.z * Z.z)) + O.z));
				outp.Add(new Contact { p = w, n = n, sep = -dep[i] });
			}
			return true;
		}
	}
}
