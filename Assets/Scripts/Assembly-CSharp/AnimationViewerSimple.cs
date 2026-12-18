using System;
using UnityEngine;

[Serializable]
public class AnimationViewerSimple : MonoBehaviour
{
	public delegate void EventHandle(int param);

	public delegate void EventHandle3(int param, EW_ANI_EVENT_TYPE eventType, int eventParam);

	private AniClip _aniClip;

	private Animation _animationSource;

	[HideInInspector]
	public string _currentAni;

	public EventHandle AnimationOver;

	public EventHandle CameraIsShake;

	public EventHandle FireRangeDamage;

	public EventHandle PlayParticleEffect;

	private Transform thisTransform;

	private AnimationState _currentState;

	private float[] _aniSpeed;

	public ParticleListArray _particleListArray;

	public AniClip ClipInfo
	{
		get
		{
			return _aniClip;
		}
	}

	public void ResetAllInterface()
	{
		AnimationOver = null;
		CameraIsShake = null;
		FireRangeDamage = null;
		PlayParticleEffect = null;
	}

	private void Awake()
	{
		thisTransform = base.transform;
		_animationSource = GetComponent<Animation>();
		_aniClip = GetComponent<AniClip>();
		if (thisTransform.parent != null && thisTransform.parent.GetComponent<IObjectEW>() != null)
		{
			BulletBase component = thisTransform.parent.GetComponent<BulletBase>();
			component._aniViewSimple = this;
		}
	}

	private void AniOver(int param)
	{
	}

	private void EventFireRange(int param)
	{
	}

	private void EventSetCameraAni(int param)
	{
		CameraController.Inst().SetCameraAnimation(param);
	}

	private void EventPlayParticle(int param)
	{
		PlayParticleEffect(param);
	}

	private void PlayParticleByName(string name)
	{
		char[] separator = new char[1] { '&' };
		string[] array = name.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (_currentAni == array[0])
		{
			_particleListArray.PlayParticle(array[1]);
		}
	}

	public void SetAniLoop(string aniName, WrapMode wrapMode)
	{
		if (_animationSource != null)
		{
			_animationSource[aniName].wrapMode = wrapMode;
		}
	}

	public void ConnectFuntion(ref EventHandle src, EventHandle targ)
	{
		src = (EventHandle)Delegate.Combine(src, targ);
	}

	public void ConnectFuntion(ref EventHandle3 src, EventHandle3 targ)
	{
		src = (EventHandle3)Delegate.Combine(src, targ);
	}

	public void DisconnectFuntion(ref EventHandle src, EventHandle targ)
	{
		src = (EventHandle)Delegate.Remove(src, targ);
	}

	public void DisconnectFuntion(ref EventHandle3 src, EventHandle3 targ)
	{
		src = (EventHandle3)Delegate.Remove(src, targ);
	}

	public void PlayAni(string name)
	{
		if (_animationSource != null)
		{
			_animationSource.Play(name);
		}
	}

	public void EventPlaySFX(string name)
	{
		SoundManager.Instance.PlaySoundEffect(name, thisTransform.position);
	}

	private void OnDestroy()
	{
		ResetAllInterface();
	}

	public bool AllOver()
	{
		return !_animationSource.isPlaying;
	}
}
