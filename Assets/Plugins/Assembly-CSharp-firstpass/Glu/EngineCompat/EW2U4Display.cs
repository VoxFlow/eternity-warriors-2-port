// CD-065 (COMPAT_DEBT.md, 2026-12-01, Release PLAN phase 1 lead AIRPLAY-1), SOURCE_FAITHFUL (engine-semantic): Unity 4.2.1's
// Display.displays on the port's platforms. In 4.2.1 the managed array starts as { main } (UnityEngine.Display..cctor) and only
// the native engine can grow it, through Display.RecreateDisplays. The 4.2.1 Windows editor (Unity.exe), the Windows players
// (player_win.exe, 32 / 64, development) and the Android players (libunity.so) never name RecreateDisplays (0 occurrences;
// positive control: DoSendMouseEvents, a method the native engine calls by name, 1 in each). So the game always saw ONE
// display there. iOS (AirPlay) was the only engine that grew it. Unity 6 lists every monitor on Windows, so AirPlayManager's
// split-screen TV mode (numpad Enter in combat) became reachable on a two-monitor PC, which the original never showed.
// Rule: the count the game reads is 4.2.1's, 1.
public static class EW2U4Display
{
	// a property, not a const: a const would make the game's tests compile-time constants (unreachable-code warnings)
	public static int Count { get { return 1; } }
}
