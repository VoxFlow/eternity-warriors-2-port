// CD-055 (COMPAT_DEBT.md, 2026-11-24; Reports/P27/trig/D3FIX.md): Unity 4.2.1's (PhysX 2.8.3) trigger pair rule for a hit box
// against a CONTROLLER-ONLY character (a CharacterController whose object has no other enabled collider: the player, whose
// BoxCollider is disabled, Player_warrior.prefab line 1424), for the two hit boxes measured to differ in play: the landed spider
// web's effect box (BulletWeb DESTROY, grounded: layer -> ENEMY_WEAPON, static trigger, never written after) and the fire trap's
// hit box (Mechanism `data`, AttackStart / AttackEnd layer switch, never written in play). Census: Reports/P27/trig/D3FIX_CENSUS.md.
// The rule (probe EW2TrigProbe v2 cases CK0-CK9, 4.2.1f4 twice, identical; Unity 6 enters every case at the switch): such a pair is
// re-tested, so its Enter / Exit reported, only in a physics step in which the controller was WRITTEN: its position changed (a
// displacing CharacterController.Move, a teleport) or its position / scale was assigned, even with the same value (CK4, CK9). NOT
// a write: Move(Vector3.zero) and the game's grounded idle Move(gravity) (CK1, CK2, CK7: never), a rotation (CK5: never). An
// unwritten pair keeps its state: no Enter after the box switches on, and (D5, probe C3W) no new Enter after a still switch-off and
// re-switch. Unity 6 decides every step. In play (EW2D3Meter v1.1, 25 rows x 2 runs per engine) 4.2.1 hits a still player late or
// never in 86-92 % of web cases and 57 % of trap cases, the port in 0 % / 14 %.
// Method: per (box, controller) pair, before each physics step (late FixedUpdate), the pair is held with Physics.IgnoreCollision
// while 4.2.1 has no pair and the controller is unwritten; at a written step it is released, so Unity 6 tests it in the same step
// 4.2.1 does. 4.2.1's pair state is read back from Unity 6's own callbacks after a released step. A pair 4.2.1 keeps while Unity 6
// dropped it (D5: the box switched off around a still player) stays held until a write finds the shapes apart (generous OBB test),
// so the re-switch gives no Enter, as in 4.2.1.
// Not reproduced (counted): the Exit 4.2.1 does not send at a still switch-off (Unity 6 sends it: D5Exit), and 4.2.1's Stays of a
// kept pair while the box is ineligible (no game handler reads a Stay of an attacker box; the web is never switched off).
// Harness: -ew2ctrlhold off (Enabled = false); planted fault -ew2ctrlholdfault noRelease (never released: every held pair never hits).
using System.Collections.Generic;
using UnityEngine;

// the controller-only character: written since the previous physics step? v1.1 (2026-11-24): it snapshots EVERY step in its own
// FixedUpdate (after the game's FixedUpdates, before the boxes decide). v1.0 snapshotted only when a box asked, so after a stretch
// with no watched box the first question compared with a stale pose and released at once (meter run d3m55: Enemy_spider_huge
// 57 % late vs 4.2.1 86 %, delay 0 in 62 of 133; levels with fire traps, asked every step, matched).
[DefaultExecutionOrder(31999)]
public sealed class EW2U4ControllerWrite : MonoBehaviour
{
	public static readonly List<EW2U4ControllerWrite> All = new List<EW2U4ControllerWrite>();
	public static int Tracked;
	public CharacterController Cc;
	float _stamp = -1f;
	Vector3 _pos, _scale;
	bool _noted, _writtenNow;

	// ActionController.Awake: a character whose only enabled collider is its CharacterController
	public static void Track(GameObject g)
	{
		CharacterController cc = g.GetComponent<CharacterController>();
		if (cc == null || g.GetComponent<EW2U4ControllerWrite>() != null) return;
		foreach (Collider c in g.GetComponents<Collider>()) if (c != cc && c.enabled) return;   // an enemy: its box pairs too (v1 C3C)
		EW2U4ControllerWrite w = g.AddComponent<EW2U4ControllerWrite>();
		w.Cc = cc;
		Tracked++;
	}

	// a same-value write site (census: PlayerWarrior spawn / ReturnNormal position, the scale lerps): 4.2.1 counts it (CK4, CK9)
	public static void NoteWrite(Transform t)
	{
		EW2U4ControllerWrite w = t != null ? t.GetComponent<EW2U4ControllerWrite>() : null;
		if (w != null) w._noted = true;
	}

	void OnEnable() { All.Add(this); _stamp = -1f; _pos = transform.position; _scale = transform.localScale; }

	void FixedUpdate() { WrittenThisStep(); }
	void OnDisable() { All.Remove(this); }

