// CD-006 corridor port, phase 5c-3 (2026-11-25; v3 the same day after the re-audit REAUDIT_20261125/code.md: H1, M1, L1-L9; v2 after
// the milestone review AUDIT_5C_20261125: K1-K5, C3): the Unity 6 host of the 4.2.1 NavMesh manager port (EW2U4NavGlue.cs over the
// ported dtCrowd). v4 (2026-11-30, CD-006 phase 6, the user: "Switch on 4.2.1 crowd"): ON by default; -ew2crowd5 on the command
// line (or EW2U4NavHost.Enabled = false before BeforeSceneLoad) turns it off, and the game then keeps the CD-006 v5 shim
// (EW2U4NavAgent / EW2U4AgentMotion) for comparison. -ew2crowd421 (its switch until v3) is still accepted and changes nothing.
// CARD-EXEMPT: engine-compat port code shipped in the game (CD-006), not a tool that produces a quoted number; judged by
// Inventory/probes/glue421/run_glue6.sh against the 4.2.1 editor in play (glue_compare.py over the glue probe's two traces).
//
// What it reproduces from the 4.2.1 binary (Reports/P3n/corridor/PHASE5C_PLAN.md, PHASE5C.md):
//  - the frame: PlayerLoop runs the NavMesh manager's update before the scripts' Update; here a PlayerLoopSystem inserted in
//    Unity 6's Update phase before ScriptRunBehaviourUpdate runs NavMeshManager421.Update(Time.deltaTime) (a frame with dt 0,
//    a pause, does nothing, as 4.2.1);
//  - the navmesh: NavMeshManager::Initialize is called by NavMeshSettings::AwakeFromLoad (IDA 0xA431B0, unconditional) on a scene
//    load: the crowd made again (4 agents, 10 x walkableRadius, the avoidance qualities; every registered agent added again).
//    An ADDITIVE load of a scene without a navmesh (EW2's combatScene after every level) leaves the crowd as it is (probe v1.4's
//    trace: the replay with no re-initialisation is EQUAL). Here the crowd belongs to a scene instance with a navmesh: an agent
//    registering from ANOTHER scene that has a navmesh (a new level, or the same level loaded again) first makes the crowd again
//    on that navmesh (EW2U4NavPolys.PinForScene); an agent in a scene without one (combatScene, where EW2's GameObjectPool parks
//    its enemies; DontDestroyOnLoad; a menu) joins the crowd there is (v2 made the crowd again for any other scene: re-audit H1);
//    a crowd whose scene is unloaded is made again for the active scene at the next tick (a menu: no crowd);
//  - an agent registers when its NavMeshAgent is enabled (AddToManager): for EW2's enemies that is the activation that runs their
//    AI's Awake right after, where the game calls EW2U4NavAgent.Stop; so the shim registers the agent there (the same order).
//    EW2U4NavAgentLink (added to the agent's GameObject) unregisters it when the object is disabled or destroyed and registers it
//    again when enabled. A NavMeshAgent disabled natively stays out of the crowd (index -1, as 4.2.1: review K4). The native Unity 6
//    agent is disabled (it would simulate and avoid on its own);
//  - TransformChanged: 4.2.1 sends it when a transform is set, to that transform and its children, a zero move too; the shim
//    forwards the game's CharacterController moves (NotifyMove) and ActionController's own writes (NotifyTransform: the FORCE_UP
//    lift, the network sync of position / rotation / scale) at once, to the links on that transform and below it (v3; v2 walked
//    up: re-audit L6); a scale change re-fills the agent's parameters (FillAgentParams reads the lossy scale, review C3 / K3); any
//    other change of the position (bit for bit) or of a STORED scale on the agent's chain (localScale bits of the agent and each
//    ancestor, and the chain itself; v2 compared the computed lossy scale, which may move with a rotation: re-audit M1) is caught
//    before the next manager update. Not caught: a write that leaves the value unchanged (L-SYS-66, re-audit L2). The scales
//    are 4.2.1's GetWorldScaleLossy (EW2U4NavLossy), read when the agent joins the crowd and on a scale change, as 4.2.1 does.
// Using the port without the player-loop hook installed throws (review K5); a hook that could not be installed logs an error.
// Refusals 4.2.1 logs are logged as its warnings ("Failed to create agent because ..."). The layer costs are the project's
// NavMesh layers (EW2: Default 1, Not Walkable 1, Jump 2, the rest 1; no EW2 polygon is area 2).
using System.Collections.Generic;
using UnityEngine;
#if UNITY_5_3_OR_NEWER
using UnityEngine.AI;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;
using UnityEngine.SceneManagement;
#endif

