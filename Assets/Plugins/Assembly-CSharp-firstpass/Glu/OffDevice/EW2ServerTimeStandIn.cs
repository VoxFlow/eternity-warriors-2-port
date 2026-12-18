// CD-057 (COMPAT_DEBT.md), PLATFORM_ADAPTER, user decision 2026-11-27: "Always on, all builds" (Boss Rush playable although the
// server-time request cannot be answered: Glu's PvP server ew2rankandroid.glu.com no longer resolves).
// Shipped: TowerSelectButtonController.OnButtonTapped refuses the Boss Rush towers (dungeon_05 / dungeon_05_h) while
// GameManager.IsServerTimeValid() is false (_serverTime == 0), sends HttpManager.requestServerTime ("get_time") and shows
// IDS_GET_SERVER_TIME_ERROR; only GameManager.onRevServerTime (a server answer) ever sets _serverTime. With the server dead every
// request ends in HttpManager.LateUpdate's error branch (connect_error from the WWW, time_out after 60 s, or server_error from a
// reply without "current_time") and Boss Rush stays locked for good.
// Port: when a get_time request ends in that error branch and no server time is held, the PC clock stands in for the answer:
// _serverTime = UTC seconds since 1970 (what the server's "current_time" carried: GameManager.GetRealServerTime adds it to the Unix
// epoch in UTC) and _realtimeSinceStartupForServerTime = floor(Time.realtimeSinceStartup), as onRevServerTime sets them. Every
// reader then runs its own shipped code (the tower button, BossRushManager.checkReset / getRefreashTime, OptionsController.Start).
// v1.1 (2026-11-27, user decision "Apply on Android too"): Android included (v1.0 kept the shipped lock there by an
// Application.platform check); the stand-in is the device clock on every platform. The request, its error handling and every other
// HttpManager path are unchanged. Release, development and harness builds alike.
using System;
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class EW2ServerTimeStandIn
	{
		public const string Version = "1.1";
		static readonly DateTime Epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);


		// whole UTC seconds since 1970 now (the server's current_time); Int32 holds it until 2038, as the shipped field does
		public static int UtcSecondsNow() { return UtcSeconds(DateTime.UtcNow); }
		public static int UtcSeconds(DateTime utc) { return (int)Math.Floor((utc - Epoch).TotalSeconds); }

	}
}
