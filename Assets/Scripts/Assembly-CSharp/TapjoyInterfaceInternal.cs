using Glu;
using UnityEngine;

public class TapjoyInterfaceInternal : MonoBehaviour
{
	private const string _gameObjectName = "TapjoyPlugin";

	public uint serverTapjoyPoints;

	private bool _isVideoPlaying;

	public bool isOfferwallOpen;

	public Tapjoy.VideoAdStateChangedHandler videoAdStateChangedHandler;

	public Tapjoy.OfferwallStateChangedHandler offerwallStateChangedHandler;

	public bool isVideoPlaying
	{
		get
		{
			return _isVideoPlaying;
		}
	}

	public static TapjoyInterfaceInternal CreateInstance()
	{
		GameObject gameObject = GameObject.Find("TapjoyPlugin");
		if (gameObject == null)
		{
			gameObject = new GameObject("TapjoyPlugin");
		}
		EW2U4DontDestroy.Apply(gameObject);
		gameObject.AddComponent<TapjoyPlugin>();
		return gameObject.AddComponent<TapjoyInterfaceInternal>();
	}

	private void Awake()
	{
		TapjoyPlugin.getTapPointsSucceeded += GetTapPointsSucceededHandler;
		TapjoyPlugin.videoAdStarted += VideoAdStartedHandler;
		TapjoyPlugin.videoAdFailed += VideoAdFailedHandler;
		TapjoyPlugin.videoAdCompleted += VideoAdCompleteHandler;
		TapjoyPlugin.viewClosed += ViewClosedHandler;
		TapjoyPlugin.showOffersFailed += OfferwallFailedHandler;
	}

	private void GetTapPointsSucceededHandler(int points)
	{
		Tapjoy.TapjoyLogger.Debug("GetTapPointsSucceeded event with points = {0}", points);
		int num = TapjoyPlugin.QueryTapPoints();
		if (num >= 0)
		{
			serverTapjoyPoints = (uint)num;
		}
	}

	private void VideoAdStartedHandler()
	{
		Tapjoy.TapjoyLogger.Debug("VideoAdStarted event");
		_isVideoPlaying = true;
		if (videoAdStateChangedHandler != null)
		{
			videoAdStateChangedHandler(true);
		}
	}

	private void VideoAdFailedHandler()
	{
		Tapjoy.TapjoyLogger.Debug("VideoAdFailed event");
		_isVideoPlaying = false;
		if (videoAdStateChangedHandler != null)
		{
			videoAdStateChangedHandler(false);
		}
	}

	private void VideoAdCompleteHandler()
	{
		Tapjoy.TapjoyLogger.Debug("VideoAdComplete event");
		_isVideoPlaying = false;
		if (videoAdStateChangedHandler != null)
		{
			videoAdStateChangedHandler(false);
		}
	}

	private void OfferwallFailedHandler()
	{
		Tapjoy.TapjoyLogger.Debug("Offerwall failed to open");
		if (offerwallStateChangedHandler != null)
		{
			offerwallStateChangedHandler(Tapjoy.OfferwallState.Failed);
		}
	}

	private void ViewClosedHandler(TapjoyViewType viewType)
	{
		Tapjoy.TapjoyLogger.Debug("ViewClosed event of view type " + viewType);
		if (viewType == TapjoyViewType.OFFERWALL)
		{
			isOfferwallOpen = false;
			if (offerwallStateChangedHandler != null)
			{
				offerwallStateChangedHandler(Tapjoy.OfferwallState.Closed);
			}
			TapjoyPlugin.GetTapPoints();
		}
	}
}
