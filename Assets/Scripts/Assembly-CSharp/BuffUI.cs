using UnityEngine;

public class BuffUI : MonoBehaviour, TimerCallBack
{
	public const int PRE_ALERT = 3;

	public UILayout[] _layout;

	public AnimationClip _anim;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void addBuff(EW_BUFFER_TYPE type, int index)
	{
		PlayerBuffData playerBuffData = GameManager.Instance._buffDataBase._buffList[(int)type];
		GameObject gameObject = Object.Instantiate(playerBuffData.PicPrefab) as GameObject;
		Transform transform = gameObject.transform;
		gameObject.GetComponent<Animation>().AddClip(_anim, "show");
		Glu.EngineCompat.EW2U4Parent.Set(transform, _layout[index].gameObject.transform); // PORT (CD-039): Unity 4.2.1 sibling order
		_layout[index].addObj(transform, (int)type);
		gameObject.GetComponent<Animation>().Play("show");
		SoundManager.Instance.PlaySoundEffect(playerBuffData._sound);
	}

	public void removeBuff(int playerIndex, EW_BUFFER_TYPE type)
	{
		_layout[playerIndex].removeObjByID((int)type);
	}

	public void alterBuff(int playerIndex, EW_BUFFER_TYPE type)
	{
		GameObject objeByID = _layout[playerIndex].getObjeByID((int)type);
		BreathEffect component = objeByID.GetComponent<BreathEffect>();
		component._isStart = true;
	}

	public void onTimeUp(int id, float passTime)
	{
		bool flag = id / 1000 == 0;
		id %= 1000;
		int playerIndex = id / 100;
		int type = id % 100;
		if (flag)
		{
			removeBuff(playerIndex, (EW_BUFFER_TYPE)type);
			return;
		}
		TimerManager.Instance.register(3f - passTime, this, id, false);
		alterBuff(playerIndex, (EW_BUFFER_TYPE)type);
	}
}