public static class EW2U4NavHost
{
	public static readonly EW2U4NavPolys.NavMeshManager421 Manager = new EW2U4NavPolys.NavMeshManager421();

	static EW2U4NavHost()
	{
		for (int i = 0; i < 32; i++) Manager.LayerCosts[i] = 1f;
		Manager.LayerCosts[2] = 2f;   // Jump
	}

#if UNITY_5_3_OR_NEWER
	static readonly List<EW2U4NavAgentLink> s_Links = new List<EW2U4NavAgentLink>();
	static readonly Dictionary<NavMeshAgent, EW2U4NavAgentLink> s_ByNative = new Dictionary<NavMeshAgent, EW2U4NavAgentLink>();
	static bool s_Installed;
	static string s_InstallError;
	static Scene s_CrowdScene;

	struct EW2U4NavManagerUpdate { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	static void Install()
	{
		PlayerLoopSystem root = PlayerLoop.GetCurrentPlayerLoop();
		for (int i = 0; i < root.subSystemList.Length; i++)
		{
			if (root.subSystemList[i].type != typeof(Update)) continue;
			var subs = new List<PlayerLoopSystem>(root.subSystemList[i].subSystemList);
			int at = subs.FindIndex(s => s.type == typeof(Update.ScriptRunBehaviourUpdate));
			if (at < 0)
			{
				s_InstallError = "Update.ScriptRunBehaviourUpdate not found in the player loop";
				return;
			}
			subs.Insert(at, new PlayerLoopSystem { type = typeof(EW2U4NavManagerUpdate), updateDelegate = Tick });
			root.subSystemList[i].subSystemList = subs.ToArray();
			PlayerLoop.SetPlayerLoop(root);
			s_Installed = true;
			return;
		}
		s_InstallError = "no Update phase in the player loop";
	}

	// NavMeshManager::Initialize for a scene: its navmesh, a new crowd, every registered agent added again
	static void InitFor(Scene sc)
	{
		s_CrowdScene = sc;
		foreach (EW2U4NavPolys.NavMeshAgent421 a in Manager.Agents) { a.Index = -1; a.CachedPolyRef = EW2U4NavPolys.NavMeshAgent421.NoCachedPoly; }
		if (!EW2U4NavPolys.PinForScene(sc.name)) { Manager.Crowd = null; return; }
		foreach (EW2U4NavAgentLink l in s_Links) l.RefreshScale();
		Manager.Initialize(EW2U4NavPolys.LoadedWalkableRadius);
	}

	// v3 (re-audit H1): only a scene with a navmesh owns a crowd; an agent in any other scene joins the crowd there is
	static void EnsureScene(Scene sc)
	{
		if (sc.name == "DontDestroyOnLoad" || !sc.IsValid()) sc = SceneManager.GetActiveScene();
		if (!s_CrowdScene.IsValid() || !s_CrowdScene.isLoaded) { InitFor(EW2U4NavPolys.HasNavMesh(sc.name) ? sc : SceneManager.GetActiveScene()); return; }
		if (s_CrowdScene != sc && EW2U4NavPolys.HasNavMesh(sc.name)) InitFor(sc);
	}

	static void Tick()
	{
		if (!s_CrowdScene.IsValid() || !s_CrowdScene.isLoaded) InitFor(SceneManager.GetActiveScene());
		if (Manager.Crowd == null) return;
		for (int i = 0; i < s_Links.Count; i++) s_Links[i].CatchTransformWrite();
		try { Manager.Update(Time.deltaTime); }
		finally
		{
			for (int i = 0; i < s_Links.Count; i++) s_Links[i].Remember();
		}
	}

