// EW2 census L-SYS-22 (2026-11-10): Unity 4.2.1's CharacterController (PhysX 2.8.3 NxCharacter, capsule controller) in pure C#
// (no UnityEngine): the same file runs in the game (EW2U4CharacterMove) and in the offline validator
// (Inventory/probes/drop_twoengine/cctemu), which replays EW2CCProbe's scene against the real NxCharacter.lib (physx283/cct.cpp).
// Rules read in the SDK's own static libraries (IDA, symbols kept; Reports/P27/cc/README.md):
//   NxCharacter CharacterController.obj: Controller::move (other controllers as user capsules / boxes, the walk-experiment rerun),
//     SweepTest::MoveCharacter (up pass with the step offset, side pass, recover pass, down pass, slope rules), DoSweepTest (iterative
//     collide-and-slide, skin margin, CollisionResponse bump 0 friction 1), UpdateTouchedGeoms (temporal box cache, growth 1.5),
//     FindTouchedCCTs, CollideGeoms, SweepCapsuleBox / SweepCapsuleCapsule / SweepCapsuleUserCapsule; SweptCapsule::ComputeTemporalBox;
//   CharacterControllerCallbacks.obj FindTouchedGeometry (statics then dynamics; triggers, controllers' own actors ('CCTS'),
//     disabled and pair-ignored shapes skipped; boxes as world OBBs relative to the cache centre);
//   PhysXCore SweepTests.obj (OPCODE / IceMaths): SweepCapsuleCapsule (extrusion, RayQuad + 4 RayCapsuleIntersect, EdgeEdgeDist),
//     SweepCapsuleBox (ExtrudeBox2 -> ExtrudeMesh, SweepSphereTriangles: CoarseCulling, CullTriangle, SweepTriSphere2, RayTriSpecial,
//     EdgeOrVertexTest, SegmentSphere; LSSTriangleOverlap -> PolygonSweptSphereIntersect for the contact normal).
//   v2 (triangle meshes): CharacterControllerCallbacks.obj outputMeshToStream (the mesh's triangles overlapping the cache box, relative
//     to the cache origin), CharacterController.obj SweepCapsuleMesh (per-pass cached triangle, mCachedTriIndex[3]);
//     SweepTests.obj NxSweepCapsuleTriangles -> SweepCapsuleTriangles: a move with a horizontal part extrudes every triangle by half
//     the cylinder along up (ExtrudeMesh, culled by the capsule's swept box: here a conservative bounding-box test, which only
//     drops triangles the sweep cannot reach) and sweeps the centre sphere (SweepSphereTriangles); a purely vertical move sweeps
//     the end sphere (bottom when moving down) with SweepSphereTriangles2 (cached triangle first, culling with the running distance).
//   v3 (spheres): outputSphereToStream (world sphere relative to the cache origin), SweepCapsuleSphere -> NxSweepSphereCapsule
//     (sphere swept along -dir against the mover's capsule inflated by its radius: RayCapsuleIntersect, closest segment point).
//   v6 (L-SYS-31 push): scene capsules (CapsuleColliders, and other controllers' kinematic proxy capsules, which Unity 4.2.1 exposes)
//     through AddCapsule: swept with SweepCapsuleCapsule like a user capsule, reported as a scene hit (mValidTri / mCN set).
// v2 (2026-11-25): Px28Sweep.Editor421 (default true) switches the capsule-against-capsule sweep, DoSweepTest's sums and
//   MoveCharacter's walk-experiment minDist to the 32-bit Unity 4.2.1 EDITOR's build of the same 2.8.3 code (x87 helpers at PC53,
//   other sum orders), judged against that binary in x86emu by Inventory/probes/glue421/capsweep421.py (sweeps and whole
//   MoveCharacter calls bit for bit); false keeps the win64 libraries' flavour the cct.exe harness validates (cctemu must set it).
// v3 (2026-11-26, CD-032 player investigation): the capsule-against-box sweep as the 32-bit 4.2.1 editor runs it (Editor421):
//   NxSweepBoxCapsule 0x13D8650 -> SweepCapsuleBox 0x13D6E70: ExtrudeBox2 0x13D59A0 (Point *= Matrix4x4 0x100F330 sums x as
//   (r01 y + r02 z) + r00 x), ExtrudeMesh 0x13D2A60 (Dot 0x10025A0 sign tests in double, SameDirection 0x1002520 (z + y) + x),
//   SweepSphereTriangles 0x13D69D0 (CoarseCulling 0x13D2910 and SquareDistance 0x13D2860 / 0x1007B20 in x87, CullTriangle
//   0x13D29C0 ((radius + t) + dpc0), ComputeTriData 0x13CC8A0, SweepTriSphere2 0x13D24E0 with RayTriSpecial 0x13D21F0,
//   EdgeOrVertexTest 0x13D23E0, SegmentSphere 0x13D2320 and RayCapsuleIntersect 0x13CD120 (RayCapsule421), the 0.01 bias in
//   double, Triangle::Normal 0x10084B0 ((z + y) + x)), LSSTriangleOverlap 0x13D5390 (Plane::Set 0x101EDA0: d summed (z + x) + y;
//   the plane projections, GetSignedDistance 0x13CCE30, PlaneSweptSphereIntersect 0x13D4D70, PolygonCircleIntersect 0x13CCFD0
//   and SweptCircleEdgeVertexIntersect 0x13D4F90 with SE_Vector2::Dot / GetLengthSquared in x87 double); judged by
//   Inventory/probes/glue421/boxsweep421.py.
// v4 (2026-11-26, CD-032): the capsule-against-mesh and sphere-against-capsule sweeps as the 32-bit 4.2.1 editor runs them
//   (Editor421; false keeps the win64 flavour for cctemu): CCT SweepCapsuleMesh 0x10253B0 -> NxSweepCapsuleTriangles 0x13D8AC0 ->
//   SweepCapsuleTriangles 0x13D82F0 (Point::IsNonZero 0x13CC2F0 bitwise; CreateCapsuleTBV 0x13D4A90 = computeBoxAroundCapsule
//   0x13D49D0 + CreateOBB 0x1021500; ExtrudeMesh 0x13D37B0 culling by triBoxOverlap 0x13D2FB0 / planeBoxOverlap 0x13D2EB0 in
//   the TBV frame (InvertPRMatrix 0x100AD80, Point * Matrix4x4 0x100AB80); SweepSphereTriangles 0x13D69D0; the vertical case's
//   end sphere chosen by dir.y's sign bit, SweepSphereTriangles2 0x13D6C10); CCT SweepCapsuleSphere 0x1024940 ->
//   NxSweepSphereCapsule 0x13D8770 -> SweepSphereCapsule 0x13D5CC0 (RayCapsuleIntersect 0x13CD120, Segment::SquareDistance
//   0x1496280, ComputePoint 0x13CC830, Point::Normalize 0xFF7350). NaN branch senses (review K1) made the editor's in the
//   shared *421 helpers (ExtrudeMesh 0x13D2AB0, SweepSphereTriangles 0x13D6ACC, SweepTriSphere2 0x13D2569 / 0x13D2590 /
//   0x13D2714, EdgeOrVertexTest 0x13D2440 / 0x13D24B1, SegmentSphere 0x13D23C9, GetPerpendicular 0x13CCD48, PolygonCircle
//   0x13CD04D / 0x13CD092 / 0x13CD0E9); finite results unchanged. Judged by Inventory/probes/glue421/meshsweep421.py.
//   Not ported: the sphere sweep's p0 == p1 branch (SweptSphereIntersect 0x13D5C00; unreachable for a controller, counted).
// Float / double use and operation order follow the binary (positions double, directions float). Not ported: convex meshes, box
// controllers; Px28Cct.Move reports them via UnsupportedShape so the adapter can fall back.
// Performance: no allocations per move (structs, reused arrays); world geometry is gathered only when the swept volume leaves the
// controller's cached box (2.8's own cache, grown 1.5x), dynamic shapes and controllers once per move.
using System;

namespace Glu.EngineCompat
{
	public struct Px28D { public double x, y, z; public Px28D(double x, double y, double z) { this.x = x; this.y = y; this.z = z; } }

	public struct Px28F
	{
		public float x, y, z;
		public Px28F(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
	}

	public struct Px28Tri { public Px28F a, b, c; }

	// a touched shape, relative to the cache origin as 2.8 stores it
	public struct Px28Geom
	{
		public int type;          // 1 user capsule (another controller), 2 triangle mesh, 3 box, 4 sphere, 5 capsule (scene)
		public int triStart, triCount;   // mesh: its triangles in Px28Cct's triangle buffer (relative to offset)
		public object user;       // the Unity collider / controller, for hit reports
		public Px28D offset;      // the cache origin
		public Px28F c, e;        // box centre (relative) and half extents
		public float r00, r01, r02, r10, r11, r12, r20, r21, r22;   // box rotation, world = R * local
		public Px28D p0, p1;      // user capsule segment (world)
		public float radius;
	}

	public interface IPx28CctWorld
	{
		// scene shapes whose world bounds overlap [min, max]: statics (no rigidbody) or dynamics; the world filters by the mover's
		// layer mask, triggers, controllers and ignored pairs, and adds them with Px28Cct.AddBox (relative to origin)
		void GatherShapes(Px28Cct mover, Px28D min, Px28D max, Px28D origin, bool statics);
		// every other enabled capsule controller the mover interacts with: Px28Cct.AddController (FindTouchedCCTs filters by the box)
		void GatherControllers(Px28Cct mover);
	}

	public sealed class Px28Cct
	{
		// the controller (Unity 4.2.1 settings, pinned by the harness: skin 0.08, cylinder height max(h - 2r, 1e-4))
		public float Radius, Height, StepOffset = 0.3f, SlopeLimit = 0.70710677f, SkinWidth = 0.08f;
		public bool HandleSlope = true;
		public Px28D Position;    // the capsule centre
		public object User;       // the mover's own Unity object (excluded by the world)
		public int UnsupportedShape;   // shapes the port does not sweep yet, seen in the last move
		public uint CollisionFlags;    // 1 sides, 2 up, 4 down

		// hits of the last move, as 2.8 reports them (user hit = another controller): index into Hits
		public struct Hit { public object user; public bool controller; public Px28D point; public Px28F normal, dir; public float length; }
		public Hit[] Hits = new Hit[16];
		public int HitCount;

		IPx28CctWorld mWorld;
		const int MaxIter = 10;
		const float VolumeGrowth = 1.5f;
		bool mHitNonWalkable, mWalkExperiment, mValidTri, mValidateCallback, mNormalizeResponse, mFirstUpdate;
		Px28F mCN;
		Px28D mCacheMin = new Px28D(double.MaxValue, double.MaxValue, double.MaxValue), mCacheMax = new Px28D(-double.MaxValue, -double.MaxValue, -double.MaxValue);
		Px28Geom[] mGeoms = new Px28Geom[32];
		Px28Tri[] mTris = new Px28Tri[64];
		int mNbTris;
		readonly int[] mCachedTri = new int[3];
		int mPass;
		int mNbGeoms, mNbStatic, mNbStaticTris;
		Px28D mOrigin;

		public Px28Cct(float radius, float height) { Radius = radius; Height = height; }

		// v2 diagnostics (offline checkers, capsweep421 --move): full geometry updates since the last ResetDiag, the cache box and
		// origin of the last one, and the touched geoms' user objects in stream order
		public int FullUpdates;
		public Px28D LastCacheMin, LastCacheMax, LastOrigin;
		public void ResetDiag() { FullUpdates = 0; }
		// offline checkers only: a cache box given from outside (gathered once, as a full update would), so a move never refills it
		public void PresetCache(Px28D min, Px28D max, IPx28CctWorld world)
		{
			mWorld = world;
			mCacheMin = min; mCacheMax = max;
			mOrigin = new Px28D((mCacheMax.x + mCacheMin.x) * 0.5, (mCacheMax.y + mCacheMin.y) * 0.5, (mCacheMax.z + mCacheMin.z) * 0.5);
			mNbGeoms = 0; mNbTris = 0;
			mWorld.GatherShapes(this, mCacheMin, mCacheMax, mOrigin, true);
			mNbStatic = mNbGeoms; mNbStaticTris = mNbTris;
			mWorld.GatherShapes(this, mCacheMin, mCacheMax, mOrigin, false);
			mWorld.GatherControllers(this);
			LastCacheMin = mCacheMin; LastCacheMax = mCacheMax; LastOrigin = mOrigin;
			mWorld = null;
		}
		public int GeomCount { get { return mNbGeoms; } }
		public object GeomUser(int i) { return mGeoms[i].user; }
		public int GeomType(int i) { return mGeoms[i].type; }

		public void InvalidateCache() { mCacheMin = new Px28D(double.MaxValue, double.MaxValue, double.MaxValue); mCacheMax = new Px28D(-double.MaxValue, -double.MaxValue, -double.MaxValue); }

		// ---- world feed --------------------------------------------------------------------------------------------------------
		public void AddBox(object user, Px28D centre, Px28F halfExtents, float r00, float r01, float r02, float r10, float r11, float r12, float r20, float r21, float r22)
		{
			Grow();
			Px28Geom g = new Px28Geom();
			g.type = 3; g.user = user; g.offset = mOrigin;
			g.c = new Px28F((float)(centre.x - mOrigin.x), (float)(centre.y - mOrigin.y), (float)(centre.z - mOrigin.z));
			g.e = halfExtents;
			g.r00 = r00; g.r01 = r01; g.r02 = r02; g.r10 = r10; g.r11 = r11; g.r12 = r12; g.r20 = r20; g.r21 = r21; g.r22 = r22;
			mGeoms[mNbGeoms++] = g;
		}

		public void ReportUnsupported() { UnsupportedShape++; }

		// a scene sphere (outputSphereToStream: world centre relative to the cache origin, world radius)
		public void AddSphere(object user, Px28D centre, float radius)
		{
			Grow();
			Px28Geom g = new Px28Geom();
			g.type = 4; g.user = user; g.offset = mOrigin;
			g.c = new Px28F((float)(centre.x - mOrigin.x), (float)(centre.y - mOrigin.y), (float)(centre.z - mOrigin.z));
			g.radius = radius;
			mGeoms[mNbGeoms++] = g;
		}

		// a triangle mesh shape: BeginMesh, AddMeshTriangle for each of its triangles overlapping the gather box (world vertices, the
		// shape's own winding), EndMesh (outputMeshToStream: one geom per shape, its triangles relative to the cache origin)
		public void BeginMesh(object user)
		{
			Grow();
			Px28Geom g = new Px28Geom();
			g.type = 2; g.user = user; g.offset = mOrigin; g.triStart = mNbTris; g.triCount = 0;
			mGeoms[mNbGeoms] = g;
		}

		// a, b, c: the triangle rotated into world orientation relative to the shape's position (NxTriangleMeshShape::getTriangle with
		// worldSpaceTranslation false); 2.8 then adds the float offset of the shape position from the cache origin
		public void AddMeshTriangle(Px28F a, Px28F b, Px28F c, Px28D shapePos)
		{
			if (mNbTris == mTris.Length) Array.Resize(ref mTris, mTris.Length * 2);
			float ox = (float)(shapePos.x - mOrigin.x), oy = (float)(shapePos.y - mOrigin.y), oz = (float)(shapePos.z - mOrigin.z);
			Px28Tri t;
			t.a = new Px28F((float)(ox + a.x), (float)(oy + a.y), (float)(oz + a.z));
			t.b = new Px28F((float)(ox + b.x), (float)(oy + b.y), (float)(oz + b.z));
			t.c = new Px28F((float)(ox + c.x), (float)(oy + c.y), (float)(oz + c.z));
			mTris[mNbTris++] = t;
			mGeoms[mNbGeoms].triCount++;
		}

		public void EndMesh() { if (mGeoms[mNbGeoms].triCount > 0) mNbGeoms++; }

		// another capsule controller: its centre, radius, cylinder height (FindTouchedCCTs: kept when its bounds touch the cache box)
		public void AddController(object user, Px28D centre, float radius, float height)
		{
			float hh = (float)(height * 0.5f);
			Px28D p0 = centre, p1 = centre; p0.y = p0.y - hh; p1.y = hh + p1.y;   // Controller::move: position -/+ height / 2 along up
			if (p0.x - radius <= mCacheMax.x && radius + p1.x >= mCacheMin.x && p0.y - radius <= mCacheMax.y && radius + p1.y >= mCacheMin.y
				&& p0.z - radius <= mCacheMax.z && radius + p1.z >= mCacheMin.z)
			{
				Grow();
				Px28Geom g = new Px28Geom();
				g.type = 1; g.user = user; g.offset = mOrigin; g.p0 = p0; g.p1 = p1; g.radius = radius;
				mGeoms[mNbGeoms++] = g;
			}
		}

