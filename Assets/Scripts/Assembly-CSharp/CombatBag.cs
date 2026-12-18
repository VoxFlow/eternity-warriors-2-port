using UnityEngine;

public class CombatBag : MonoBehaviour
{
	public GameObject _box;

	public GameObject _resurgePanel;

	public GameObject _bgColor1;

	public GameObject _bgColor2;

	public GameObject _bgColor3;

	public GameObject _arrowUp;

	public GameObject _arrowDown;

	public GameObject _textNumber;

	public UIScrollList _scollList;

	public SpriteText _context;

	public UIButton _fullScreenButton;

	private float _panelW;

	private Vector3 _oldPos;

	private void Start()
	{
		_oldPos = base.transform.position;
		_scollList.viewableArea.x = Screen.width;
		_scollList.SetupCameraAndSizes();
		_fullScreenButton.scriptWithMethodToInvoke = this;
		_fullScreenButton.methodToInvoke = "CloseBag";
		_fullScreenButton.Color = new Color(0f, 0f, 0f, 0f);
		_context.Text = LanguageTextManager.GetString("IDS_TUTORIAL_YOU_HAVE_GOT");
		MoveOut();
	}

	public void CloseBag()
	{
		if (!CombatController.Instance.MissionFinishInvoded)
		{
			MoveOut();
		}
	}

	public GameObject GetBgColorPrefab(int rareColor)
	{
		switch (rareColor)
		{
		case 3:
			return _bgColor1;
		case 2:
			return _bgColor2;
		default:
			return _bgColor3;
		}
	}

	public void Show()
	{
		if (CombatController.Instance.MissionFinishInvoded)
		{
			_fullScreenButton.gameObject.SetActive(false);
		}
		else
		{
			_fullScreenButton.gameObject.SetActive(true);
		}
		MoveIn();
		_scollList.ClearList(true);
		float num = 0f;
		GameObject gameObject = Object.Instantiate(_resurgePanel) as GameObject;
		_panelW = gameObject.GetComponent<UIListItem>().width;
		GameObject gameObject2 = Object.Instantiate(_box) as GameObject;
		PackedSprite component = gameObject2.GetComponent<PackedSprite>();
		float width = component.width;
		float height = component.height;
		Object.Destroy(gameObject);
		Object.Destroy(gameObject2);
		GameManager.Instance.PlayerProfile.TempInventory.SortByScore();
		if (GameManager.Instance != null)
		{
			foreach (ItemInventory item in GameManager.Instance.PlayerProfile.TempInventory.Inventory)
			{
				GameObject picPrefab = item.ItemData.PicPrefab;
				if (picPrefab != null)
				{
					GameObject gameObject3 = Object.Instantiate(_resurgePanel) as GameObject;
					num += _panelW;
					Transform parent = gameObject3.transform.Find("Icon");
					GameObject gameObject4 = Object.Instantiate(picPrefab) as GameObject;
					Glu.EngineCompat.EW2U4Parent.Set(gameObject4.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
					gameObject4.transform.localPosition = new Vector3(0f, 0f, -1f);
					gameObject4.transform.localRotation = Quaternion.identity;
					PackedSprite component2 = gameObject4.GetComponent<PackedSprite>();
					component2.SetSize(width, height);
					ItemData.ItemType itemType = ItemData.GetItemType(item.ItemData);
					switch (itemType)
					{
					case ItemData.ItemType.Armor:
					{
						ArmorData armorData = (ArmorData)item.ItemData;
						GameObject gameObject8 = Object.Instantiate(GetBgColorPrefab(armorData._rareColor)) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject8.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject8.transform.localPosition = new Vector3(0f, 0f, 0f);
						gameObject8.transform.localRotation = Quaternion.identity;
						break;
					}
					case ItemData.ItemType.Weapon:
					{
						WeaponData weaponData = (WeaponData)item.ItemData;
						GameObject gameObject6 = Object.Instantiate(GetBgColorPrefab(weaponData._rareColor)) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject6.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject6.transform.localPosition = new Vector3(0f, 0f, 0f);
						gameObject6.transform.localRotation = Quaternion.identity;
						GameObject gameObject7 = Object.Instantiate(item.ItemData.MaskPrefab) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject7.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject7.transform.localPosition = new Vector3(0f, 0f, -2f);
						gameObject7.GetComponent<PackedSprite>().Color = item.ItemData._maskColor;
						gameObject7.GetComponent<PackedSprite>().SetSize(width, height);
						break;
					}
					default:
					{
						GameObject gameObject5 = Object.Instantiate(GetBgColorPrefab(1)) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject5.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject5.transform.localPosition = new Vector3(0f, 0f, 0f);
						gameObject5.transform.localRotation = Quaternion.identity;
						break;
					}
					}
					if (itemType == ItemData.ItemType.Weapon || itemType == ItemData.ItemType.Armor)
					{
						ItemInfo equippedItemInfo = GameManager.Instance.PlayerProfile.GetEquippedItemInfo(item.ItemData._class);
						ItemInventory itemInventory = GameManager.Instance.PlayerProfile.PlayerInventory.GetItemInventory(equippedItemInfo);
						int score = itemInventory.GetScore();
						int score2 = item.GetScore();
						GameObject gameObject9 = null;
						gameObject9 = ((score2 <= score) ? _arrowDown : _arrowUp);
						GameObject gameObject10 = Object.Instantiate(gameObject9) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject10.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject10.transform.localPosition = new Vector3(35f, -35f, -3f);
						gameObject10.transform.localRotation = Quaternion.identity;
					}
					else
					{
						GameObject gameObject11 = Object.Instantiate(_textNumber) as GameObject;
						Glu.EngineCompat.EW2U4Parent.Set(gameObject11.transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
						gameObject11.transform.localPosition = new Vector3(35f, -35f, -3f);
						gameObject11.transform.localRotation = Quaternion.identity;
						SpriteText component3 = gameObject11.GetComponent<SpriteText>();
						component3.Text = "x" + item.Amount;
					}
					_scollList.AddItem(gameObject3);
				}
				else
				{
					Debug.LogError("PicPrefab is null:" + item.ItemData._nameId);
				}
			}
		}
		float num2 = (float)Screen.width * 1f / (float)Screen.height * 640f;
		if (num < num2)
		{
			Vector3 localPosition = _scollList.transform.localPosition;
			localPosition.x = (num2 - num) / 2f;
			_scollList.transform.localPosition = localPosition;
		}
		else
		{
			Vector3 localPosition2 = _scollList.transform.localPosition;
			localPosition2.x = 0f;
			_scollList.transform.localPosition = localPosition2;
		}
	}

	public bool IsShowing()
	{
		if (base.transform.position.z > 0f)
		{
			return true;
		}
		return false;
	}

	public void MoveOut()
	{
		base.transform.position = new Vector3(0f, 0f, -_oldPos.z);
	}

	public void MoveIn()
	{
		base.transform.position = _oldPos;
	}
}