	// the shim's entry: the agent registered once, at the game's first call (its AI's Awake)
	public static EW2U4NavPolys.NavMeshAgent421 For(NavMeshAgent native)
	{
		if (!s_Installed)
			throw new System.InvalidOperationException("EW2U4NavHost: the player-loop hook could not be installed (" + s_InstallError + ")");
		EW2U4NavAgentLink link;
		if (!s_ByNative.TryGetValue(native, out link) || link == null)   // v3 (re-audit L7): no GetComponent per shim call
		{
			link = native.GetComponent<EW2U4NavAgentLink>();
			if (link == null)
			{
				link = native.gameObject.AddComponent<EW2U4NavAgentLink>();
				link.Bind(native);
			}
			s_ByNative[native] = link;
		}
		// re-audit L4: after a script reload in play the link's agent is gone; a fresh one is bound (it stays out of the crowd: the
		// native agent was disabled by the first bind, so it reads as natively disabled) instead of a NullReferenceException per Move
		if (link.Agent == null) link.Bind(native);
		return link.Agent;
	}

	internal static void Forget(NavMeshAgent native) { if (native != null) s_ByNative.Remove(native); }

	// v3 (re-audit L6): a write to t reaches the agents on t and below it (4.2.1 sends TransformChanged down the hierarchy)
	internal static void Notify(Transform t, int mask)
	{
		for (int i = 0; i < s_Links.Count; i++)
		{
			EW2U4NavAgentLink l = s_Links[i];
			if (l != null && l.Agent != null && (l.transform == t || l.transform.IsChildOf(t))) l.Changed(mask);
		}
	}

	internal static void Register(EW2U4NavAgentLink l)
	{
		EnsureScene(l.gameObject.scene);
		if (!s_Links.Contains(l)) s_Links.Add(l);
		l.RefreshScale();
		if (Manager.Crowd == null)
			Debug.LogWarning("Failed to create agent because there is no valid NavMesh", l);   // 4.2.1's warning (NavMeshAgent.cpp:558)
		Manager.Register(l.Agent);
		if (Manager.Crowd != null && l.Agent.Index == -1)
			Debug.LogWarning("Failed to create agent because it is not close enough to the NavMesh", l);   // 4.2.1 (NavMeshAgent.cpp:572)
	}

	internal static void Unregister(EW2U4NavAgentLink l)
	{
		s_Links.Remove(l);
		Manager.Unregister(l.Agent);
	}
#endif
}

#if UNITY_5_3_OR_NEWER
// the 4.2.1 NavMeshAgent's place on the GameObject: its settings from the native component, its lifecycle, its transform
public class EW2U4NavAgentLink : MonoBehaviour
{
	public EW2U4NavPolys.NavMeshAgent421 Agent;
	NavMeshAgent m_Native;
	bool m_Bound, m_Registered, m_NativeEnabled;
	int m_LastX, m_LastY, m_LastZ;   // the position's bits (re-audit L3: an IEEE != misses -0.0 and repeats NaN)
	Transform[] m_Chain = new Transform[0];
	int[] m_ChainBits = new int[0];   // 3 per transform: localScale x, y, z bits

	public void Bind(NavMeshAgent native)
	{
		var a = new EW2U4NavPolys.NavMeshAgent421();
		a.Radius = native.radius; a.Height = native.height; a.Speed = native.speed; a.Acceleration = native.acceleration;
		a.AngularSpeed = native.angularSpeed; a.StoppingDistance = native.stoppingDistance; a.BaseOffset = native.baseOffset;
		a.AutoBraking = native.autoBraking; a.AutoRepath = native.autoRepath; a.AutoTraverseOffMeshLink = native.autoTraverseOffMeshLink;
		a.ObstacleAvoidanceType = (byte)native.obstacleAvoidanceType; a.AvoidancePriority = native.avoidancePriority;
		a.WalkableMask = unchecked((uint)native.areaMask);
		Transform t = transform;
		float off = native.baseOffset;
		a.GroundPosition = delegate { return t.TransformPoint(new Vector3(0f, -off, 0f)); };
		a.SetGroundPosition = delegate(Vector3 g) { t.position = g + (t.position - t.TransformPoint(new Vector3(0f, -off, 0f))); };
		Agent = a;
		m_Native = native;
		if (!m_Bound) { m_NativeEnabled = native.enabled; native.enabled = false; }   // the port is the agent now
		m_Bound = true;
		m_Registered = false;
		if (m_NativeEnabled && isActiveAndEnabled) { EW2U4NavHost.Register(this); m_Registered = true; }   // review K4: a disabled one stays out
		RememberPosition(); RememberScale();
	}

