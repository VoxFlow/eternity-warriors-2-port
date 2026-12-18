using System.Collections.Generic;
using UnityEngine;

public class LootManager : MonoBehaviour
{
	public MonsterLootDataBase _monsterLootDataBase;

	public MapLootDataBase _mapLootDataBase;

	public Vector3[] _lootForce;

	private static Vector3[] _stlootForce;

	private static bool _loaded;

	private static Dictionary<string, RollData[]> _lootTable;

	private static Dictionary<string, RollData[]> _mapLootTable;

	public GameObject _lootMoney;

	private static GameObject _lootMoneyObj;

	public MonsterLootDataBase MonsterLoot
	{
		get
		{
			return _monsterLootDataBase;
		}
	}

	public GameObject LootMoney
	{
		get
		{
			return _lootMoney;
		}
	}

	private void Start()
	{
		LoadLootData();
		_lootMoneyObj = LootMoney;
		_stlootForce = _lootForce;
	}

	private void Update()
	{
	}

	public static RollData GetMonsterLoot(string monsterId, int lootType, float hitPercent)
	{
		RollData result = null;
		if (_loaded && RollUtility.IsHit(hitPercent))
		{
			if (lootType == 1 && GameManager.Instance.IsDungeon)
			{
				string text = GameManager.Instance.SelectedStageId;
				if (LevelManager.isHardLevel(text))
				{
					text = text.Substring(0, text.Length - 2);
				}
				result = RollUtility.GetRollResult(_mapLootTable[text]);
			}
			else
			{
				result = RollUtility.GetRollResult(_lootTable[monsterId]);
			}
		}
		return result;
	}

	private void LoadLootData()
	{
		if (!_loaded)
		{
			_lootTable = new Dictionary<string, RollData[]>();
			for (int i = 0; i < _monsterLootDataBase._dataTable.Length; i++)
			{
				_lootTable[_monsterLootDataBase._dataTable[i]._monsterId] = _monsterLootDataBase._dataTable[i]._lootGroup;
			}
			_mapLootTable = new Dictionary<string, RollData[]>();
			for (int j = 0; j < _mapLootDataBase._dataTable.Length; j++)
			{
				_mapLootTable[_mapLootDataBase._dataTable[j]._mapId] = _mapLootDataBase._dataTable[j]._lootGroup;
			}
		}
		_loaded = true;
	}

	public static string[] GetMonsterLoots(string monsterId, float hit, int rollTime)
	{
		return new string[rollTime];
	}

	public static void Loot(string monsterId, int lootType, float hit, int rollTime, Vector3 pos, Vector3[] fireAnchors, Vector3 moneyMoveSpeed)
	{
		List<RollData> list = new List<RollData>();
		for (int i = 0; i < rollTime; i++)
		{
			RollData monsterLoot = GetMonsterLoot(monsterId, lootType, hit);
			if (monsterLoot != null)
			{
				list.Add(monsterLoot);
			}
		}
		int num = 0;
		foreach (RollData item in list)
		{
			if (item == null)
			{
				continue;
			}
			GameObject gameObject = null;
			EW_LOOT_OBJ_TYPE lootType2 = EW_LOOT_OBJ_TYPE.LOOT_NONE;
			if (item._value == "money")
			{
				if (null != _lootMoneyObj)
				{
					gameObject = _lootMoneyObj;
					lootType2 = EW_LOOT_OBJ_TYPE.LOOT_MONEY;
				}
			}
			else
			{
				ItemData itemData = GameManager.Instance.ItemDatabase[item._value];
				if (itemData != null)
				{
					gameObject = itemData.DropPrefab;
					lootType2 = ((ItemData.GetItemType(itemData) != ItemData.ItemType.Element) ? EW_LOOT_OBJ_TYPE.LOOT_EQUIPMENT : EW_LOOT_OBJ_TYPE.LOOT_ELEMENT);
				}
			}
			if (!(gameObject != null))
			{
				continue;
			}
			if (item._value == "money")
			{
				GameObject gameObject2 = GameManager.Instance.InstanceObject(gameObject, pos, Quaternion.identity);
				ParticleLoot component = gameObject2.GetComponent<ParticleLoot>();
				if (null != component)
				{
					GameManager instance = GameManager.Instance;
					if (instance.IsCoinBuffOn)
					{
						component.MoneyCount = item._count * instance.CoinBuffEffect / 100;
					}
					else
					{
						component.MoneyCount = item._count;
					}
					component.MoveSpeed = moneyMoveSpeed;
				}
				num++;
				SoundManager.Instance.PlaySoundEffect("money_drop");
				continue;
			}
			for (int j = 0; j < item._count; j++)
			{
				GameObject gameObject3 = GameManager.Instance.InstanceObject(gameObject, pos, Quaternion.identity);
				float y = Random.Range(0f, 360f);
				EW2U4Xf.Rotate(gameObject3.transform, new Vector3(0f, y, 0f));
				LootObject componentInChildren = gameObject3.GetComponentInChildrenU4<LootObject>();
				if (null != componentInChildren)
				{
					componentInChildren.LootObjId = item._value;
					componentInChildren.LootType = lootType2;
					componentInChildren.LootObjCount = 1;
				}
				Rigidbody component2 = gameObject3.GetComponent<Rigidbody>();
				if (null != component2)
				{
					if (fireAnchors != null && num < fireAnchors.Length)
					{
						component2.linearVelocity = fireAnchors[num];
					}
					else
					{
						component2.linearVelocity = _stlootForce[num];
					}
					EW2U4LootDrop.Attach(gameObject3, component2.linearVelocity); // CD-029: Unity 4.2.1 drop physics
				}
				num++;
				SoundManager.Instance.PlaySoundEffect("item_drop");
			}
		}
	}

	public static void Loot(string monsterId, float hit, int rollTime, Vector3 pos)
	{
	}

	public static void GenerateLoot(string lootId, Vector3 pos)
	{
		ItemData itemData = GameManager.Instance.ItemDatabase[lootId];
		if (!(null != itemData))
		{
			return;
		}
		GameObject dropPrefab = itemData.DropPrefab;
		if (dropPrefab != null)
		{
			GameObject gameObject = GameManager.Instance.InstanceObject(dropPrefab, pos, Quaternion.identity);
			EW_LOOT_OBJ_TYPE lootType = EW_LOOT_OBJ_TYPE.LOOT_EQUIPMENT;
			if (lootId.Contains("element"))
			{
				lootType = EW_LOOT_OBJ_TYPE.LOOT_ELEMENT;
			}
			LootObject componentInChildren = gameObject.GetComponentInChildrenU4<LootObject>();
			if (null != componentInChildren)
			{
				componentInChildren.LootObjId = lootId;
				componentInChildren.LootType = lootType;
				componentInChildren.LootObjCount = 1;
			}
			Rigidbody body = gameObject.GetComponent<Rigidbody>();
			if (null != body)
			{
				EW2U4LootDrop.Attach(gameObject, body.linearVelocity); // CD-029: Unity 4.2.1 drop physics
			}
		}
	}
}