		// v6 (L-SYS-31 push, Reports/LSYS31/push/README.md): a scene capsule shape (a CapsuleCollider, or another controller's own
		// kinematic proxy capsule, which Unity 4.2.1 makes a touched shape by replacing its 'CCTS' shape user data with the
		// CharacterController). Swept like a user capsule (NxSweepCapsuleCapsule) but a scene hit: it sets mValidTri / mCN and is
		// reported as a shape hit. p0 / p1: the world segment ends; the world has already culled it by the gather box.
		public void AddCapsule(object user, Px28D p0, Px28D p1, float radius)
		{
			Grow();
			Px28Geom g = new Px28Geom();
			g.type = 5; g.user = user; g.offset = mOrigin; g.p0 = p0; g.p1 = p1; g.radius = radius;
			mGeoms[mNbGeoms++] = g;
		}

		void Grow() { if (mNbGeoms == mGeoms.Length) Array.Resize(ref mGeoms, mGeoms.Length * 2); }

		// ---- Controller::move (capsule) ----------------------------------------------------------------------------------------
		public void Move(Px28F disp, float minDist, IPx28CctWorld world)
		{
			mWorld = world;
			UnsupportedShape = 0; HitCount = 0;
			mFirstUpdate = true;
			mWalkExperiment = false;
			Px28D start = Position;
			uint flags = CollisionFlags;
			MoveCharacter(disp, minDist, ref flags);
			if (mHitNonWalkable)
			{
				mWalkExperiment = true;
				Position = start;
				MoveCharacter(disp, minDist, ref flags);
				mWalkExperiment = false;
			}
			CollisionFlags = flags;
			mWorld = null;
		}

		// ---- SweepTest::MoveCharacter ------------------------------------------------------------------------------------------
		void MoveCharacter(Px28F direction, float minDist, ref uint collisionFlags)
		{
			mHitNonWalkable = false;
			uint flags = 0;
			float stepOffset = StepOffset;
			float dirUp = direction.y;
			double originalBottom = Position.y;
			if (dirUp > 0f || mWalkExperiment) stepOffset = 0f;
			Px28F up = new Px28F(0f, 0f, 0f), down = new Px28F(0f, 0f, 0f);
			if (dirUp >= 0f) up.y = dirUp; else down.y = dirUp;
			Px28F side = direction; side.y = 0f;
			Px28F recover = new Px28F(0f, 0f, 0f);
			bool sensor = false;
			bool sideNonZero = side.x != 0f || side.y != 0f || side.z != 0f;
			if (sideNonZero && stepOffset > 0f)
			{
				up.y = (float)(stepOffset + up.y);
				float ln = (float)Math.Sqrt((float)(((float)((float)(side.x * side.x) + (float)(side.y * side.y))) + (float)(side.z * side.z)));
				float nx = side.x, ny = side.y, nz = side.z;
				if (ln != 0f) { float inv = (float)(1f / ln); ny = (float)(side.y * inv); nz = (float)(side.z * inv); nx = (float)(inv * side.x); }
				recover = new Px28F((float)(nx * Radius), (float)(ny * Radius), (float)(nz * Radius));
			}
			// the first temporal box: the component-wise largest of the three passes
			Px28F big = new Px28F(Math.Max(up.x, side.x), Math.Max(up.y, side.y), Math.Max(up.z, side.z));
			if (big.x < down.x) big.x = down.x;
			if (big.y < down.y) big.y = down.y;
			if (big.z < down.z) big.z = down.z;
			UpdateTouchedGeoms(Position, big);
			mPass = 0;

			int nb;
			mValidateCallback = !mWalkExperiment;
			if (!mWalkExperiment && DoSweepTest(up, 1, out nb, minDist, false) && nb != 0)
			{
				flags = 2;
				double rise = Position.y - originalBottom;
				if (rise < stepOffset) stepOffset = (float)rise;
			}
			mPass = 1;
			mValidateCallback = !mWalkExperiment;
			Px28D originalCenter = Position;
			mValidTri = false;
			if (DoSweepTest(side, MaxIter, out nb, minDist, false) && nb != 0)
			{
				flags |= 1;
				if (HandleSlope && mValidTri && direction.y <= 0f)
				{
					float n = mCN.y;
					if (n >= -0.000001f && n < SlopeLimit && (float)(((float)((float)(mCN.x * 0f) + mCN.y)) + (float)(mCN.z * 0f)) != 0f)
					{
						mHitNonWalkable = true;
						Position.y = originalCenter.y;
					}
				}
			}
			if ((recover.x != 0f || recover.y != 0f || recover.z != 0f) && !mHitNonWalkable)
			{
				bool cb = mValidateCallback;
				mValidateCallback = false;
				Px28D saved = Position;
				if (DoSweepTest(recover, 1, out nb, minDist, false) && nb == 0)
				{
					Px28F d2 = new Px28F(0f, 0f, 0f);
					d2.y = (float)(d2.y - stepOffset);
					if (DoSweepTest(d2, 1, out nb, minDist, false))
					{
						if (nb == 0 || SlopeLimit <= mCN.y) sensor = true;
					}
				}
				Position = saved;
				mValidateCallback = cb;
			}
			mPass = 2;
			Px28D beforeDown = Position;
			if (sideNonZero) down.y = (float)(down.y - stepOffset);
			mValidTri = false;
			if (DoSweepTest(down, 1, out nb, minDist, true) && nb != 0)
			{
				flags |= 4;
				if (HandleSlope && mValidTri && direction.y <= 0f && !sensor)
				{
					float n = mCN.y;
					if (n >= -0.000001f && n < SlopeLimit && (float)(((float)((float)(mCN.x * 0f) + mCN.y)) + (float)(mCN.z * 0f)) != 0f)
					{
						mHitNonWalkable = true;
						if (!mWalkExperiment) return;
						Position.y = beforeDown.y;
					}
				}
			}
			if (HandleSlope && mValidTri && direction.y <= 0f)
			{
				float n = mCN.y;
				if (n >= 0f && n < SlopeLimit && !sensor)
				{
					mHitNonWalkable = true;
					if (!mWalkExperiment) return;
					mNormalizeResponse = true;
					double dh = Position.y <= originalBottom ? 0.0 : Position.y - originalBottom;
					double fall = Math.Abs(direction.y) + dh;
					// v2: the 32-bit editor build (MoveCharacter 0x1027345) multiplies by 1.0 / MaxIter in double
					double md = fall >= minDist ? minDist : Px28Sweep.Editor421 ? 1.0 / MaxIter * fall : fall / (float)MaxIter;
					Px28F rp = new Px28F(0f, 0f, 0f);
					rp.y = -(float)fall;
					DoSweepTest(rp, MaxIter, out nb, (float)md, false);
					mNormalizeResponse = false;
				}
			}
			collisionFlags = flags;
		}

		// ---- SweepTest::DoSweepTest --------------------------------------------------------------------------------------------
		bool DoSweepTest(Px28F direction, int maxIter, out int nbCollisions, float minDist, bool downPass)
		{
			nbCollisions = 0;
			if (direction.x == 0f && direction.y == 0f && direction.z == 0f) return false;
			mValidTri = false;
			bool moved = false;
			int nb = 0;
			Px28D cur = Position;
			Px28D target = new Px28D(cur.x + direction.x, cur.y + direction.y, cur.z + direction.z);
			Px28D end = cur;
			bool reached = false;
			while (maxIter != 0)
			{
				maxIter--;
				Px28F cd = new Px28F((float)(target.x - cur.x), (float)(target.y - cur.y), (float)(target.z - cur.z));
				UpdateTouchedGeoms(cur, cd);
				// v2: the 32-bit editor build (DoSweepTest 0x1026310) sums y, z, x where the win64 build sums y, x, z
				bool e4 = Px28Sweep.Editor421;
				float len = (float)Math.Sqrt(e4 ? (float)(((float)((float)(cd.y * cd.y) + (float)(cd.z * cd.z))) + (float)(cd.x * cd.x)) : (float)(((float)((float)(cd.y * cd.y) + (float)(cd.x * cd.x))) + (float)(cd.z * cd.z)));
				if (len < minDist) break;
				float inv = (float)(1f / len);
				cd.y = (float)(cd.y * inv); cd.x = (float)(cd.x * inv); cd.z = (float)(cd.z * inv);
				if ((e4 ? (float)(((float)((float)(direction.y * cd.y) + (float)(direction.z * cd.z))) + (float)(cd.x * direction.x)) : (float)(((float)((float)(cd.y * direction.y) + (float)(cd.x * direction.x))) + (float)(cd.z * direction.z))) <= 0f) break;
				float dist = (float)(len + SkinWidth);
				moved = true;
				int gi; Px28F wn; Px28D wp;
				if (!CollideGeoms(cur, cd, ref dist, out gi, out wn, out wp)) { end = target; reached = true; break; }
				if (mGeoms[gi].type < 2)
				{
					if (mValidateCallback) RecordHit(gi, true, wp, wn, cd, len);
					if (downPass && nb == 0) maxIter += 9;
				}
				else
				{
					mValidTri = true;
					mCN = wn;
					if (mValidateCallback) RecordHit(gi, false, wp, wn, cd, len);
				}
				nb++;
				if (!(dist <= SkinWidth))
				{
					float adv = (float)(dist - SkinWidth);
					cur.x = cur.x + ((float)(cd.x * adv)); cur.y = cur.y + ((float)(cd.y * adv)); cur.z = cur.z + ((float)(cd.z * adv));
				}
				Px28F n = wn;
				if (mWalkExperiment)
				{
					n.y = 0f;
					float nl = (float)Math.Sqrt(e4 ? (float)(((float)((float)(n.z * n.z) + (float)(n.y * n.y))) + (float)(n.x * n.x)) : (float)(((float)((float)(n.y * n.y) + (float)(n.x * n.x))) + (float)(n.z * n.z)));
					if (nl != 0f) { float ni = (float)(1f / nl); n.x = (float)(n.x * ni); n.y = (float)(n.y * ni); n.z = (float)(n.z * ni); }
				}
				// CollisionResponse(target, cur, cd, n, bump 0, friction 1, mNormalizeResponse)
				float d = e4 ? (float)(((float)((float)(n.y * cd.y) + (float)(n.z * cd.z))) + (float)(n.x * cd.x)) : (float)(((float)((float)(n.y * cd.y) + (float)(n.x * cd.x))) + (float)(n.z * cd.z));
				float rz = (float)(cd.z - (float)(((float)(n.z * 2f)) * d)), rx = (float)(cd.x - (float)(((float)(n.x * 2f)) * d)), ry = (float)(cd.y - (float)(((float)(n.y * 2f)) * d));
				float rl = (float)Math.Sqrt(e4 ? (float)(((float)((float)(rz * rz) + (float)(ry * ry))) + (float)(rx * rx)) : (float)(((float)((float)(ry * ry) + (float)(rx * rx))) + (float)(rz * rz)));
				if (rl != 0f) { float ri = (float)(1f / rl); rx = (float)(rx * ri); ry = (float)(ry * ri); rz = (float)(rz * ri); }
				float dn = e4 ? (float)(((float)((float)(rz * n.z) + (float)(ry * n.y))) + (float)(rx * n.x)) : (float)(((float)((float)(ry * n.y) + (float)(rx * n.x))) + (float)(rz * n.z));
				float ty = (float)(ry - (float)(n.y * dn)), tz = (float)(rz - (float)(n.z * dn)), tx = (float)(rx - (float)(dn * n.x));
				double ddx = target.x - cur.x, ddy = target.y - cur.y, ddz = target.z - cur.z;
				double amp = Math.Sqrt(e4 ? (ddz * ddz + ddy * ddy) + ddx * ddx : (ddy * ddy + ddx * ddx) + ddz * ddz);
				if (mNormalizeResponse)
				{
					float tl = (float)Math.Sqrt(e4 ? (float)(((float)((float)(tz * tz) + (float)(ty * ty))) + (float)(tx * tx)) : (float)(((float)((float)(ty * ty) + (float)(tx * tx))) + (float)(tz * tz)));
					if (tl != 0f) { float ti = (float)(1f / tl); ty = (float)(ty * ti); tz = (float)(tz * ti); tx = (float)(ti * tx); }
				}
				float a = (float)amp;
				target = cur;
				target.y = target.y + ((float)(ty * a));
				target.z = target.z + ((float)(tz * a));
				target.x = ((float)(a * tx)) + cur.x;
			}
			if (!reached) end = cur;
			nbCollisions = nb;
			Position = end;
			return moved;
		}

		void RecordHit(int gi, bool controller, Px28D wp, Px28F wn, Px28F dir, float len)
		{
			if (HitCount == Hits.Length) Array.Resize(ref Hits, Hits.Length * 2);
			Hit h; h.user = mGeoms[gi].user; h.controller = controller; h.point = wp; h.normal = wn; h.dir = dir; h.length = len;
			Hits[HitCount++] = h;
		}

		// ---- SweepTest::UpdateTouchedGeoms (+ SweptCapsule::ComputeTemporalBox) -----------------------------------------------
		void UpdateTouchedGeoms(Px28D center, Px28F dir)
		{
			float ex = Radius, ey = Radius, ez = Radius;
			ey = (float)((float)(Height * 0.5f) + ey);
			ex = (float)(SkinWidth + ex); ey = (float)(SkinWidth + ey); ez = (float)(SkinWidth + ez);
			Px28D e = new Px28D(center.x + dir.x, center.y + dir.y, center.z + dir.z);
			Px28D mn = new Px28D(center.x - ex, center.y - ey, center.z - ez), mx = new Px28D(ex + center.x, ey + center.y, ez + center.z);
			if (e.x - ex < mn.x) mn.x = e.x - ex;
			if (e.y + (-ey) < mn.y) mn.y = e.y + (-ey);
			if (e.z + (-ez) < mn.z) mn.z = e.z + (-ez);
			if (ex + e.x > mx.x) mx.x = ex + e.x;
			if (e.y + ey > mx.y) mx.y = e.y + ey;
			if (e.z + ez > mx.z) mx.z = e.z + ez;
			if (mn.x < mCacheMin.x || mn.y < mCacheMin.y || mn.z < mCacheMin.z || mx.x > mCacheMax.x || mx.y > mCacheMax.y || mx.z > mCacheMax.z)
			{
				double cx = (mn.x + mx.x) * 0.5, cy = (mn.y + mx.y) * 0.5, cz = (mn.z + mx.z) * 0.5;
				float hx = (float)((float)((float)((float)(mx.x - mn.x) * 0.5f)) * VolumeGrowth), hy = (float)((float)((float)((float)(mx.y - mn.y) * 0.5f)) * VolumeGrowth), hz = (float)((float)((float)((float)(mx.z - mn.z) * 0.5f)) * VolumeGrowth);
				mCacheMin = new Px28D(cx - hx, cy - hy, cz - hz);
				mCacheMax = new Px28D(hx + cx, hy + cy, hz + cz);
				mOrigin = new Px28D((mCacheMax.x + mCacheMin.x) * 0.5, (mCacheMax.y + mCacheMin.y) * 0.5, (mCacheMax.z + mCacheMin.z) * 0.5);
				mNbGeoms = 0; mNbTris = 0;
				mCachedTri[0] = mCachedTri[1] = mCachedTri[2] = 0; mPass = 0;   // a full update zeroes the caches and the pass index
				mWorld.GatherShapes(this, mCacheMin, mCacheMax, mOrigin, true);
				mNbStatic = mNbGeoms; mNbStaticTris = mNbTris;
				mWorld.GatherShapes(this, mCacheMin, mCacheMax, mOrigin, false);
				mWorld.GatherControllers(this);
				mFirstUpdate = false;
				FullUpdates++; LastCacheMin = mCacheMin; LastCacheMax = mCacheMax; LastOrigin = mOrigin;
			}
			else if (mFirstUpdate)
			{
				mFirstUpdate = false;
				mNbGeoms = mNbStatic; mNbTris = mNbStaticTris;
				mWorld.GatherShapes(this, mCacheMin, mCacheMax, mOrigin, false);
				mWorld.GatherControllers(this);
			}
		}

		// ---- CollideGeoms ------------------------------------------------------------------------------------------------------
		bool CollideGeoms(Px28D center, Px28F dir, ref float dist, out int geom, out Px28F normal, out Px28D point)
		{
			bool hit = false;
			geom = -1; normal = new Px28F(0f, 0f, 0f); point = new Px28D(0, 0, 0);
			for (int i = 0; i < mNbGeoms; i++)
			{
				float t = dist; Px28F n; Px28D p;
				bool h;
				if (mGeoms[i].type == 3) h = SweepCapsuleBoxGeom(ref mGeoms[i], center, dir, ref t, out n, out p);
				else if (mGeoms[i].type == 1 || mGeoms[i].type == 5) h = SweepCapsuleUserCapsule(ref mGeoms[i], center, dir, ref t, out n, out p);
				else if (mGeoms[i].type == 2) h = SweepCapsuleMesh(ref mGeoms[i], center, dir, ref t, out n, out p);
				else if (mGeoms[i].type == 4) h = SweepCapsuleSphere(ref mGeoms[i], center, dir, ref t, out n, out p);
				else continue;
				if (h && t < dist) { dist = t; normal = n; point = p; geom = i; hit = true; }
			}
			return hit;
		}

