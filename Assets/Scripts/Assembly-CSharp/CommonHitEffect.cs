using UnityEngine;

public class CommonHitEffect : MonoBehaviour
{
	public GameObject[] _physicalHitEffect;

	public GameObject[] _iceHitEffect;

	public GameObject[] _thunderHitEffect;

	public GameObject[] _fireHitEffect;

	public GameObject[] _poisonHitEffect;

	private static CommonHitEffect _instance;

	public static CommonHitEffect Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(CommonHitEffect)) as CommonHitEffect;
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
	}

	private void Update()
	{
	}

	public void PlayHitEffect(EW_HIT_DAMAGE_TYPE hdt, EW_OBJECT_TYPE objT, bool isCriticalHit, ref Vector3 point)
	{
		int num = 0;
		GameObject source = null;
		if (objT == EW_OBJECT_TYPE.OBJ_MECHANISM)
		{
			num = 2;
		}
		else if (isCriticalHit)
		{
			num = 1;
		}
		switch (hdt)
		{
		case EW_HIT_DAMAGE_TYPE.PHYSICAL:
			source = _physicalHitEffect[num];
			break;
		case EW_HIT_DAMAGE_TYPE.FIRE:
			source = _fireHitEffect[num];
			break;
		case EW_HIT_DAMAGE_TYPE.ICE:
			source = _iceHitEffect[num];
			break;
		case EW_HIT_DAMAGE_TYPE.THUNDER:
			source = _thunderHitEffect[num];
			break;
		case EW_HIT_DAMAGE_TYPE.POISON:
			source = _poisonHitEffect[num];
			break;
		}
		ParticleManager.Instance.PlayDirectly(source, -1f, ref point);
	}
}
