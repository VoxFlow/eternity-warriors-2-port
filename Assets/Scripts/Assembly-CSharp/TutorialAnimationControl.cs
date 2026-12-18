using System.Collections;
using UnityEngine;

public class TutorialAnimationControl : MonoBehaviour
{
	public AnimationClip[] animations;

	public WrapMode _palyMode;

	private int currentIndex;

	private bool _isPlaying;

	private bool _isTutorial;

	private float _progressTime;

	private float _timeAtLastFrame;

	private float _timeAtCurrentFrame;

	private float _deltaTime;

	private AnimationState _currState;

	private void Start()
	{
		StartTutorial();
	}

	private void OnEnable()
	{
		StartTutorial();
	}

	private void OnDisable()
	{
		StopTutorial();
	}

	private IEnumerator UpdateCoroutine()
	{
		_timeAtLastFrame = Time.realtimeSinceStartup;
		while (_isTutorial)
		{
			_timeAtCurrentFrame = Time.realtimeSinceStartup;
			_deltaTime = _timeAtCurrentFrame - _timeAtLastFrame;
			_timeAtLastFrame = _timeAtCurrentFrame;
			if (_isPlaying)
			{
				_progressTime += _deltaTime;
				_currState.normalizedTime = _progressTime / _currState.length;
				base.GetComponent<Animation>().Sample();
				if (_progressTime >= _currState.length && _palyMode != WrapMode.Loop)
				{
					_currState.enabled = false;
					_isPlaying = false;
					PlayNext();
				}
			}
			yield return new WaitForEndOfFrame();
		}
		yield return null;
	}

	private void PlayAnimation(string suffix)
	{
		_progressTime = 0f;
		_currState = base.GetComponent<Animation>()[suffix];
		_currState.weight = 1f;
		_currState.blendMode = AnimationBlendMode.Blend;
		_currState.wrapMode = _palyMode;
		_currState.normalizedTime = 0f;
		_currState.enabled = true;
		_isPlaying = true;
	}

	public void StartTutorial()
	{
		_isTutorial = true;
		PlayAnimation(animations[0].name);
		StartCoroutine(UpdateCoroutine());
	}

	public void StopTutorial()
	{
		_isTutorial = false;
	}

	public void PlayNext()
	{
		PlayAnimation(animations[currentIndex++ % animations.Length].name);
	}
}