	// FillAgentParams' CalculateDimensionScales: max(|lossy x|, |lossy z|), |lossy y|, with 4.2.1's own lossy scale (v3: Unity 6's
	// lossyScale is other code and differs for a rotated transform: re-audit M1, EW2U4NavLossy.cs)
	internal void RefreshScale()
	{
		Vector3 s = EW2U4NavLossy.Of(transform);
		Agent.ScaleXZ = Mathf.Max(Mathf.Abs(s.x), Mathf.Abs(s.z)); Agent.ScaleY = Mathf.Abs(s.y);
	}

	void OnEnable() { if (m_Bound && m_NativeEnabled && !m_Registered && Agent != null) { EW2U4NavHost.Register(this); m_Registered = true; RememberPosition(); RememberScale(); } }
	void OnDisable() { if (m_Registered) { EW2U4NavHost.Unregister(this); m_Registered = false; } }
	void OnDestroy() { EW2U4NavHost.Forget(m_Native); }

	// a transform write the game forwarded (4.2.1's TransformChanged at the write): 1 position, 2 rotation, 8 scale
	public void Changed(int mask)
	{
		if (Agent == null) return;   // re-audit L4
		if ((mask & 8) != 0) { RefreshScale(); RememberScale(); }   // re-audit L1: a position-only change leaves the scale check armed
		Agent.TransformChanged(mask);
		RememberPosition();
	}

	public void Moved() { Changed(1); }

	static int B(float f) { return System.BitConverter.SingleToInt32Bits(f); }

	internal void CatchTransformWrite()
	{
		if (Agent == null) return;
		Vector3 p = transform.position;
		int mask = 0;
		if (B(p.x) != m_LastX || B(p.y) != m_LastY || B(p.z) != m_LastZ) mask |= 1;
		if (ScaleChainChanged()) mask |= 8;
		if (mask != 0) Changed(mask);
	}

	// the stored scales of the agent and its ancestors, and the chain itself (a reparent changes the lossy scale too)
	bool ScaleChainChanged()
	{
		int i = 0;
		for (Transform x = transform; x != null; x = x.parent, i++)
		{
			if (i >= m_Chain.Length || m_Chain[i] != x) return true;
			Vector3 s = x.localScale;
			if (B(s.x) != m_ChainBits[3 * i] || B(s.y) != m_ChainBits[3 * i + 1] || B(s.z) != m_ChainBits[3 * i + 2]) return true;
		}
		return i != m_Chain.Length;
	}

	void RememberScale()
	{
		int n = 0;
		for (Transform x = transform; x != null; x = x.parent) n++;
		if (m_Chain.Length != n) { m_Chain = new Transform[n]; m_ChainBits = new int[3 * n]; }
		int i = 0;
		for (Transform x = transform; x != null; x = x.parent, i++)
		{
			Vector3 s = x.localScale;
			m_Chain[i] = x; m_ChainBits[3 * i] = B(s.x); m_ChainBits[3 * i + 1] = B(s.y); m_ChainBits[3 * i + 2] = B(s.z);
		}
	}

	void RememberPosition() { Vector3 p = transform.position; m_LastX = B(p.x); m_LastY = B(p.y); m_LastZ = B(p.z); }

	// after the manager update (which moves the transform itself only with updatePosition on): the position only, so a scale write
	// that was not caught yet stays armed (re-audit L1)
	internal void Remember() { if (Agent != null) RememberPosition(); }
}
#endif
