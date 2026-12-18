// CD-029 (COMPAT_DEBT.md, 2026-11-10; KB topic 27 L-SYS-01/02): runs a loot drop's contacts with the level's static boxes the way Unity
// 4.2.1 (PhysX 2.8.3) did, through Px28Drop (EW2Px28Drop.cs; validated against the real PhysX 2.8.3 libraries and 4.2.1 itself on 2,000
// probe cases: Reports/P27/drop/README.md). Unity 6 keeps the body (dynamic, so its other contacts - the player, moving bodies - stay
// Unity 6's) but no longer touches the static boxes: each one near the drop is ignored for the drop's collider, gravity is off, and every
// FixedUpdate hands Unity 6 the emulated step as the velocity that moves the root exactly there. When Unity 6's own step moved the body
// elsewhere (a contact it still owns), the emulation takes that result over.
// Statics emulated: non-trigger BoxColliders without a Rigidbody on the layers loot collides with (plane 12, airWall 23); EW2's scenes
// have 712 + 271 of them and no other static shape on those layers (5 dragon-part spheres on plane stay Unity 6's).
// v1.2 (2026-11-17, KB L-SYS-31, Reports/LSYS31/drops_fix/README.md): KINEMATIC boxes too - non-trigger BoxColliders on a kinematic
// Rigidbody on a layer the drop collides with (the player's 0.6 x 1.8 x 0.6 box): Unity 6 ignores them for the drop's collider and they
// join the emulated step with the statics, so a drop squeezed between the player and the ground is solved as PhysX 2.8.3 solved it (one
// solver for both contacts) instead of Unity 6 pushing it out of the player through the ignored ground. A sleeping drop wakes when a
// touching kinematic box appeared or moved (4.2.1 wakes it on the kinematic body's teleport). The controllers' own shapes stay Unity 6's.
using System.Collections.Generic;
using Glu.EngineCompat;
using UnityEngine;

public sealed class EW2U4LootDropBody : MonoBehaviour
{
	const int StaticMask = (1 << 12) | (1 << 23);
	int _kinMask;   // v1.2: the drop layer's collision row (kinematic partner boxes)
	readonly Dictionary<BoxCollider, Px28Box> _kinPrev = new Dictionary<BoxCollider, Px28Box>();   // touching kinematic boxes at the last step
	readonly List<BoxCollider> _kinNow = new List<BoxCollider>();
	const float Skin = 0.01f;   // PhysX 2.8 skin width (Unity 4: minPenetrationForPenalty); bounds margin of the pair test


	Rigidbody _rb;
	BoxCollider _box;
	Px28Drop _d;
	Vector3 _off;            // root -> box centre (= mass centre), world; rotation frozen
	Vector3 _predRoot, _vSet;
	bool _primed;
	int _steps;
	readonly Dictionary<BoxCollider, Px28Drop.Pair> _pairs = new Dictionary<BoxCollider, Px28Drop.Pair>();
	readonly Dictionary<BoxCollider, int> _born = new Dictionary<BoxCollider, int>();   // step at which each live pair appeared
	System.Comparison<BoxCollider> _byBorn;
	// pair order: the pair that appeared later first, then ascending instance id (see Step)
	int ByBorn(BoxCollider a, BoxCollider b) { int c0 = _born[b].CompareTo(_born[a]); return c0 != 0 ? c0 : a.GetInstanceID().CompareTo(b.GetInstanceID()); }
	readonly List<BoxCollider> _gone = new List<BoxCollider>();
	readonly HashSet<Collider> _ignored = new HashSet<Collider>();
	readonly List<Px28Drop.Pair> _now = new List<Px28Drop.Pair>();
	readonly List<BoxCollider> _nowCols = new List<BoxCollider>();
	readonly Collider[] _hits = new Collider[64];

