// CD-044 (COMPAT_DEBT.md), L-PLAT-19, user decision 2026-11-16: "On Android I want it to open the Playstore (idc that it's no
// longer there) & on PC I want it to open the playstore link on default browser".
// The shipped rate-game URL (LocalizationHelper.getRateGameURL; used by HttpManager.cs:728 and SummaryUIController.cs:411) is
// "market://details?id=<package>" on google builds and "amzn://apps/android?p=<package>" otherwise. On Android it is returned
// unchanged (the store app handles it, as shipped). Anywhere else a store scheme has no handler (Windows shows "pick an app"),
// so it becomes the Play Store web page https://play.google.com/store/apps/details?id=<package>, which Application.OpenURL opens
// in the default browser. Any other URL is returned unchanged. Pure function of (url, platform). Checked in the player: the
// campaign pilot writes compat_rate_url (shipped -> opened) and compat_store_link_cases (planted inputs) to its summary.
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public static class EW2StoreLink
	{
		public const string PlayWeb = "https://play.google.com/store/apps/details?id=";

		public static string ForPlatform(string url)
		{
			return ForPlatform(url, Application.platform == RuntimePlatform.Android);
		}

		public static string ForPlatform(string url, bool android)
		{
			if (android || string.IsNullOrEmpty(url)) return url;
			string pkg = null;
			if (url.StartsWith("market://details?id=", System.StringComparison.Ordinal)) pkg = url.Substring("market://details?id=".Length);
			else if (url.StartsWith("amzn://apps/android?p=", System.StringComparison.Ordinal)) pkg = url.Substring("amzn://apps/android?p=".Length);
			if (pkg == null) return url;
			int amp = pkg.IndexOf('&');
			if (amp >= 0) pkg = pkg.Substring(0, amp);
			return pkg.Length > 0 ? PlayWeb + pkg : url;
		}
	}
}
