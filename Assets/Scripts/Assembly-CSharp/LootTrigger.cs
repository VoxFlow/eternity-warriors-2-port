using UnityEngine;

public class LootTrigger : MonoBehaviour
{
	public LootFireAnchor[] _lootFireAnchors;

	public MoneyLootPosControl _moneyLootPosControl;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Loot(string id, int lootType, float hitPercent, int rollTime)
	{
		Vector3 moneyMoveSpeed = new Vector3(0f, 0f, 0f);
		Vector3[] array = null;
		if (_moneyLootPosControl != null && _moneyLootPosControl._endPos != null && _moneyLootPosControl._timeSeconds >= 0.0001f && _lootFireAnchors != null && _lootFireAnchors.Length > 0)
		{
			Vector3 vector = _moneyLootPosControl._endPos.position - base.transform.position;
			vector /= _moneyLootPosControl._timeSeconds;
			moneyMoveSpeed = new Vector3(vector.x, 0f, vector.z);
			array = new Vector3[_lootFireAnchors.Length];
			for (int i = 0; i < _lootFireAnchors.Length; i++)
			{
				Vector3 vector2 = _lootFireAnchors[i]._anchorPos.position - base.transform.position;
				EW2U4Xf.Normalize(ref vector2);
				array[i] = vector2 * _lootFireAnchors[i]._fireSpeed;
			}
		}
		LootManager.Loot(id, lootType, hitPercent, rollTime, base.transform.position, array, moneyMoveSpeed);
	}
}
