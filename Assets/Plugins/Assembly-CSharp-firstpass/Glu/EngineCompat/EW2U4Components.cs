// CD-028 (COMPAT_DEBT.md), written by Inventory/tools/u4_children_rewrite.py: Unity 4's GetComponent(s)InChildren without
// includeInactive (KB topic 27 L-API-01): on an object inactive in the hierarchy Unity 4 returns nothing, Unity 6 searches it. Every
// other case is Unity 6's own call (equal to Unity 4, order included). Harness builds count the calls where the rule changed the
// result (U4Changed), reported by the pilot; the first 20 are logged with their stack (v1.1). v1.2: see Note.
using System;
using UnityEngine;

public static class EW2U4Components
{

	static bool Inactive(GameObject g) { return g != null && !g.activeInHierarchy; }

	// v1.2 (audit 2026-12-17): conditional, so release players skip the argument too (the Unity 6 search it makes was run on every
	// call on an inactive object and thrown away); the empty answers use Array.Empty (no allocation; an empty array cannot be changed)
	[System.Diagnostics.Conditional("EW2_HARNESS"), System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
	static void Note(bool unity6Found)
	{
	}

	public static T GetComponentInChildrenU4<T>(this Component c)
	{
		if (c != null && Inactive(c.gameObject)) { Note(c.GetComponentInChildren<T>() != null); return default(T); }
		return c.GetComponentInChildren<T>();
	}

	public static T GetComponentInChildrenU4<T>(this GameObject g)
	{
		if (Inactive(g)) { Note(g.GetComponentInChildren<T>() != null); return default(T); }
		return g.GetComponentInChildren<T>();
	}

	public static Component GetComponentInChildrenU4(this Component c, Type t)
	{
		if (c != null && Inactive(c.gameObject)) { Note(c.GetComponentInChildren(t) != null); return null; }
		return c.GetComponentInChildren(t);
	}

	public static Component GetComponentInChildrenU4(this GameObject g, Type t)
	{
		if (Inactive(g)) { Note(g.GetComponentInChildren(t) != null); return null; }
		return g.GetComponentInChildren(t);
	}

	public static T[] GetComponentsInChildrenU4<T>(this Component c)
	{
		if (c != null && Inactive(c.gameObject)) { Note(c.GetComponentsInChildren<T>().Length > 0); return Array.Empty<T>(); }
		return c.GetComponentsInChildren<T>();
	}

	public static T[] GetComponentsInChildrenU4<T>(this GameObject g)
	{
		if (Inactive(g)) { Note(g.GetComponentsInChildren<T>().Length > 0); return Array.Empty<T>(); }
		return g.GetComponentsInChildren<T>();
	}

	public static Component[] GetComponentsInChildrenU4(this Component c, Type t)
	{
		if (c != null && Inactive(c.gameObject)) { Note(c.GetComponentsInChildren(t).Length > 0); return Array.Empty<Component>(); }
		return c.GetComponentsInChildren(t);
	}

	public static Component[] GetComponentsInChildrenU4(this GameObject g, Type t)
	{
		if (Inactive(g)) { Note(g.GetComponentsInChildren(t).Length > 0); return Array.Empty<Component>(); }
		return g.GetComponentsInChildren(t);
	}
}