	static Px28V P(Vector3 v) { return new Px28V(v.x, v.y, v.z); }
	static Vector3 V(Px28V v) { return new Vector3(v.x, v.y, v.z); }
	static Vector3 Abs(Vector3 v) { return new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z)); }

	// the shipped drop body: a Rigidbody on the root with rotation frozen and exactly one solid collider, a BoxCollider on that object
	public static bool Setup(GameObject drop, Vector3 velocity)
	{
		Rigidbody rb = drop != null ? drop.GetComponent<Rigidbody>() : null;
		BoxCollider box = null; int solid = 0;
		if (rb != null)
			foreach (Collider c in drop.GetComponentsInChildren<Collider>(true))
				if (!c.isTrigger && c.enabled) { solid++; box = c as BoxCollider; }
		if (rb == null || rb.isKinematic || solid != 1 || box == null || box.gameObject != drop
			|| (rb.constraints & RigidbodyConstraints.FreezeRotation) != RigidbodyConstraints.FreezeRotation || rb.mass <= 0f)
		{
			return false;
		}
		EW2U4LootDropBody b = drop.AddComponent<EW2U4LootDropBody>();
		b._rb = rb; b._box = box;
		Transform t = drop.transform;
		Quaternion q = t.rotation;
		b._off = q * Vector3.Scale(t.lossyScale, box.center);
		Px28Drop d = new Px28Drop
		{
			a0 = P(q * Vector3.right), a1 = P(q * Vector3.up), a2 = P(q * Vector3.forward),
			e = P(Abs(Vector3.Scale(t.lossyScale, box.size)) * 0.5f),
			x = P(rb.position + b._off), v = P(velocity),
			SkinSum = (float)(2f * Skin), Iterations = Physics.defaultSolverIterations
		};
		d.SetBoxMass(rb.mass);   // the solid box only (4.2.1 measurement: a child trigger box does not change the drop's motion)
		b._d = d;
		rb.useGravity = false;   // gravity is in the emulated step
		for (int l = 0; l < 32; l++) if (!Physics.GetIgnoreLayerCollision(drop.layer, l)) b._kinMask |= 1 << l;
		return true;
	}

	// v1.2: the step's pairs into _nowCols (kinematicOnly: the sleeping drop's wake test, nothing else collected); returns whether a touching
	// kinematic box appeared or moved since the last step. A kinematic box: non-trigger BoxCollider on a kinematic Rigidbody (not the drop's)
	// on a layer of the drop's collision row; a static box: non-trigger BoxCollider without a Rigidbody on the plane / airWall layers.
	bool Gather(Vector3 c, Vector3 ext, float reach, Bounds mine, int mask, bool kinematicOnly)
	{
		int n = Physics.OverlapBoxNonAlloc(c, ext + Vector3.one * reach, _hits, Quaternion.identity, mask, QueryTriggerInteraction.Ignore);
		_now.Clear(); _nowCols.Clear(); _kinNow.Clear();
		bool moved = false;
		for (int i = 0; i < n; i++)
		{
			BoxCollider bc = _hits[i] as BoxCollider;
			if (bc == null || bc.isTrigger) continue;
			Rigidbody arb = bc.attachedRigidbody;
			bool kin = arb != null && arb != _rb && arb.isKinematic && (_kinMask & (1 << bc.gameObject.layer)) != 0;
			if (!kin && (kinematicOnly || arb != null || (StaticMask & (1 << bc.gameObject.layer)) == 0)) continue;
			if (_ignored.Add(bc)) Physics.IgnoreCollision(_box, bc, true);
			Bounds other = bc.bounds; other.Expand((float)(2f * Skin));
			if (!mine.Intersects(other)) continue;
			if (kin)
			{
				Px28Box kb = BoxOf(bc), pb;
				if (!_kinPrev.TryGetValue(bc, out pb) || Moved(pb, kb)) moved = true;
				_kinNow.Add(bc);
			}
			if (!kinematicOnly) _nowCols.Add(bc);
		}
		_gone.Clear();
		foreach (BoxCollider k in _kinPrev.Keys) if (!_kinNow.Contains(k)) _gone.Add(k);
		foreach (BoxCollider k in _gone) _kinPrev.Remove(k);
		foreach (BoxCollider k in _kinNow) _kinPrev[k] = BoxOf(k);
		return moved;
	}

	static bool Moved(Px28Box a, Px28Box b)
	{
		return a.c.x != b.c.x || a.c.y != b.c.y || a.c.z != b.c.z || a.a0.x != b.a0.x || a.a0.y != b.a0.y || a.a0.z != b.a0.z
			|| a.a1.x != b.a1.x || a.a1.y != b.a1.y || a.a1.z != b.a1.z;
	}

	static Px28Box BoxOf(BoxCollider bc)
	{
		Transform t = bc.transform; Quaternion q = t.rotation;
		return new Px28Box
		{
			c = P(t.TransformPoint(bc.center)), e = P(Abs(Vector3.Scale(t.lossyScale, bc.size)) * 0.5f),
			a0 = P(q * Vector3.right), a1 = P(q * Vector3.up), a2 = P(q * Vector3.forward)
		};
	}

	// Unity 4 default material 0.6 / 0.6 / 0 (every EW2 collider uses it); combine mode average
	static void Material(Collider a, Collider b, out float mus, out float mud, out float bounce)
	{
		PhysicsMaterial ma = a.sharedMaterial, mb = b.sharedMaterial;
		float sa = ma != null ? ma.staticFriction : 0.6f, sb = mb != null ? mb.staticFriction : 0.6f;
		float da = ma != null ? ma.dynamicFriction : 0.6f, db = mb != null ? mb.dynamicFriction : 0.6f;
		float ra = ma != null ? ma.bounciness : 0f, rb = mb != null ? mb.bounciness : 0f;
		mus = (float)(((float)(sa + sb)) * 0.5f); mud = (float)(((float)(da + db)) * 0.5f); bounce = (float)(((float)(ra + rb)) * 0.5f);
	}

	void FixedUpdate()
	{
		if (_d == null || _rb == null) return;
		float dt = Time.fixedDeltaTime;
		// Unity 6's step after ours moved the body away from the emulated pose (a contact Unity 6 still owns): take its result over
		if (_primed)
		{
			Vector3 dp = _rb.position - _predRoot, dv = _rb.linearVelocity - _vSet;
			if (dp.sqrMagnitude > 1e-8f || dv.sqrMagnitude > 1e-8f)
			{
				_d.x = P(_rb.position + _off);
				_d.v = _d.v + P(dv);
				_d.Wake();
			}
		}
		Vector3 c = V(_d.x);
		Vector3 ext = new Vector3((float)((float)((float)(Mathf.Abs(_d.a0.x) * _d.e.x) + (float)(Mathf.Abs(_d.a1.x) * _d.e.y)) + (float)(Mathf.Abs(_d.a2.x) * _d.e.z)),
			(float)((float)((float)(Mathf.Abs(_d.a0.y) * _d.e.x) + (float)(Mathf.Abs(_d.a1.y) * _d.e.y)) + (float)(Mathf.Abs(_d.a2.y) * _d.e.z)),
			(float)((float)((float)(Mathf.Abs(_d.a0.z) * _d.e.x) + (float)(Mathf.Abs(_d.a1.z) * _d.e.y)) + (float)(Mathf.Abs(_d.a2.z) * _d.e.z)));
		float reach = (float)((float)(V(_d.v).magnitude * dt) + 0.25f);
		Bounds mine = new Bounds(c, 2f * (ext + Vector3.one * Skin));
		// v1.2: a sleeping drop wakes when a touching kinematic box appeared or moved since the last step (MEASURED on the probe's three
		// squeezed drops: the PhysX 2.8.3 libraries reproduce 4.2.1 only when the drop is woken at the kinematic body's teleport)
		if (_d.asleep)
		{
			if (!Gather(c, ext, reach, mine, _kinMask, true)) { _vSet = Vector3.zero; _predRoot = _rb.position; return; }
			_d.Wake();
		}
		// static (and v1.2: kinematic) boxes near the drop: Unity 6 ignores them for the drop's collider; the ones whose bounds overlap (skin
		// margin) are the step's pairs
		Gather(c, ext, reach, mine, StaticMask | _kinMask, false);
		// row order between several pairs (v1.1, 2026-11-13, KB census lead F2): a body walks its pairs NEWEST-FIRST (CCC SPEC 23.2), measured
		// on two ground boxes at a seam vs the PC PhysX 2.8.3 libraries and 4.2.1 (step 1 equal in 2,000 / 2,000 cases only in that order):
		// the pair that appeared at the later step first; pairs that appeared at the same step: the later-created shape first (the probe's
		// creation order). Unity 6 gives a later-created object the LOWER instance id: ascending id = later first (MEASURED on the probe's
		// run-time boxes: 1,945 / 2,000 seam cases within 1 cm of the PC PhysX 2.8.3 libraries, 1,594 with the opposite tie order); for
		// colliders loaded with a scene the id stands for PhysX's shape creation order: INFERRED
		_gone.Clear();
		foreach (BoxCollider k in _born.Keys) if (!_nowCols.Contains(k)) _gone.Add(k);
		foreach (BoxCollider k in _gone) _born.Remove(k);
		foreach (BoxCollider k in _nowCols) if (!_born.ContainsKey(k)) _born[k] = _steps;
		if (_byBorn == null) _byBorn = ByBorn;   // second review 2026-12-02 (S9): one delegate per body, not one per step; same comparison
		_nowCols.Sort(_byBorn);
		foreach (BoxCollider bc in _nowCols)
		{
			Px28Drop.Pair pr;
			if (!_pairs.TryGetValue(bc, out pr)) { pr = new Px28Drop.Pair(); Material(_box, bc, out pr.mus, out pr.mud, out pr.bounce); pr.kinematic = _kinNow.Contains(bc); _pairs[bc] = pr; }
			pr.box = BoxOf(bc);
			_now.Add(pr);
		}
		_d.Step(_now, dt, P(Physics.gravity));
		_steps++;
		Vector3 root = V(_d.x) - _off;
		_vSet = _d.asleep ? Vector3.zero : (root - _rb.position) / dt;   // Unity 6 integrates x += v dt (no gravity, no drag, rotation frozen)
		_rb.linearVelocity = _vSet;
		_rb.angularVelocity = Vector3.zero;
		_predRoot = _d.asleep ? _rb.position : root;
		_primed = true;
		if (_d.asleep)
		{
		}
	}
}
