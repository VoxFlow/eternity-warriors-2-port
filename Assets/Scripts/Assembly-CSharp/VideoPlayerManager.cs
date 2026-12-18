using System.Collections;
using UnityEngine;

public class VideoPlayerManager : MonoBehaviour
{
	public string _filename = "intro.mp4";

	public Color _backgroundColor = Color.black;

	public float _durationToDetectSkip = 45f;

	private float _skippedPercentage;

	private static VideoPlayerManager _instance;

	public float SkippedPercentage
	{
		get
		{
			return _skippedPercentage;
		}
	}

	public static VideoPlayerManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(VideoPlayerManager)) as VideoPlayerManager;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Start()
	{
		EW2U4DontDestroy.Apply(base.gameObject);
	}

	private void AppManagerStarted()
	{
		StartCoroutine(DoPlayVideo());
	}

	private IEnumerator DoPlayVideo()
	{
		float startTime = Time.realtimeSinceStartup;
#if UNITY_ANDROID || UNITY_IOS
		Handheld.PlayFullScreenMovie(_filename, _backgroundColor, FullScreenMovieControlMode.CancelOnInput, FullScreenMovieScalingMode.AspectFit);
#endif
		yield return null;
		float duration = Time.realtimeSinceStartup - startTime;
		if (_durationToDetectSkip > 0f)
		{
			_skippedPercentage = Mathf.Clamp01(duration / _durationToDetectSkip);
		}
	}
}