		// the mover's capsule relative to the geom's origin (2.8: segment along up, radius without the skin)
		void LocalCapsule(Px28D center, Px28D offset, out Px28F p0, out Px28F p1)
		{
			float hh = (float)(Height * 0.5f);
			float lx = (float)(center.x - offset.x), ly = (float)(center.y - offset.y), lz = (float)(center.z - offset.z);
			p0 = new Px28F((float)(0f + lx), (float)(((float)(hh + 0f)) + ly), (float)(0f + lz));
			p1 = new Px28F((float)(0f + lx), (float)(((float)(0f - hh)) + ly), (float)(0f + lz));
		}

		bool SweepCapsuleBoxGeom(ref Px28Geom g, Px28D center, Px28F dir, ref float dist, out Px28F normal, out Px28D point)
		{
			Px28F p0, p1; LocalCapsule(center, g.offset, out p0, out p1);
			float t; Px28F nrm;
			point = new Px28D(0, 0, 0); normal = new Px28F(0f, 0f, 0f);
			if (!Px28Sweep.CapsuleBox(p0, p1, Radius, ref g, dir, dist, out t, out nrm)) return false;
			if (t >= dist) return false;
			dist = t;
			if (t == 0f) return false;
			normal = nrm;
			point = center;   // 2.8 computes the touched point (segment-OBB distance); only reported, never used by the motion
			return true;
		}

		// SweepCapsuleMesh: NxSweepCapsuleTriangles with the pass's cached triangle (no t == 0 rejection here, unlike the others)
		bool SweepCapsuleMesh(ref Px28Geom g, Px28D center, Px28F dir, ref float dist, out Px28F normal, out Px28D point)
		{
			point = new Px28D(0, 0, 0); normal = new Px28F(0f, 0f, 0f);
			if (g.triCount == 0) return false;
			Px28F c0 = new Px28F((float)(center.x - g.offset.x), (float)(center.y - g.offset.y), (float)(center.z - g.offset.z));
			int cached = mCachedTri[mPass];
			if ((uint)cached >= (uint)g.triCount) cached = 0;
			float t; Px28F hit, nrm; int index;
			if (!Px28Sweep.CapsuleMesh(mTris, g.triStart, g.triCount, c0, Radius, Height, dir, dist, out hit, out nrm, out t, out index, cached) || t >= dist) return false;
			dist = t;
			normal = nrm;
			point = new Px28D(hit.x + g.offset.x, hit.y + g.offset.y, hit.z + g.offset.z);
			mCachedTri[mPass] = index;
			return true;
		}

		// SweepCapsuleSphere: NxSweepSphereCapsule(sphere, mover capsule, -dir)
		bool SweepCapsuleSphere(ref Px28Geom g, Px28D center, Px28F dir, ref float dist, out Px28F normal, out Px28D point)
		{
			Px28F p0, p1; LocalCapsule(center, g.offset, out p0, out p1);
			Px28F nd = new Px28F(-dir.x, -dir.y, -dir.z);
			float t; Px28F ip, nrm;
			point = new Px28D(0, 0, 0); normal = new Px28F(0f, 0f, 0f);
			if (!Px28Sweep.CapsuleSphere(g.c, g.radius, p0, p1, Radius, nd, dist, out t, out ip, out nrm)) return false;
			if (t >= dist) return false;
			dist = t;
			if (t == 0f) return false;
			normal = nrm;
			point = new Px28D(g.offset.x + ip.x, g.offset.y + ip.y, g.offset.z + ip.z);
			return true;
		}

		bool SweepCapsuleUserCapsule(ref Px28Geom g, Px28D center, Px28F dir, ref float dist, out Px28F normal, out Px28D point)
		{
			Px28F p0, p1; LocalCapsule(center, g.offset, out p0, out p1);
			Px28F q0 = new Px28F((float)(g.p0.x - g.offset.x), (float)(g.p0.y - g.offset.y), (float)(g.p0.z - g.offset.z));
			Px28F q1 = new Px28F((float)(g.p1.x - g.offset.x), (float)(g.p1.y - g.offset.y), (float)(g.p1.z - g.offset.z));
			Px28F nd = new Px28F(-dir.x, -dir.y, -dir.z);
			float t; Px28F ip, nrm;
			point = new Px28D(0, 0, 0); normal = new Px28F(0f, 0f, 0f);
			if (!(Px28Sweep.Editor421 ? Px28Sweep.CapsuleCapsule421(p0, p1, Radius, q0, q1, g.radius, nd, dist, out t, out ip, out nrm)
				: Px28Sweep.CapsuleCapsule(p0, p1, Radius, q0, q1, g.radius, nd, dist, out t, out ip, out nrm))) return false;
			if (t >= dist) return false;
			dist = t;
			if (t == 0f) return false;
			normal = nrm;
			point = new Px28D(g.offset.x + ip.x, ip.y + g.offset.y, g.offset.z + ip.z);
			return true;
		}
	}

	// OPCODE / IceMaths sweeps of PhysX 2.8.3 (PhysXCore SweepTests.obj), operation order as compiled
	public static class Px28Sweep
	{
		static float Dot(Px28F a, Px28F b) { return (float)(((float)((float)(b.y * a.y) + (float)(b.x * a.x))) + (float)(b.z * a.z)); }
		static Px28F Cross(Px28F a, Px28F b) { return new Px28F((float)((float)(a.y * b.z) - (float)(a.z * b.y)), (float)((float)(a.z * b.x) - (float)(a.x * b.z)), (float)((float)(a.x * b.y) - (float)(a.y * b.x))); }
		static Px28F Sub(Px28F a, Px28F b) { return new Px28F((float)(a.x - b.x), (float)(a.y - b.y), (float)(a.z - b.z)); }
		static Px28F Add(Px28F a, Px28F b) { return new Px28F((float)(a.x + b.x), (float)(a.y + b.y), (float)(a.z + b.z)); }
		static Px28F Mul(Px28F a, float s) { return new Px28F((float)(a.x * s), (float)(a.y * s), (float)(a.z * s)); }
		static float Mag(Px28F a) { return (float)Math.Sqrt((float)(((float)((float)(a.x * a.x) + (float)(a.y * a.y))) + (float)(a.z * a.z))); }
		static float SqMag(Px28F a) { return (float)(((float)((float)(a.x * a.x) + (float)(a.y * a.y))) + (float)(a.z * a.z)); }
		static Px28F Normalize(Px28F a)
		{
			float m = (float)(((float)((float)(a.x * a.x) + (float)(a.y * a.y))) + (float)(a.z * a.z));
			if (m != 0f) { float i = (float)(1f / (float)Math.Sqrt(m)); a.x = (float)(a.x * i); a.y = (float)(a.y * i); a.z = (float)(a.z * i); }
			return a;
		}
		static Px28F DivS(Px28F a, float s) { s = (float)(1f / s); return new Px28F((float)(a.x * s), (float)(a.y * s), (float)(a.z * s)); }
		static Px28F DenNormal(Px28F v0, Px28F v1, Px28F v2) { return Cross(Sub(v0, v1), Sub(v0, v2)); }

		// ---- v2 (2026-11-25, CD-032 glue probe): the capsule sweeps as the Unity 4.2.1 Windows EDITOR runs them -------------------
		// The port below (CapsuleCapsule and its helpers) follows NVIDIA's win64 static libraries, which the harness validates (SSE,
		// every float operation rounded). The 4.2.1 editor links the 32-bit PhysX 2.8.3 (NpPhysicsSDK::getInternalVersion 0x13C74C0
		// returns 283) built for /arch:SSE2 with x87 left in the float-returning helpers, which run at the editor's 53-bit precision
		// (the same rule set as the Detour code, Reports/P3n/corridor/PHASE3.md), so a value returned in st(0) is not rounded to float:
		//   - NxVec3::magnitude 0x1008400: sqrt((x*x + y*y) + z*z) in double, returned unrounded;
		//   - IceMaths::Point::Dot 0x10025A0: (z*z' + y*y') + x*x' in double (exact products), rounded where the caller stores it;
		//   - Point::SetLength 0x13CC300: k = length / magnitude in double, each component (float)(c * k);
		//   - RayQuad 0x13D1170: t = (float)(Dot(e2, q) * (1 / det)) with the unrounded dot; u and v rejected on the SIGN BIT (-0 too);
		//   - RayCapsuleIntersect 0x13CD120: kU from a double 1 / sqrtf, kD and kP from Dot, invD = (float)(1 / magnitude) unrounded,
		//     the parallel case's roots in double;
		//   - Point::SameDirection 0x1002520: SSE (z*z' + y*y') + x*x' >= 0;
		//   - SweepCapsuleCapsule 0x13D5ED0, EdgeEdgeDist 0x13D0FA0 (Dot as above, NaN u takes the u < 0 branch, NaN t -> 0).
		// Editor421 (default) uses these for every capsule against capsule sweep (other controllers, their proxies, scene capsules)
		// and (v3) every capsule against box sweep (CapsuleBox421, boxsweep421.py), (v4) every mesh and sphere sweep (CapsuleTriangles421,
		// SphereCapsule421, meshsweep421.py). The offline validator against the win64 libraries (cctemu) sets Editor421 = false.
		public static bool Editor421 = true;

		static float Dot87f(Px28F a, Px28F b) { return (float)Dot87(a, b); }
		static double Dot87(Px28F a, Px28F b) { return ((double)a.z * b.z + (double)a.y * b.y) + (double)a.x * b.x; }
		static double Mag87(Px28F a) { return Math.Sqrt(((double)a.x * a.x + (double)a.y * a.y) + (double)a.z * a.z); }
		static bool SignSet(float f) { return (BitConverter.ToInt32(BitConverter.GetBytes(f), 0) & int.MinValue) != 0; }

		public static bool CapsuleCapsule421(Px28F a0, Px28F a1, float ra, Px28F b0, Px28F b1, float rb, Px28F dir, float length, out float minDist, out Px28F ip, out Px28F normal)
		{
			minDist = 0f; ip = new Px28F(0f, 0f, 0f); normal = new Px28F(0f, 0f, 0f);
			Px28F D = Mul(Sub(b1, b0), 0.5f);
			Px28F c1 = Mul(Add(b1, b0), 0.5f);
			Px28F x = Sub(a0, D), p1 = Sub(a1, D), y = Add(a0, D), p1b = Add(a1, D);
			float rs = (float)(rb + ra);
			Px28F s = DenNormal(y, p1b, p1);
			double k = rs / Mag87(s);   // SetLength
			s = new Px28F((float)(s.x * k), (float)(s.y * k), (float)(s.z * k));
			Px28F pa, pb, pc;
			if ((float)(((float)((float)(dir.z * s.z) + (float)(dir.y * s.y))) + (float)(dir.x * s.x)) >= 0f) { pc = Sub(x, s); pa = Sub(p1, s); pb = Sub(p1b, s); }
			else { pb = Add(x, s); pa = Add(p1, s); pc = Add(p1b, s); }
			bool hit = false;
			float t, u, v;
			if (RayQuad421(c1, dir, pa, pb, pc, out t, out u, out v, true) && t >= 0f && length > t) { length = t; hit = true; }
			else
			{
				for (int i = 0; i < 4; i++)
				{
					Px28F q0 = i == 0 ? x : i == 1 ? p1 : i == 2 ? p1b : x;
					Px28F q1 = i == 0 ? p1 : i == 1 ? p1b : i == 2 ? y : y;
					float s0, s1;
					int n = RayCapsule421(c1, dir, q0, q1, rs, out s0, out s1);
					if (n != 0)
					{
						float w = s0;
						if (n != 1) { w = s1; if (s1 > s0) w = s0; }
						if (w >= 0f && length > w) { length = w; hit = true; }
					}
				}
			}
			if (!hit) return false;
			Px28F m0 = Sub(a0, Mul(dir, length)), m1 = Sub(a1, Mul(dir, length));
			Px28F ex, ey;
			EdgeEdgeDist421(out ex, out ey, m0, Sub(m1, m0), b0, Sub(b1, b0));
			normal = Normalize(Sub(ex, ey));
			ip = DivS(Add(Mul(ex, rb), Mul(ey, ra)), (float)(ra + rb));
			minDist = length;
			return true;
		}

		static bool RayQuad421(Px28F orig, Px28F dir, Px28F v0, Px28F v1, Px28F v2, out float t, out float u, out float v, bool cull)
		{
			t = 0f; u = 0f; v = 0f;
			Px28F e1 = Sub(v1, v0), e2 = Sub(v2, v0);
			Px28F q = Cross(dir, e2);
			double detd = Dot87(e1, q);
			float det = (float)detd;
			Px28F tv = Sub(orig, v0);
			if (cull)
			{
				if (0.000001f > det) return false;
				u = Dot87f(tv, q);
				if (SignSet(u) || u > det) return false;
				q = Cross(tv, e1);
				v = Dot87f(dir, q);
				if (SignSet(v) || v > det) return false;
				float inv = (float)(1f / det);
				t = (float)(Dot87(e2, q) * inv);
				u = (float)(u * inv); v = (float)(v * inv);
				return true;
			}
			if (det > -0.000001f && 0.000001f > det) return false;
			float invd = (float)(1.0 / detd);
			u = (float)(Dot87(tv, q) * invd);
			if (SignSet(u) || u > 1f) return false;
			q = Cross(tv, e1);
			v = (float)(Dot87(dir, q) * invd);
			if (SignSet(v) || v > 1f) return false;
			t = (float)(Dot87(e2, q) * invd);
			return true;
		}

