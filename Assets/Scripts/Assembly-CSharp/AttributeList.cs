using UnityEngine;

public class AttributeList : ScriptableObject
{
	public float[] _attribute = new float[39];

	private EnemyData _data;

	public EnemyData Data
	{
		get
		{
			return _data;
		}
	}

	public void setData(EnemyData data)
	{
		_data = data;
		_attribute[0] = data._hp;
		_attribute[4] = data._runSpeed;
		_attribute[2] = data._critRate / 100f;
		_attribute[3] = data._critDamage / 100f;
		_attribute[6] = data._attack;
		_attribute[5] = data._armor;
		_attribute[32] = data._threshold;
		_attribute[9] = data._posionResist;
		_attribute[10] = data._posionDamage;
		_attribute[11] = data._thunderResist;
		_attribute[12] = data._thunderDamage;
		_attribute[13] = data._iceResist;
		_attribute[14] = data._iceDamage;
		_attribute[7] = data._fireResist;
		_attribute[8] = data._fireDamage;
		_attribute[33] = data._exp;
	}
}
