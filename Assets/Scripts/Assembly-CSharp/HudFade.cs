using System;
using UnityEngine;

public class HudFade : MonoBehaviour
{
	public enum State
	{
		FadeOut = 0,
		Idle = 1,
		FadeIn = 2,
		Finished = 3
	}

	public float _fadeOutTime = 0.1f;

	public float _fadeInTime = 0.1f;

	public float _lifeTime = 0.5f;

	public bool _autoFadeIn = true;

	public GameObject _texture;

	public bool _keepFadeTexture;

	private GameObject _textureInstance;

	private LegacyGUITexture _guiTexture;

	private float _currentTime;

	private float _stateAlpha;

	private State _fadeState = State.Finished;

	public Action<State> EventChangeState;

	public bool AutoFadeIn
	{
		get
		{
			return _autoFadeIn;
		}
		set
		{
			_autoFadeIn = value;
		}
	}

	public State FadeState
	{
		get
		{
			return _fadeState;
		}
	}

	private void Awake()
	{
		_textureInstance = UnityEngine.Object.Instantiate(_texture) as GameObject;
		if (_keepFadeTexture)
		{
			EW2U4DontDestroy.Apply(_textureInstance);
		}
		_guiTexture = _textureInstance.GetComponent<LegacyGUITexture>();
		_guiTexture.enabled = false;
		_guiTexture.pixelInset = new Rect(0f, 0f, Screen.width, Screen.height);
		_textureInstance.transform.position = new Vector3(0f, 0f, 6f);
		Color black = Color.black;
		black.a = 0f;
		_guiTexture.color = black;
	}

	public void FadeOut()
	{
		_fadeState = State.FadeOut;
		_currentTime = 0f;
		Color black = Color.black;
		black.a = 0f;
		_guiTexture.color = black;
		_stateAlpha = _guiTexture.color.a;
		_guiTexture.enabled = true;
		if (EventChangeState != null)
		{
			EventChangeState(_fadeState);
		}
	}

	public void FadeIn()
	{
		Color black = Color.black;
		black.a = 1f;
		_guiTexture.color = black;
		_stateAlpha = _guiTexture.color.a;
		_guiTexture.enabled = true;
		_fadeState = State.FadeIn;
		if (EventChangeState != null)
		{
			EventChangeState(_fadeState);
		}
	}

	private void Update()
	{
		Color black = Color.black;
		switch (_fadeState)
		{
		case State.FadeOut:
		{
			_currentTime += Time.deltaTime;
			float num = _stateAlpha + _currentTime / _fadeOutTime;
			if (num >= 1f)
			{
				num = 1f;
				_stateAlpha = 1f;
				_currentTime = 0f;
				_fadeState = State.Idle;
				if (EventChangeState != null)
				{
					EventChangeState(_fadeState);
				}
			}
			black.a = num;
			_guiTexture.color = black;
			break;
		}
		case State.Idle:
			if (!_autoFadeIn)
			{
				break;
			}
			_currentTime += Time.deltaTime;
			if (_currentTime >= _lifeTime)
			{
				_currentTime = 0f;
				_fadeState = State.FadeIn;
				if (EventChangeState != null)
				{
					EventChangeState(_fadeState);
				}
			}
			break;
		case State.FadeIn:
		{
			_currentTime += Time.deltaTime;
			float num = _stateAlpha - _currentTime / _fadeInTime;
			if (num <= 0f)
			{
				num = 0f;
				_stateAlpha = 0f;
				_currentTime = 0f;
				_guiTexture.enabled = false;
				_fadeState = State.Finished;
				if (EventChangeState != null)
				{
					EventChangeState(_fadeState);
				}
			}
			black.a = num;
			_guiTexture.color = black;
			break;
		}
		}
	}
}
