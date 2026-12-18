// CD-050 (COMPAT_DEBT.md, 2026-11-18; KB topic 27 L-API-06), SOURCE_FAITHFUL (log only): Unity 4.2.1's silent DontDestroyOnLoad on a
// child object. Measured (EW2 system census v1.2, EW2MiscProbe on 4.2.1 itself, Reports/P27/system_census.md): DontDestroyOnLoad on
// a child of a non-persistent root, as a GameObject or a component, has the same effect in both engines (destroyed with its root;
// a persistent root keeps it). The only difference is the log: 4.2.1 is silent, Unity 6 logs "DontDestroyOnLoad only works for
// root GameObjects or components on root GameObjects." each time (11 lines from boot to the world map; the game calls it from
// DontDestroy.Awake on prefab children, among 38 sites).
// Port rule: for a GameObject or a Component whose object has a parent, skip the engine call (Unity 6 would do nothing but log);
// everything else (roots, meshes, materials, other assets) goes to UnityEngine.Object.DontDestroyOnLoad unchanged.
// Call sites rewritten by Inventory/tools/p6_dontdestroy_rewrite.py (pinned count).
// Scope: PER_CALL. Active on every platform (an engine difference, not a device one).
using UnityEngine;

public static class EW2U4DontDestroy
{
	public static void Apply(Object target)
	{
		GameObject go = target as GameObject;
		if (go == null)
		{
			Component c = target as Component;
			if (c != null) go = c.gameObject;
		}
		if (go != null && go.transform.parent != null) return;   // a child: no effect in either engine; 4.2.1 logs nothing
		Object.DontDestroyOnLoad(target);
	}
}
