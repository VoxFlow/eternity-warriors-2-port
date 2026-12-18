// CD-024 (COMPAT_DEBT.md), PLATFORM_ADAPTER (KB topic 27 L-PLAT-20; user decision 2026-11-05 "Fix both"): the shipped Android
// player ran the game's float / double parsing and formatting under the invariant culture (libmono on Android: no LC_ALL/LANG
// -> "C"); a Windows player takes the user's region, and on a comma-decimal Windows (de-DE, fr-FR, vi-VN, ...) float.Parse("0.7")
// returns 7 with no error. 58 parse sites in game and plugin code read config, store and save values this way.
// Rule: before the first scene loads, the process's default culture and the main thread's culture are the invariant culture.
// Harness / editor builds only: -ew2culture <name> sets that culture instead (planted fault for the check), never in release.
using System.Globalization;
using System.Threading;
using UnityEngine;

public static class EW2Culture
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	static void Pin()
	{
		CultureInfo c = CultureInfo.InvariantCulture;
		CultureInfo.DefaultThreadCurrentCulture = c;
		CultureInfo.DefaultThreadCurrentUICulture = c;
		Thread.CurrentThread.CurrentCulture = c;
		Thread.CurrentThread.CurrentUICulture = c;
	}
}
