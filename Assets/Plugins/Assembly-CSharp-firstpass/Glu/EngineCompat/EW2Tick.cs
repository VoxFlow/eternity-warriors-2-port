// EW2 CD-081 (2026-12-10, moved out of EW2TickDriver.cs for the RC8 release check: the release strips the driver, and kept code
// (EW2FramePacing, EW2DesktopControls) asks this class, so the released project did not compile). What game code asks about the
// 30 Hz game tick. Only EW2TickDriver (harness / editor builds, -ew2tick) sets Active; without it, as in every release build,
// every frame is a tick and Count is Time.frameCount: the shipped meaning, the original code path.
// CARD-EXEMPT: engine-compat shim (CD-081), verified by EW2TickCheck (O1 inertness hash, plants) and the pilot runs in
// Reports/FRAMERATE_DESIGN/STAGE_A_RESULTS.md.
using UnityEngine;

namespace Glu.EngineCompat
{
	// What game code asks (always compiled). Tick off: every frame is a tick and Count is Time.frameCount (the shipped meaning).
	public static class EW2Tick
	{
		public static bool Active { get; internal set; }
		internal static bool s_isTick = true;
		internal static int s_count;
		public static bool IsTickFrame { get { return !Active || s_isTick; } }
		public static int Count { get { return Active ? s_count : Time.frameCount; } }
	}
}
