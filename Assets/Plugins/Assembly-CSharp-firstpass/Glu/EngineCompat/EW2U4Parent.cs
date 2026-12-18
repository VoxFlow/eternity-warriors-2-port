// CD-039 (COMPAT_DEBT.md), SOURCE_FAITHFUL, 2026-11-13 (topic 27 L-API-30, fresh-context review): where a Transform is parented at
// run time, Unity 4.2.1 inserts it among its new siblings before the first sibling whose name is greater; children already there
// keep their order (loaded scene / prefab data keeps its stored order, and Instantiate keeps it too). Unity 6 appends the child at
// the end. Evidence: EW2RuleProbe v20b (children parented at run time enumerate by name on 4.2.1, in insertion order on Unity 6)
// and EW2ChildDump on the tutorial level, EW-2-Ref421 (4.2.1, shipped bundles) vs the port: 191 / 193 parents equal, the 2
// different ones (the player clone's runtime-attached equipment, the camera's runtime effect child) reproduced exactly by this
// rule (Inventory/tools/p27_childorder_compare.py). The game's 129 run-time `x.parent = p` statements call Set instead
// (Inventory/tools/p27_parent_rewrite.py).
// v2 (2026-11-26, CD-039 v2, read from the 4.2.1f4 editor: Transform::SetParent 0x7172E0):
//  - the name order is SemiNumericCompare 0x92EA90 (digit runs compared as numbers, ASCII letters folded to lower case, every
//    byte from ':' up after any number), not a plain case-insensitive compare (v1): "e9" now goes before "e10" as in 4.2.1;
//  - the re-parent's arithmetic: 4.2.1 keeps the world pose by its own GetPosition / GetRotation / GetWorldRotationAndScale and
//    SetRotationSafe / SetPosition / SetWorldRotationAndScale, which rewrites the LOCAL SCALE of a turned transform (1 -> 3f7ffffe
//    on one axis: glue probe frame 210, the pool's release / acquire); Unity 6 keeps the local scale and computes the local
//    position / rotation its own way. EW2U4Reparent421.Compute gives 4.2.1's three local values (Inventory/probes/reparent421:
//    the editor's own functions in x86emu, 33,000 cases bit-equal) and Set writes them after Unity 6's relink; the rotation goes
//    through EW2U4Xf's 4.2.1 shadow (Unity 6 renormalises a stored rotation). The 43 `x.parent = null` statements call Set too
//    (p27_parent_rewrite.py v2). Off switch (A/B): Pose = false, or EW2_PARENT421=0 at start: the relink and the sibling order
//    only (v1 with v2's name order).
// Residual (audit 2026-12-17, M5; not probed): a nested Awake run by the relink sees Unity 6's provisional local pose before this
//   file writes 4.2.1's, and if it re-parents the same child the outer Set then writes its pose and sibling index over it. Whether
//   4.2.1's SetParent ran Awake before or after its pose write is not known. The four game Awakes that call Set re-parent other
//   objects, not the one being parented (checked 2026-12-17: each Set in those Awakes moves an object the Awake itself just created
//   or instantiated), so the case is not reached by the game.
using UnityEngine;

namespace Glu.EngineCompat
{
	public static class EW2U4Parent
	{

		static float[] sOld = new float[40], sNew = new float[40];
		static readonly float[] sOut = new float[10];

		public static void Set(Transform child, Transform parent)
		{
			// a loop: 4.2.1 and Unity 6 both refuse it (the same call, so the same refusal), and nothing else changes: v2.1 (second
			// review 2026-12-02, S2) returns here; v2 went on to reorder the child among its OLD siblings by the refused parent's
			// children, which 4.2.1 never does
			if (Loops(child, parent)) { child.parent = parent; return; }
			{
				int nOld = EW2U4Xf.Chain(child, ref sOld);
				int nNew = parent == null ? 0 : EW2U4Xf.Chain(parent, ref sNew);
				EW2U4Reparent421.Compute(sOld, nOld, sNew, nNew, sOut);   // false: 4.2.1 kept the old local rotation (in sOut)
				// v2.2 (2026-12-11, pass 36, gap 0cecee96): the pose is copied out of the shared buffers BEFORE the relink. `child.parent =`
				// runs Awake / OnEnable of a child that becomes active in the hierarchy, and four game Awakes call Set (ActionController,
				// UIScrollList, PvPRankController, PvPUIController): a nested Set overwrote sOut, and v2.1 then gave this child the inner
				// child's pose.
				Vector3 pos = new Vector3(sOut[0], sOut[1], sOut[2]), scl = new Vector3(sOut[7], sOut[8], sOut[9]);
				Quaternion rot = new Quaternion(sOut[3], sOut[4], sOut[5], sOut[6]);
				child.parent = parent;
				child.localPosition = pos;
				EW2U4Xf.StoreLocal(child, rot);
				child.localScale = scl;
			}
			if (parent == null) return;
			int n = parent.childCount, idx = 0, target = -1;
			string key = child.name;
			for (int i = 0; i < n; i++)
			{
				Transform s = parent.GetChild(i);
				if (s == child) continue;
				if (EW2U4Reparent421.SemiNumericCompare(key, s.name) < 0) { target = idx; break; }
				idx++;
			}
			child.SetSiblingIndex(target < 0 ? n - 1 : target);
		}

		static bool Loops(Transform child, Transform parent)
		{
			for (Transform p = parent; p != null; p = p.parent) if (p == child) return true;
			return false;
		}
	}
}
