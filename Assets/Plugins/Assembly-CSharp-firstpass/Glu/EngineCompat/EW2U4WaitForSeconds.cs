// CD-041 (COMPAT_DEBT.md, 2026-11-14; KB topic 27 L-API-21): Unity 4.2.1's WaitForSeconds resume frame. Measured with one probe source in
// both engines (Inventory/probes/drop_twoengine EW2WaitProbe v1: 16 waits x 120 start phases, Time.captureFramerate 30 and 60) and fitted
// with Inventory/tools/wait_rule_fit.py v1.1 against each engine's own clock:
//   4.2.1: wake = (float)(start time as a double + seconds), resume in the first LATER frame whose (float)time >= wake
//          (1920 / 1920 at 30 fps and 1920 / 1920 at 60 fps; KB rule F, as Unity 3.5.6 / 4.0.1f2);
//   Unity 6: the same compare at full double precision, one frame later in 551 / 1920 (30 fps) and 696 / 1920 (60 fps) cases.
// This class reproduces the 4.2.1 rule (1920 / 1920 at both rates on Unity 6). It is a CustomYieldInstruction, so it uses scaled game time as
// WaitForSeconds does. EW2 starts no wait from a physics callback (census 2026-11-14: 21 FixedUpdate / OnTrigger / OnCollision methods,
// 0 StartCoroutine), so the KB's physics-context start (fixed time) is not modelled. Used at every `yield return new WaitForSeconds(...)`
// of the game (Inventory/tools/cd041_wait_rewrite.py).
using UnityEngine;

public sealed class EW2U4WaitForSeconds : CustomYieldInstruction
{
	readonly float m_Wake;
	readonly int m_StartFrame;

	public EW2U4WaitForSeconds(float seconds)
	{
		m_Wake = (float)(Time.timeAsDouble + seconds);
		m_StartFrame = Time.frameCount;
	}

	// 4.2.1 never resumes a wait in the frame that started it (a 0 s wait resumes next frame, measured).
	public override bool keepWaiting { get { return Time.frameCount == m_StartFrame || (float)Time.timeAsDouble < m_Wake; } }
}
