// CD-011 (COMPAT_DEBT.md), PLATFORM_ADAPTER: the dead Glu content hosts answered at the transport boundary (P4c,
// Reports/P4c/p4c_plan.md step 3). A device today reaches these hosts' failure through DNS/HTTP: the WWW completes on a later
// frame with www.error set, and the callers take their ConnectionError branch (version check: offline; store: the bundled
// 056a68f_431). Here a request for a dead host is pointed at a local file URL that cannot exist, which fails the same way
// without network traffic. It also keeps a third party who re-registers a Glu domain or S3 bucket name from serving anything to
// the game. Every other URL is returned unchanged.
// v2 (2026-12-02, second review R7, the user: "Blank stored, redirect active"): every Glu-owned host (glu.com and any subdomain),
// Glu's S3 buckets (bjstudio, gluservices, bjwd), the CloudFront distribution and Glu's internal stage address 10.5.4.142, and
// two more sites: HttpManager's PvP / rank server request (ew2rankandroid.glu.com: no longer resolves, so connect_error as before;
// CD-057's server-time stand-in reads that branch) and GluPushManager's token registration (runs only once a push token exists).
// Sites: AppManager version checks (2), StoreDataManager online store request (1), HttpManager.Send (1), GluPushManager (1).
using System;
using System.IO;
using UnityEngine;

public static class EW2DeadHost
{
	static readonly string[] s_Dead =
	{
		"bjstudio.s3.amazonaws.com", "gluservices.s3.amazonaws.com", "bjwd.s3.amazonaws.com", "d2fo9k0pax5pvp.cloudfront.net",
		"10.5.4.142",
	};

	public static bool IsDead(string host)
	{
		if (string.IsNullOrEmpty(host))
		{
			return false;
		}
		string h = host.ToLowerInvariant();
		return Array.IndexOf(s_Dead, h) >= 0 || h == "glu.com" || h.EndsWith(".glu.com", StringComparison.Ordinal);
	}

	public static string Url(string url)
	{
		Uri u;
		if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url, UriKind.Absolute, out u) || !IsDead(u.Host))
		{
			return url;
		}
		// a path under a folder this player never creates: the request fails with www.error set
		string missing = Path.Combine(Path.Combine(Application.temporaryCachePath, "ew2-dead-host"), u.Host).Replace('\\', '/');
		return "file:///" + missing.TrimStart('/') + u.AbsolutePath;
	}
}
