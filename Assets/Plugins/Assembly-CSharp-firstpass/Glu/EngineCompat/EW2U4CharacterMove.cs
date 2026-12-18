// EW2 census L-SYS-22 (2026-11-10): Unity 4.2.1's CharacterController.Move for EW2's wide controllers (radius x scale >= 1: the
// guards, minotaurs, cobra / shadow warriors, zombie guards, yetis), through EW2Px28Cct (PhysX 2.8.3 NxCharacter in C#, validated
// against the real library: Reports/P27/cc/README.md). Unity 6's own controller lets these squashed capsules climb onto each other;
// 4.2.1's does not (EW2CCProbe v3: 26 / 27 touching offsets).
// Called from SysCharController (the game's only CharacterController.Move / isGrounded path). Unity 4.2.1 behaviour reproduced:
//   - position kept in double between moves (NxController), re-read from the transform only when something else moved it;
//   - world: scene shapes from the layer matrix row of the mover's layer, triggers / controllers' own colliders / ignored pairs
//     skipped, statics and dynamics (attached rigidbody) as 2.8 sorts them; every other enabled CharacterController as a capsule
//     (emulated ones at their exact positions), honouring IgnoreCollision and (v5) the layer matrix (v1-v4 ignored it, assuming
//     NXIF_INTERACTION_INCLUDE; probe v4 showed 4.2.1 lets an ignored 8 vs 8 controller pair pass);
//   - v5: also every narrow controller's move that starts overlapped (StartsOverlapped, KB L-SYS-31);
//   - isGrounded = collision flags & below of the last move;
//   - OnControllerColliderHit only for scene-shape hits, in 2.8's callback order: 4.2.1's hit report (libunity vtable 0x8FE560)
//     records shape hits (sub_186E04, NX_ACTION_NONE) and nothing for controller hits (sub_16B8FC returns 0).
// v2: triangle meshes (Dungeon_5th_*, BattleField_1st) in PhysX 2.8.3's cooked triangle order (EW2Px28CookedMeshes, baked by
// physx283/cct.exe cook= from EW2CctMeshExport). v3: sphere colliders (SD_dragon_*). v6 (L-SYS-31 push): the scene of the last physics
// step (other controllers' kinematic proxy capsules, kinematic bodies queried by their last-step bounds) and capsule colliders. Still unsupported nearby (convex meshes): that move falls back to
// Unity 6's controller (counted in Fallbacks).
// v8 (2026-11-25, glue probe u6c / u6cm, read in the 4.2.1 Windows editor, IDA): the Unity glue as 4.2.1 has it. The controller
// centre is Transform::TransformPoint(center) (0x710E70, ported: U4TransformPoint); it is pushed into the 2.8 controller only on
// TransformChanged with the position bit (a position or scale write, an ancestor's change; never a rotation write, never the
// controller's own write) or on Create (activation, SetCenter, SetSlopeLimit); every move first empties 2.8's geometry cache
// (reportSceneChanged); the result goes back through SetPositionWithLocalOffset (position + (centre - TransformPoint(center)));
// radius / cylinder height from GetGlobalExtents (floor 1e-5) on GetWorldScaleLossy, refreshed only when 4.2.1 refreshes them;
// slope limit as Create computes it; the proxy at (float) of the controller's position. Not visible from Unity 6: a same-value
// transform write (4.2.1 resyncs on it) and a toggle shorter than a physics step (polled in OnPhysicsStep; since v8.9 the pool's
// switch-on reports itself through Activated, so a pooled controller released and acquired between two steps is seen).
// v8.1 (2026-11-26, CD-032 player investigation, Reports/P27/cc/player/README.md): harness accessors LastFlags / Desync (the
// EW2CcPlayer replay); box extents from 4.2.1's GetWorldScaleLossy (BoxCollider::GetGlobalExtents 0x59C370; Unity 6's lossyScale was
// 1-2 ulps off on 10 of 227 level boxes); with EW2Px28Cct v3 the capsule-box sweep is the 32-bit 4.2.1 editor's (its 20,000 cases).
// v8.2 (2026-11-26): the player in the default (AllIncludesPlayer). v8.3 (2026-11-26, review Reports/P27/cc/audit_20261126.md C1):
// the default is exactly the measured set, the controllers with a NavMeshAgent plus the player's (a PlayerWarrior on its GameObject);
// v8.2's AllIncludesPlayer returned true for EVERY controller, unmeasured kinds included (Enemy_stakes, the r 0 / h 0 controllers of
// Tower_1st_floor_04): those keep v7's wide / squashed / overlapped rule. Box scale: EW2U4NavLossy.Of (allocation-free since 2026-11-26).
// v8.4 (2026-11-26, review K1 / K2 / K6): GetGlobalExtents and the box extents branch as the editor does on NaN and keep -0;
// Parented counts emulated moves of a controller under a parent (the static census: none with SysCharController); every float
// operation of this file and EW2Px28Cct cast to float: Unity 6's Mono (editor and player) keeps float intermediates in double
// even through locals, while 4.2.1's native PhysX rounds each SSE operation (glue probe u6cm: 3,742 -> 109 differing agent-frames).
// v8.5 (2026-11-26): a static box's pose as 4.2.1 builds it (QuatToMat421 / MatToQuat421 / IdentMul; capsweep421 v1.3 --player).
// v8.6 (2026-11-26): a static triangle mesh as 4.2.1 builds it (GetMesh: the scale-delta cook, the position and rotation of
// GetPositionAndRotation, NxMat33(NxQuat(M)), NxMat33::multiply's operation order; capsweep421 v1.4 --player --shapes).
// v8.7 (2026-11-26, CD-032 boxes on rigidbodies; read in the 4.2.1 editor IDB): a BoxCollider on a rigidbody as 4.2.1 builds it.
// Its shape-in-actor pose is set at creation (Collider::FinalizeCreate 0x5B25F0 -> NpActor::createShape -> Actor::shapeFactory
// 0x13F9F40) and again at every transform write that reaches the collider (BoxCollider::TransformChanged 0x59C750 ->
// NpShape::setLocalPose 0x140EA80; the physics step's own transform writes do not send it: PhysicsManager::SetTransformMessageEnabled
// 0x5CA7B0): GetRelativeToParentPositionAndRotationUtility 0x5AFC80 (TransformPoint(center), GetRotation, SetTR, times
// GetWorldToLocalMatrixNoScale 0x716EA0 of the body's transform, MultiplyMatrices4x4Simd), stored as (t, NxQuat(M) 0x5D4100)
// (Shape::setShape2ActorPQ 0x1427AA0, verbatim). The scene query's world box is NpBoxShape::getWorldOBB 0x1435300 =
// NxMat34::multiply 0x13F2660 (NxMat33::multiply 0x13CA590, NxMat33 * vector 0xFF72B0 + t) of the actor pose (getActor2World_API
// 0x13FA970: NxMat33(q) 0x5AF4C0 of the body's actor quaternion, its position; Rigidbody.position / rotation read the same two
// values, NpActor::getGlobalPosition 0x13FF000 / getGlobalOrientationQuat 0x13FF040) and that local pose. NoteBodyShape records the
// local pose at the write (EW2U4LootDrop.Attach for every drop: LootManager calls it right after the spawn's last write); a body box
// never noted is posed from its transform now. The actor pose is the body transform's world position / rotation (the 4.2.1
// rotation shadow): an emulated drop's transform is its emulated position (CD-029), not 4.2.1's float state (unproven equal).
// v8.8 (2026-12-11, OPEN_ITEMS LP13-54, class sweep Reports/P27/class_sweeps): a controller reactivated since the last physics
// step no longer leaves its old proxy behind (Proxy()). Test: workspace Reports/P27/cc/react_probe (real shim, Unity 6 player):
// a mover walking into the old spot in the reactivation frame was stopped by a ghost capsule in v8.7, passes in v8.8 as in 4.2.1.
// Performance: one Px28Cct per emulated controller, no allocations per move; world queries on 2.8's geometry-cache misses (every
// move since v8: the cache is emptied per move, as 4.2.1) plus one
// dynamic-shape query per move; Stopwatch totals for the harness summary.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2U4CharacterMove
	{
		public const float WideRadius = 1f;
		// v8.4 Parented (review K6): emulated moves of a controller under a parent transform (the write-back uses Unity 6's world /
		// local conversion there, not 4.2.1's: the static census found 4 parented controllers, none with SysCharController)

		sealed class Entry
		{
			public CharacterController cc;
			public Transform tr;
			public Px28Cct cct;          // null: moved by Unity 6
			public Vector3 written;      // the transform position this emulation last wrote
			public bool synced;
			public Vector3 proxy;        // v6: the controller's centre at the last physics step (2.8's kinematic proxy actor)
			public bool hasProxy;
			public bool proxyGone;       // v8.8: an inactive spell was seen; until the next physics step the proxy is the new one (Proxy())
			// v8: what makes 4.2.1 push the transform into the controller again (CharacterController::TransformChanged 0x5A2130 on a
			// change mask with bit 1, Create 0x5A2A00 on SetCenter / SetSlopeLimit / activation), as last seen by this emulation
			public Vector3 center, scale;
			public float slope;
			public bool recreate = true;  // 4.2.1 Create pending (registration, activation after an inactive spell)
			// v8: the 2.8 controller's radius and cylinder height as 4.2.1 last set them (GetGlobalExtents 0x5A1FE0: at Create, SetRadius /
			// SetHeight, and TransformChanged with the scale bit 8), not recomputed per move: Unity 6's lossyScale of a turned
			// transform moves in its low bits, 4.2.1 does not refresh them on a rotation write
			public float rad, cyl, srcR, srcH;
			public bool agent;         // v8: a NavMeshAgent on the controller's GameObject (the enemies; the glue probe measured these)
			public bool player;        // v8.3: a PlayerWarrior on the controller's GameObject (the hero; EW2CcPlayer measured it)
			public Vector3 extScale;
			public bool extOk;
		}

		const float kMinSize = 0.0000099999997f;   // GetGlobalExtents' floor for the radius and the cylinder height

		// 4.2.1 CharacterController::GetGlobalExtents (0x5A1FE0) on Transform::GetWorldScaleLossy (0x7142D0, EW2U4NavLossy.Of)
		static void Extents(CharacterController cc, Transform tr, out float r, out float h)
		{
			Vector3 s = EW2U4NavLossy.Of(tr);
			// v8.4 (review audit_20261126.md K1): every compare as the editor branches (comiss / comisd + ja: an unordered NaN takes
			// the not-taken side), so a NaN stays NaN where 4.2.1 keeps it; finite results unchanged
			float hh = (float)(cc.height * s.y); if (0f > hh) hh = -hh;              // 0x5A2064 comiss 0,v; jbe; xorps (keeps -0)
			if (kMinSize > hh) hh = kMinSize;                                // 0x5A2074 comiss kMin,v; ja -> kMin
			float az = 0f > s.z ? -s.z : s.z, ax = 0f > s.x ? -s.x : s.x;
			float rr = (float)(cc.radius * ((double)az > (double)ax ? az : ax));       // 0x5A20B2 comisd az,ax; ja -> az
			float ch = (float)((double)hh - 2.0 * (double)rr);                // 0x5A20E7 subsd in double, one rounding
			h = kMinSize > ch ? kMinSize : ch;                               // 0x5A20EF
			r = kMinSize > rr ? kMinSize : rr;                               // 0x5A2106
		}

		static void EnsureExtents(Entry e)
		{
			Vector3 k = ScaleKey(e.tr);
			if (e.extOk && e.cc.radius == e.srcR && e.cc.height == e.srcH && Same(k, e.extScale)) return;
			Extents(e.cc, e.tr, out e.rad, out e.cyl);
			e.srcR = e.cc.radius; e.srcH = e.cc.height; e.extScale = k; e.extOk = true;
		}

		// radius and cylinder height of any controller as 2.8 holds them (an unregistered one: as it would be created now)
		static void ShapeOf(CharacterController cc, out float r, out float h)
		{
			Entry e;
			if (sById.TryGetValue(cc.GetInstanceID(), out e) && !e.recreate) { EnsureExtents(e); r = e.rad; h = e.cyl; }
			else Extents(cc, cc.transform, out r, out h);
		}

		static bool Same(Vector3 a, Vector3 b) { return a.x == b.x && a.y == b.y && a.z == b.z; }   // exact (Unity's == is approximate)

		// v8: is the controller's double position still the one 2.8 would hold (no position / scale / centre / slope change since our
		// last write)? A same-value transform write, which 4.2.1 also forwards (SetLocalPosition always sends TransformChanged(1)),
		// cannot be seen from Unity 6.
		static bool StillSynced(Entry e)
		{
			return e.cct != null && e.synced && Same(e.tr.position, e.written) && Same(e.cc.center, e.center) && Same(ScaleKey(e.tr), e.scale)
				&& e.cc.slopeLimit == e.slope;
		}

		// the local scales up the chain (not lossyScale: Unity 6 derives that from the world matrix, so a rotation alone moves its
		// low bits, and 4.2.1 does not resync on a rotation write)
		static Vector3 ScaleKey(Transform t)
		{
			Vector3 s = Vector3.one;
			for (; t != null; t = t.parent) { Vector3 l = t.localScale; s.x =(float)(s.x*(l.x)); s.y =(float)(s.y*(l.y)); s.z =(float)(s.z*(l.z)); }
			return s;
		}

		// ---- v6 (2026-11-17, L-SYS-31 push, Reports/LSYS31/push/README.md): the 2.8 scene as of the last physics step -------------
		// PhysX 2.8.3 against the real NxCharacter.lib (physx283/cctpush.cpp) and libunity 4.2.1 (sub_186980):
		//   - every controller owns a kinematic proxy actor (capsule radius 0.8 r, cylinder 0.8 h) that NxControllerManager moves only
		//     at a simulation step. Unity 4.2.1 replaces the proxy shape's 'CCTS' user data with the CharacterController (shape +4 =
		//     the component, for raycasts), so 2.8's FindTouchedGeometry no longer skips it: other controllers touch it
		//     as a scene capsule where the controller was at the last step. This is 4.2.1's 0.08-0.60 m climb when leaving an
		//     overlapped controller and its pushes / jumps when a controller is moved by its transform.
		//     A proxy contact is NOT a hit report on 4.2.1: probe cc_hit421 (review 2026-11-17 R3a-2) gives no controller hit,
		//     also through the proxy. DispatchHits still sends one here (user = the CharacterController); the game's only receiver,
		//     ActionController, drops every CharacterController hit (its PORT filter), so play is the same (final audit 2026-12-03 S1 #1).
		//   - a kinematic body moved by its transform (setGlobalPose) is swept at its new pose but found by the scene query only
		//     through its broad-phase bounds of the last step.
		// Snapshots are taken by EW2U4CctStepRecorder in the last FixedUpdate of each step (just before the simulation).
		public static bool StepScene = true;   // false: v5 behaviour (harness switch -ew2ccstep off, set by EW2Pilot)
		sealed class Snap { public Collider col; public int id; public Vector3 pos; public bool has; }
		static readonly Dictionary<int, Snap> sSnaps = new Dictionary<int, Snap>();   // kinematic colliders, by instance id
		static readonly List<Snap> sSnapList = new List<Snap>();
		static GameObject sRecorder;

		static void EnsureRecorder()
		{
			if (sRecorder != null || !Application.isPlaying) return;
			sRecorder = new GameObject("EW2U4CctStepRecorder");
			sRecorder.hideFlags = HideFlags.HideAndDontSave;
			UnityEngine.Object.DontDestroyOnLoad(sRecorder);
			sRecorder.AddComponent<EW2U4CctStepRecorder>();
		}

		static Snap Track(Collider col)
		{
			int id = col.GetInstanceID();
			Snap s;
			if (sSnaps.TryGetValue(id, out s)) return s;
			s = new Snap(); s.col = col; s.id = id;
			sSnaps[id] = s; sSnapList.Add(s);
			return s;
		}

		static void TrackOwnColliders(Entry e)
		{
			foreach (Collider col in e.cc.GetComponents<Collider>())
			{
				if (col is CharacterController || col.isTrigger) continue;
				Rigidbody rb = col.attachedRigidbody;
				if (rb == null || !rb.isKinematic) continue;
				Snap s = Track(col); s.pos = col.transform.position; s.has = true;
			}
		}

		// one physics step: the proxies move to their controllers, the kinematic bodies' query bounds to their poses
		internal static void OnPhysicsStep()
		{
			for (int i = 0; i < sAll.Count; i++)
			{
				Entry e = sAll[i];
				if (e.cc == null) continue;
				// v8: an inactive controller has no 2.8 controller in 4.2.1 (Collider deactivation releases it; activation runs Create
				// again: a new controller at TransformPoint(center)). Seen here, once per physics step.
				if (!e.cc.enabled || !e.cc.gameObject.activeInHierarchy) { e.synced = false; e.recreate = true; e.proxyGone = true; continue; }
				// v8: the proxy goes where Controller::move / setPos last sent it: moveGlobalPosition((float)position)
				e.proxy = StillSynced(e) ? new Vector3((float)e.cct.Position.x, (float)e.cct.Position.y, (float)e.cct.Position.z) : WorldCenter(e.cc, e.tr);
				e.hasProxy = true;
				e.proxyGone = false;
			}
			for (int i = sSnapList.Count - 1; i >= 0; i--)
			{
				Snap s = sSnapList[i];
				if (s.col == null) { sSnaps.Remove(s.id); sSnapList.RemoveAt(i); continue; }
				s.pos = s.col.transform.position; s.has = true;
			}
		}

		static readonly Dictionary<int, Entry> sById = new Dictionary<int, Entry>();
		static readonly List<Entry> sAll = new List<Entry>();
		static readonly World sWorld = new World();

		// ---- registry (SysCharController.Init / OnDestroy) ----------------------------------------------------------------------
		public static void Register(CharacterController cc)
		{
			if (cc == null) return;
			int id = cc.GetInstanceID();
			if (sById.ContainsKey(id)) return;
			Entry e = new Entry(); e.cc = cc; e.tr = cc.transform; e.agent = cc.GetComponent<UnityEngine.AI.NavMeshAgent>() != null; e.player = IsPlayer(cc);
			sById[id] = e; sAll.Add(e);
			// v6: 2.8 creates the proxy actor (and the broad-phase bounds of the controller's own bodies) where it is created
			e.proxy = WorldCenter(cc, e.tr); e.hasProxy = true;
			TrackOwnColliders(e);
			EnsureRecorder();
		}

		public static void Unregister(CharacterController cc)
		{
			if (ReferenceEquals(cc, null)) return;
			Entry e;
			int id = cc.GetInstanceID();
			if (sById.TryGetValue(id, out e)) { sById.Remove(id); sAll.Remove(e); }
		}

		static float ScaledRadius(CharacterController cc, Transform tr)
		{
			Vector3 s = tr.lossyScale;
			return (float)(cc.radius * Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.z)));
		}

		static float CylinderHeight(CharacterController cc, Transform tr, float r)
		{
			float h = (float)((float)(cc.height * Mathf.Abs(tr.lossyScale.y)) - (float)(2f * r));
			return h > 0.0001f ? h : 0.0001f;   // pinned against Unity 4.2.1 (EW2CCProbe, harness hmin)
		}

		// v8: the controller centre as 4.2.1 computes it, CharacterController::GetWorldCenterPosition (0x5A1F80) =
		// Transform::TransformPoint(m_Center) (0x710E70)
		static Vector3 WorldCenter(CharacterController cc, Transform tr) { return U4TransformPoint(tr, cc.center); }

		// v8.8 (2026-12-11, OPEN_ITEMS LP13-54): another controller's proxy as a move sees it. A controller seen inactive at a step was
		// reactivated since (callers skip inactive ones): 4.2.1's activation ran Create, a new 2.8 controller and proxy at the pose it
		// was activated at (GameObjectPool places, then activates), and the old proxy is gone. Until the next step records the new
		// proxy, the controller's centre now stands in for it (a transform write after the activation moves the 2.8 controller too:
		// TransformChanged, INFERRED to reach the proxy at once). v8.7 kept the pre-deactivation proxy: a ghost capsule at the old spot.
		static Vector3 Proxy(Entry o) { return o.proxyGone ? WorldCenter(o.cc, o.tr) : o.proxy; }

		// Unity 4.2.1 Transform::TransformPoint (editor 0x710E70, SSE2): per level up to the root, p = localRotation * (localScale x p)
		// + localPosition. Scale products and the quaternion's float terms are rounded to float; each rotated component is summed in
		// double (1 - (a + b) included) and rounded to float once; the translation is a float add.
		static Vector3 U4TransformPoint(Transform t, Vector3 p)
		{
			float px = p.x, py = p.y, pz = p.z;
			for (; t != null; t = t.parent)
			{
				Vector3 s = t.localScale; Quaternion q = EW2U4NavLossy.LocalRotation(t); Vector3 lp = t.localPosition;   // the game's 4.2.1 rotation shadow when installed (EW2U4Xf)
				float sx = (float)(px * s.x), sy = (float)(py * s.y), sz = (float)(pz * s.z);
				float x2 = (float)(q.x * 2f), y2 = (float)(q.y * 2f), z2 = (float)(q.z * 2f);
				float xx = (float)(q.x * x2), yy = (float)(q.y * y2), zz = (float)(q.z * z2), xy = (float)(q.x * y2), xz = (float)(q.x * z2), yz = (float)(q.y * z2);
				float wx = (float)(q.w * x2), wy = (float)(q.w * y2), wz = (float)(q.w * z2);
				double rx = (1.0 - ((double)zz + yy)) * sx + ((double)xy - wz) * sy;
				rx = rx + ((double)wy + xz) * sz;
				double ry = (1.0 - ((double)zz + xx)) * sy + ((double)wz + xy) * sx;
				ry = ry + ((double)yz - wx) * sz;
				double rz = ((double)wx + yz) * sy + ((double)xz - wy) * sx;
				rz = rz + (1.0 - ((double)yy + xx)) * sz;
				px = (float)((float)rx + lp.x); py = (float)((float)ry + lp.y); pz = (float)((float)rz + lp.z);
			}
			return new Vector3(px, py, pz);
		}

		// 4.2.1 Create (0x5A2A00): slopeLimit = cos(float((m_SlopeLimit / 360.0 + same) * 3.1415927f)) in x87 double, clamped at 0
		static float U4SlopeCos(float deg)
		{
			double v = deg / 360.0;
			float a = (float)((v + v) * 3.1415927410125732);
			float c = (float)Math.Cos(a);
			return c < 0f ? 0f : c;
		}

		// v7 (2026-11-25, CD-006 phase 6 prerequisite): every controller through the 2.8 emulation, not only the wide / squashed ones and
		// the narrow moves that start overlapped. Unity 6's controller differs from 4.2.1's on narrow agents too (glue probe v1.2:
		// 607 of 9,442 moves 1 ulp, 50 more, capsule contacts and step-ups); judged by the glue probe's u6c run (-probeCct421).
		// v8 (2026-11-26): the default, on the user's "Finish it now" (u6c 7,037 vs Unity 6's controller 9,046 differing agent-frames of
		// 18,193; with the game's Normalize also ported (EW2U4Xf v1.1) 3,742). Harness switch: -ew2ccall off (EW2Pilot) = v7's selection.
		// Scope: the controllers with a NavMeshAgent (every enemy the AI moves), which the glue probe measured. The player's controller
		// keeps v7's selection: with it emulated too, the pilot's dungeon_01_map_03 row failed in both of two runs (the hero on a ledge
		// with no path; the Huge Spider fight capped at 720 s, 561 misses) and passed with it off on the same build; the player's
		// controller has no 4.2.1 measurement (COMPAT_DEBT CD-032). -ew2ccall all (EW2Pilot) includes it, for that investigation.
		// v8.2 (2026-11-26): the player too, by default. Measured per move against 4.2.1 (EW2CcPlayer, Reports/P27/cc/player/README.md,
		// run ccp421_k): 15,857 of 24,882 moves bit-equal (Unity 6's controller 4,620, v8's default 5,017); moves away from other
		// characters over 10 um: in a scene the replay matched 0 of 8,791 (Unity 6 59), elsewhere 107 of 3,125 (Unity 6 441); flags 284
		// (585 / 384). The pilot does not judge it: 4.2.1 itself sticks in these rows (dungeon_01_map_03 in cctp421_a, ccp421_a,
		// ccp421_i; tower_01 trigger_2 in ccp421_f); with the player emulated 6 of 8 rows passed (the v8.2 default smoke stuck in the
		// zombie_poison fight ccp421_a also sticks in), without it 3 of 4.
		// -ew2ccall agents (EW2Pilot) = v8's selection (the player on Unity 6's controller).
		public static bool AllControllers = true, AllIncludesPlayer = true;
		// v8.3: the hero's controller (PlayerWarrior lives in Assembly-CSharp, which this assembly cannot reference by type)
		static bool IsPlayer(CharacterController cc)
		{
			return cc.GetComponent("PlayerWarrior") != null;
		}

		public static bool IsEmulated(CharacterController cc)
		{
			if (cc == null) return false;
			// v4: squashed shapes (world height < 2 x radius: the cylinder collapses to the 0.0001 floor). The shipped controllers split
			// cleanly (p27_cc_shape_census: squashed r 0.85-1.2, tall r <= 0.6); r >= 1 alone missed the d5 shadow warrior boss (0.85,
			// seen climbing the player in Unity 6, pilot cd032_unset) and Elite_guard_N_blue / _purple (0.9).
			if (AllControllers)   // v7: every controller, narrow ones included; v8: the agents only, unless AllIncludesPlayer
			{
				Entry ae;
				bool known = sById.TryGetValue(cc.GetInstanceID(), out ae);
				if (known ? ae.agent : cc.GetComponent<UnityEngine.AI.NavMeshAgent>() != null) return true;
				// v8.3: the player only (v8.2 returned true here for every controller: review C1)
				if (AllIncludesPlayer && (known ? ae.player : IsPlayer(cc))) return true;
			}
			Transform tr = cc.transform;
			float r = ScaledRadius(cc, tr);
			return r >= WideRadius || (float)(cc.height * Mathf.Abs(tr.lossyScale.y)) < (float)(2f * r);
		}

		// v5 (2026-11-16, KB L-SYS-31, Reports/LSYS31/README.md + EMULATOR.md): a NARROW controller's move that starts overlapping a
		// collider also goes through the 2.8 emulation. 4.2.1 blocks a controller in an overlapped hit box (the enemies' / player's
		// solid box) and only slows it in an overlapped static box; Unity 6's controller climbs onto the box (+1.25 m) or walks
		// through. Probe v4 (399 cases): Unity 6 alone 282 end positions equal to 4.2.1, this rule 345. Test = OverlapCapsule at the
		// controller's radius (no skin: with the skin the floor counts), the mover's layer-matrix row, triggers and the controller's own
		// GameObject (all 79 shipped controller prefabs keep their hit box there) and IgnoreCollision pairs excluded. Harness switch:
		// OverlapStart (-ew2ccoverlap off).
		public static bool OverlapStart = true;
		public static readonly Dictionary<string, int> OverlapWith = new Dictionary<string, int>();   // harness: mover > overlapped collider

		// v6: a narrow move also goes through the emulation when 4.2.1's scene of the last physics step differs from Unity 6's current
		// one within the move's reach: another controller whose proxy is out of its current capsule (moved more than 0.2 r sideways or
		// 0.1 h vertically since the step: a transform set, a fast move), or a kinematic body (not the mover's own) moved since the
		// step. Reach = the mover's capsule bounds at the start and at start + motion, plus the skin.
		static bool StepSensitive(CharacterController cc, Transform tr, Vector3 motion)
		{
			float r = ScaledRadius(cc, tr), hh = (float)(CylinderHeight(cc, tr, r) * 0.5f), sk = cc.skinWidth;
			Vector3 c = WorldCenter(cc, tr), d = c + motion;
			Vector3 mn = Vector3.Min(c, d) - new Vector3((float)(r + sk), (float)((float)(hh + r) + sk), (float)(r + sk)), mx = Vector3.Max(c, d) + new Vector3((float)(r + sk), (float)((float)(hh + r) + sk), (float)(r + sk));
			int layer = cc.gameObject.layer;
			for (int i = 0; i < sAll.Count; i++)
			{
				Entry o = sAll[i];
				if (o.cc == null || o.cc == cc || !o.hasProxy || !o.cc.enabled || !o.cc.gameObject.activeInHierarchy) continue;
				if (Physics.GetIgnoreLayerCollision(layer, o.cc.gameObject.layer)) continue;
				float orr = ScaledRadius(o.cc, o.tr), ohh = (float)(CylinderHeight(o.cc, o.tr, orr) * 0.5f);
				Vector3 op = Proxy(o);   // v8.8
				Vector3 oc = WorldCenter(o.cc, o.tr), dp = oc - op;
				if (Mathf.Sqrt((float)((float)(dp.x * dp.x) + (float)(dp.z * dp.z))) <= (float)(0.2f * orr) && Mathf.Abs(dp.y) <= (float)(0.2f * ohh)) continue;
				Vector3 e = new Vector3(orr, (float)(ohh + orr), orr);
				if (BoxesOverlap(oc - e, oc + e, mn, mx) || BoxesOverlap(op - e, op + e, mn, mx)) return true;
			}
			for (int i = 0; i < sSnapList.Count; i++)
			{
				Snap s = sSnapList[i];
				Collider col = s.col;
				if (col == null || !s.has || !col.enabled || col.gameObject == cc.gameObject || !col.gameObject.activeInHierarchy) continue;
				if (Physics.GetIgnoreLayerCollision(layer, col.gameObject.layer)) continue;
				Vector3 now = col.transform.position;
				if ((now - s.pos).sqrMagnitude <= 1e-6f) continue;
				Bounds b = col.bounds;
				if (BoxesOverlap(b.min, b.max, mn, mx) || BoxesOverlap(b.min + (s.pos - now), b.max + (s.pos - now), mn, mx)) return true;
			}
			return false;
		}

		static bool BoxesOverlap(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1)
		{
			return !(a1.x < b0.x || a0.x > b1.x || a1.y < b0.y || a0.y > b1.y || a1.z < b0.z || a0.z > b1.z);
		}
		static Collider[] sOvl = new Collider[32];   // v8.9.1: grows when a query fills it (audit 2026-12-17)

		static bool StartsOverlapped(CharacterController cc, Transform tr)
		{
			float r = ScaledRadius(cc, tr);
			float half = Mathf.Max(0f, (float)((float)((float)(cc.height * Mathf.Abs(tr.lossyScale.y)) * 0.5f) - r));
			Vector3 wc = WorldCenter(cc, tr);
			int layer = cc.gameObject.layer, mask = 0;
			for (int i = 0; i < 32; i++) if (!Physics.GetIgnoreLayerCollision(layer, i)) mask |= 1 << i;
			int n = Physics.OverlapCapsuleNonAlloc(wc - Vector3.up * half, wc + Vector3.up * half, r, sOvl, mask, QueryTriggerInteraction.Ignore);
			while (n == sOvl.Length && sOvl.Length < 4096)   // a full buffer may have dropped hits: query again with room (same query, same order rule)
			{
				sOvl = new Collider[sOvl.Length * 2];
				n = Physics.OverlapCapsuleNonAlloc(wc - Vector3.up * half, wc + Vector3.up * half, r, sOvl, mask, QueryTriggerInteraction.Ignore);
			}
			for (int i = 0; i < n; i++)
			{
				Collider col = sOvl[i];
				if (col == null || col.gameObject == cc.gameObject || Physics.GetIgnoreCollision(cc, col)) continue;
				return true;
			}
			return false;
		}

		// ---- CharacterController.Move -----------------------------------------------------------------------------------------
		// returns false when the caller should use Unity's own Move (a narrow controller that does not start overlapped)
		public static bool Move(CharacterController cc, Vector3 motion)
		{
			if (cc == null || !cc.enabled || !cc.gameObject.activeInHierarchy) return false;
			Entry e;
			if (!IsEmulated(cc))
			{
				bool step = false;
				if (!OverlapStart || !(StartsOverlapped(cc, cc.transform) || (step = StepScene && StepSensitive(cc, cc.transform, motion))))
				{
					// Unity's own Move: isGrounded must come from Unity again (IsGrounded answers from the emulation only while synced)
					if (sById.TryGetValue(cc.GetInstanceID(), out e)) e.synced = false;
					return false;
				}
			}
			if (!sById.TryGetValue(cc.GetInstanceID(), out e)) { Register(cc); e = sById[cc.GetInstanceID()]; }
			Transform tr = e.tr;
			// v8: Create again (a new 2.8 controller: extents, position, cache) on activation, SetCenter, SetSlopeLimit
			if (e.recreate || !Same(cc.center, e.center) || cc.slopeLimit != e.slope) { e.recreate = false; e.extOk = false; e.synced = false; }
			EnsureExtents(e);
			if (e.cct == null) { e.cct = new Px28Cct(e.rad, e.cyl); e.cct.User = e; }
			Px28Cct c = e.cct;
			c.Radius = e.rad; c.Height = e.cyl;
			c.StepOffset = cc.stepOffset;
			c.SlopeLimit = U4SlopeCos(cc.slopeLimit);   // v8: 4.2.1 Create's formula (was Mathf.Cos(slopeLimit * Deg2Rad))
			c.SkinWidth = cc.skinWidth;
			// v8: 4.2.1 pushes the transform into the controller only when something changed it (TransformChanged with bit 1: any
			// position write, a scale write (mask 0xB), an ancestor's change) or the controller was made again (Create: SetCenter,
			// SetSlopeLimit, activation); never on its own write (Move clears its own TransformChanged bit around the write) and never
			// on a rotation write (mask 2). setPosition takes the float TransformPoint(center) widened to double.
			if (!StillSynced(e))
			{
				Vector3 wc = WorldCenter(cc, tr);
				c.Position = new Px28D(wc.x, wc.y, wc.z);
				c.InvalidateCache();
				e.synced = true;
				e.written = tr.position; e.center = cc.center; e.scale = ScaleKey(tr); e.slope = cc.slopeLimit;
			}
			// v8: 4.2.1 calls NxController::reportSceneChanged before every move (CharacterController::Move 0x5A1B86;
			// CapsuleController::reportSceneChanged 0x10231E0 empties the geometry cache box), so every move gathers its geometry
			// afresh around its own first temporal box: the cache origin (the float local frame of every touched shape) is that
			// box's centre. v1-v7 kept 2.8's cache across moves.
			c.InvalidateCache();
			Px28D start = c.Position;
			uint startFlags = c.CollisionFlags;
			sWorld.Begin(e, cc);
			c.Move(new Px28F(motion.x, motion.y, motion.z), cc.minMoveDistance, sWorld);
			if (c.UnsupportedShape > 0)
			{
				// a shape the port cannot sweep yet: this move by Unity 6, from the same start
				c.Position = start; c.CollisionFlags = startFlags;
				e.synced = false;
				return false;
			}
			// v8: 4.2.1 CharacterController::Move (0x5A1AE0) writes pos = (float)getFilteredPosition() (sharpness 1: the position)
			// through Transform::SetPositionWithLocalOffset(pos, m_Center) (0x715490): newPosition = GetPosition() +
			// (pos - TransformPoint(m_Center)), float per component, with the transform as it is now (a rotation written since the
			// last move included). v1-v7 wrote pos - (TransformPoint(center) - position), which loses the low bits 4.2.1 keeps
			// (glue probe u6c: g1a0 frame 1, y 3 ulps).
			Vector3 wcNow = WorldCenter(cc, tr), cur = tr.position;
			float fx = (float)c.Position.x, fy = (float)c.Position.y, fz = (float)c.Position.z;
			float dx = (float)(fx - wcNow.x), dy = (float)(fy - wcNow.y), dz = (float)(fz - wcNow.z);
			Vector3 p = new Vector3((float)(cur.x + dx), (float)(cur.y + dy), (float)(cur.z + dz));
			tr.position = p;          // autoSyncTransforms (ProjectSettings) moves Unity's own controller with it
			e.written = tr.position;
			DispatchHits(e, c);
			return true;
		}

		// v8.1 (2026-11-26, harness: EW2CcPlayer replay): the last emulated move's collision flags (-1: none), and a resync from the
		// transform forced at the next move (as after a transform write in 4.2.1)
		public static int LastFlags(CharacterController cc)
		{
			Entry e;
			return cc != null && sById.TryGetValue(cc.GetInstanceID(), out e) && e.cct != null ? (int)e.cct.CollisionFlags : -1;
		}

		public static void Desync(CharacterController cc)
		{
			Entry e;
			if (cc != null && sById.TryGetValue(cc.GetInstanceID(), out e)) e.synced = false;
		}

		// v8.9 (2026-12-16, gap cce5d65b): the pool's switch-on (GameObjectPool.Acquire / AcquireLocal, after SetActive(true)) reports
		// the activation, so an off + on between two physics steps is seen as 4.2.1's activation (Create again at the activated pose,
		// the old proxy gone), not only when OnPhysicsStep catches the object inactive. Reachable: a dragon-level wave spawns in the
		// death notification of its last enemy (CombatController.DragonWaveClear), and an enemy of the same prefab released earlier in
		// that frame is popped again. Other switch-offs (none known for controller objects) still rely on the step poll.
		public static long QuickToggles;   // activations the step poll never saw inactive (the hole this closes); harness log line
		static readonly System.Collections.Generic.List<CharacterController> sActivated = new System.Collections.Generic.List<CharacterController>();
		public static void Activated(GameObject go)
		{
			if (go == null || sAll.Count == 0) return;
			// v8.9.1 (audit 2026-12-17): a reused list, so a pool spawn allocates nothing (every pooled effect and bullet passes here)
			go.GetComponentsInChildren(true, sActivated);
			for (int i = 0; i < sActivated.Count; i++)
			{
				CharacterController cc = sActivated[i];
				Entry e;
				if (!sById.TryGetValue(cc.GetInstanceID(), out e)) continue;
				if (!e.proxyGone)
				{
					QuickToggles++;
				}
				e.synced = false; e.recreate = true; e.proxyGone = true;
			}
		}

		// 4.2.1: isGrounded = the last move's below flag; null when Unity's own controller answers
		public static bool? IsGrounded(CharacterController cc)
		{
			Entry e;
			if (cc == null || !sById.TryGetValue(cc.GetInstanceID(), out e) || e.cct == null || !e.synced) return null;
			return (e.cct.CollisionFlags & 4u) != 0;
		}

		// ---- OnControllerColliderHit (shape hits only, as 4.2.1's ControllerHitReport) -------------------------------------------
		static FieldInfo fCtl, fCol, fPoint, fNormal, fDir, fLen, fPush;
		static bool sHitReady, sHitBroken;
		static ControllerColliderHit sHit;

		static bool PrepareHit()
		{
			if (sHitReady) return true;
			if (sHitBroken) return false;
			try
			{
				Type t = typeof(ControllerColliderHit);
				BindingFlags bf = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
				fCtl = t.GetField("m_Controller", bf); fCol = t.GetField("m_Collider", bf); fPoint = t.GetField("m_Point", bf);
				fNormal = t.GetField("m_Normal", bf); fDir = t.GetField("m_MoveDirection", bf); fLen = t.GetField("m_MoveLength", bf); fPush = t.GetField("m_Push", bf);
				if (fCtl == null || fCol == null || fPoint == null || fNormal == null) throw new MissingFieldException("ControllerColliderHit");
				sHit = (ControllerColliderHit)System.Runtime.Serialization.FormatterServices.GetUninitializedObject(t);
				sHitReady = true;
			}
			catch (Exception ex)
			{
				// second review 2026-12-02 (S4): a release build said nothing here, and the game then never received
				// OnControllerColliderHit (the skill dash hits). One error line, once, so a player log shows it.
				sHitBroken = true;
				UnityEngine.Debug.LogError("EW2U4CharacterMove: OnControllerColliderHit dispatch unavailable (" + ex.Message + ")");
			}
			return sHitReady;
		}

		static void Set(FieldInfo f, object v)
		{
			if (f == null) return;
			if (f.FieldType == typeof(int) && v is UnityEngine.Object) v = ((UnityEngine.Object)v).GetInstanceID();
			f.SetValue(sHit, v);
		}

		static void DispatchHits(Entry e, Px28Cct c)
		{
			int n = c.HitCount;
			if (n == 0) return;
			for (int i = 0; i < n; i++)
			{
				Px28Cct.Hit h = c.Hits[i];
				if (h.controller) continue;   // 4.2.1 records no controller hits
				Collider col = h.user as Collider;
				if (col == null || !PrepareHit()) continue;
				Set(fCtl, e.cc); Set(fCol, col);
				Set(fPoint, new Vector3((float)h.point.x, (float)h.point.y, (float)h.point.z));
				Set(fNormal, new Vector3(h.normal.x, h.normal.y, h.normal.z));
				Set(fDir, new Vector3(h.dir.x, h.dir.y, h.dir.z));
				Set(fLen, h.length);
				Set(fPush, 0);
				e.cc.gameObject.SendMessage("OnControllerColliderHit", sHit, SendMessageOptions.DontRequireReceiver);
			}
		}

		// ---- triangle meshes (v2): the cooked mesh as the controller reads it ---------------------------------------------------
		// Unity 4.2.1 cooked a MeshCollider's mesh at load (libunity sub_1A3760 / sub_2CAF38 / sub_1A6F60: submesh triangles in order,
		// exact-position weld, scale baked when the transform is scaled, 16-bit indices); the controller then reads the cooked
		// triangles rotated by the shape pose, relative to its position (outputMeshToStream). The cooked triangle order comes from
		// EW2Px28CookedMeshes (PhysX 2.8.3 cooking of the shipped meshes); an unknown mesh uses the source order (MeshesUnbaked).

		sealed class MeshData
		{
			public Px28Tri[] tris;     // rotated, relative to pos
			public Px28D[] mn, mx;     // world bounds per triangle
			public int count;
			public Px28D pos;
			public Vector3 snapPos; public Quaternion snapRot; public Vector3 snapScale; public Mesh snapMesh;
		}
		static readonly Dictionary<int, MeshData> sMeshes = new Dictionary<int, MeshData>();

		static MeshData GetMesh(MeshCollider mc)
		{
			Mesh m = mc.sharedMesh;
			if (m == null || !m.isReadable) return null;
			Transform t = mc.transform;
			Vector3 s = Vector3.one;
			for (Transform p = t; p != null; p = p.parent) s = Vector3.Scale(s, p.localScale);
			MeshData md;
			int id = mc.GetInstanceID();
			if (sMeshes.TryGetValue(id, out md) && md.snapMesh == m && md.snapPos == t.position && md.snapRot == t.rotation && md.snapScale == s) return md;
			Vector3[] v = m.vertices;
			EW2Px28CookedMeshes.Entry e;
			string key = m.name.Replace(' ', '_') + "|" + Bits(s.x) + Bits(s.y) + Bits(s.z);
			int[] tri;
			if (EW2Px28CookedMeshes.ByKey.TryGetValue(key, out e) && e.vertexCount == v.Length) 
			{
				tri = e.tris;
			}
			else
			{
				var all = new List<int>();
				for (int sm = 0; sm < m.subMeshCount; sm++) if (m.GetTopology(sm) == MeshTopology.Triangles) all.AddRange(m.GetTriangles(sm));
				tri = all.ToArray();
			}
			md = new MeshData();
			md.count = tri.Length / 3;
			md.tris = new Px28Tri[md.count]; md.mn = new Px28D[md.count]; md.mx = new Px28D[md.count];
			// v8.6 (capsweep421 v1.4 --player --shapes, Reports/P27/cc/player/README.md "v8.6"): the shape as 4.2.1 builds it.
			// MeshCollider::Create 0x5C5B60: a transform type other than kNoScaleTransform cooks the vertices through TransformPoints3x3
			// 0x7687B0 of Transform::CalculateTransformMatrixScaleDelta 0x716D30 (v8.5 multiplied by the product of the local scales);
			// Collider::FetchPoseFromTransform 0x5B19B0: GetPositionAndRotation 0x70F060 (v8.5: Unity 6's position and rotation), the
			// double-sum matrix, NpShape::setGlobalPose 0x140ED40 stores NxQuat(M) 0x5D4100, Shape::setShape2ActorPQ 0x1427AA0 keeps
			// NxMat33(q) 0x5AF4C0 as absPose.M (v8.5: a float fromQuat); getTriangle 0x14483F0 rotates each vertex by NxMat34::multiply
			// 0x13D40E0 (NxMat33::multiply 0xFF72B0's order, + 0: v8.5 summed x in another order).
			int nch = 0;
			for (Transform p = t; p != null; p = p.parent) nch++;
			if (sChain.Length < 10 * nch) sChain = new float[10 * nch];
			nch = 0;
			for (Transform p = t; p != null; p = p.parent, nch++)
			{
				Vector3 lp = p.localPosition, ls = p.localScale; Quaternion lq = EW2U4NavLossy.LocalRotation(p);
				int o = 10 * nch;
				sChain[o] = lp.x; sChain[o + 1] = lp.y; sChain[o + 2] = lp.z; sChain[o + 3] = lq.x; sChain[o + 4] = lq.y; sChain[o + 5] = lq.z; sChain[o + 6] = lq.w;
				sChain[o + 7] = ls.x; sChain[o + 8] = ls.y; sChain[o + 9] = ls.z;
			}
			float px, py, pz, qx, qy, qz, qw;
			PosRot421(sChain, nch, out px, out py, out pz, out qx, out qy, out qz, out qw);
			int ty = ScaleDelta421(sChain, nch, sMS);
			QuatToMat421(qx, qy, qz, qw, sM1);
			float nx, ny, nz, nw;
			MatToQuat421(sM1, out nx, out ny, out nz, out nw);
			QuatToMat421(nx, ny, nz, nw, sM2);
			md.pos = new Px28D(px, py, pz);
			for (int k = 0; k < md.count; k++)
			{
				Vector3 va = v[tri[k * 3]], vb = v[tri[k * 3 + 1]], vc = v[tri[k * 3 + 2]];
				Px28F a = Rot421(va.x, va.y, va.z, ty, sMS, sM2);
				Px28F b = Rot421(vb.x, vb.y, vb.z, ty, sMS, sM2);
				Px28F c = Rot421(vc.x, vc.y, vc.z, ty, sMS, sM2);
				md.tris[k].a = a; md.tris[k].b = b; md.tris[k].c = c;
				md.mn[k] = new Px28D((float)(px + Math.Min(a.x, Math.Min(b.x, c.x))) - 0.001, (float)(py + Math.Min(a.y, Math.Min(b.y, c.y))) - 0.001, (float)(pz + Math.Min(a.z, Math.Min(b.z, c.z))) - 0.001);
				md.mx[k] = new Px28D((float)(px + Math.Max(a.x, Math.Max(b.x, c.x))) + 0.001, (float)(py + Math.Max(a.y, Math.Max(b.y, c.y))) + 0.001, (float)(pz + Math.Max(a.z, Math.Max(b.z, c.z))) + 0.001);
			}
			md.snapMesh = m; md.snapPos = t.position; md.snapRot = t.rotation; md.snapScale = s;
			sMeshes[id] = md;
			return md;
		}

		// ---- v8.6: 4.2.1's transform math for a mesh shape (main thread only, static buffers) ---------------------------------
		// The editor's MSVC SSE2 code evaluates float expressions in double and rounds at each float variable (written here as
		// double expressions with one (float) cast); its SIMD / NxMat33 code rounds every operation (a cast on each).
		// BEGIN v8.6 helpers (Inventory/probes/glue421/capsweep421 --meshtest compiles this region offline against the replicas)
		static float[] sChain = new float[40];   // per level (0 the collider's transform, up to the root): localPosition, localRotation, localScale
		static readonly float[] sMS = new float[16], sMA = new float[16], sMB = new float[16], sMC = new float[16];

		// Transform::RecalculateTransformType 0x70BE90: 0 no scale, 1 uniform, 2 non-uniform, 6 negative
		static int TransformType421(float x, float y, float z)
		{
			float d = (float)(x - y); if (d < 0f) d = -d;
			float e = (float)(y - z); if (e < 0f) e = -e;
			if (d >= 9.99999974737875e-05f || e >= 9.99999974737875e-05f) return (double)y * x * z >= 0.0 ? 2 : 6;
			float f = (float)(x - 1f); if (f < 0f) f = -f;
			if (f >= 9.99999974737875e-05f) return x < 0f ? 6 : 1;
			return 0;
		}

		// QuaternionToMatrix 0x76A690 (column-major 4x4; the editor's invalid-quaternion warning is not reproduced)
		static void QuatToMatrix421(float qx, float qy, float qz, float qw, float[] m)
		{
			float x = (float)(qx * 2.0), y = (float)(qy * 2.0), z = (float)(qz * 2.0);
			float xx = (float)((double)qx * x), yy = (float)((double)qy * y), zz = (float)((double)qz * z);
			float xy = (float)((double)qx * y), xz = (float)((double)qx * z), yz = (float)((double)qy * z);
			float wx = (float)((double)qw * x), wy = (float)((double)qw * y), wz = (float)((double)qw * z);
			m[0] = (float)(1.0 - ((double)zz + yy)); m[1] = (float)((double)wz + xy); m[2] = (float)((double)xz - wy); m[3] = 0f;
			m[4] = (float)((double)xy - wz); m[5] = (float)(1.0 - ((double)zz + xx)); m[6] = (float)((double)wx + yz); m[7] = 0f;
			m[8] = (float)((double)wy + xz); m[9] = (float)((double)yz - wx); m[10] = (float)(1.0 - ((double)yy + xx)); m[11] = 0f;
			m[12] = 0f; m[13] = 0f; m[14] = 0f; m[15] = 1f;
		}

		// MultiplyMatrices4x4Simd 0xECAAA0 (NATIVE 0xC10AF0): o = L * R, each entry ((L1 r1 + L0 r0) + L2 r2) + L3 r3, single precision
		static void Mul44421(float[] L, float[] R, float[] o)
		{
			for (int j = 0; j < 4; j++)
				for (int i = 0; i < 4; i++)
				{
					float a = (float)((float)(L[4 + i] * R[4 * j + 1]) + (float)(L[i] * R[4 * j]));
					a = (float)(a + (float)(L[8 + i] * R[4 * j + 2]));
					o[4 * j + i] = (float)((float)(L[12 + i] * R[4 * j + 3]) + a);
				}
		}

		// Transform::GetPositionAndRotation 0x70F060 over the chain (chain[0] the collider's transform)
		static void PosRot421(float[] ch, int n, out float px, out float py, out float pz, out float rx, out float ry, out float rz, out float rw)
		{
			px = ch[0]; py = ch[1]; pz = ch[2]; rx = ch[3]; ry = ch[4]; rz = ch[5]; rw = ch[6];
			for (int i = 1; i < n; i++)
			{
				int b = 10 * i;
				float sx = (float)(ch[b + 7] * px), sy = (float)(ch[b + 8] * py), sz = (float)(ch[b + 9] * pz);
				float qx = ch[b + 3], qy = ch[b + 4], qz = ch[b + 5], qw = ch[b + 6];
				float x2 = (float)(qx * 2.0), y2 = (float)(qy * 2.0), z2 = (float)(qz * 2.0);
				float xx = (float)((double)qx * x2), yy = (float)((double)qy * y2), zz = (float)((double)qz * z2);
				float xy = (float)((double)qx * y2), xz = (float)((double)qx * z2), yz = (float)((double)qy * z2);
				float wx = (float)((double)qw * x2), wz = (float)((double)qw * z2), wy = (float)((double)qw * y2);
				float ox = (float)((1.0 - ((double)zz + yy)) * sx + ((double)xy - wz) * sy + ((double)wy + xz) * sz);
				float oy = (float)((1.0 - ((double)zz + xx)) * sy + ((double)wz + xy) * sx + ((double)yz - wx) * sz);
				float oz = (float)(((double)xz - wy) * sx + ((double)wx + yz) * sy + (1.0 - ((double)yy + xx)) * sz);
				px = (float)(ch[b] + ox); py = (float)(ch[b + 1] + oy); pz = (float)(ch[b + 2] + oz);
				float x = rx, y = ry, z = rz, w = rw;
				rx = (float)((double)qw * x + (double)qx * w + (double)qy * z - (double)qz * y);
				ry = (float)((double)qy * w + (double)qw * y + (double)qz * x - (double)qx * z);
				rz = (float)((double)qz * w + (double)qw * z + (double)qx * y - (double)qy * x);
				rw = (float)((double)qw * w - (double)qx * x - (double)qy * y - (double)qz * z);
			}
		}

		// Transform::CalculateTransformMatrixScaleDelta 0x716D30: CalculateTransformMatrix 0x716360 (root first: Matrix4x4f::SetTRS
		// 0x766300 for a scaled node, SetTR 0x7662D0 otherwise, MultiplyMatrices4x4Simd), then SetTRInverse 0x766430 of
		// GetPositionAndRotation times it, translation cleared (the identity when the chain has no scale); returns the type
		static int ScaleDelta421(float[] ch, int nch, float[] o)
		{
			int ty = 0; bool have = false;
			for (int n = nch - 1; n >= 0; n--)
			{
				int b = 10 * n;
				float sx = ch[b + 7], sy = ch[b + 8], sz = ch[b + 9];
				int it = TransformType421(sx, sy, sz);
				QuatToMatrix421(ch[b + 3], ch[b + 4], ch[b + 5], ch[b + 6], sMA);
				if (it != 0)
				{
					sMA[0] = (float)(sx * sMA[0]); sMA[1] = (float)(sx * sMA[1]); sMA[2] = (float)(sMA[2] * sx);
					sMA[4] = (float)(sy * sMA[4]); sMA[5] = (float)(sMA[5] * sy); sMA[6] = (float)(sMA[6] * sy);
					sMA[8] = (float)(sMA[8] * sz); sMA[9] = (float)(sz * sMA[9]); sMA[10] = (float)(sMA[10] * sz);
				}
				sMA[12] = ch[b]; sMA[13] = ch[b + 1]; sMA[14] = ch[b + 2];
				if (!have) { Array.Copy(sMA, sMB, 16); have = true; }
				else { Mul44421(sMB, sMA, sMC); Array.Copy(sMC, sMB, 16); }
				ty |= it;
				if ((ty & 2) != 0) ty &= ~1;
			}
			if ((ty & 3) == 0)
			{
				for (int i = 0; i < 16; i++) o[i] = (i % 5 == 0) ? 1f : 0f;
				return ty;
			}
			float px, py, pz, qx, qy, qz, qw;
			PosRot421(ch, nch, out px, out py, out pz, out qx, out qy, out qz, out qw);
			QuatToMatrix421(-qx, -qy, -qz, qw, sMA);
			float vx = -px, vy = -py, vz = -pz;
			float t12 = (float)((double)sMA[4] * vy + (double)sMA[0] * vx + (double)sMA[8] * vz + sMA[12]);
			float t13 = (float)((double)sMA[5] * vy + (double)sMA[1] * vx + (double)sMA[9] * vz + sMA[13]);
			float t14 = (float)((double)sMA[6] * vy + (double)sMA[2] * vx + (double)sMA[10] * vz + sMA[14]);
			float t15 = (float)((double)sMA[7] * vy + (double)sMA[3] * vx + (double)sMA[11] * vz + sMA[15]);
			sMA[12] = t12; sMA[13] = t13; sMA[14] = t14; sMA[15] = t15;
			Mul44421(sMA, sMB, o);
			o[12] = 0f; o[13] = 0f; o[14] = 0f;
			return ty;
		}

		// one source vertex: cooked (TransformPoints3x3 0x7687B0 of the scale delta when the type is not kNoScaleTransform), then
		// rotated by absPose.M (NxMat33::multiply 0xFF72B0, row-major r, single precision) plus NxMat34::multiply's zero translation
		static Px28F Rot421(float x, float y, float z, int ty, float[] sm, float[] r)
		{
			if (ty != 0)
			{
				float cx = (float)((double)x * sm[0] + (double)y * sm[4] + (double)z * sm[8]);
				float cy = (float)((double)x * sm[1] + (double)y * sm[5] + (double)z * sm[9]);
				float cz = (float)((double)y * sm[6] + (double)x * sm[2] + (double)z * sm[10]);
				x = cx; y = cy; z = cz;
			}
			float ox = (float)((float)((float)(r[1] * y) + (float)(r[2] * z)) + (float)(r[0] * x));
			float oy = (float)((float)((float)(r[3] * x) + (float)(r[4] * y)) + (float)(r[5] * z));
			float oz = (float)((float)((float)(r[6] * x) + (float)(r[7] * y)) + (float)(r[8] * z));
			// + 0 (the identity pose's translation): -0 becomes +0, everything else unchanged (written as a test: no compiler folds it)
			return new Px28F(ox == 0f ? 0f : ox, oy == 0f ? 0f : oy, oz == 0f ? 0f : oz);
		}
		// END v8.6 helpers

		// ---- v8.7: 4.2.1's pose of a box on a rigidbody (main thread only, static buffers) ------------------------------------
		// BEGIN v8.7 helpers (Inventory/probes/glue421/capsweep421 --bodytest compiles this region offline against the replicas)
		static readonly float[] sBA = new float[16], sBB = new float[16], sBC = new float[16], sBL = new float[9], sBW = new float[9];
		static float[] sBChain = new float[40];

		// Transform::TransformPoint 0x710E70 over the chain (level 0 first, as EW2U4CharacterMove.U4TransformPoint)
		static void TransformPoint421(float[] ch, int n, ref float px, ref float py, ref float pz)
		{
			for (int i = 0; i < n; i++)
			{
				int b = 10 * i;
				float qx = ch[b + 3], qy = ch[b + 4], qz = ch[b + 5], qw = ch[b + 6];
				float sx = (float)(px * ch[b + 7]), sy = (float)(py * ch[b + 8]), sz = (float)(pz * ch[b + 9]);
				float x2 = (float)(qx * 2f), y2 = (float)(qy * 2f), z2 = (float)(qz * 2f);
				float xx = (float)(qx * x2), yy = (float)(qy * y2), zz = (float)(qz * z2), xy = (float)(qx * y2), xz = (float)(qx * z2), yz = (float)(qy * z2);
				float wx = (float)(qw * x2), wy = (float)(qw * y2), wz = (float)(qw * z2);
				double rx = (1.0 - ((double)zz + yy)) * sx + ((double)xy - wz) * sy;
				rx = rx + ((double)wy + xz) * sz;
				double ry = (1.0 - ((double)zz + xx)) * sy + ((double)wz + xy) * sx;
				ry = ry + ((double)yz - wx) * sz;
				double rz = ((double)wx + yz) * sy + ((double)xz - wy) * sx;
				rz = rz + (1.0 - ((double)yy + xx)) * sz;
				px = (float)((float)rx + ch[b]); py = (float)((float)ry + ch[b + 1]); pz = (float)((float)rz + ch[b + 2]);
			}
		}

		// the shape-in-actor pose: GetRelativeToParentPositionAndRotationUtility 0x5AFC80 of the collider (chain level 0) relative to
		// the body's transform (level bl), then NpShape::setLocalPose 0x140EA80 (body case: t and NxQuat(M) 0x5D4100) -> local[0..6]
		// = lpx lpy lpz lqx lqy lqz lqw
		static void BodyLocal421(float[] ch, int n, int bl, float cx, float cy, float cz, float[] local)
		{
			float px = cx, py = cy, pz = cz;
			TransformPoint421(ch, n, ref px, ref py, ref pz);
			float wx, wy, wz, qx, qy, qz, qw;
			PosRot421(ch, n, out wx, out wy, out wz, out qx, out qy, out qz, out qw);
			QuatToMatrix421(qx, qy, qz, qw, sBA);                       // SetTR 0x7662D0: the child matrix
			sBA[12] = px; sBA[13] = py; sBA[14] = pz;
			float[] bch = ch;
			if (bl > 0)
			{
				if (sBChain.Length < 10 * (n - bl)) sBChain = new float[10 * (n - bl)];
				Array.Copy(ch, 10 * bl, sBChain, 0, 10 * (n - bl));
				bch = sBChain;
			}
			float bx, by, bz, bqx, bqy, bqz, bqw;
			PosRot421(bch, n - bl, out bx, out by, out bz, out bqx, out bqy, out bqz, out bqw);
			QuatToMatrix421(-bqx, -bqy, -bqz, bqw, sBB);                // GetWorldToLocalMatrixNoScale 0x716EA0: SetTRInverse 0x766430
			float vx = -bx, vy = -by, vz = -bz;
			float t12 = (float)((double)sBB[4] * vy + (double)sBB[0] * vx + (double)sBB[8] * vz + sBB[12]);
			float t13 = (float)((double)sBB[5] * vy + (double)sBB[1] * vx + (double)sBB[9] * vz + sBB[13]);
			float t14 = (float)((double)sBB[6] * vy + (double)sBB[2] * vx + (double)sBB[10] * vz + sBB[14]);
			float t15 = (float)((double)sBB[7] * vy + (double)sBB[3] * vx + (double)sBB[11] * vz + sBB[15]);
			sBB[12] = t12; sBB[13] = t13; sBB[14] = t14; sBB[15] = t15;
			Mul44421(sBB, sBA, sBC);
			// FinalizeCreate / TransformChanged copy the column-major matrix into the row-major NxMat34
			sBL[0] = sBC[0]; sBL[1] = sBC[4]; sBL[2] = sBC[8]; sBL[3] = sBC[1]; sBL[4] = sBC[5]; sBL[5] = sBC[9]; sBL[6] = sBC[2]; sBL[7] = sBC[6]; sBL[8] = sBC[10];
			float lx, ly, lz, lw;
			MatToQuat421(sBL, out lx, out ly, out lz, out lw);
			local[0] = sBC[12]; local[1] = sBC[13]; local[2] = sBC[14]; local[3] = lx; local[4] = ly; local[5] = lz; local[6] = lw;
		}

		// NpBoxShape::getWorldOBB 0x1435300: NxMat34::multiply 0x13F2660 (actor = NxMat33(q) 0x5AF4C0, p; local = NxMat33(lq), lp):
		// rot = NxMat33::multiply 0x13CA590, centre = NxMat33 * lp 0xFF72B0 + p; rot row-major into m[0..8], centre into m[9..11]
		static void BodyWorld421(float apx, float apy, float apz, float aqx, float aqy, float aqz, float aqw, float[] local, float[] m)
		{
			QuatToMat421(aqx, aqy, aqz, aqw, sBW);
			QuatToMat421(local[3], local[4], local[5], local[6], sBL);
			for (int i = 0; i < 3; i++)
				for (int j = 0; j < 3; j++)
					m[3 * i + j] = (float)((float)((float)(sBW[3 * i] * sBL[j]) + (float)(sBW[3 * i + 1] * sBL[3 + j])) + (float)(sBW[3 * i + 2] * sBL[6 + j]));
			float x = local[0], y = local[1], z = local[2];
			float ox = (float)((float)((float)(sBW[1] * y) + (float)(sBW[2] * z)) + (float)(sBW[0] * x));
			float oy = (float)((float)((float)(sBW[3] * x) + (float)(sBW[4] * y)) + (float)(sBW[5] * z));
			float oz = (float)((float)((float)(sBW[6] * x) + (float)(sBW[7] * y)) + (float)(sBW[8] * z));
			m[9] = (float)(ox + apx); m[10] = (float)(oy + apy); m[11] = (float)(oz + apz);
		}
		// END v8.7 helpers

		// v8.7: the local pose each noted body box got at its last transform write (by collider instance id)
		public static bool BodyPose421 = true;   // false: v8.6's float fromQuat of the transform (harness switch -ew2ccbody off, EW2Pilot)
		static readonly Dictionary<int, float[]> sBodyLocal = new Dictionary<int, float[]>();
		static readonly float[] sBodyNow = new float[7], sBodyM = new float[12];

		static int FillChain(Transform t)
		{
			int nch = 0;
			for (Transform p = t; p != null; p = p.parent) nch++;
			if (sChain.Length < 10 * nch) sChain = new float[10 * nch];
			nch = 0;
			for (Transform p = t; p != null; p = p.parent, nch++)
			{
				Vector3 lp = p.localPosition, ls = p.localScale; Quaternion lq = EW2U4NavLossy.LocalRotation(p);
				int o = 10 * nch;
				sChain[o] = lp.x; sChain[o + 1] = lp.y; sChain[o + 2] = lp.z; sChain[o + 3] = lq.x; sChain[o + 4] = lq.y; sChain[o + 5] = lq.z; sChain[o + 6] = lq.w;
				sChain[o + 7] = ls.x; sChain[o + 8] = ls.y; sChain[o + 9] = ls.z;
			}
			return nch;
		}

		static bool BodyLocalNow(BoxCollider b, Rigidbody rb, float[] local)
		{
			Transform t = b.transform, bt = rb.transform;
			int nch = FillChain(t), bl = 0;
			for (Transform p = t; p != null && p != bt; p = p.parent) bl++;
			if (bl >= nch) return false;
			Vector3 c = b.center;
			BodyLocal421(sChain, nch, bl, c.x, c.y, c.z, local);
			return true;
		}

		// a transform write reached this body box (4.2.1 resets its shape-in-actor pose there): EW2U4LootDrop.Attach for every drop
		public static void NoteBodyShape(BoxCollider b)
		{
			if (b == null) return;
			Rigidbody rb = b.attachedRigidbody;
			if (rb == null) return;
			float[] l = new float[7];
			if (!BodyLocalNow(b, rb, l)) return;
			if (sBodyLocal.Count > 4096) sBodyLocal.Clear();   // drops are short-lived; a cleared entry is posed from its transform
			sBodyLocal[b.GetInstanceID()] = l;
		}

		// v8.5: 4.2.1's static-box pose helpers (see GatherShapes); static buffers, main thread only
		static readonly float[] sM1 = new float[9], sM2 = new float[9], sM3 = new float[9];
		// Collider::FetchPoseFromTransformUtility 0x5B1670 and NxMat33(const NxQuat&) 0x5AF4C0 (identical): terms in double, one rounding
		static void QuatToMat421(float x, float y, float z, float w, float[] m)
		{
			double zz = (double)z * z * 2.0, yy = (double)y * y * 2.0, xx = (double)x * x * 2.0;
			double yx = (double)y * x * 2.0, zw = (double)z * w * 2.0, zx = (double)z * x * 2.0, yw = (double)y * w * 2.0, zy = (double)z * y * 2.0, wx = (double)w * x * 2.0;
			m[0] = (float)(1.0 - yy - zz); m[1] = (float)(yx - zw); m[2] = (float)(yw + zx);
			m[3] = (float)(zw + yx); m[4] = (float)(1.0 - xx - zz); m[5] = (float)(zy - wx);
			m[6] = (float)(zx - yw); m[7] = (float)(wx + zy); m[8] = (float)(1.0 - xx - yy);
		}
		// NxQuat::NxQuat(const NxMat33&) 0x5D4100
		static void MatToQuat421(float[] m, out float qx, out float qy, out float qz, out float qw)
		{
			double s01 = (double)m[0] + m[4];
			float tr = (float)(m[8] + s01), s, k;
			if (!(tr < 0f)) { s = (float)Math.Sqrt((float)(tr + 1.0)); qw = (float)(s * 0.5); k = (float)(0.5 / s);
				qx = (float)(((double)m[7] - m[5]) * k); qy = (float)(((double)m[2] - m[6]) * k); qz = (float)(((double)m[3] - m[1]) * k); return; }
			int i = m[4] > m[0] ? 1 : 0; if (m[8] > (i == 1 ? m[4] : m[0])) i = 2;
			if (i == 0) { s = (float)Math.Sqrt((float)(((double)m[0] - ((double)m[8] + m[4])) + 1.0)); qx = (float)(s * 0.5); k = (float)(0.5 / s);
				qy = (float)(((double)m[3] + m[1]) * k); qz = (float)(((double)m[6] + m[2]) * k); qw = (float)(((double)m[7] - m[5]) * k); }
			else if (i == 1) { s = (float)Math.Sqrt((float)(((double)m[4] - ((double)m[8] + m[0])) + 1.0)); qy = (float)(s * 0.5); k = (float)(0.5 / s);
				qx = (float)(((double)m[3] + m[1]) * k); qz = (float)(((double)m[7] + m[5]) * k); qw = (float)(((double)m[2] - m[6]) * k); }
			else { s = (float)Math.Sqrt((float)(((double)m[8] - s01) + 1.0)); qz = (float)(s * 0.5); k = (float)(0.5 / s);
				qx = (float)(((double)m[6] + m[2]) * k); qy = (float)(((double)m[7] + m[5]) * k); qw = (float)(((double)m[3] - m[1]) * k); }
		}
		// NxMat33::multiplyTransposeLeft 0x13F9110 / multiply 0x13CA590 by the identity: only a zero's sign changes
		static bool NegBit(float v) { return (BitConverter.SingleToInt32Bits(v) & int.MinValue) != 0; }
		static void IdentMul(float[] a, float[] o)
		{
			for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++)
			{
				float v = a[3 * i + j];
				if (v != 0f) { o[3 * i + j] = v; continue; }
				bool neg = NegBit(v); for (int r = 0; r < 3; r++) if (r != i && !NegBit(a[3 * r + j])) neg = false;
				o[3 * i + j] = neg ? -0f : 0f;
			}
		}

		static string Bits(float f) { return BitConverter.ToInt32(BitConverter.GetBytes(f), 0).ToString("X8"); }

		// ---- the world as 2.8's FindTouchedGeometry / FindTouchedCCTs see it -----------------------------------------------------
		sealed class World : IPx28CctWorld
		{
			Entry mMover;
			CharacterController mCc;
			int mMask;
			Collider[] mBuf = new Collider[128];   // v8.9.1: grows when a query fills it (audit 2026-12-17)
			int mN;
			Px28D mQMin, mQMax;
			bool mHave;
			static readonly int[] sMasks = new int[32];
			static readonly bool[] sMaskReady = new bool[32];

			public void Begin(Entry mover, CharacterController cc)
			{
				mMover = mover; mCc = cc; mHave = false;
				int l = cc.gameObject.layer;
				if (!sMaskReady[l])
				{
					int m = 0;
					for (int i = 0; i < 32; i++) if (!Physics.GetIgnoreLayerCollision(l, i)) m |= 1 << i;
					sMasks[l] = m; sMaskReady[l] = true;
				}
				mMask = sMasks[l];
			}

			void Query(Px28D min, Px28D max)
			{
				if (mHave && mQMin.x == min.x && mQMin.y == min.y && mQMin.z == min.z && mQMax.x == max.x && mQMax.y == max.y && mQMax.z == max.z) return;
				Vector3 c = new Vector3((float)((min.x + max.x) * 0.5), (float)((min.y + max.y) * 0.5), (float)((min.z + max.z) * 0.5));
				Vector3 h = new Vector3((float)((max.x - min.x) * 0.5), (float)((max.y - min.y) * 0.5), (float)((max.z - min.z) * 0.5));
				mN = Physics.OverlapBoxNonAlloc(c, h, mBuf, Quaternion.identity, mMask, QueryTriggerInteraction.Ignore);
				while (mN == mBuf.Length && mBuf.Length < 4096)   // v8.9.1: release players truncated silently at 128; query again with room
				{
					mBuf = new Collider[mBuf.Length * 2];
					mN = Physics.OverlapBoxNonAlloc(c, h, mBuf, Quaternion.identity, mMask, QueryTriggerInteraction.Ignore);
				}
				mQMin = min; mQMax = max; mHave = true;
			}

			public void GatherShapes(Px28Cct mover, Px28D min, Px28D max, Px28D origin, bool statics)
			{
				Query(min, max);
				for (int i = 0; i < mN; i++)
				{
					Collider col = mBuf[i];
					if (col == null || col is CharacterController) continue;   // controllers' own actors ('CCTS')
					if ((col.attachedRigidbody == null) != statics) continue;
					if (Physics.GetIgnoreCollision(mCc, col)) continue;
					if (StepScene && !statics && !StepBoundsOverlap(col, min, max)) continue;   // v6: found by its bounds at the last step
					if (StepScene && col is CapsuleCollider) { AddCapsuleCollider(mover, (CapsuleCollider)col); continue; }   // v6
					MeshCollider mc = col as MeshCollider;
					if (mc != null && !mc.convex)
					{
						MeshData md = GetMesh(mc);
						if (md == null) { mover.ReportUnsupported(); continue; }
						mover.BeginMesh(col);
						for (int k = 0; k < md.count; k++)
							if (!(md.mx[k].x < min.x || md.mn[k].x > max.x || md.mx[k].y < min.y || md.mn[k].y > max.y || md.mx[k].z < min.z || md.mn[k].z > max.z))
								mover.AddMeshTriangle(md.tris[k].a, md.tris[k].b, md.tris[k].c, md.pos);
						mover.EndMesh();
						continue;
					}
					SphereCollider sph = col as SphereCollider;
					if (sph != null)
					{
						// getWorldSphere: centre through the pose, radius by the largest absolute scale (Unity 4 sphere shapes)
						Transform st = sph.transform; Vector3 ls = st.lossyScale;
						Vector3 sc = st.TransformPoint(sph.center);
						mover.AddSphere(col, new Px28D(sc.x, sc.y, sc.z), (float)(sph.radius * Mathf.Max(Mathf.Abs(ls.x), Mathf.Max(Mathf.Abs(ls.y), Mathf.Abs(ls.z)))));
						continue;
					}
					BoxCollider b = col as BoxCollider;
					if (b == null) { mover.ReportUnsupported(); continue; }
					Transform t = b.transform;
					Vector3 wc = t.TransformPoint(b.center);
					// v8.1: 4.2.1's box dimensions, BoxCollider::GetGlobalExtents 0x59C370: |(size * GetWorldScaleLossy) * 0.5| (v8 used Unity 6's
					// lossyScale, 1-2 ulps off on turned level boxes: ccplayer_boxes, 10 of 227 boxes, the stairs among them)
					Vector3 s = EW2U4NavLossy.Of(t), bs = b.size;
					float bx = (float)(bs.x * s.x), by = (float)(bs.y * s.y), bz = (float)(bs.z * s.z);
					// v8.4 (review K2): 4.2.1 negates only when 0 > v (0x59C444 comiss 0,v; jbe; xorps): -0 stays -0, NaN stays NaN
					float hx = (float)(bx * 0.5f), hy = (float)(by * 0.5f), hz = (float)(bz * 0.5f);
					Px28F e = new Px28F(0f > hx ? -hx : hx, 0f > hy ? -hy : hy, 0f > hz ? -hz : hz);
					if (statics)
					{
						// v8.5 (2026-11-26, the stairs' 1-ulp residuals, capsweep421 v1.3 --player): a static box's pose as 4.2.1 builds it.
						// Collider::FetchPoseFromTransformUtility 0x5B1670 (double-sum matrix), NpShape::setGlobalPose 0x140ED40 stores
						// NxQuat(M) 0x5D4100, getLocalPose 0x140E300 rebuilds NxMat33(q) 0x5AF4C0 and multiplyInverseRTLeft 0x13F9380 by the
						// identity actor pose, getWorldOBB 0x1435300 multiplies by it again (only zero signs change), centre t + 0. With it the
						// editor's MoveCharacter and Px28Cct.Move agree on every judged move and equal 4.2.1 on 1,150 / 1,150 pure-chain moves
						// (stairs 100 / 100); the float fromQuat it replaces differs from 4.2.1's chain on 69 of 227 level boxes.
						Quaternion q = t.rotation; float qx, qy, qz, qw;
						QuatToMat421(q.x, q.y, q.z, q.w, sM1);
						MatToQuat421(sM1, out qx, out qy, out qz, out qw);
						QuatToMat421(qx, qy, qz, qw, sM2);
						IdentMul(sM2, sM3); IdentMul(sM3, sM2);
						mover.AddBox(col, new Px28D(wc.x == 0f ? 0f : wc.x, wc.y == 0f ? 0f : wc.y, wc.z == 0f ? 0f : wc.z), e,
							sM2[0], sM2[1], sM2[2], sM2[3], sM2[4], sM2[5], sM2[6], sM2[7], sM2[8]);
					}
					else if (BodyPose421)
					{
						// v8.7: a box on a rigidbody as 4.2.1 builds it (see the header): actor pose x the noted shape-in-actor pose
						Rigidbody rb = col.attachedRigidbody;
						float[] l;
						if (sBodyLocal.TryGetValue(col.GetInstanceID(), out l))
						{
						}
						else if (BodyLocalNow(b, rb, sBodyNow)) l = sBodyNow;
						if (l != null)
						{
							int nb = FillChain(rb.transform);
							float ax, ay, az, aqx, aqy, aqz, aqw;
							PosRot421(sChain, nb, out ax, out ay, out az, out aqx, out aqy, out aqz, out aqw);
							BodyWorld421(ax, ay, az, aqx, aqy, aqz, aqw, l, sBodyM);
							mover.AddBox(col, new Px28D(sBodyM[9], sBodyM[10], sBodyM[11]), e,
								sBodyM[0], sBodyM[1], sBodyM[2], sBodyM[3], sBodyM[4], sBodyM[5], sBodyM[6], sBodyM[7], sBodyM[8]);
							continue;
						}
						AddBodyBoxFloat(mover, col, t, wc, e);
					}
					else AddBodyBoxFloat(mover, col, t, wc, e);
				}
				if (!statics && StepScene) GatherProxies(mover, min, max);
				if (!statics) mHave = false;   // the next move queries the dynamics again
			}

			// v8.6's body box (v8.7: kept as the -ew2ccbody off control): Unity 6's TransformPoint(center) and a float fromQuat
			static void AddBodyBoxFloat(Px28Cct mover, Collider col, Transform t, Vector3 wc, Px28F e)
			{
					{
						// a box on a rigidbody: v8.4's float fromQuat (v8.7: the control arm)
						Quaternion q = t.rotation;
						float x = q.x, y = q.y, z = q.z, w = q.w;
						// NxMat33::fromQuat
						mover.AddBox(col, new Px28D(wc.x, wc.y, wc.z), e,
							(float)((float)(1f - (float)((float)(y * y) * 2f)) - (float)((float)(z * z) * 2f)), (float)((float)((float)(x * y) * 2f) - (float)((float)(w * z) * 2f)), (float)((float)((float)(x * z) * 2f) + (float)((float)(w * y) * 2f)),
							(float)((float)((float)(x * y) * 2f) + (float)((float)(w * z) * 2f)), (float)((float)(1f - (float)((float)(x * x) * 2f)) - (float)((float)(z * z) * 2f)), (float)((float)((float)(y * z) * 2f) - (float)((float)(w * x) * 2f)),
							(float)((float)((float)(x * z) * 2f) - (float)((float)(w * y) * 2f)), (float)((float)((float)(y * z) * 2f) + (float)((float)(w * x) * 2f)), (float)((float)(1f - (float)((float)(x * x) * 2f)) - (float)((float)(y * y) * 2f)));
					}
			}

			// v6: a kinematic body is found by 2.8's scene query through its broad-phase bounds of the last step (Unity 4.2.1 moves a
			// kinematic body set by its transform with setGlobalPose: swept at the new pose, queried at the old bounds until the next
			// step). First seen without a snapshot: taken as current.
			static bool StepBoundsOverlap(Collider col, Px28D min, Px28D max)
			{
				Rigidbody rb = col.attachedRigidbody;
				if (rb == null || !rb.isKinematic) return true;
				Snap s = Track(col);
				Vector3 now = col.transform.position;
				if (!s.has) { s.pos = now; s.has = true; }
				Bounds b = col.bounds;
				Vector3 c = b.center + (s.pos - now), e = b.extents;
				return !((float)(c.x + e.x) < min.x || (float)(c.x - e.x) > max.x || (float)(c.y + e.y) < min.y || (float)(c.y - e.y) > max.y || (float)(c.z + e.z) < min.z || (float)(c.z - e.z) > max.z);
			}

			// v6: a scene capsule (the world segment; radius by the larger cross-axis scale, as Unity sizes the PhysX capsule)
			static void AddCapsuleCollider(Px28Cct mover, CapsuleCollider k)
			{
				Transform t = k.transform;
				Vector3 s = t.lossyScale;
				int d = k.direction;
				float sa = Mathf.Abs(d == 0 ? s.x : d == 1 ? s.y : s.z);
				float sr = d == 0 ? Mathf.Max(Mathf.Abs(s.y), Mathf.Abs(s.z)) : d == 1 ? Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.z)) : Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.y));
				float r = (float)(k.radius * sr), half = Mathf.Max(0f, (float)((float)((float)(k.height * sa) * 0.5f) - r));
				Vector3 c = t.TransformPoint(k.center);
				Vector3 ax = t.rotation * (d == 0 ? Vector3.right : d == 1 ? Vector3.up : Vector3.forward);
				Vector3 a = c - ax * half, b = c + ax * half;
				mover.AddCapsule(k, new Px28D(a.x, a.y, a.z), new Px28D(b.x, b.y, b.z), r);
			}

			// v6: every other controller's kinematic proxy capsule (0.8 r, 0.8 cylinder height, at its centre of the last step), a scene
			// capsule in 4.2.1 (its 'CCTS' user data replaced); filtered like a shape of the controller's layer (activeGroups) and by
			// IgnoreCollision; the mover's own proxy is never touched
			void GatherProxies(Px28Cct mover, Px28D min, Px28D max)
			{
				int ml = mCc.gameObject.layer;
				for (int i = 0; i < sAll.Count; i++)
				{
					Entry o = sAll[i];
					if (o == mMover || !o.hasProxy) continue;
					CharacterController cc = o.cc;
					if (cc == null || !cc.enabled || !cc.gameObject.activeInHierarchy) continue;
					if (Physics.GetIgnoreLayerCollision(ml, cc.gameObject.layer) || Physics.GetIgnoreCollision(mCc, cc)) continue;
					float r, ch; ShapeOf(cc, out r, out ch);   // v8: the extents 2.8 holds
					float pr = (float)(r * 0.8f), ph = (float)(ch * 0.8f), hh = (float)(ph * 0.5f);
					Vector3 p = Proxy(o);   // v8.8
					if ((float)(p.x + pr) < min.x || (float)(p.x - pr) > max.x || (float)((float)(p.y + hh) + pr) < min.y || (float)((float)(p.y - hh) - pr) > max.y || (float)(p.z + pr) < min.z || (float)(p.z - pr) > max.z) continue;
					mover.AddCapsule(cc, new Px28D(p.x, (float)(p.y - hh), p.z), new Px28D(p.x, (float)(p.y + hh), p.z), pr);
				}
			}

			public void GatherControllers(Px28Cct mover)
			{
				for (int i = 0; i < sAll.Count; i++)
				{
					Entry o = sAll[i];
					if (o == mMover) continue;
					CharacterController cc = o.cc;
					if (cc == null || !cc.enabled || !cc.gameObject.activeInHierarchy) continue;
					if (Physics.GetIgnoreCollision(mCc, cc)) continue;
					// v5: the layer matrix is honoured for controller pairs too: 4.2.1 lets two player-layer (8 vs 8, ignored in the
					// shipped matrix) controllers pass through each other (probe v4 PUSH PLAYER cc walk: 4.2.1 2.00 m, emulator before
					// v5 0.70 m). Unchanged for the wide enemies: layer 9 collides with every controller layer (0, 8, 9, 26).
					if (Physics.GetIgnoreLayerCollision(mCc.gameObject.layer, cc.gameObject.layer)) continue;
					float r, ch; ShapeOf(cc, out r, out ch);   // v8: the extents 2.8 holds
					Px28D p;
					if (StillSynced(o)) p = o.cct.Position;   // v8: exact compare (Unity's Vector3 == is approximate)
					else { Vector3 wc = WorldCenter(cc, o.tr); p = new Px28D(wc.x, wc.y, wc.z); }
					mover.AddController(cc, p, r, ch);
				}
			}
		}
	}
}