		static int RayCapsule421(Px28F origin, Px28F dir, Px28F c0, Px28F c1, float radius, out float s0, out float s1)
		{
			s0 = 0f; s1 = 0f;
			Px28F capsDir = Sub(c1, c0);
			Px28F kW = capsDir;
			float wLen = (float)Mag87(kW);
			kW = DivS(kW, wLen);
			Px28F kU;
			float ax = Math.Abs(kW.x), ay = Math.Abs(kW.y);
			if (!(ax >= ay))   // fcomip + jb: |x| < |y| or unordered
			{
				double inv = 1.0 / (float)Math.Sqrt((float)((float)(kW.z * kW.z) + (float)(kW.y * kW.y)));
				kU = new Px28F(0f, (float)(kW.z * inv), (float)(-(inv * kW.y)));
			}
			else
			{
				double inv = 1.0 / (float)Math.Sqrt((float)((float)(kW.z * kW.z) + (float)(kW.x * kW.x)));
				kU = new Px28F((float)(-(kW.z * inv)), 0f, (float)(inv * kW.x));
			}
			Px28F kV = Normalize(Cross(kW, kU));
			Px28F kD = new Px28F(Dot87f(kU, dir), Dot87f(kV, dir), Dot87f(kW, dir));
			double dl = Mag87(kD);
			float fRoot = (float)dl, invD = (float)(1.0 / dl);
			kD = new Px28F((float)(kD.x * invD), (float)(kD.y * invD), (float)(kD.z * invD));
			Px28F diff = Sub(origin, c0);
			Px28F kP = new Px28F(Dot87f(kU, diff), Dot87f(kV, diff), Dot87f(kW, diff));
			float z = kD.z, pz = kP.z;
			float r2 = (float)(radius * radius);
			if (Math.Abs(kD.z) >= 0.99999988f || 0.00000011920929f > fRoot)
			{
				double axisDir = Dot87(dir, capsDir);
				float disc = (float)(((float)(r2 - (float)(kP.x * kP.x))) - (float)(kP.y * kP.y));
				if (0.0 > axisDir && disc >= 0f)
				{
					float root = (float)Math.Sqrt(disc);
					s0 = (float)(((double)pz + root) * invD);
					s1 = (float)(-((((double)wLen - pz) + root) * invD));
					return 2;
				}
				if ((float)axisDir > 0f && disc >= 0f)
				{
					float root = (float)Math.Sqrt(disc);
					s0 = (float)(-(((double)root + pz) * invD));
					s1 = (float)((((double)wLen - pz) + root) * invD);
					return 2;
				}
				return 0;
			}
			float fA = (float)((float)(kD.y * kD.y) + (float)(kD.x * kD.x));
			float fB = (float)((float)(kD.y * kP.y) + (float)(kD.x * kP.x));
			float fC = (float)(((float)((float)(kP.y * kP.y) + (float)(kP.x * kP.x))) - r2);
			float disc2 = (float)((float)(fB * fB) - (float)(fC * fA));
			if (0f > disc2) return 0;
			int n = 0;
			if (disc2 > 0f)
			{
				float root = (float)Math.Sqrt(disc2), inv = (float)(1f / fA);
				float tt = (float)(((float)(-fB - root)) * inv);
				float tmp = (float)((float)(tt * z) + pz);
				if (tmp >= 0f && wLen >= tmp) { n = 1; s0 = (float)(tt * invD); }
				tt = (float)(((float)(root - fB)) * inv);
				tmp = (float)((float)(tt * z) + pz);
				if (tmp >= 0f && wLen >= tmp) { if (n == 0) s0 = (float)(tt * invD); else s1 = (float)(tt * invD); n++; }
				if (n == 2) return 2;
			}
			else
			{
				float tt = -((float)(fB / fA));
				float tmp = (float)((float)(tt * z) + pz);
				if (tmp >= 0f && wLen >= tmp) { s0 = (float)(tt * invD); return 1; }
			}
			float b2 = (float)((float)(pz * z) + fB), c2 = (float)((float)(pz * pz) + fC);
			float d2 = (float)((float)(b2 * b2) - c2);
			if (d2 > 0f)
			{
				float root = (float)Math.Sqrt(d2);
				float tt = (float)(-b2 - root);
				if (!(0f < (float)((float)(tt * z) + pz))) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
				tt = (float)(root - b2);
				if (!(0f < (float)((float)(tt * z) + pz))) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			else if (d2 == 0f)
			{
				float tt = -b2;
				if (!(0f < (float)((float)(tt * z) + pz))) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			float b3 = (float)(b2 - (float)(z * wLen));
			float d3 = (float)((float)(b3 * b3) - ((float)(((float)(((float)(wLen - (float)(pz * 2f))) * wLen)) + c2)));
			if (d3 > 0f)
			{
				float root = (float)Math.Sqrt(d3);
				float tt = (float)(-b3 - root);
				if ((float)((float)(tt * z) + pz) >= wLen) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
				tt = (float)(root - b3);
				if ((float)((float)(tt * z) + pz) >= wLen) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			else if (d3 == 0f)
			{
				float tt = -b3;
				if ((float)((float)(tt * z) + pz) >= wLen) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			return n;
		}

		static void EdgeEdgeDist421(out Px28F x, out Px28F y, Px28F p, Px28F a, Px28F q, Px28F b)
		{
			Px28F T = Sub(q, p);
			float aa = Dot87f(a, a), bb = Dot87f(b, b), ab = Dot87f(a, b), at = Dot87f(a, T), bt = Dot87f(b, T);
			float den = (float)((float)(bb * aa) - (float)(ab * ab));
			float t = den == 0f ? 0f : Clamp01Nan0((float)(((float)((float)(at * bb) - (float)(bt * ab))) / den));
			float u;
			if (bb == 0f) u = 0f;
			else
			{
				u = (float)(((float)((float)(t * ab) - bt)) / bb);
				if (0f > u) { u = 0f; t = Clamp01Nan0((float)(at / aa)); }
				else if (u > 1f) { u = 1f; t = Clamp01Nan0((float)(((float)(at + ab)) / aa)); }
				else if (!(u >= 0f)) { u = 0f; t = Clamp01Nan0((float)(at / aa)); }   // NaN: comiss sets CF, the u < 0 branch
			}
			x = Add(p, Mul(a, t));
			y = Add(q, Mul(b, u));
		}

		static float Clamp01Nan0(float t) { return 0f > t ? 0f : t > 1f ? 1f : (t >= 0f && 1f >= t) ? t : 0f; }

		// ---- capsule against capsule (SweepCapsuleCapsule; lss0 static, lss1 moving along dir) ----------------------------------
		public static bool CapsuleCapsule(Px28F a0, Px28F a1, float ra, Px28F b0, Px28F b1, float rb, Px28F dir, float length, out float minDist, out Px28F ip, out Px28F normal)
		{
			minDist = 0f; ip = new Px28F(0f, 0f, 0f); normal = new Px28F(0f, 0f, 0f);
			Px28F D = Mul(Sub(b1, b0), 0.5f);
			Px28F c1 = Mul(Add(b1, b0), 0.5f);
			Px28F x = Sub(a0, D), p1 = Sub(a1, D), y = Add(a0, D), p1b = Add(a1, D);
			float rs = (float)(ra + rb);
			Px28F s = DenNormal(y, p1b, p1);
			float k = (float)(rs / Mag(s)); s = new Px28F((float)(k * s.x), (float)(k * s.y), (float)(k * s.z));
			Px28F pa, pb, pc;
			if ((float)(((float)((float)(dir.y * s.y) + (float)(dir.x * s.x))) + (float)(dir.z * s.z)) >= 0f) { pc = Sub(x, s); pa = Sub(p1, s); pb = Sub(p1b, s); }
			else { pb = Add(x, s); pa = Add(p1, s); pc = Add(p1b, s); }
			bool hit = false;
			float t, u, v;
			if (RayQuad(c1, dir, pa, pb, pc, out t, out u, out v, true) && t >= 0f && t < length) { length = t; hit = true; }
			else
			{
				for (int i = 0; i < 4; i++)
				{
					Px28F q0 = i == 0 ? x : i == 1 ? p1 : i == 2 ? p1b : x;
					Px28F q1 = i == 0 ? p1 : i == 1 ? p1b : i == 2 ? y : y;
					float s0, s1;
					int n = RayCapsule(c1, dir, q0, q1, rs, out s0, out s1);
					if (n != 0)
					{
						float w = s0;
						if (n != 1 && s0 >= s1) w = s1;
						if (w >= 0f && w < length) { length = w; hit = true; }
					}
				}
			}
			if (!hit) return false;
			Px28F m0 = Sub(a0, Mul(dir, length)), m1 = Sub(a1, Mul(dir, length));
			Px28F ex, ey;
			EdgeEdgeDist(out ex, out ey, m0, Sub(m1, m0), b0, Sub(b1, b0));
			normal = Normalize(Sub(ex, ey));
			ip = DivS(Add(Mul(ex, rb), Mul(ey, ra)), (float)(ra + rb));
			minDist = length;
			return true;
		}

		static bool RayQuad(Px28F orig, Px28F dir, Px28F v0, Px28F v1, Px28F v2, out float t, out float u, out float v, bool cull)
		{
			t = 0f; u = 0f; v = 0f;
			Px28F e1 = Sub(v1, v0), e2 = Sub(v2, v0);
			Px28F q = Cross(dir, e2);
			float det = Dot(e1, q);
			if (cull)
			{
				if (det < 0.000001f) return false;
				Px28F tv = Sub(orig, v0);
				u = Dot(tv, q);
				if (u < 0f || u > det) return false;
				q = Cross(tv, e1);
				v = Dot(dir, q);
				if (v < 0f || v > det) return false;
				t = (float)(Dot(e2, q) * ((float)(1f / det)));
				u = (float)(((float)(1f / det)) * u); v = (float)(((float)(1f / det)) * v);
				return true;
			}
			if (det > -0.000001f && det < 0.000001f) return false;
			float inv = (float)(1f / det);
			Px28F tv2 = Sub(orig, v0);
			u = (float)(Dot(tv2, q) * inv);
			if (u < 0f || u > 1f) return false;
			q = Cross(tv2, e1);
			v = (float)(Dot(dir, q) * inv);
			if (v < 0f || v > 1f) return false;
			t = (float)(Dot(e2, q) * inv);
			return true;
		}

		// RayCapsuleIntersect (Eberly); returns the number of roots in s0 / s1
		static int RayCapsule(Px28F origin, Px28F dir, Px28F c0, Px28F c1, float radius, out float s0, out float s1)
		{
			s0 = 0f; s1 = 0f;
			Px28F capsDir = Sub(c1, c0);
			Px28F kW = capsDir;
			float wLen = Mag(kW);
			kW = DivS(kW, wLen);
			Px28F kU;
			if (Math.Abs(kW.x) < Math.Abs(kW.y))
			{
				float l = (float)Math.Sqrt((float)((float)(kW.z * kW.z) + (float)(kW.y * kW.y)));
				kU = new Px28F(0f, (float)(kW.z * ((float)(1f / l))), -((float)(((float)(1f / l)) * kW.y)));
			}
			else
			{
				float l = (float)Math.Sqrt((float)((float)(kW.z * kW.z) + (float)(kW.x * kW.x)));
				kU = new Px28F(-((float)(kW.z * ((float)(1f / l)))), 0f, (float)(((float)(1f / l)) * kW.x));
			}
			Px28F kV = Normalize(Cross(kW, kU));
			Px28F kD = new Px28F(Dot(kU, dir), Dot(kV, dir), Dot(kW, dir));
			float dLen = Mag(kD);
			float invD = (float)(1f / dLen);
			kD = new Px28F((float)(kD.x * invD), (float)(kD.y * invD), (float)(kD.z * invD));
			Px28F diff = Sub(origin, c0);
			Px28F kP = new Px28F(Dot(kU, diff), Dot(kV, diff), Dot(kW, diff));
			float z = kD.z;
			float r2 = (float)(radius * radius);
			if (Math.Abs(kD.z) >= 0.99999988f || dLen < 0.00000011920929f)
			{
				float axisDir = Dot(dir, capsDir);
				float disc = (float)(((float)(r2 - (float)(kP.x * kP.x))) - (float)(kP.y * kP.y));
				if (axisDir < 0f && disc >= 0f)
				{
					float root = (float)Math.Sqrt(disc);
					s0 = (float)(((float)(kP.z + root)) * invD); s1 = -((float)(((float)(((float)(wLen - kP.z)) + root)) * invD));
					return 2;
				}
				if (axisDir > 0f && disc >= 0f)
				{
					float root = (float)Math.Sqrt(disc);
					s1 = (float)(((float)(((float)(wLen - kP.z)) + root)) * invD); s0 = -((float)(((float)(root + kP.z)) * invD));
					return 2;
				}
				return 0;
			}
			float fA = (float)((float)(kD.y * kD.y) + (float)(kD.x * kD.x));
			float fB = (float)((float)(kD.y * kP.y) + (float)(kD.x * kP.x));
			float fC = (float)(((float)((float)(kP.y * kP.y) + (float)(kP.x * kP.x))) - r2);
			float disc2 = (float)((float)(fB * fB) - (float)(fC * fA));
			if (disc2 < 0f) return 0;
			int n = 0;
			float pz = kP.z;
			if (disc2 > 0f)
			{
				float inv = (float)(1f / fA), root = (float)Math.Sqrt(disc2);
				float tt = (float)(((float)(-fB - root)) * inv);
				float tmp = (float)((float)(tt * z) + pz);
				if (tmp >= 0f && tmp <= wLen) { n = 1; s0 = (float)(tt * invD); }
				tt = (float)(((float)(root - fB)) * inv);
				tmp = (float)((float)(tt * z) + pz);
				if (tmp >= 0f && tmp <= wLen) { if (n == 0) s0 = (float)(tt * invD); else s1 = (float)(tt * invD); n++; }
				if (n == 2) return 2;
			}
			else
			{
				float tt = -((float)(fB / fA));
				float tmp = (float)((float)(tt * z) + pz);
				if (tmp >= 0f && tmp <= wLen) { s0 = (float)(tt * invD); return 1; }
			}
			// bottom hemisphere
			float b2 = (float)(fB + (float)(pz * z)), c2 = (float)(fC + (float)(pz * pz));
			float d2 = (float)((float)(b2 * b2) - c2);
			if (d2 > 0f)
			{
				float root = (float)Math.Sqrt(d2);
				float tt = (float)(-b2 - root);
				if ((float)((float)(tt * z) + pz) <= 0f) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
				tt = (float)(root - b2);
				if ((float)((float)(tt * z) + pz) <= 0f) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			else if (d2 == 0f)
			{
				float tt = -b2;
				if ((float)((float)(tt * z) + pz) <= 0f) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			// top hemisphere
			float b3 = (float)(b2 - (float)(z * wLen));
			float d3 = (float)((float)(b3 * b3) - ((float)(((float)(((float)(wLen - (float)(pz * 2f))) * wLen)) + c2)));
			if (d3 > 0f)
			{
				float root = (float)Math.Sqrt(d3);
				float tt = (float)(-b3 - root);
				if ((float)((float)(tt * z) + pz) >= wLen) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
				tt = (float)(root - b3);
				if ((float)((float)(tt * z) + pz) >= wLen) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			else if (d3 == 0f)
			{
				float tt = -b3;
				if ((float)((float)(tt * z) + pz) >= wLen) { Put(ref n, ref s0, ref s1, (float)(tt * invD)); if (n == 2) return 2; }
			}
			return n;
		}

		static void Put(ref int n, ref float s0, ref float s1, float v) { if (n == 0) s0 = v; else s1 = v; n++; }

		static void EdgeEdgeDist(out Px28F x, out Px28F y, Px28F p, Px28F a, Px28F q, Px28F b)
		{
			Px28F T = Sub(q, p);
			float aa = Dot(a, a), bb = Dot(b, b), ab = Dot(a, b), at = Dot(a, T), bt = Dot(b, T);
			float den = (float)((float)(bb * aa) - (float)(ab * ab));
			float t;
			if (den == 0f) t = 0f;
			else
			{
				t = (float)(((float)((float)(at * bb) - (float)(bt * ab))) / den);
				if (t < 0f) t = 0f; else if (t > 1f) t = 1f; else if (!(t >= 0f && t <= 1f)) t = 0f;   // NaN -> 0
			}
			float u;
			if (bb == 0f) u = 0f;
			else
			{
				u = (float)(((float)((float)(t * ab) - bt)) / bb);
				if (u < 0f) ClampLow(out u, ref t, at, aa);
				else if (u <= 1f) { }   // inside
				else
				{
					// u > 1 (and NaN, which fails both tests above)
					u = 1f; t = (float)(((float)(at + ab)) / aa);
					if (t < 0f) t = 0f; else if (t > 1f) t = 1f;
				}
			}
			x = Add(p, Mul(a, t));
			y = Add(q, Mul(b, u));
		}

		static void ClampLow(out float u, ref float t, float at, float aa)
		{
			u = 0f; t = (float)(at / aa);
			if (t >= 0f) { if (t > 1f) t = 1f; } else t = 0f;   // NaN -> 0
		}

		// ---- capsule against box (NxSweepBoxCapsule -> SweepCapsuleBox): extrude the box by the half segment, sweep the centre sphere
		static readonly int[] BoxIdx = { 0, 2, 1, 0, 3, 2, 1, 6, 5, 1, 2, 6, 5, 7, 4, 5, 6, 7, 4, 3, 0, 4, 7, 3, 3, 6, 2, 3, 7, 6, 5, 0, 1, 5, 4, 0 };
		static readonly Px28Tri[] sBoxTris = new Px28Tri[12];
		static readonly Px28Tri[] sExtruded = new Px28Tri[12 * 7];
		static readonly Px28F[] sPts = new Px28F[8];

		public static bool CapsuleBox(Px28F l0, Px28F l1, float radius, ref Px28Geom box, Px28F dir, float length, out float minDist, out Px28F normal)
		{
			if (Editor421) return CapsuleBox421(l0, l1, radius, ref box, dir, length, out minDist, out normal);
			return CapsuleBoxWin64(l0, l1, radius, ref box, dir, length, out minDist, out normal);
		}

		// ---- v3: the 32-bit editor's capsule-against-box sweep (see the file header) -------------------------------------------
		static bool SameDir421(Px28F a, Px28F b) { return (float)(((float)((float)(a.z * b.z) + (float)(a.y * b.y))) + (float)(a.x * b.x)) >= 0f; }
		static double SqMag87(Px28F a) { return ((double)a.x * a.x + (double)a.y * a.y) + (double)a.z * a.z; }
		static double SqDist87(Px28F a, Px28F b)
		{
			double dx = (double)a.x - b.x, dy = (double)a.y - b.y, dz = (double)a.z - b.z;
			return (dx * dx + dy * dy) + dz * dz;
		}
		static float Sqrtf(float x) { return (float)Math.Sqrt(x); }

		public static bool CapsuleBox421(Px28F l0, Px28F l1, float radius, ref Px28Geom box, Px28F dir, float length, out float minDist, out Px28F normal)
		{
			normal = new Px28F(0f, 0f, 0f);
			Px28F D = Mul(Sub(l1, l0), 0.5f);
			Px28F e = box.e, mn = new Px28F(-e.x, -e.y, -e.z);
			sPts[0] = new Px28F(mn.x, mn.y, mn.z); sPts[1] = new Px28F(e.x, mn.y, mn.z); sPts[2] = new Px28F(e.x, e.y, mn.z); sPts[3] = new Px28F(mn.x, e.y, mn.z);
			sPts[4] = new Px28F(mn.x, mn.y, e.z); sPts[5] = new Px28F(e.x, mn.y, e.z); sPts[6] = new Px28F(e.x, e.y, e.z); sPts[7] = new Px28F(mn.x, e.y, e.z);
			for (int i = 0; i < 8; i++)
			{
				Px28F p = sPts[i];
				// Point *= Matrix4x4 (0x100F330): x' = (m10 y + m20 z) + m00 x + m30; y', z' = (m0k x + m1k y) + m2k z + m3k
				sPts[i] = new Px28F((float)(((float)(((float)((float)(p.y * box.r01) + (float)(p.z * box.r02))) + (float)(p.x * box.r00))) + box.c.x), (float)(((float)(((float)((float)(p.x * box.r10) + (float)(p.y * box.r11))) + (float)(p.z * box.r12))) + box.c.y),
					(float)(((float)(((float)((float)(p.x * box.r20) + (float)(p.y * box.r21))) + (float)(p.z * box.r22))) + box.c.z));
			}
			for (int i = 0; i < 12; i++) { sBoxTris[i].a = sPts[BoxIdx[i * 3]]; sBoxTris[i].b = sPts[BoxIdx[i * 3 + 1]]; sBoxTris[i].c = sPts[BoxIdx[i * 3 + 2]]; }
			int nt = ExtrudeMesh421(sBoxTris, 12, D, sExtruded, dir);
			Px28F centre = Mul(Add(l0, l1), 0.5f);
			float t; Px28F hit, nrm; int idx;
			if (SweepSphereTriangles421(sExtruded, nt, centre, radius, dir, length, out hit, out nrm, out t, out idx)) { normal = nrm; minDist = t; return true; }
			minDist = length;
			return false;
		}

		static void AddTri421(Px28Tri[] tris, ref int n, Px28F a, Px28F b, Px28F c, Px28F dir)
		{
			Px28Tri t; t.a = a; t.b = b; t.c = c;
			if (Dot87(DenNormal(a, b, c), dir) > 0.0) { t.b = c; t.c = b; }   // Triangle::Flip
			tris[n++] = t;
		}

		static int ExtrudeMesh421(Px28Tri[] src, int count, Px28F ext, Px28Tri[] dst, Px28F dir)
		{
			int n = 0;
			for (int i = 0; i < count; i++)
			{
				Px28Tri s = src[i];
				Px28F dn = DenNormal(s.a, s.b, s.c);
				if (Dot87(dn, dir) > 0.0) continue;   // v4: fcomip; ja 0x13D2AB0 (a NaN dot is extruded)
				Px28F p0 = s.a, p1 = s.b, p2 = s.c;
				Px28F p0b = Add(p0, ext), p1b = Add(p1, ext), p2b = Add(p2, ext);
				p0 = Sub(p0, ext); p1 = Sub(p1, ext); p2 = Sub(p2, ext);
				Px28Tri cap;
				if (SameDir421(dn, ext)) { cap.a = p0b; cap.b = p1b; cap.c = p2b; }
				else { cap.a = p0; cap.b = p1; cap.c = p2; }
				dst[n++] = cap;
				AddTri421(dst, ref n, p1, p1b, p2b, dir); AddTri421(dst, ref n, p1, p2b, p2, dir);
				AddTri421(dst, ref n, p0, p2, p2b, dir); AddTri421(dst, ref n, p0, p2b, p0b, dir);
				AddTri421(dst, ref n, p0b, p1b, p1, dir); AddTri421(dst, ref n, p0b, p1, p0, dir);
			}
			return n;
		}

		const float kBias = 0.0099999998f;

		static bool SweepSphereTriangles421(Px28Tri[] tris, int nb, Px28F center, float radius, Px28F dir, float length, out Px28F hit, out Px28F normal, out float t, out int index)
		{
			hit = new Px28F(0f, 0f, 0f); normal = hit; t = length; index = -1;
			if (nb == 0) return false;
			Px28F vp = Mul(dir, length);
			float dpc0 = (float)Dot87(center, dir);
			for (int i = 0; i < nb; i++)
			{
				Px28Tri tri = tris[i];
				if (!CoarseCulling421(center, dir, t, radius, tri) || !CullTriangle421(tri, dir, center, radius, length, dpc0)) continue;
				Px28F tn = DenNormal(tri.a, tri.b, tri.c);
				double magd = Mag87(tn);
				float mag = (float)magd, area = (float)(magd * 0.5);
				if (area == 0f || Dot87(tn, dir) > 0.0) continue;   // v4: fcomip; ja 0x13D6ACC (NaN goes on)
				tn = DivS(tn, mag);
				float cd;
				if (SweepTriSphere2_421(tri, tn, center, radius, dir, out cd))
				{
					double c2 = Dot87(tn, dir) * (double)kBias + cd;
					if (t > c2) { t = (float)c2; index = i; }   // the unrounded sum is compared (fcomip), the float stored
				}
			}
			if (index == -1) return false;
			if (!LssTriangleOverlap421(tris[index], center, vp, radius, out hit)) return false;
			normal = Normalize(Sub(Add(center, Mul(dir, t)), hit));
			Px28F rn = TriNormal421(tris[index]);
			t = (float)(t - Dot87(rn, dir) * (double)kBias);
			return true;
		}

		// Triangle::Normal (0x10084B0): (v0 - v1) x (v0 - v2), normalised with the squares summed (z + y) + x
		static Px28F TriNormal421(Px28Tri w)
		{
			Px28F n = Cross(Sub(w.a, w.b), Sub(w.a, w.c));
			float m = (float)(((float)((float)(n.z * n.z) + (float)(n.y * n.y))) + (float)(n.x * n.x));
			if (m != 0f) { float k = (float)(1f / (float)Math.Sqrt(m)); n.x = (float)(n.x * k); n.y = (float)(n.y * k); n.z = (float)(n.z * k); }
			return n;
		}

		static double SquareDistance421(Px28F p0, Px28F dir, float t, Px28F point)
		{
			Px28F diff = Sub(point, p0);
			double ft = Dot87(diff, dir);
			if (!(ft > 0.0)) return SqMag87(diff);
			float fT = (float)ft;
			diff = fT >= t ? Sub(diff, Mul(dir, t)) : Sub(diff, Mul(dir, fT));
			return SqMag87(diff);
		}

		static bool CoarseCulling421(Px28F center, Px28F dir, float t, float radius, Px28Tri tri)
		{
			Px28F tc = Mul(Add(Add(tri.a, tri.b), tri.c), 0.33333334f);
			float sq = (float)SquareDistance421(center, dir, t, tc);
			double d = ((double)Sqrtf(sq) - radius) - 0.000099999997f;
			if (0.0 > d) return true;
			float d2 = (float)(d * d);
			if (SqDist87(tc, tri.a) >= d2 || SqDist87(tc, tri.b) >= d2 || SqDist87(tc, tri.c) >= d2) return true;
			return false;
		}

		static bool CullTriangle421(Px28Tri tri, Px28F dir, Px28F center, float radius, float t, float dpc0)
		{
			float a = (float)Dot87(tri.a, dir), b = (float)Dot87(tri.b, dir), c = (float)Dot87(tri.c, dir);
			float m = a > b ? b : a;
			if (m > c) m = c;
			if (m > (float)(((float)(radius + t)) + dpc0)) return false;
			if (dpc0 > a && dpc0 > b && dpc0 > c) return false;
			return true;
		}

		static bool SweepTriSphere2_421(Px28Tri tri, Px28F normal, Px28F center, float radius, Px28F dir, out float minDist)
		{
			minDist = 0f;
			Px28F ip = Mul(normal, radius);
			if (SameDir421(dir, ip)) ip = new Px28F(-ip.x, -ip.y, -ip.z);
			float t, u, v;
			int r = RayTriSpecial421(Sub(center, ip), dir, tri.a, tri.b, tri.c, out t, out u, out v);
			if (r == 0) return false;
			// v4 NaN senses: comiss 0, t; ja 0x13D256C rejects only an ordered t < 0 (a NaN t is the distance); comiss 0, u / 0, v;
			// jbe 0x13D2599 / 0x13D25AA / 0x13D2717 take the ">= 0" side for NaN
			if (r == 2) { if (0f > t) return false; minDist = t; return true; }
			int va, vb, second;
			Px28F pt;
			if (!(0f > u))
			{
				if (!(0f > v)) { va = 1; vb = 2; goto Capsule; }
				if (!((float)(u + v) > 1f)) { va = 0; vb = 1; goto Capsule; }
				va = 1;
				pt = Add(Add(Mul(tri.b, u), Mul(tri.c, v)), Mul(tri.a, (float)(((float)(1f - u)) - v)));
				if (EdgeOrVertexTest421(pt, tri, 1, 0, 2, out second)) goto Vertex;
				vb = second; goto Capsule;
			}
			if (!(0f > v))
			{
				vb = 2;
				if (!((float)(u + v) > 1f)) { va = 0; goto Capsule; }
				va = 2;
				pt = Add(Add(Mul(tri.b, u), Mul(tri.c, v)), Mul(tri.a, (float)(((float)(1f - u)) - v)));
				if (EdgeOrVertexTest421(pt, tri, 2, 0, 1, out second)) goto Vertex;
				vb = second; goto Capsule;
			}
			va = 0;
			pt = Add(Add(Mul(tri.b, u), Mul(tri.c, v)), Mul(tri.a, (float)(((float)(1f - u)) - v)));
			if (EdgeOrVertexTest421(pt, tri, 0, 1, 2, out second)) goto Vertex;
			vb = second;
		Capsule:
			{
				float s0, s1;
				int n = RayCapsule421(center, dir, V(tri, va), V(tri, vb), radius, out s0, out s1);
				if (n != 0)
				{
					float w = s0;
					if (n != 1) { w = s1; if (s1 > s0) w = s0; }
					if (w >= 0f) { minDist = w; return true; }
				}
				return false;
			}
		Vertex:
			{
				float d;
				if (SegmentSphere421(center, dir, 100f, V(tri, va), radius, out d)) { minDist = d; return true; }
				return false;
			}
		}

		static int RayTriSpecial421(Px28F orig, Px28F dir, Px28F v0, Px28F v1, Px28F v2, out float t, out float u, out float v)
		{
			t = 0f; u = 0f; v = 0f;
			Px28F e1 = Sub(v1, v0), e2 = Sub(v2, v0);
			Px28F q = Cross(dir, e2);
			double det = Dot87(e1, q);
			if (det > (double)-0.000001f && 0.000001f > (float)det) return 0;
			float inv = (float)(1.0 / det);
			Px28F tv = Sub(orig, v0);
			u = (float)(Dot87(tv, q) * inv);
			q = Cross(tv, e1);
			v = (float)(Dot87(dir, q) * inv);
			if (0f > u || u > 1f || 0f > v || (float)(u + v) > 1f) return 1;
			t = (float)(Dot87(e2, q) * inv);
			return 2;
		}

		static bool EdgeOrVertexTest421(Px28F p, Px28Tri tri, int cand, int vert0, int vert1, out int second)
		{
			Px28F e0 = Sub(V(tri, cand), V(tri, vert0)), diff = Sub(p, V(tri, vert0));
			float da = (float)Dot87(e0, diff);
			if (!(Dot87(e0, e0) > da))   // v4: fcomip; jbe 0x13D2444 (NaN takes the "<=" side)
			{
				e0 = Sub(V(tri, cand), V(tri, vert1)); diff = Sub(p, V(tri, vert1));
				float db = (float)Dot87(e0, diff);
				if (!(Dot87(e0, e0) > db)) { second = vert1; return true; }   // 0x13D24B5 jbe
				second = vert1; return false;
			}
			second = vert0;
			return false;
		}

		static bool SegmentSphere421(Px28F origin, Px28F dir, float length, Px28F center, float radius, out float dist)
		{
			dist = 0f;
			Px28F off = Sub(center, origin);
			float b = (float)Dot87(dir, off), c = (float)Dot87(off, off);
			float rr = (float)(radius * radius);
			if (rr >= c) { dist = 0f; return true; }
			if (0f >= b) return false;
			if ((float)(b - length) > radius) return false;
			float d = (float)(rr - ((float)(c - (float)(b * b))));
			if (0f > d) return false;
			double res = (double)b - Sqrtf(d);
			dist = (float)res;
			return !(res > length);   // v4: fcomip; jbe 0x13D23CD (a NaN distance is a hit)
		}

		// ---- LSSTriangleOverlap as the 32-bit editor runs it --------------------------------------------------------------------
		struct P2 { public float x, y; public P2(float x, float y) { this.x = x; this.y = y; } }
		static readonly P2[] sProj421 = new P2[3];
		static double Dot2(P2 a, P2 b) { return (double)b.y * a.y + (double)b.x * a.x; }
		static double LenSq2(P2 a) { return (double)a.x * a.x + (double)a.y * a.y; }
		static P2 ToPlane421(Px28F u, Px28F v, Px28F p) { return new P2((float)Dot87(u, p), (float)Dot87(v, p)); }

		static bool LssTriangleOverlap421(Px28Tri tri, Px28F p0, Px28F delta, float radius, out Px28F hit)
		{
			hit = new Px28F(0f, 0f, 0f);
			// Plane::Set(p0, p1, p2) 0x101EDA0
			Px28F n = Cross(Sub(tri.b, tri.a), Sub(tri.c, tri.a));
			float m = (float)(((float)((float)(n.x * n.x) + (float)(n.y * n.y))) + (float)(n.z * n.z));
			if (m != 0f) { float k = (float)(1f / (float)Math.Sqrt(m)); n.x = (float)(n.x * k); n.y = (float)(n.y * k); n.z = (float)(n.z * k); }
			float d = -((float)(((float)((float)(tri.a.z * n.z) + (float)(tri.a.x * n.x))) + (float)(tri.a.y * n.y)));
			// SE_Plane::GetBasisVectors 0x13CCE50 (GetPerpendicular 0x13CCD10, SE_Vector3::Cross 0x13CCC90)
			Px28F u = Perpendicular421(n);
			Px28F v = Cross(n, u);
			sProj421[0] = ToPlane421(u, v, tri.a); sProj421[1] = ToPlane421(u, v, tri.b); sProj421[2] = ToPlane421(u, v, tri.c);
			// PolygonSweptSphereIntersect 0x13D51C0
			float nd = (float)Dot87(n, delta), sd = (float)(Dot87(p0, n) + d);
			float t1, t2;
			if (nd == 0f)
			{
				if (Math.Abs(sd) > radius) return false;
				t1 = 0f; t2 = 1f;
			}
			else
			{
				float inv = (float)(1f / nd);
				t1 = (float)(((float)(radius - sd)) * inv); t2 = (float)(((float)(-radius - sd)) * inv);
				if (t1 > t2) { float sw = t1; t1 = t2; t2 = sw; }
				if (t1 > 1f || 0f > t2) return false;
				if (0f > t1) t1 = 0f;
			}
			float a = -((float)(nd * nd)), bq = (float)(((float)(sd * nd)) * -2f), c = (float)((float)(radius * radius) - (float)(sd * sd));
			P2 begin = ToPlane421(u, v, p0), dl = ToPlane421(u, v, delta);
			P2 pt = new P2(0f, 0f);
			float rsq = (float)(((float)(((float)((float)(a * t1) + bq)) * t1)) + c);
			P2 cc = new P2((float)(begin.x + (float)(dl.x * t1)), (float)(begin.y + (float)(dl.y * t1)));
			if (!PolygonCircle421(cc, rsq, ref pt))
			{
				if (!SweptCircleEdgeVertex421(begin, dl, a, bq, c, ref pt)) return false;
			}
			hit = new Px28F((float)(((float)((float)(u.x * pt.x) + (float)(v.x * pt.y))) - (float)(n.x * d)), (float)(((float)((float)(u.y * pt.x) + (float)(v.y * pt.y))) - (float)(n.y * d)), (float)(((float)((float)(u.z * pt.x) + (float)(v.z * pt.y))) - (float)(n.z * d)));
			return true;
		}

		// SE_Vector3::GetPerpendicular 0x13CCD10. v4: fcomip |x|, |y|; jbe 0x13CCD4D (NaN takes the y / z branch)
		static Px28F Perpendicular421(Px28F n)
		{
			if (!(Math.Abs(n.x) > Math.Abs(n.y))) { float k = (float)(1f / (float)Math.Sqrt((float)((float)(n.y * n.y) + (float)(n.z * n.z)))); return new Px28F(0f, (float)(k * n.z), -((float)(k * n.y))); }
			float k2 = (float)(1f / (float)Math.Sqrt((float)((float)(n.z * n.z) + (float)(n.x * n.x))));
			return new Px28F((float)(k2 * n.z), 0f, -((float)(k2 * n.x)));
		}

		static bool PolygonCircle421(P2 c, float rsq, ref P2 outP)
		{
			for (int i = 0, j = 2; i < 3; j = i, i++)
			{
				P2 e = new P2((float)(sProj421[j].x - sProj421[i].x), (float)(sProj421[j].y - sProj421[i].y)), w = new P2((float)(c.x - sProj421[i].x), (float)(c.y - sProj421[i].y));
				if ((float)((float)(w.y * e.x) - (float)(e.y * w.x)) > 0f) goto Edges;
			}
			outP = c; return true;
		Edges:
			bool hit = false;
			for (int i = 0, j = 2; i < 3; j = i, i++)
			{
				P2 e = new P2((float)(sProj421[j].x - sProj421[i].x), (float)(sProj421[j].y - sProj421[i].y)), w = new P2((float)(c.x - sProj421[i].x), (float)(c.y - sProj421[i].y));
				double dd = Dot2(w, e);
				float ds = (float)dd;
				// v4 NaN senses: fcomip 0, dd; jbe 0x13CD051 (NaN: the edge side); fcomip l2, ds; jb 0x13CD096 and fcomip rsq, l;
				// jb 0x13CD0E9 (NaN skips)
				if (0.0 > dd)
				{
					double l = LenSq2(w);
					if (rsq >= l) { outP = sProj421[i]; rsq = (float)l; hit = true; }
				}
				else
				{
					double l2 = LenSq2(e);
					if (!(l2 >= ds)) continue;
					float k = (float)(ds / (float)l2);
					P2 p = new P2((float)(sProj421[i].x + (float)(e.x * k)), (float)(sProj421[i].y + (float)(e.y * k)));
					double l = LenSq2(new P2((float)(p.x - c.x), (float)(p.y - c.y)));
					if (!(rsq >= l)) continue;
					outP = p; rsq = (float)l; hit = true;
				}
			}
			return hit;
		}

		static bool SweptCircleEdgeVertex421(P2 begin, P2 delta, float a, float b, float c, ref P2 outP)
		{
			float ub = 1f; bool hit = false;
			for (int i = 0, j = 2; i < 3; j = i, i++)
			{
				P2 bv = new P2((float)(sProj421[i].x - begin.x), (float)(sProj421[i].y - begin.y));
				float a1 = (float)(a - LenSq2(delta));
				double db = Dot2(delta, bv);
				float b1 = (float)((db + db) + b);
				float c1 = (float)(c - LenSq2(bv));
				float t;
				if (LowestRoot421(a1, b1, c1, ub, out t)) { ub = t; hit = true; outP = sProj421[i]; }
				P2 e = new P2((float)(sProj421[j].x - sProj421[i].x), (float)(sProj421[j].y - sProj421[i].y));
				float ed = (float)Dot2(e, delta), eb = (float)Dot2(e, bv);
				double L = LenSq2(e);
				float l2 = (float)L;
				float qc = (float)((double)eb * eb + L * c1);
				double ebd = (double)eb * ed;
				float qb = (float)(L * b1 - (ebd + ebd));
				float qa = (float)((double)ed * ed + L * a1);
				if (LowestRoot421(qa, qb, qc, ub, out t))
				{
					float f = (float)((float)(ed * t) - eb);
					if (f >= 0f && l2 >= f)
					{
						hit = true; ub = t;
						float k = (float)(f / l2);
						outP = new P2((float)(sProj421[i].x + (float)(e.x * k)), (float)(sProj421[i].y + (float)(e.y * k)));
					}
				}
			}
			return hit;
		}

		// FindLowestRootInInterval 0x13D4E90
		static bool LowestRoot421(float a, float b, float c, float ub, out float x)
		{
			x = 0f;
			float det = (float)((float)(b * b) - (float)(((float)(a * c)) * 4f));
			if (0f > det) return false;
			float sg = 0f > b ? -1f : 1f;
			float q = (float)(((double)Sqrtf(det) * sg + b) * -0.5);
			float x1 = (float)(q / a), x2 = (float)(c / q);
			if (x1 > x2) { float s = x1; x1 = x2; x2 = s; }
			if (x1 >= 0f && ub >= x1) { x = x1; return true; }
			if (!(x2 >= 0f) || !(ub >= x2)) return false;
			x = x2; return true;
		}

		// ---- v4: capsule against triangles and sphere against capsule as the 32-bit editor runs them (see the file header) -------
		public static bool CapsuleMesh(Px28Tri[] tris, int start, int count, Px28F center, float radius, float height, Px28F dir, float length,
			out Px28F hit, out Px28F normal, out float t, out int index, int cachedIndex)
		{
			if (Editor421) return CapsuleTriangles421(tris, start, count, center, radius, height, dir, length, out hit, out normal, out t, out index, cachedIndex);
			return CapsuleTriangles(tris, start, count, center, radius, height, dir, length, out hit, out normal, out t, out index, cachedIndex);
		}

		public static bool CapsuleSphere(Px28F sc, float sr, Px28F l0, Px28F l1, float lr, Px28F dir, float length, out float d, out Px28F ip, out Px28F nrm)
		{
			if (Editor421) return SphereCapsule421(sc, sr, l0, l1, lr, dir, length, out d, out ip, out nrm);
			return SphereCapsule(sc, sr, l0, l1, lr, dir, length, out d, out ip, out nrm);
		}

		static float AbsBits(float f) { return BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits(f) & 0x7FFFFFFF); }

		// NxSweepSphereCapsule 0x13D8770 -> SweepSphereCapsule 0x13D5CC0 (segment branch): RayCapsuleIntersect 0x13CD120 on the capsule
		// inflated by the sphere radius (sr + lr, SSE), the nearer root (comiss s1, s0; jbe), t rejected by comiss t, 0; jb (NaN too)
		// and comiss length, t; jbe; then Segment::SquareDistance 0x1496280 (its t only), ComputePoint 0x13CC830, Point::Normalize
		// 0xFF7350, ip -= nrm * lr. p0 == p1 (ClothBounds::operator== 0x13CC380, bitwise) takes SweptSphereIntersect 0x13D5C00 in the
		// editor: not ported (a controller's segment keeps half the cylinder height >= 5e-5), counted, the segment code runs instead.
		public static bool SphereCapsule421(Px28F sc, float sr, Px28F l0, Px28F l1, float lr, Px28F dir, float length, out float d, out Px28F ip, out Px28F nrm)
		{
			d = 0f; ip = new Px28F(0f, 0f, 0f); nrm = ip;
			float s0, s1;
			int n = RayCapsule421(sc, dir, l0, l1, (float)(sr + lr), out s0, out s1);
			if (n == 0) return false;
			float t = s0;
			if (n != 1) { t = s1; if (s1 > s0) t = s0; }
			if (!(t >= 0f) || !(length > t)) return false;
			d = t;
			Px28F q0 = Sub(l0, Mul(dir, t)), q1 = Sub(l1, Mul(dir, t));
			// Segment::SquareDistance(point, &t): t = (dx*px + dz*pz) + dy*py; comiss 0, t; jb (NaN: the t > 0 side); comiss t, len2; jb
			Px28F diff = Sub(sc, q0), sd = Sub(q1, q0);
			float ft = (float)(((float)((float)(sd.x * diff.x) + (float)(sd.z * diff.z))) + (float)(sd.y * diff.y));
			if (0f >= ft) ft = 0f;
			else
			{
				float sq = (float)(((float)((float)(sd.z * sd.z) + (float)(sd.x * sd.x))) + (float)(sd.y * sd.y));
				if (ft >= sq) ft = 1f; else ft = (float)(ft / sq);
			}
			ip = Add(q0, Mul(sd, ft));
			nrm = Normalize(Sub(ip, sc));
			ip = Sub(ip, Mul(nrm, lr));
			return true;
		}

		// NxSweepCapsuleTriangles 0x13D8AC0 -> SweepCapsuleTriangles 0x13D82F0 (up = y). A move with a horizontal part
		// (Point::IsNonZero 0x13CC2F0 on dir without its up component: the bits ORed, sign masked) extrudes the triangles the
		// capsule's swept box touches by half the cylinder (CreateCapsuleTBV 0x13D4A90, ExtrudeMesh 0x13D37B0 with triBoxOverlap
		// 0x13D2FB0) and sweeps the centre sphere (SweepSphereTriangles 0x13D69D0); a vertical move sweeps the end sphere (the
		// bottom one when dir.y has its sign bit set, -0 too) with SweepSphereTriangles2 0x13D6C10.
		public static bool CapsuleTriangles421(Px28Tri[] tris, int start, int count, Px28F center, float radius, float height, Px28F dir, float length,
			out Px28F hit, out Px28F normal, out float t, out int index, int cachedIndex)
		{
			hit = new Px28F(0f, 0f, 0f); normal = hit; t = length; index = cachedIndex;
			if (((BitConverter.SingleToInt32Bits(dir.x) | BitConverter.SingleToInt32Bits(dir.z)) & 0x7FFFFFFF) != 0)
			{
				Px28F ext = new Px28F(0f, (float)(height * 0.5f), 0f);
				if (sMeshExt.Length < count * 7) { sMeshExt = new Px28Tri[count * 7 * 2]; sMeshIds = new int[count * 7 * 2]; }
				Obb421 tbv = CapsuleTbv421(center, height, radius, dir, length);
				int n = ExtrudeMeshTbv421(tris, start, count, ext, sMeshExt, sMeshIds, dir, ref tbv);
				int idx;
				if (!SweepSphereTriangles421(sMeshExt, n, center, radius, dir, length, out hit, out normal, out t, out idx)) return false;
				index = sMeshIds[idx];
				return true;
			}
			Px28F c = center;
			if (BitConverter.SingleToInt32Bits(dir.y) < 0) c.y = (float)(c.y - (float)(height * 0.5f)); else c.y = (float)((float)(height * 0.5f) + c.y);
			return SweepSphereTriangles2_421(tris, start, count, c, radius, dir, length, out hit, out normal, out t, ref index);
		}

		struct Obb421 { public Px28F c, e, r0, r1, r2; }   // IceMaths::OBB: centre, extents, rotation rows

		// CreateCapsuleTBV 0x13D4A90: computeBoxAroundCapsule 0x13D49D0 (centre, extents (h/2 + r, r, r), rows up, (1,0,0), up ^ (1,0,0);
		// the identity when the height is an ordered 0), then CreateOBB 0x1021500 (the box swept along dir by length)
		static Obb421 CapsuleTbv421(Px28F center, float height, float radius, Px28F d, float L)
		{
			Px28F be = new Px28F((float)((float)(height * 0.5f) + radius), radius, radius);
			Px28F b0, b1, b2;
			if (height == 0f) { b0 = new Px28F(1f, 0f, 0f); b1 = new Px28F(0f, 1f, 0f); b2 = new Px28F(0f, 0f, 1f); }
			else { b0 = new Px28F(0f, 1f, 0f); b1 = new Px28F(1f, 0f, 0f); b2 = new Px28F(0f, 0f, -1f); }
			// the box axis least aligned with dir (comiss / jbe, cmova: NaN keeps the earlier choice)
			float o0 = AbsBits((float)(((float)((float)(b0.y * d.y) + (float)(b0.z * d.z))) + (float)(d.x * b0.x)));
			float o1 = AbsBits((float)(((float)((float)(b1.y * d.y) + (float)(b1.z * d.z))) + (float)(d.x * b1.x)));
			float o2 = AbsBits((float)(((float)((float)(b2.y * d.y) + (float)(b2.z * d.z))) + (float)(d.x * b2.x)));
			int a = 1, s = 2; float m = o0;
			if (o1 > o0) { m = o1; a = 0; }
			if (o2 > m) { a = 0; s = 1; }
			if ((a == 0 ? o0 : a == 1 ? o1 : o2) > (s == 0 ? o0 : s == 1 ? o1 : o2)) a = s;
			Px28F row = a == 0 ? b0 : a == 1 ? b1 : b2;
			float dp = (float)(((float)((float)(d.y * row.y) + (float)(d.z * row.z))) + (float)(d.x * row.x));
			float rz = (float)(row.z - (float)(d.z * dp)), ry = (float)(row.y - (float)(d.y * dp)), rx = (float)(row.x - (float)(d.x * dp));
			float mm = (float)(((float)((float)(rz * rz) + (float)(ry * ry))) + (float)(rx * rx));
			if (mm != 0f) { float k = (float)(1f / (float)Math.Sqrt(mm)); rx = (float)(k * rx); ry = (float)(ry * k); rz = (float)(rz * k); }
			Px28F c = new Px28F((float)((float)(d.y * rz) - (float)(d.z * ry)), (float)((float)(d.z * rx) - (float)(d.x * rz)), (float)((float)(d.x * ry) - (float)(d.y * rx)));
			Obb421 o;
			o.r0 = d; o.r1 = new Px28F(rx, ry, rz); o.r2 = c;
			float y1 = (float)(((float)(((float)((float)(d.z * rz) + (float)(d.y * ry))) + (float)(d.x * rx))) * L);
			float y2 = (float)(((float)(((float)((float)(d.z * c.z) + (float)(d.y * c.y))) + (float)(d.x * c.x))) * L);
			float ex = (float)(((float)(((float)((float)(AbsBits((float)(((float)((float)(b2.y * d.y) + (float)(b2.z * d.z))) + (float)(b2.x * d.x))) * be.z) + (float)(AbsBits((float)(((float)((float)(b1.y * d.y) + (float)(b1.z * d.z))) + (float)(b1.x * d.x))) * be.y)))
				+ (float)(AbsBits((float)(((float)((float)(b0.y * d.y) + (float)(b0.z * d.z))) + (float)(b0.x * d.x))) * be.x))) + (float)(L * 0.5f));
			float ey = (float)(((float)(((float)((float)(AbsBits((float)(((float)((float)(b2.y * ry) + (float)(b2.z * rz))) + (float)(b2.x * rx))) * be.z) + (float)(AbsBits((float)(((float)((float)(b1.y * ry) + (float)(b1.z * rz))) + (float)(b1.x * rx))) * be.y)))
				+ (float)(AbsBits((float)(((float)((float)(b0.y * ry) + (float)(b0.z * rz))) + (float)(b0.x * rx))) * be.x))) + (float)(y1 * 0.5f));
			float ez = (float)(((float)(((float)((float)(AbsBits((float)(((float)((float)(b2.y * c.y) + (float)(b2.z * c.z))) + (float)(b2.x * c.x))) * be.z) + (float)(AbsBits((float)(((float)((float)(b1.y * c.y) + (float)(b1.z * c.z))) + (float)(b1.x * c.x))) * be.y)))
				+ (float)(AbsBits((float)(((float)((float)(b0.y * c.y) + (float)(b0.z * c.z))) + (float)(b0.x * c.x))) * be.x))) + (float)(y2 * 0.5f));
			o.e = new Px28F(ex, ey, ez);
			o.c = new Px28F((float)(center.x + (float)(((float)(d.x * L)) * 0.5f)), (float)(center.y + (float)(((float)(d.y * L)) * 0.5f)), (float)(center.z + (float)(((float)(L * d.z)) * 0.5f)));
			return o;
		}

		// ExtrudeMesh 0x13D37B0 (the mesh flavour): back faces culled (Dot; fcomip; ja: NaN extruded), each triangle moved into the
		// TBV's frame (InvertPRMatrix 0x100AD80, Point * Matrix4x4 0x100AB80) and kept when triBoxOverlap says so; the 7 triangles
		// as ExtrudeMesh421, each with its source triangle's index
		static int ExtrudeMeshTbv421(Px28Tri[] src, int start, int count, Px28F ext, Px28Tri[] dst, int[] ids, Px28F dir, ref Obb421 tbv)
		{
			Px28F R0 = tbv.r0, R1 = tbv.r1, R2 = tbv.r2, T = tbv.c;
			float t0 = -((float)(((float)((float)(T.x * R0.x) + (float)(R0.y * T.y))) + (float)(T.z * R0.z)));
			float t1 = -((float)(((float)((float)(T.z * R1.z) + (float)(R1.x * T.x))) + (float)(T.y * R1.y)));
			float t2 = -((float)(((float)((float)(T.z * R2.z) + (float)(R2.x * T.x))) + (float)(T.y * R2.y)));
			int n = 0;
			for (int i = 0; i < count; i++)
			{
				Px28Tri s = src[start + i];
				Px28F dn = DenNormal(s.a, s.b, s.c);
				if (Dot87(dn, dir) > 0.0) continue;
				Px28F va = ToTbv(s.a, R0, R1, R2, t0, t1, t2), vb = ToTbv(s.b, R0, R1, R2, t0, t1, t2), vc = ToTbv(s.c, R0, R1, R2, t0, t1, t2);
				if (!TriBoxOverlap421(va, vb, vc, tbv.e)) continue;
				Px28F p0 = s.a, p1 = s.b, p2 = s.c;
				Px28F p0b = Add(p0, ext), p1b = Add(p1, ext), p2b = Add(p2, ext);
				p0 = Sub(p0, ext); p1 = Sub(p1, ext); p2 = Sub(p2, ext);
				Px28Tri cap;
				if (SameDir421(dn, ext)) { cap.a = p0b; cap.b = p1b; cap.c = p2b; }
				else { cap.a = p0; cap.b = p1; cap.c = p2; }
				int first = n;
				dst[n++] = cap;
				AddTri421(dst, ref n, p1, p1b, p2b, dir); AddTri421(dst, ref n, p1, p2b, p2, dir);
				AddTri421(dst, ref n, p0, p2, p2b, dir); AddTri421(dst, ref n, p0, p2b, p0b, dir);
				AddTri421(dst, ref n, p0b, p1b, p1, dir); AddTri421(dst, ref n, p0b, p1, p0, dir);
				for (int k = first; k < n; k++) ids[k] = i;
			}
			return n;
		}

		// p * InvM: x' = ((m10 y + m20 z) + m00 x) + m30 ... with InvM's rotation the TBV's transposed and m3k = -(T . row k)
		static Px28F ToTbv(Px28F p, Px28F R0, Px28F R1, Px28F R2, float t0, float t1, float t2)
		{
			return new Px28F((float)(((float)(((float)((float)(R0.y * p.y) + (float)(R0.z * p.z))) + (float)(R0.x * p.x))) + t0), (float)(((float)(((float)((float)(R1.x * p.x) + (float)(R1.y * p.y))) + (float)(R1.z * p.z))) + t1),
				(float)(((float)(((float)((float)(R2.x * p.x) + (float)(R2.y * p.y))) + (float)(R2.z * p.z))) + t2));
		}

		// triBoxOverlap 0x13D2FB0 (Akenine-Moller, box centre 0): nine edge-axis tests, the three box axes, planeBoxOverlap 0x13D2EB0;
		// every reject is comiss; ja (an unordered compare never rejects) except planeBoxOverlap's last (comiss; jb: NaN rejects)
		static bool TriBoxOverlap421(Px28F a, Px28F b, Px28F c, Px28F h)
		{
			Px28F v0 = new Px28F((float)(a.x - 0f), (float)(a.y - 0f), (float)(a.z - 0f)), v1 = new Px28F((float)(b.x - 0f), (float)(b.y - 0f), (float)(b.z - 0f)), v2 = new Px28F((float)(c.x - 0f), (float)(c.y - 0f), (float)(c.z - 0f));
			Px28F e0 = Sub(v1, v0), e1 = Sub(v2, v1), e2 = Sub(v0, v2);
			float fx = Math.Abs(e0.x), fy = Math.Abs(e0.y), fz = Math.Abs(e0.z);
			if (AxisOut((float)((float)(e0.z * v0.y) - (float)(e0.y * v0.z)), (float)((float)(e0.z * v2.y) - (float)(e0.y * v2.z)), (float)((float)(h.z * fy) + (float)(h.y * fz)))) return false;
			if (AxisOut((float)((float)(e0.x * v0.z) - (float)(e0.z * v0.x)), (float)((float)(e0.x * v2.z) - (float)(e0.z * v2.x)), (float)((float)(h.x * fz) + (float)(h.z * fx)))) return false;
			if (AxisOut((float)((float)(e0.y * v2.x) - (float)(e0.x * v2.y)), (float)((float)(e0.y * v1.x) - (float)(e0.x * v1.y)), (float)((float)(h.x * fy) + (float)(h.y * fx)))) return false;
			fx = Math.Abs(e1.x); fy = Math.Abs(e1.y); fz = Math.Abs(e1.z);
			if (AxisOut((float)((float)(e1.z * v0.y) - (float)(e1.y * v0.z)), (float)((float)(e1.z * v2.y) - (float)(e1.y * v2.z)), (float)((float)(h.z * fy) + (float)(h.y * fz)))) return false;
			if (AxisOut((float)((float)(e1.x * v0.z) - (float)(e1.z * v0.x)), (float)((float)(e1.x * v2.z) - (float)(e1.z * v2.x)), (float)((float)(h.x * fz) + (float)(h.z * fx)))) return false;
			if (AxisOut((float)((float)(e1.y * v0.x) - (float)(e1.x * v0.y)), (float)((float)(e1.y * v1.x) - (float)(e1.x * v1.y)), (float)((float)(h.x * fy) + (float)(h.y * fx)))) return false;
			fx = Math.Abs(e2.x); fy = Math.Abs(e2.y); fz = Math.Abs(e2.z);
			if (AxisOut((float)((float)(e2.z * v0.y) - (float)(e2.y * v0.z)), (float)((float)(e2.z * v1.y) - (float)(e2.y * v1.z)), (float)((float)(h.z * fy) + (float)(h.y * fz)))) return false;
			if (AxisOut((float)((float)(e2.x * v0.z) - (float)(e2.z * v0.x)), (float)((float)(e2.x * v1.z) - (float)(e2.z * v1.x)), (float)((float)(h.x * fz) + (float)(h.z * fx)))) return false;
			if (AxisOut((float)((float)(e2.y * v2.x) - (float)(e2.x * v2.y)), (float)((float)(e2.y * v1.x) - (float)(e2.x * v1.y)), (float)((float)(h.x * fy) + (float)(h.y * fx)))) return false;
			if (RangeOut(v0.x, v1.x, v2.x, h.x) || RangeOut(v0.y, v1.y, v2.y, h.y) || RangeOut(v0.z, v1.z, v2.z, h.z)) return false;
			Px28F nrm = new Px28F((float)((float)(e1.z * e0.y) - (float)(e1.y * e0.z)), (float)((float)(e1.x * e0.z) - (float)(e1.z * e0.x)), (float)((float)(e1.y * e0.x) - (float)(e1.x * e0.y)));
			// planeBoxOverlap(normal, v0, h)
			float mnx, mny, mnz, mxx, mxy, mxz;
			PlaneRange(nrm.x, h.x, v0.x, out mnx, out mxx); PlaneRange(nrm.y, h.y, v0.y, out mny, out mxy); PlaneRange(nrm.z, h.z, v0.z, out mnz, out mxz);
			if ((float)(((float)((float)(nrm.x * mnx) + (float)(nrm.y * mny))) + (float)(nrm.z * mnz)) > 0f) return false;
			if (!((float)(((float)((float)(nrm.x * mxx) + (float)(nrm.y * mxy))) + (float)(nrm.z * mxz)) >= 0f)) return false;
			return true;
		}

		// one edge-axis test: p / q the two projections in the binary's operand order ("comiss q, p; jbe": min = p, max = q only when
		// q > p), rejected when min > rad or -rad > max
		static bool AxisOut(float p, float q, float rad)
		{
			float mn, mx;
			if (q > p) { mn = p; mx = q; } else { mn = q; mx = p; }
			return mn > rad || -rad > mx;
		}

		static bool RangeOut(float a, float b, float c, float h)
		{
			float mn = a, mx = a;
			if (a > b) mn = b;
			if (b > a) mx = b;
			if (mn > c) mn = c;
			if (c > mx) mx = c;
			return mn > h || -h > mx;
		}

		static void PlaneRange(float n, float h, float v, out float vmin, out float vmax)
		{
			if (n > 0f) { vmin = (float)(-h - v); vmax = (float)(h - v); }
			else { vmin = (float)(h - v); vmax = (float)(-h - v); }
		}

		// SweepSphereTriangles2 0x13D6C10: the cached triangle first (then 1..n-1, the cached slot taking 0), CullTriangle with the
		// running t, LSSTriangleOverlap's result not checked (an unset contact keeps the caller's point: 0 here, counted)
		static bool SweepSphereTriangles2_421(Px28Tri[] tris, int start, int nb, Px28F center, float radius, Px28F dir, float length, out Px28F hit, out Px28F normal, out float t, ref int index)
		{
			hit = new Px28F(0f, 0f, 0f); normal = hit; t = length;
			if (nb == 0) return false;
			int cached = index;
			index = -1;
			Px28F vp = Mul(dir, length);
			float dpc0 = (float)Dot87(center, dir);
			for (int k = 0; k < nb; k++)
			{
				int i = k != 0 ? (k == cached ? 0 : k) : cached;
				Px28Tri tri = tris[start + i];
				if (!CoarseCulling421(center, dir, t, radius, tri) || !CullTriangle421(tri, dir, center, radius, t, dpc0)) continue;
				Px28F tn = DenNormal(tri.a, tri.b, tri.c);
				double magd = Mag87(tn);
				float mag = (float)magd, area = (float)(magd * 0.5);
				if (area == 0f || Dot87(tn, dir) > 0.0) continue;   // fcomip; ja 0x13D6D2F
				tn = DivS(tn, mag);
				float cd;
				if (SweepTriSphere2_421(tri, tn, center, radius, dir, out cd))
				{
					double c2 = Dot87(tn, dir) * (double)kBias + cd;
					if (t > c2) { t = (float)c2; index = i; }   // fld [t]; fcomip st, st(1); jbe 0x13D6D85
				}
			}
			if (index == -1) return false;
			LssTriangleOverlap421(tris[start + index], center, vp, radius, out hit);
			normal = Normalize(Sub(Add(center, Mul(dir, t)), hit));
			Px28F rn = TriNormal421(tris[start + index]);
			t = (float)(t - Dot87(rn, dir) * (double)kBias);
			return true;
		}

		static bool CapsuleBoxWin64(Px28F l0, Px28F l1, float radius, ref Px28Geom box, Px28F dir, float length, out float minDist, out Px28F normal)
		{
			normal = new Px28F(0f, 0f, 0f);
			Px28F D = Mul(Sub(l1, l0), 0.5f);
			Px28F e = box.e, mn = new Px28F(-e.x, -e.y, -e.z);
			// AABB::ComputePoints (ICE order), then p *= world (row-vector form of world = R * local + c)
			sPts[0] = new Px28F(mn.x, mn.y, mn.z); sPts[1] = new Px28F(e.x, mn.y, mn.z); sPts[2] = new Px28F(e.x, e.y, mn.z); sPts[3] = new Px28F(mn.x, e.y, mn.z);
			sPts[4] = new Px28F(mn.x, mn.y, e.z); sPts[5] = new Px28F(e.x, mn.y, e.z); sPts[6] = new Px28F(e.x, e.y, e.z); sPts[7] = new Px28F(mn.x, e.y, e.z);
			for (int i = 0; i < 8; i++)
			{
				Px28F p = sPts[i];
				sPts[i] = new Px28F((float)(((float)(((float)((float)(p.x * box.r00) + (float)(p.y * box.r01))) + (float)(p.z * box.r02))) + box.c.x), (float)(((float)(((float)((float)(p.x * box.r10) + (float)(p.y * box.r11))) + (float)(p.z * box.r12))) + box.c.y), (float)(((float)(((float)((float)(p.x * box.r20) + (float)(p.y * box.r21))) + (float)(p.z * box.r22))) + box.c.z));
			}
			for (int i = 0; i < 12; i++) { sBoxTris[i].a = sPts[BoxIdx[i * 3]]; sBoxTris[i].b = sPts[BoxIdx[i * 3 + 1]]; sBoxTris[i].c = sPts[BoxIdx[i * 3 + 2]]; }
			int nt = ExtrudeMesh(sBoxTris, 12, D, sExtruded, dir);
			Px28F centre = Mul(Add(l0, l1), 0.5f);
			float t; Px28F hit, nrm; int idx;
			if (SweepSphereTriangles(sExtruded, nt, centre, radius, dir, length, out hit, out nrm, out t, out idx)) { normal = nrm; minDist = t; return true; }
			minDist = length;
			return false;
		}

		static void AddTri(Px28Tri[] tris, ref int n, Px28F a, Px28F b, Px28F c, Px28F dir)
		{
			Px28Tri t; t.a = a; t.b = b; t.c = c;
			if (Dot(DenNormal(a, b, c), dir) > 0f) { t.b = c; t.c = b; }   // Triangle::Flip
			tris[n++] = t;
		}

		static int ExtrudeMesh(Px28Tri[] src, int count, Px28F ext, Px28Tri[] dst, Px28F dir)
		{
			int n = 0;
			for (int i = 0; i < count; i++)
			{
				Px28Tri s = src[i];
				Px28F dn = DenNormal(s.a, s.b, s.c);
				if (!(Dot(dn, dir) <= 0f)) continue;
				Px28F p0 = s.a, p1 = s.b, p2 = s.c;
				Px28F p0b = Add(p0, ext), p1b = Add(p1, ext), p2b = Add(p2, ext);
				p0 = Sub(p0, ext); p1 = Sub(p1, ext); p2 = Sub(p2, ext);
				Px28Tri cap;
				if ((float)(((float)((float)(ext.y * dn.y) + (float)(ext.x * dn.x))) + (float)(ext.z * dn.z)) >= 0f) { cap.a = p0b; cap.b = p1b; cap.c = p2b; }
				else { cap.a = p0; cap.b = p1; cap.c = p2; }
				dst[n++] = cap;
				AddTri(dst, ref n, p1, p1b, p2b, dir); AddTri(dst, ref n, p1, p2b, p2, dir);
				AddTri(dst, ref n, p0, p2, p2b, dir); AddTri(dst, ref n, p0, p2b, p0b, dir);
				AddTri(dst, ref n, p0b, p1b, p1, dir); AddTri(dst, ref n, p0b, p1, p0, dir);
			}
			return n;
		}

		// ---- sphere against capsule (NxSweepSphereCapsule -> SweepSphereCapsule), segment branch ---------------------------------
		// (p0 == p1, the sphere-sphere branch, needs a zero-height capsule; controllers keep at least 1e-4: never reached)
		public static bool SphereCapsule(Px28F sc, float sr, Px28F l0, Px28F l1, float lr, Px28F dir, float length, out float d, out Px28F ip, out Px28F nrm)
		{
			d = 0f; ip = new Px28F(0f, 0f, 0f); nrm = ip;
			float s0, s1;
			int n = RayCapsule(sc, dir, l0, l1, (float)(sr + lr), out s0, out s1);
			if (n == 0) return false;
			float t = s0;
			if (n != 1 && s0 >= s1) t = s1;
			if (!(t >= 0f && t < length)) return false;
			d = t;
			Px28F q0 = Sub(l0, Mul(dir, t)), q1 = Sub(l1, Mul(dir, t));
			// Segment::SquareDistance(point, &t) then ComputePoint
			Px28F diff = Sub(sc, q0), sd = Sub(q1, q0);
			float ft = Dot(diff, sd);
			if (ft <= 0f) ft = 0f;
			else
			{
				float sq = SqMag(sd);
				if (ft >= sq) ft = 1f; else ft = (float)(ft / sq);
			}
			ip = Add(q0, Mul(sd, ft));
			nrm = Normalize(Sub(ip, sc));
			ip = Sub(ip, Mul(nrm, lr));
			return true;
		}

		// ---- capsule against triangles (NxSweepCapsuleTriangles -> SweepCapsuleTriangles), up = y -------------------------------
		static Px28Tri[] sMeshExt = new Px28Tri[7 * 64];
		static int[] sMeshIds = new int[7 * 64];

		public static bool CapsuleTriangles(Px28Tri[] tris, int start, int count, Px28F center, float radius, float height, Px28F dir, float length,
			out Px28F hit, out Px28F normal, out float t, out int index, int cachedIndex)
		{
			hit = new Px28F(0f, 0f, 0f); normal = hit; t = length; index = cachedIndex;
			if (dir.x != 0f || dir.z != 0f)
			{
				Px28F ext = new Px28F(0f, (float)(height * 0.5f), 0f);
				if (sMeshExt.Length < count * 7) { sMeshExt = new Px28Tri[count * 7 * 2]; sMeshIds = new int[count * 7 * 2]; }
				// the swept capsule's bounds (superset of 2.8's swept OBB test)
				float hx = radius, hy = (float)(radius + (float)(height * 0.5f)), hz = radius;
				float ex = (float)(center.x + (float)(dir.x * length)), ey = (float)(center.y + (float)(dir.y * length)), ez = (float)(center.z + (float)(dir.z * length));
				float mnx = (float)(Math.Min(center.x, ex) - hx), mny = (float)(Math.Min(center.y, ey) - hy), mnz = (float)(Math.Min(center.z, ez) - hz);
				float mxx = (float)(Math.Max(center.x, ex) + hx), mxy = (float)(Math.Max(center.y, ey) + hy), mxz = (float)(Math.Max(center.z, ez) + hz);
				const float pad = 0.001f;
				int n = 0;
				for (int i = 0; i < count; i++)
				{
					Px28Tri s = tris[start + i];
					if (Math.Max(s.a.x, Math.Max(s.b.x, s.c.x)) < (float)(mnx - pad) || Math.Min(s.a.x, Math.Min(s.b.x, s.c.x)) > (float)(mxx + pad)
						|| Math.Max(s.a.y, Math.Max(s.b.y, s.c.y)) < (float)(mny - pad) || Math.Min(s.a.y, Math.Min(s.b.y, s.c.y)) > (float)(mxy + pad)
						|| Math.Max(s.a.z, Math.Max(s.b.z, s.c.z)) < (float)(mnz - pad) || Math.Min(s.a.z, Math.Min(s.b.z, s.c.z)) > (float)(mxz + pad)) continue;
					int before = n;
					n = ExtrudeOne(s, ext, sMeshExt, n, dir);
					for (int k = before; k < n; k++) sMeshIds[k] = i;
				}
				int idx;
				if (!SweepSphereTriangles(sMeshExt, n, center, radius, dir, length, out hit, out normal, out t, out idx)) return false;
				index = sMeshIds[idx];
				return true;
			}
			Px28F c = center;
			if (dir.y >= 0f) c.y = (float)((float)(height * 0.5f) + c.y); else c.y = (float)(c.y - (float)(height * 0.5f));
			return SweepSphereTriangles2(tris, start, count, c, radius, dir, length, out hit, out normal, out t, ref index);
		}

		// one triangle of ExtrudeMesh (cap + 3 quads); the caller has already culled it by bounds
		static int ExtrudeOne(Px28Tri s, Px28F ext, Px28Tri[] dst, int n, Px28F dir)
		{
			Px28F dn = DenNormal(s.a, s.b, s.c);
			if (!(Dot(dn, dir) <= 0f)) return n;
			Px28F p0 = s.a, p1 = s.b, p2 = s.c;
			Px28F p0b = Add(p0, ext), p1b = Add(p1, ext), p2b = Add(p2, ext);
			p0 = Sub(p0, ext); p1 = Sub(p1, ext); p2 = Sub(p2, ext);
			Px28Tri cap;
			if ((float)(((float)((float)(ext.y * dn.y) + (float)(ext.x * dn.x))) + (float)(ext.z * dn.z)) >= 0f) { cap.a = p0b; cap.b = p1b; cap.c = p2b; }
			else { cap.a = p0; cap.b = p1; cap.c = p2; }
			dst[n++] = cap;
			AddTri(dst, ref n, p1, p1b, p2b, dir); AddTri(dst, ref n, p1, p2b, p2, dir);
			AddTri(dst, ref n, p0, p2, p2b, dir); AddTri(dst, ref n, p0, p2b, p0b, dir);
			AddTri(dst, ref n, p0b, p1b, p1, dir); AddTri(dst, ref n, p0b, p1, p0, dir);
			return n;
		}

		// SweepSphereTriangles2: the cached triangle first (then 1..n-1, the cached slot taking 0), culling with the running t
		static bool SweepSphereTriangles2(Px28Tri[] tris, int start, int nb, Px28F center, float radius, Px28F dir, float length, out Px28F hit, out Px28F normal, out float t, ref int index)
		{
			hit = new Px28F(0f, 0f, 0f); normal = hit; t = length;
			if (nb == 0) return false;
			int cached = index;
			index = -1;
			Px28F vp = Mul(dir, length);
			float dpc0 = Dot(center, dir);
			for (int k = 0; k < nb; k++)
			{
				int i = k != 0 ? (k == cached ? 0 : k) : cached;
				Px28Tri tri = tris[start + i];
				if (!CoarseCulling(center, dir, t, radius, tri) || !CullTriangle(tri, dir, center, radius, t, dpc0)) continue;
				Px28F tn = DenNormal(tri.a, tri.b, tri.c);
				float mag = Mag(tn);
				if ((float)(mag * 0.5f) == 0f || Dot(tn, dir) > 0f) continue;
				tn = DivS(tn, mag);
				float cd;
				if (SweepTriSphere2(tri, tn, center, radius, dir, out cd))
				{
					cd = (float)(cd + (float)(Dot(tn, dir) * 0.0099999998f));
					if (cd < t) { t = cd; index = i; }
				}
			}
			if (index == -1) return false;
			LssTriangleOverlap(tris[start + index], center, vp, radius, out hit);
			// result not checked here (unlike SweepSphereTriangles): 2.8 builds the normal from an unset stack value
			normal = Normalize(Sub(Add(center, Mul(dir, t)), hit));
			Px28Tri w = tris[start + index];
			Px28F rn = Normalize(Cross(Sub(w.a, w.b), Sub(w.a, w.c)));
			t = (float)(t - (float)(Dot(rn, dir) * 0.0099999998f));
			return true;
		}

		// ---- SweepSphereTriangles ----------------------------------------------------------------------------------------------
		static bool SweepSphereTriangles(Px28Tri[] tris, int nb, Px28F center, float radius, Px28F dir, float length, out Px28F hit, out Px28F normal, out float t, out int index)
		{
			hit = new Px28F(0f, 0f, 0f); normal = hit; t = length; index = -1;
			if (nb == 0) return false;
			Px28F vp = Mul(dir, length);
			float dpc0 = Dot(center, dir);
			for (int i = 0; i < nb; i++)
			{
				Px28Tri tri = tris[i];
				if (!CoarseCulling(center, dir, t, radius, tri) || !CullTriangle(tri, dir, center, radius, length, dpc0)) continue;
				Px28F tn = DenNormal(tri.a, tri.b, tri.c);
				float mag = Mag(tn);
				if ((float)(mag * 0.5f) == 0f || Dot(tn, dir) > 0f) continue;
				tn = DivS(tn, mag);
				float cd;
				if (SweepTriSphere2(tri, tn, center, radius, dir, out cd))
				{
					cd = (float)(cd + (float)(Dot(tn, dir) * 0.0099999998f));
					if (cd < t) { t = cd; index = i; }
				}
			}
			if (index == -1) return false;
			if (!LssTriangleOverlap(tris[index], center, vp, radius, out hit)) return false;
			normal = Normalize(Sub(Add(center, Mul(dir, t)), hit));
			Px28Tri w = tris[index];
			Px28F rn = Normalize(Cross(Sub(w.a, w.b), Sub(w.a, w.c)));
			t = (float)(t - (float)(Dot(rn, dir) * 0.0099999998f));
			return true;
		}

		static float SquareDistance(Px28F p0, Px28F dir, float t, Px28F point)
		{
			Px28F diff = Sub(point, p0);
			float ft = Dot(diff, dir);
			if (ft > 0f) diff = Sub(diff, ft < t ? Mul(dir, ft) : Mul(dir, t));
			return SqMag(diff);
		}

		static bool CoarseCulling(Px28F center, Px28F dir, float t, float radius, Px28Tri tri)
		{
			Px28F tc = Mul(Add(Add(tri.a, tri.b), tri.c), 0.33333334f);
			float d = (float)(((float)((float)Math.Sqrt(SquareDistance(center, dir, t, tc)) - radius)) - 0.000099999997f);
			if (d < 0f) return true;
			float d2 = (float)(d * d);
			if (d2 > SqMag(Sub(tc, tri.a)) && d2 > SqMag(Sub(tc, tri.b)) && d2 > SqMag(Sub(tc, tri.c))) return false;
			return true;
		}

		static bool CullTriangle(Px28Tri tri, Px28F dir, Px28F center, float radius, float t, float dpc0)
		{
			float a = Dot(tri.a, dir), b = Dot(tri.b, dir), c = Dot(tri.c, dir);
			float m = a; if (b < m) m = b; if (c < m) m = c;
			return m <= (float)(((float)(t + dpc0)) + radius) && (a >= dpc0 || b >= dpc0 || c >= dpc0);
		}

		static Px28F V(Px28Tri t, int i) { return i == 0 ? t.a : i == 1 ? t.b : t.c; }

		static bool SweepTriSphere2(Px28Tri tri, Px28F normal, Px28F center, float radius, Px28F dir, out float minDist)
		{
			minDist = 0f;
			Px28F ip = Mul(normal, radius);
			if (Dot(dir, ip) >= 0f) ip = new Px28F(-ip.x, -ip.y, -ip.z);
			float t, u, v;
			int r = RayTriSpecial(Sub(center, ip), dir, tri.a, tri.b, tri.c, out t, out u, out v);
			if (r == 0) return false;
			if (r == 2) { if (t < 0f) return false; minDist = t; return true; }
			int va, vb, second;
			Px28F pt;
			if (u >= 0f)
			{
				if (v >= 0f) { va = 1; vb = 2; goto Capsule; }
				if ((float)(u + v) <= 1f) { va = 0; vb = 1; goto Capsule; }
				va = 1;
				pt = Add(Add(Mul(tri.b, u), Mul(tri.c, v)), Mul(tri.a, (float)(((float)(1f - u)) - v)));
				if (EdgeOrVertexTest(pt, tri, 1, 0, 2, out second)) goto Vertex;
				vb = second; goto Capsule;
			}
			if (v >= 0f)
			{
				vb = 2;
				if ((float)(u + v) <= 1f) { va = 0; goto Capsule; }
				va = 2;
				pt = Add(Add(Mul(tri.b, u), Mul(tri.c, v)), Mul(tri.a, (float)(((float)(1f - u)) - v)));
				if (EdgeOrVertexTest(pt, tri, 2, 0, 1, out second)) goto Vertex;
				vb = second; goto Capsule;
			}
			va = 0;
			pt = Add(Add(Mul(tri.b, u), Mul(tri.c, v)), Mul(tri.a, (float)(((float)(1f - u)) - v)));
			if (EdgeOrVertexTest(pt, tri, 0, 1, 2, out second)) goto Vertex;
			vb = second;
		Capsule:
			{
				float s0, s1;
				int n = RayCapsule(center, dir, V(tri, va), V(tri, vb), radius, out s0, out s1);
				if (n != 0)
				{
					float w = s0;
					if (n != 1 && s0 >= s1) w = s1;
					if (w >= 0f) { minDist = w; return true; }
				}
				return false;
			}
		Vertex:
			{
				float d;
				if (SegmentSphere(center, dir, 100f, V(tri, va), radius, out d)) { minDist = d; return true; }
				return false;
			}
		}

		static int RayTriSpecial(Px28F orig, Px28F dir, Px28F v0, Px28F v1, Px28F v2, out float t, out float u, out float v)
		{
			t = 0f; u = 0f; v = 0f;
			Px28F e1 = Sub(v1, v0), e2 = Sub(v2, v0);
			Px28F q = Cross(dir, e2);
			float det = Dot(e1, q);
			if (det > -0.000001f && det < 0.000001f) return 0;
			float inv = (float)(1f / det);
			Px28F tv = Sub(orig, v0);
			u = (float)(Dot(tv, q) * inv);
			q = Cross(tv, e1);
			v = (float)(Dot(dir, q) * inv);
			if (u < 0f || u > 1f || v < 0f || (float)(u + v) > 1f) return 1;
			t = (float)(Dot(e2, q) * inv);
			return 2;
		}

		static bool EdgeOrVertexTest(Px28F p, Px28Tri tri, int cand, int vert0, int vert1, out int second)
		{
			Px28F e0 = Sub(V(tri, cand), V(tri, vert0)), diff = Sub(p, V(tri, vert0));
			int s = vert0;
			if (Dot(e0, diff) >= Dot(e0, e0))
			{
				s = vert1;
				e0 = Sub(V(tri, cand), V(tri, vert1)); diff = Sub(p, V(tri, vert1));
				if (Dot(e0, diff) >= Dot(e0, e0)) { second = vert1; return true; }
			}
			second = s;
			return false;
		}

		static bool SegmentSphere(Px28F origin, Px28F dir, float length, Px28F center, float radius, out float dist)
		{
			dist = 0f;
			Px28F off = Sub(center, origin);
			float b = Dot(dir, off), c = Dot(off, off);
			if (c <= (float)(radius * radius)) { dist = 0f; return true; }
			if (b > 0f && (float)(b - length) <= radius)
			{
				float d = (float)((float)(radius * radius) - ((float)(c - (float)(b * b))));
				if (d >= 0f) { dist = (float)(b - (float)Math.Sqrt(d)); if (dist <= length) return true; }
			}
			return false;
		}

		// ---- LSSTriangleOverlap -> PolygonSweptSphereIntersect (the contact point the normal is built from) -------------------
		struct V2 { public float x, y; public V2(float x, float y) { this.x = x; this.y = y; } }
		static readonly V2[] sProj = new V2[3];

		static bool LssTriangleOverlap(Px28Tri tri, Px28F p0, Px28F delta, float radius, out Px28F hit)
		{
			hit = new Px28F(0f, 0f, 0f);
			// Plane::Set(p0, p1, p2)
			Px28F n = Normalize(Cross(Sub(tri.b, tri.a), Sub(tri.c, tri.a)));
			float d = -Dot(tri.a, n);
			// SE_Plane::GetBasisVectors
			Px28F u;
			if (Math.Abs(n.x) <= Math.Abs(n.y)) { float k = (float)(1f / (float)Math.Sqrt((float)((float)(n.y * n.y) + (float)(n.z * n.z)))); u = new Px28F(0f, (float)(k * n.z), -((float)(k * n.y))); }
			else { float k = (float)(1f / (float)Math.Sqrt((float)((float)(n.z * n.z) + (float)(n.x * n.x)))); u = new Px28F((float)(k * n.z), 0f, -((float)(k * n.x))); }
			Px28F v = Cross(n, u);
			sProj[0] = ToPlane(u, v, tri.a); sProj[1] = ToPlane(u, v, tri.b); sProj[2] = ToPlane(u, v, tri.c);
			// PolygonSweptSphereIntersect
			float t1, t2;
			if (!PlaneSweptSphere(n, d, p0, delta, radius, out t1, out t2)) return false;
			float nd = SDot(n, delta), sd = (float)(SDot(p0, n) + d);
			float a = -((float)(nd * nd)), b = (float)(((float)(nd * -2f)) * sd), c = (float)((float)(radius * radius) - (float)(sd * sd));
			V2 begin = ToPlane(u, v, p0), dl = ToPlane(u, v, delta);
			V2 pt = new V2(0f, 0f);
			float rsq = (float)(((float)(((float)((float)(a * t1) + b)) * t1)) + c);
			V2 cc = new V2((float)(begin.x + (float)(dl.x * t1)), (float)(begin.y + (float)(dl.y * t1)));
			if (!PolygonCircle(cc, rsq, ref pt))
			{
				if (!SweptCircleEdgeVertex(begin, dl, a, b, c, ref pt)) return false;
			}
			Px28F nk = new Px28F((float)(n.x * d), (float)(n.y * d), (float)(n.z * d));
			hit = new Px28F((float)(((float)((float)(u.x * pt.x) + (float)(v.x * pt.y))) - nk.x), (float)(((float)((float)(u.y * pt.x) + (float)(v.y * pt.y))) - nk.y), (float)(((float)((float)(u.z * pt.x) + (float)(v.z * pt.y))) - nk.z));
			return true;
		}

		static float SDot(Px28F a, Px28F b) { return (float)(((float)((float)(a.x * b.x) + (float)(a.y * b.y))) + (float)(a.z * b.z)); }
		static V2 ToPlane(Px28F u, Px28F v, Px28F p) { return new V2(SDot(u, p), SDot(v, p)); }
		static float D2(V2 a, V2 b) { return (float)((float)(a.x * b.x) + (float)(a.y * b.y)); }

		static bool PlaneSweptSphere(Px28F n, float d, Px28F begin, Px28F delta, float r, out float t1, out float t2)
		{
			float nd = SDot(n, delta), sd = (float)(SDot(begin, n) + d);
			if (nd == 0f)
			{
				if (Math.Abs(sd) <= r) { t1 = 0f; t2 = 1f; return true; }
				t1 = t2 = 0f; return false;
			}
			t1 = (float)(((float)(r - sd)) * ((float)(1f / nd)));
			t2 = (float)(((float)(-r - sd)) * ((float)(1f / nd)));
			if (t2 < t1) { float s = t1; t1 = t2; t2 = s; }
			if (t1 > 1f || t2 < 0f) return false;
			if (t1 < 0f) t1 = 0f;
			if (t2 > 1f) t2 = 1f;
			return true;
		}

		static bool PolygonCircle(V2 c, float rsq, ref V2 outP)
		{
			// PolygonContains
			bool inside = true;
			for (int i = 0, j = 2; i < 3; j = i, i++)
			{
				V2 e = new V2((float)(sProj[j].x - sProj[i].x), (float)(sProj[j].y - sProj[i].y)), w = new V2((float)(c.x - sProj[i].x), (float)(c.y - sProj[i].y));
				if ((float)((float)(w.y * e.x) - (float)(e.y * w.x)) > 0f) { inside = false; break; }
			}
			if (inside) { outP = c; return true; }
			bool hit = false;
			for (int i = 0, j = 2; i < 3; j = i, i++)
			{
				V2 e = new V2((float)(sProj[j].x - sProj[i].x), (float)(sProj[j].y - sProj[i].y)), w = new V2((float)(c.x - sProj[i].x), (float)(c.y - sProj[i].y));
				float dd = D2(w, e);
				if (dd < 0f)
				{
					float l = D2(w, w);
					if (l <= rsq) { outP = sProj[i]; rsq = l; hit = true; }
				}
				else
				{
					float l2 = D2(e, e);
					if (dd > l2) continue;
					float k = (float)(dd / l2);
					V2 p = new V2((float)(sProj[i].x + (float)(e.x * k)), (float)(sProj[i].y + (float)(e.y * k)));
					V2 q = new V2((float)(p.x - c.x), (float)(p.y - c.y));
					float l = D2(q, q);
					if (l <= rsq) { outP = p; rsq = l; hit = true; }
				}
			}
			return hit;
		}

		static bool SweptCircleEdgeVertex(V2 begin, V2 delta, float a, float b, float c, ref V2 outP)
		{
			float ub = 1f; bool hit = false;
			for (int i = 0, j = 2; i < 3; j = i, i++)
			{
				V2 bv = new V2((float)(sProj[i].x - begin.x), (float)(sProj[i].y - begin.y));
				float a1 = (float)(a - D2(delta, delta));
				float b1 = (float)((float)(D2(delta, bv) * 2f) + b);
				float c1 = (float)(c - D2(bv, bv));
				float t;
				if (LowestRoot(a1, b1, c1, ub, out t)) { ub = t; hit = true; outP = sProj[i]; }
				V2 e = new V2((float)(sProj[j].x - sProj[i].x), (float)(sProj[j].y - sProj[i].y));
				float ed = D2(e, delta), eb = D2(e, bv), l2 = D2(e, e);
				if (LowestRoot((float)((float)(ed * ed) + (float)(l2 * a1)), (float)((float)(l2 * b1) - (float)(((float)(eb * 2f)) * ed)), (float)((float)(eb * eb) + (float)(l2 * c1)), ub, out t))
				{
					float f = (float)((float)(ed * t) - eb);
					if (f >= 0f && f <= l2)
					{
						hit = true; ub = t;
						float k = (float)(f / l2);
						outP = new V2((float)(sProj[i].x + (float)(e.x * k)), (float)(sProj[i].y + (float)(e.y * k)));
					}
				}
			}
			return hit;
		}

		static bool LowestRoot(float a, float b, float c, float ub, out float x)
		{
			x = 0f;
			float det = (float)((float)(b * b) - (float)(((float)(a * 4f)) * c));
			if (det < 0f) return false;
			float sg = b >= 0f ? 1f : -1f;
			float q = (float)(((float)((float)((float)Math.Sqrt(det) * sg) + b)) * -0.5f);
			float x2 = (float)(c / q), x1 = (float)(q / a);
			if (x2 < x1) { float s = x1; x1 = x2; x2 = s; }
			if (x1 >= 0f && x1 <= ub) { x = x1; return true; }
			if (x2 < 0f || x2 > ub) return false;
			x = x2; return true;
		}
	}
}
