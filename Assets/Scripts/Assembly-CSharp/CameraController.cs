using System;
using UnityEngine;

public class CameraController : MonoBehaviour
{
	protected Camera _coreCamera;

	private Transform thisTransform;

	protected FeatureCamera _currentCamera;

	protected FeatureCamera _oldCamera;

	public FeatureCamera DefaultCamera;

	public FeatureCamera The3rdRoleCamera;

	public FeatureCamera DefaultCamera_Arena;

	public FeatureCamera PVPCamera;

	protected float _timer;

	protected float _duration;

	protected GameObject _callbackTarget;

	protected string _callbackname = string.Empty;

	protected SkillCamera _skillCamera;

	protected float _skillTime;

	protected SkillCamera _lastSkillCamera;

	protected SkillCamera _defaultSkillCamera;

	public SkillCameraList skillCamera;

	public SkillCameraList skillCameraThe3rdRoleView;

	public SkillCameraList skillCamera_Arena;

	public SkillCameraList skillCamera_PVP;

	public ShakeData shakeData;

	protected ShakeCamera _shakeCamera;

	protected float _fovFactor;

	protected Animation _preserveEffect;

	protected float _rotationOffsetAngle;

	private UnderWater underWaterEffect;

	protected static CameraController _instance;

	public Camera uiCam;

	public Camera apCam;

	public bool Is3rdRoleCameraEnabled { get; set; }

	public bool IsCameraArenaEnabled { get; set; }

	public bool IsPVPCameraEnabled { get; set; }

	public bool IsCameraTransforming { get; set; }

	public bool IsFullScreenEffectEnabled
	{
		get
		{
			if ((bool)underWaterEffect)
			{
				return underWaterEffect.IsEnabled;
			}
			return false;
		}
		set
		{
			if ((bool)underWaterEffect)
			{
				underWaterEffect.IsEnabled = value;
			}
		}
	}

	public Camera MainCamera
	{
		get
		{
			return _coreCamera;
		}
	}