	// once per physics step (stamped by Time.fixedTime): position or local scale changed, or a noted write, since the last step
	public bool WrittenThisStep()
	{
		float now = Time.fixedTime;
		if (_stamp != now)
		{
			Vector3 p = transform.position, s = transform.localScale;
			_writtenNow = _noted || p != _pos || s != _scale;   // the pose at the previous step (or at OnEnable)
			_pos = p; _scale = s; _noted = false; _stamp = now;
		}
		return _writtenNow;
	}
}

[DefaultExecutionOrder(32000)]   // after the game's FixedUpdates: decides right before the step's simulation
public sealed class EW2U4ControllerPairHold : MonoBehaviour
{

	sealed class Pair { public EW2U4ControllerWrite T; public bool E4, Held, P6, Retest; }
	readonly List<Pair> _pairs = new List<Pair>();
	Collider _col;

	// BulletWeb (landed web) and ActionController.AttackStart for a Mechanism: the hit box to emulate
	public static void Watch(GameObject box)
	{
		if (box == null || box.GetComponent<EW2U4ControllerPairHold>() != null) return;
		box.AddComponent<EW2U4ControllerPairHold>();
	}

	void Awake()
	{
		_col = GetComponent<Collider>();
		transform.hasChanged = false;
	}

	Pair Get(EW2U4ControllerWrite t)
	{
		foreach (Pair p in _pairs) if (p.T == t) return p;
		Pair n = new Pair { T = t };
		_pairs.Add(n);
		return n;
	}

	bool Eligible(EW2U4ControllerWrite t)
	{
		return _col != null && _col.enabled && gameObject.activeInHierarchy && t != null && t.isActiveAndEnabled && t.Cc != null
			&& t.Cc.enabled && !Physics.GetIgnoreLayerCollision(gameObject.layer, t.gameObject.layer);
	}

	void FixedUpdate()
	{
		if (_col == null) return;
		bool boxWritten = transform.hasChanged;   // census: never written in play; any write (an ancestor's too) re-tests every pair
		transform.hasChanged = false;
		for (int i = 0; i < EW2U4ControllerWrite.All.Count; i++)
		{
			EW2U4ControllerWrite t = EW2U4ControllerWrite.All[i];
			Pair p = Get(t);
			if (p.Retest) { p.E4 = p.P6; p.Retest = false; }   // 4.2.1's result of the last written step = Unity 6's (released) result
			bool el = Eligible(t);
			bool w = boxWritten || t.WrittenThisStep();
			bool hold;
			if (w)
			{
				if (p.E4 && !p.P6 && el && Touching(t, 0.15f)) 
				{
					hold = true;
				}   // 4.2.1 keeps its pair: no new Enter
				else
				{
					hold = false; p.Retest = true;
				}
			}
			else if (!p.E4) hold = el && !p.P6;          // 4.2.1 has no pair and nothing re-tests it: Unity 6 must not create one
			else hold = !p.P6;                            // 4.2.1 keeps a pair Unity 6 dropped (D5): no re-Enter at a re-switch
			if (hold) Physics.IgnoreCollision(_col, t.Cc, true);   // re-asserted each step (idempotent; LP13-34 2026-12-08: Unity 6 keeps an ignore across deactivation and enable, IgnoreProbe)
			else if (p.Held && el) Physics.IgnoreCollision(_col, t.Cc, false);
			if (!el && p.Held && !hold) Physics.IgnoreCollision(_col, t.Cc, false);
			p.Held = hold;
		}
	}

	bool Touching(EW2U4ControllerWrite t, float margin)
	{
		BoxCollider b = _col as BoxCollider;
		if (b == null) return true;
		Vector3 half = Vector3.Scale(b.size, b.transform.lossyScale) * 0.5f + new Vector3(margin, margin, margin);
		Collider[] hits = Physics.OverlapBox(b.transform.TransformPoint(b.center), half, b.transform.rotation, 1 << t.gameObject.layer,
			QueryTriggerInteraction.Collide);
		foreach (Collider c in hits) if (c == t.Cc) return true;
		return false;
	}

	void OnTriggerEnter(Collider c)
	{
		EW2U4ControllerWrite t = c.GetComponent<EW2U4ControllerWrite>();
		if (t == null || c != t.Cc) return;
		Get(t).P6 = true;
	}

	void OnTriggerExit(Collider c)
	{
		EW2U4ControllerWrite t = c.GetComponent<EW2U4ControllerWrite>();
		if (t == null || c != t.Cc) return;
		Pair p = Get(t);
		p.P6 = false;
	}

	void OnDisable()
	{
		foreach (Pair p in _pairs)
		{
			p.Held = false; p.P6 = false; p.E4 = false; p.Retest = false;
		}
	}
}
