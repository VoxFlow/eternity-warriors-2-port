// CD-031 (COMPAT_DEBT.md, 2026-11-10; KB topic 27 L-API-19): Unity 4.2.1's timed Object.Destroy(obj, t). Measured with the same probe source
// in both engines (Inventory/probes/drop_twoengine -probeTime, Time.captureFramerate 30 and 60, delays 0.02 .. 1.5 s): 4.2.1 removes the
// object in the first frame whose game time is at least call time + t; Unity 6 removes it one frame earlier, for every delay. EW2's only
// timed destroys go through GameManager.DestoryObject (BulletBase / BulletWeb, 0.1 s). t <= 0 is Unity's own immediate Destroy.
using System.Collections.Generic;
using UnityEngine;

public sealed class EW2U4Destroy : MonoBehaviour
{
	struct Pending { public Object obj; public float due; }
	static EW2U4Destroy s_runner;
	readonly List<Pending> _pending = new List<Pending>();

	public static new void Destroy(Object obj, float t)   // hides Object.Destroy on purpose (CD-031; `new`: no CS0108)
	{
		if (obj == null) return;
		if (t <= 0f) { Object.Destroy(obj); return; }
		if (s_runner == null)
		{
			GameObject g = new GameObject("EW2U4Destroy");
			g.hideFlags = HideFlags.HideAndDontSave;
			Object.DontDestroyOnLoad(g);
			s_runner = g.AddComponent<EW2U4Destroy>();
		}
		s_runner._pending.Add(new Pending { obj = obj, due = Time.time + t });   // 4.2.1: float due time, float Time.time compare (reproduces its 16 measured frames from its own times; a double compare: 10 / 16)
	}

	// a frame's Update loop: due objects are destroyed at its end (Unity's deferred destroy), so LateUpdate no longer sees them
	void Update()
	{
		float now = Time.time;
		for (int i = _pending.Count - 1; i >= 0; i--)
		{
			Pending p = _pending[i];
			if (p.obj == null) { _pending.RemoveAt(i); continue; }
			if (now >= p.due) { Object.Destroy(p.obj); _pending.RemoveAt(i); }
		}
	}
}
