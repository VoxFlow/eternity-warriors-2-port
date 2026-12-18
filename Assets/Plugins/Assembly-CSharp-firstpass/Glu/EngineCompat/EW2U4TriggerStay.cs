// CD-077 (COMPAT_DEBT.md, 2026-12-08; Reports/P27/trig/LSYS63_SHIM_DESIGN.md, reviewed by a fresh-context agent the same day): Unity
// 4.2.1's (PhysX 2.8.3) first OnTriggerStay of a pair comes on the physics step AFTER its OnTriggerEnter; Unity 6 already sends a Stay in
// the Enter step (rule D1, Reports/P27/trig/README.md, EW2TrigProbe both engines). In the game this makes the landed web's DOT start one
// physics step (0.02 s) early (ActionController.OnTriggerStay -> AddAndLengthenDot creates the DOT on its first call; in about 1 contact
// in 50 a 1 s DotManager tick falls between the two creation steps), and gives CharController's push one extra same-step Stay.
// Rule kept here: per (receiver, other collider) and per physics step, the first N Stays after N Enters of that key in the same step are
// dropped. Unity 6 dispatches a key's Enter before its same-step Stay (0 exceptions in the probe logs) and sends one Stay per active
// pair (a character's CharacterController and BoxCollider are two pairs with one trigger), so dropping exactly the entered-this-step
// count leaves the Stays of pairs that entered on earlier steps, as 4.2.1. State lives one step only (no Exit hooks, nothing to leak).
// Step identity: Time.fixedTimeAsDouble, constant within one physics step's callbacks and strictly increasing per step (timeScale and
// slow motion change how many steps run, not this).
// Not reproduced (recorded in CD-077): a contact that ENDS by a transform write: 4.2.1 sends its Exit one step late with one more Stay
// (D4 family, DEVIATED as L-SYS-65); the game's DOT source, the landed web, is static, so its contacts end by CharacterController.Move.
// Call sites: ActionController.OnTriggerEnter / OnTriggerStay, CharController.OnTriggerEnter / OnTriggerStay (the only OnTriggerStay
// receivers in game code). NoteEnter goes first in the Enter handler, AllowStay first in the Stay handler (before any early return).
// Harness (EW2Pilot): -ew2stay off (Enabled = false: Unity 6 behaviour); planted faults -ew2stayfault keepAll (never drops) / dropAll
// (drops every Stay of a key that entered in the step) / offByOne (drops one more than entered). Observer: null in play; the harness
// meter EW2DotMeter (-ew2dotmeter) sets it to see every Enter (kind 0) and every Stay passed (1) or dropped (2), shim on or off.
// 2026-12-10 (final audit c-7): Fault, the counters and Observer exist only in harness / editor / development builds (as CD-069 and
// CD-079 guard theirs); a release player runs the plain rule (no fault compare per Enter / Stay). Enabled stays the release toggle.
using System.Collections.Generic;
using UnityEngine;

public static class EW2U4TriggerStay
{
	public static bool Enabled = true;

	static double s_step = double.NaN;
	static readonly Dictionary<long, int> s_pending = new Dictionary<long, int>();

	static long Key(Object receiver, Collider other)
	{
		return ((long)receiver.GetInstanceID() << 32) ^ (uint)other.GetInstanceID();
	}

	static void Roll()
	{
		double t = Time.fixedTimeAsDouble;
		if (t != s_step)
		{
			s_step = t;
			s_pending.Clear();
		}
	}

	// first statement of the receiver's OnTriggerEnter
	public static void NoteEnter(Object receiver, Collider other)
	{
		if (!Enabled || receiver == null || other == null) return;
		Roll();
		long k = Key(receiver, other);
		int n;
		s_pending.TryGetValue(k, out n);
		s_pending[k] = n + 1;
	}

	// first statement of the receiver's OnTriggerStay: false = 4.2.1 sends no Stay for this pair in this step, return at once
	public static bool AllowStay(Object receiver, Collider other)
	{
		return Decide(receiver, other);
	}

	static bool Decide(Object receiver, Collider other)
	{
		if (!Enabled || receiver == null || other == null) return true;
		// final audit c-8: nothing entered this step (or none pending): no Stay to drop and nothing for Roll() to clear
		if (s_pending.Count == 0)
		{
			return true;
		}
		Roll();
		long k = Key(receiver, other);
		int n;
		if (s_pending.TryGetValue(k, out n) && n > 0)
		{
			s_pending[k] = n - 1;
			return false;
		}
		return true;
	}
}
