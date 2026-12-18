// CD-006 (COMPAT_DEBT.md), v4 (2026-11-05), SOURCE_FAITHFUL shim. v4 = re-fit to Unity 4.2.1f4 (the shipped engine; v1-v3 were
// fitted to Unity 4.5.4, K30/K31): the agent never moves the transform (4.2.1 keeps updatePosition off after the game's Stop +
// destination, enemies move at the game's own 3.00 m/s), and the game reads the agent's post-avoidance velocity as
// desiredVelocity (4.2.1 slows and swerves round obstacles with the steering target unchanged). Evidence and the A/B of the
// variants: Reports/P3n/fence/README.md "v4". Rules 1-3 below describe 4.5 and stay for the probe A/B (-ew2u45step, -ew2u4dv 0).
// v3 header:
// CD-006 (COMPAT_DEBT.md), v3, SOURCE_FAITHFUL shim: Unity 4 NavMeshAgent stop/resume and position semantics on Unity 6,
// used at the game's own call sites (ArcherAI, SkeletonAI: Stop and the destination setter). Same source compiles in
// Unity 4.5 (Inventory/probes), where it only calls the engine, so the probe checks the rules against the original.
// Measured rules (EW2AgentSteerProbe, Unity 4.5.4f1 proxy for 4.2.1f4, Reports/P3n/steer):
//  1. Stop(stopUpdates) marks the agent stopped; the next destination set resumes it and sets updatePosition = true
//     (stopUpdates true or false; updatePosition false before or after Stop; updateRotation unchanged). Without a Stop,
//     setting a destination leaves the flags alone (v5-v6: modes stoponly, nopos, late, stoponce, prefalse, stopfalse).
//     Unity 6: Stop keeps isStopped and the destination setter neither resumes nor touches the flags.
//  2. An agent driving its transform while script code also moves that transform (the AI's CharacterController.Move in
//     Update): Unity 4.5 adds the agent's step to the move (4.00 m/s = 3 + 1), Unity 6 resyncs the agent to the transform
//     and drops its step (3.00 m/s; nextPosition == transform every frame, velocity 1) (v8-v10: walkmove, walkmove1,
//     walkmoveA100; the KB L-SYS-29 "equal" does not hold here).
//  3. (v3, P3n-dv) desiredVelocity under rule 2: 4.5 steers from the script-moved transform at the corner of the corridor
//     as the agent left it, and moves the corridor along only afterwards. A move that carries the enemy past a corner gives
//     one frame pointing back at it (28 frames in 11/12 chase cases, Unity 6 none); and the frame the path arrives reports
//     zero (12/12). Measured offline on Reports/P3n/steer/v12 (direction from the previous frame's end position to a path
//     corner within 2 deg on 42/46 reversal and 1,649/1,673 other frames). Unity 6: EW2U4AgentMotion keeps that value for
//     the next frame's read through DesiredVelocity.
// Unity 6 implementation of 2 for resumed agents: the engine's updatePosition stays off and EW2U4AgentMotion places the
// agent at the transform after every game Update (execution order 10000) and the transform at the agent's simulated
// position in LateUpdate, i.e. 4.5's order: external move first, then the agent's step from there.
// Not covered (not used by EW2, not measured): Resume(), ResetPath, Warp while stopped; a game write to updatePosition
// after a resume; Stop on an agent not yet on a navmesh (Unity 6 ignores it with an error; 4.5 had already placed it).
// v6 (2026-11-25, CD-006 phase 5c-3): with EW2U4NavHost.Enabled (on by default since phase 6, 2026-11-30; -ew2crowd5 turns it off) every entry routes to the 4.2.1 NavMeshAgent port
// (EW2U4NavGlue.cs, EW2U4NavHost.cs: judged against the 4.2.1 editor in play); SetDestination returns its result (4.2.1's bool;
// the game's call sites ignore it), and SetUpdatePosition / SetUpdateRotation / Velocity / RemainingDistance / SteeringTarget /
// PathPending are new entries (the game's updatePosition / updateRotation writes go through them). Off: v5 as before.
using System.Collections.Generic;
using UnityEngine;
#if UNITY_5_3_OR_NEWER
using UnityEngine.AI;
#endif

public static class EW2U4NavAgent
{
	// release form (the 4.2.1 NavMesh manager port, EW2U4NavHost, always on): every call goes to the agent's 4.2.1 agent
	public static void Stop(NavMeshAgent agent, bool stopUpdates) { EW2U4NavHost.For(agent).Stop(stopUpdates); }
	public static bool SetDestination(NavMeshAgent agent, Vector3 target) { return EW2U4NavHost.For(agent).SetDestination(target); }
	// the game's updatePosition / updateRotation writes (ArcherAI, SkeletonAI Awake)
	public static void SetUpdatePosition(NavMeshAgent agent, bool on) { EW2U4NavHost.For(agent).UpdatePosition = on; }
	public static void SetUpdateRotation(NavMeshAgent agent, bool on) { EW2U4NavHost.For(agent).UpdateRotation = on; }
	public static Vector3 Velocity(NavMeshAgent agent) { return EW2U4NavHost.For(agent).Velocity; }
	public static float RemainingDistance(NavMeshAgent agent) { return EW2U4NavHost.For(agent).RemainingDistance; }
	public static Vector3 SteeringTarget(NavMeshAgent agent) { return EW2U4NavHost.For(agent).SteeringTarget; }
	public static bool PathPending(NavMeshAgent agent) { return EW2U4NavHost.For(agent).PathPending; }
	// the game's CharacterController.Move on an agent's object (SysCharController.Move) and its other transform writes: 4.2.1's
	// TransformChanged (mask 1 position, 2 rotation, 8 scale)
	public static void NotifyMove(Transform t) { EW2U4NavHost.Notify(t, 1); }
	public static void NotifyTransform(Transform t, int mask) { EW2U4NavHost.Notify(t, mask); }
	// the game's hasPath and desiredVelocity reads (AI.GetNavWay)
	public static bool HasPath(NavMeshAgent agent) { return EW2U4NavHost.For(agent).HasPath; }
	public static Vector3 DesiredVelocity(NavMeshAgent agent) { return EW2U4NavHost.For(agent).DesiredVelocity; }
}