	public static CameraController Inst()
	{
		if (_instance == null)
		{
			_instance = UnityEngine.Object.FindFirstObjectByType(typeof(CameraController)) as CameraController;
		}
		return _instance;
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	public void StartPreserveEffect()
	{
		_preserveEffect.Play("shake3_loop");
	}

	public void StopPreserveEffect()
	{
		_preserveEffect.Stop();
	}

	private void Awake()
	{
		IsCameraArenaEnabled = false;
		Is3rdRoleCameraEnabled = false;
		IsPVPCameraEnabled = false;
		IsCameraTransforming = false;
		apCam.enabled = false;
	}

	private void Start()
	{
		thisTransform = base.transform;
		if (NetworkManager.Instance.IsPVPEnabled)
		{
			IsPVPCameraEnabled = true;
		}
		if ((bool)CombatController.Instance._playerspawn)
		{
			SpawnPointInfo component = CombatController.Instance._playerspawn.GetComponent<SpawnPointInfo>();
			if ((bool)component)
			{
				_rotationOffsetAngle = component._spawnFaceToAngle;
			}
		}
		_preserveEffect = base.gameObject.transform.Find("cameraeffect").gameObject.GetComponent<Animation>();
		_coreCamera = this.GetComponentInChildrenU4<Camera>();
		_timer = 0f;
		_duration = 1000f;
		_shakeCamera = new ShakeCamera();
		_shakeCamera.SetAnim(_coreCamera.gameObject.GetComponent<Animation>(), _coreCamera.gameObject.GetComponent<Animation>().clip.name);
		SetDefaultCamera(true);
		_oldCamera = null;
		_fovFactor = GameManager.Instance.GetFovFactor();
		if (RenderSettings.skybox != null)
		{
			_coreCamera.clearFlags = CameraClearFlags.Skybox;
		}
		else
		{
			_coreCamera.clearFlags = CameraClearFlags.Color;
			_coreCamera.backgroundColor = RenderSettings.fogColor;
		}
		int deviceLevel = GameManager.Instance.GetDeviceLevel();
		int num = LayerMask.NameToLayer("LOD_low");
		int num2 = LayerMask.NameToLayer("LOD_high");
		_coreCamera.cullingMask &= ~((1 << num) | (1 << num2));
		if (deviceLevel <= 2)
		{
			_coreCamera.cullingMask |= 1 << num;
		}
		else
		{
			_coreCamera.cullingMask |= 1 << num2;
		}
		_defaultSkillCamera = new SkillCamera();
		_defaultSkillCamera._cameraName = "last skill camera";
		_defaultSkillCamera._fadeIn = 0f;
		_defaultSkillCamera._last = 0f;
		_defaultSkillCamera._fadeOut = 0f;
		_defaultSkillCamera._horizontalRotation = 0f;
		_defaultSkillCamera._verticalRotation = 0f;
		_defaultSkillCamera._radius = 0f;
		_defaultSkillCamera._fieldOfView = _currentCamera.FieldOfView;
		_defaultSkillCamera._shakeEffect = string.Empty;
		_defaultSkillCamera._shakeTime = 0f;
		underWaterEffect = (UnderWater)_coreCamera.GetComponent("UnderWater");
	}

	private void LateUpdate()
	{
		underWaterEffect.enabled = IsFullScreenEffectEnabled;
		if (_currentCamera != null && _currentCamera.Target != null)
		{
			UpdateInternal(Time.deltaTime);
		}
		_shakeCamera.Update(Time.deltaTime);
	}

	private void UpdateInternal(float deltaTime)
	{
		Vector3 vector = _currentCamera.Target.position;
		if (_oldCamera == null)
		{
			_currentCamera.UpdateLocal(ref _coreCamera, ref thisTransform);
		}
		else
		{
			_timer += deltaTime;
			float num = Mathf.Min(_timer / _duration, 1f);
			_currentCamera.UpdateLocal(num, _oldCamera, ref _coreCamera, ref thisTransform);
			vector = Vector3.Lerp(_oldCamera.Target.position, vector, num);
			if (num >= 1f)
			{
				if (num > 1f)
				{
					IsCameraTransforming = false;
				}
				_oldCamera = null;
				if (_callbackTarget != null && _callbackname != null)
				{
					_callbackTarget.SendMessage(_callbackname);
				}
			}
		}
		if (_skillCamera != null && (_currentCamera == DefaultCamera || _currentCamera == The3rdRoleCamera || _currentCamera == DefaultCamera_Arena || _currentCamera == PVPCamera))
		{
			_skillTime += deltaTime;
			float num2 = _skillTime - _skillCamera._fadeIn - _skillCamera._last;
			if (num2 <= 0f)
			{
				float percent = Mathf.Min(_skillTime / _skillCamera._fadeIn, 1f);
				_skillCamera.RunCamera(percent, ref _coreCamera, ref thisTransform, _lastSkillCamera);
			}
			else
			{
				float percent2 = 1f - Mathf.Min(num2 / _skillCamera._fadeOut, 1f);
				_skillCamera.RunCamera(percent2, ref _coreCamera, ref thisTransform);
				if (num2 >= _skillCamera._fadeOut)
				{
					_skillCamera = null;
					_shakeCamera.StopShake();
				}
			}
		}
		if (!Is3rdRoleCameraEnabled)
		{
			EW2U4Xf.LookAt(thisTransform, Vector3.zero);
			thisTransform.position += vector;
		}
		else if (IsCameraTransforming)
		{
			EW2U4Xf.LookAt(thisTransform, Vector3.zero);
			thisTransform.position += vector;
			UpdateRotationToFollowPlayer(_timer / _duration);
		}
		else
		{
			thisTransform.position += vector;
		}
		_coreCamera.fieldOfView *= _fovFactor;
		if (SceneSettings.g_lightInfo != null && SceneSettings.g_lightInfo._projectCamera != null && SceneSettings.g_lightInfo._projectCamera.enabled)
		{
			SceneSettings.g_lightInfo._projectCamNode.position = vector;
		}
	}

	public void UpdateRotationToFollowPlayer(float percent)
	{
		Quaternion to = EW2U4Xf.AngleAxis(_rotationOffsetAngle, Vector3.up);
		EW2U4Xf.SetRot(thisTransform, EW2U4Xf.Lerp(EW2U4Xf.Rot(thisTransform), to, percent));
		Vector3 vector = thisTransform.position - _currentCamera.Target.position;
		float f = (float)Math.PI / 180f * _rotationOffsetAngle;
		Vector3 one = Vector3.one;
		one.x = vector.x * Mathf.Cos(f) + vector.z * Mathf.Sin(f);
		one.z = (-vector.x) * Mathf.Sin(f) + vector.z * Mathf.Cos(f);
		one.y = vector.y;
		Vector3 to2 = _currentCamera.Target.position + one;
		thisTransform.position = Vector3.Lerp(thisTransform.position, to2, percent);
	}

	public void SetSkillCamera(SkillCamera camera)
	{
		_lastSkillCamera = ((_skillCamera != null) ? _skillCamera : _defaultSkillCamera);
		_skillCamera = camera;
		_skillTime = 0f;
	}

	public void SetCameraAnimation(int index)
	{
		SkillCamera skillCamera = (IsPVPCameraEnabled ? skillCamera_PVP._skillCameraList[index] : (Is3rdRoleCameraEnabled ? skillCameraThe3rdRoleView._skillCameraList[index] : (IsCameraArenaEnabled ? skillCamera_Arena._skillCameraList[index] : this.skillCamera._skillCameraList[index])));
		_shakeCamera.StopShake();
		if (skillCamera._fadeIn >= 0f)
		{
			SetSkillCamera(skillCamera);
		}
		if (skillCamera._shakeEffect != string.Empty)
		{
			_shakeCamera.Shake(skillCamera._shakeEffect, skillCamera._shakeTime, 1f);
		}
	}

	public void SetCameraAnimationByName(string cameraName)
	{
		int cameraAnimation = 0;
		bool flag = false;
		SkillCameraList skillCameraList = (IsPVPCameraEnabled ? skillCamera_PVP : (Is3rdRoleCameraEnabled ? skillCameraThe3rdRoleView : (IsCameraArenaEnabled ? skillCamera_Arena : skillCamera)));
		for (int i = 0; i < skillCameraList._skillCameraList.Length; i++)
		{
			if (skillCameraList._skillCameraList[i]._cameraName == cameraName)
			{
				cameraAnimation = i;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			SetCameraAnimation(cameraAnimation);
		}
		else
		{
			Debug.LogError("Skill camera [" + cameraName + "] is not exist!");
		}
	}

	public void FinishCameraAnimation()
	{
		if (_skillCamera != null)
		{
			_skillTime = _skillCamera._fadeIn + _skillCamera._last;
		}
		_shakeCamera.StopShake();
	}

	public void SetDefaultCamera(bool forceFaceToTarget)
	{
		if (IsPVPCameraEnabled)
		{
			_currentCamera = PVPCamera;
		}
		else if (Is3rdRoleCameraEnabled)
		{
			_currentCamera = The3rdRoleCamera;
			if (forceFaceToTarget)
			{
				Quaternion rotation = EW2U4Xf.AngleAxis(-45f, EW2U4Xf.Up(The3rdRoleCamera.Target.root));
				EW2U4Xf.SetRot(thisTransform, rotation);
			}
		}
		else if (IsCameraArenaEnabled)
		{
			_currentCamera = DefaultCamera_Arena;
		}
		else
		{
			_currentCamera = DefaultCamera;
		}
	}

	public void SetFeatureCamera(FeatureCamera camera, float duration, GameObject target, string CALLBACK)
	{
		if (!(_currentCamera == camera))
		{
			_oldCamera = _currentCamera;
			if (camera == null)
			{
				SetDefaultCamera(false);
			}
			else
			{
				_currentCamera = camera;
			}
			_duration = duration;
			_timer = 0f;
			_callbackTarget = target;
			_callbackname = CALLBACK;
		}
	}

	public void PreviewSkillCamera(int index)
	{
		SetCameraAnimation(index);
	}

	public void PreviewUpdate(float deltaTime)
	{
		UpdateInternal(deltaTime);
	}

	public void SetTarget(Transform target)
	{
		DefaultCamera.Target = target;
		DefaultCamera_Arena.Target = target;
		The3rdRoleCamera.Target = target;
		PVPCamera.Target = target;
	}

	public void ChangeToThe3rdRoleView(int interval)
	{
		Is3rdRoleCameraEnabled = true;
		IsCameraTransforming = true;
		Inst().SetFeatureCamera(Inst().The3rdRoleCamera, interval, base.gameObject, "OnThe3rdRoleViewChanged");
	}

	public void ChangeToDefaultView(int interval)
	{
		Is3rdRoleCameraEnabled = false;
		Inst().SetFeatureCamera(Inst().DefaultCamera, interval, base.gameObject, "OnDefaultViewChanged");
	}

	public void ChangeToDefaultArenaView(int interval)
	{
		Is3rdRoleCameraEnabled = false;
		Inst().SetFeatureCamera(Inst().DefaultCamera_Arena, interval, base.gameObject, "OnDefaultViewArenaChanged");
	}

	public void ChangeToDefaultPVPView(int interval)
	{
		Is3rdRoleCameraEnabled = false;
		IsPVPCameraEnabled = true;
		Inst().SetFeatureCamera(Inst().PVPCamera, interval, base.gameObject, "OnDefaultViewPVPChanged");
	}

	private void OnThe3rdRoleViewChanged()
	{
		CombatController.Instance.PlayerAcceptInput = true;
		_defaultSkillCamera._fieldOfView = _currentCamera.FieldOfView;
	}

	private void OnDefaultViewChanged()
	{
		_defaultSkillCamera._fieldOfView = _currentCamera.FieldOfView;
	}

	private void OnDefaultViewArenaChanged()
	{
		_defaultSkillCamera._fieldOfView = _currentCamera.FieldOfView;
	}

	private void OnDefaultViewPVPChanged()
	{
		_defaultSkillCamera._fieldOfView = _currentCamera.FieldOfView;
	}
}
