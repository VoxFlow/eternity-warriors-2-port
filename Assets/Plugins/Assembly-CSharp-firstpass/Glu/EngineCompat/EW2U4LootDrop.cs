// CD-029 (COMPAT_DEBT.md, 2026-11-10): Unity 4.2.1's loot-drop physics (KB topic 27 L-SYS-01/02). LootManager calls Attach for every
// equipment / element drop right after it sets the launch velocity (Loot) or spawns it (GenerateLoot). The drop's contacts with the
// level's static boxes then run as PhysX 2.8.3 ran them (EW2U4LootDropBody + Px28Drop). Harness / Editor / development builds also log
// the spawn ("EW2DROPSPAWN": root height above the ground below it, body box, yaw, launch velocity).
using UnityEngine;

public static class EW2U4LootDrop
{
	public static void Attach(GameObject drop, Vector3 velocity)
	{
		if (drop == null) return;
		// CD-032 v8.7: the drop's solid box keeps the local pose 4.2.1 gave it at its last transform write (BoxCollider::TransformChanged
		// 0x59C750 -> NpShape::setLocalPose); LootManager calls Attach right after that write
		foreach (BoxCollider b in drop.GetComponents<BoxCollider>())
			if (!b.isTrigger) Glu.EngineCompat.EW2U4CharacterMove.NoteBodyShape(b);
		EW2U4LootDropBody.Setup(drop, velocity);
	}
}
