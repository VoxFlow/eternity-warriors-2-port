// EW2 CD-035 (2026-11-10, UG5 / branch P2b): Unity 4.2.1's OnLevelWasLoaded dispatch. Shipped libunity (IDA): after a NORMAL level load
// (load operation mode 0, sub_2DB3A0 -> sub_2DB374 -> sub_2DAE94; additive and other modes never send it) sub_2BAE3C collects the
// active GameObjects, sorts their instance IDs ascending (std::set<long>) and sends OnLevelWasLoaded(level) to each in turn, skipping an
// object that an earlier receiver destroyed or deactivated. Unity 6 sends it in no ID order (EW2MiscProbe v8: LW_0, LW_5, LW_3, ...; in
// game the 6 receivers' order changed between loads, GameManager before EZAnimator in 2 of 3, 4.2.1 never). The game's 8 handlers are
// renamed EW2_OnLevelWasLoaded (Inventory/tools/p2b_lwl_rename.py) so Unity 6 no longer calls them, and this dispatcher sends that
// message on single-mode scene loads in 4.2.1's order. Unity 6 assigns instance IDs as 4.2.1 does for these objects (created at run
// time: negative, newest first; loaded: positive, load order): sorted by the port's own IDs the receivers come out exactly in 4.2.1's
// order on every load (pilot p2b_port vs Reports/ref421/p2b_ref). Timing: sceneLoaded runs after Awake / OnEnable and before Start,
// the slot both engines send it in (probe v8).
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Glu.EngineCompat
{
	public sealed class EW2U4LevelLoaded : MonoBehaviour
	{
		public const string Message = "EW2_OnLevelWasLoaded";
		// the game's receivers (classes that implement it; renamed by p2b_lwl_rename.py)
		static readonly string[] Receivers = { "AirPlayManager, Assembly-CSharp", "GameManager, Assembly-CSharp", "PlayHavenManager, Assembly-CSharp",
			"SceneManager, Assembly-CSharp", "AppManager, Assembly-CSharp-firstpass", "EZAnimator, Assembly-CSharp-firstpass",
			"PhotonHandler, Assembly-CSharp-firstpass", "UIManager, Assembly-CSharp-firstpass" };
		static Type[] s_Types;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Boot()
		{
			GameObject g = new GameObject("EW2U4LevelLoaded");
			g.hideFlags = HideFlags.HideAndDontSave;
			UnityEngine.Object.DontDestroyOnLoad(g);
			g.AddComponent<EW2U4LevelLoaded>();
		}

		void OnEnable() { SceneManager.sceneLoaded += OnLoaded; }
		void OnDisable() { SceneManager.sceneLoaded -= OnLoaded; }

		static void OnLoaded(Scene scene, LoadSceneMode mode)
		{
			if (mode != LoadSceneMode.Single) return;   // 4.2.1: additive loads send nothing
			if (s_Types == null)
			{
				var t = new List<Type>();
				foreach (string n in Receivers) { Type x = Type.GetType(n); if (x != null) t.Add(x); }
				s_Types = t.ToArray();
			}
			var gos = new List<GameObject>();
			var seen = new HashSet<int>();
			foreach (Type t in s_Types)
				foreach (UnityEngine.Object o in UnityEngine.Object.FindObjectsByType(t, FindObjectsInactive.Include, FindObjectsSortMode.None))
				{
					GameObject g = ((Component)o).gameObject;
					if (g.activeInHierarchy && seen.Add(g.GetInstanceID())) gos.Add(g);
				}
			gos.Sort((a, b) => a.GetInstanceID().CompareTo(b.GetInstanceID()));
			int level = scene.buildIndex;
			foreach (GameObject g in gos)
			{
				if (g == null || !g.activeInHierarchy) continue;   // destroyed or switched off by an earlier receiver
				g.SendMessage(Message, level, SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
