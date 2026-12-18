using System;
using Glu;
using UnityEngine;

[Serializable]
public class PluginTapjoy
{
	public delegate void TapjoyPointHandler(uint totalPnt);

	public static string _appKey;

	public static string _secretKey;

	private static float _tik;

	private static float _timeStep = 10f;

	private static uint _tapjoyPoint;

	private static TapjoyPointHandler _tapjoyPntHandler;

	private static bool _isTapJoyOpen_LastRecord;

	public static void Init(string appKey, string secretKey, bool showVideo, Tapjoy.VideoAdStateChangedHandler videoHandler)
	{
		_appKey = appKey;
		_secretKey = secretKey;
		Tapjoy.Initialize(_appKey, _secretKey, showVideo);
		_tapjoyPoint = Tapjoy.GetPoints();
		_tik = _timeStep;
		RegisterVideoCallback(videoHandler);
	}

	public static void RegisterVideoCallback(Tapjoy.VideoAdStateChangedHandler handler)
	{
		Tapjoy.onVideoAdStateChanged += handler;
	}

	public static void RegisterPointCallback(TapjoyPointHandler handler)
	{
		_tapjoyPntHandler = handler;
	}

	public static void Update()
	{
		_tik -= Time.deltaTime;
		if (_tik <= 0f)
		{
			uint points = Tapjoy.GetPoints();
			if (points != _tapjoyPoint && _tapjoyPntHandler != null)
			{
				_tapjoyPntHandler(points);
			}
			_tapjoyPoint = points;
			_tik = _timeStep;
		}
		if (_isTapJoyOpen_LastRecord && !IsTapJoyOpen())
		{
			PluginManager.Instance.ShowPlayHaven(PluginManager.Instance._PlayHavenPlacementTjclosed);
		}
		_isTapJoyOpen_LastRecord = IsTapJoyOpen();
	}

	public static uint GetTapjoyPoint()
	{
		return _tapjoyPoint;
	}

	public static void ResumeTapjoy()
	{
	}

	public static void Destroy()
	{
	}

	public static void ActionComplete(string id)
	{
		TapjoyPlugin.ActionComplete(id);
	}

	public static void ShowTapjoy()
	{
		Tapjoy.OpenOfferwall();
	}

	public static bool IsTapJoyOpen()
	{
		return false;
	}
}
