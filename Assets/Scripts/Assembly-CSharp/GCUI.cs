using System.Collections.Generic;
using UnityEngine;

public class GCUI : MonoBehaviour
{
	public GameObject[] _gcNames;

	public SpriteText[] _failTexts;

	public GameObject[] _gcIcons;

	private string[] _ids;

	private bool _isLoadingFinish = true;


	private int _requestId = -1;

	private bool _useOriginalSize;

	public string[] GCIds
	{
		set
		{
			_ids = value;
		}
	}

	public bool IsFinishLoading
	{
		get
		{
			return _isLoadingFinish;
		}
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void clear()
	{
		if (_gcNames.Length > 0)
		{
			GameObject[] gcNames = _gcNames;
			foreach (GameObject gameObject in gcNames)
			{
				if (gameObject != null)
				{
					gameObject.GetComponent<Renderer>().sharedMaterial.SetTexture("_MainTex", null);
				}
			}
		}
		if (_gcIcons.Length <= 0)
		{
			return;
		}
		GameObject[] gcIcons = _gcIcons;
		foreach (GameObject gameObject2 in gcIcons)
		{
			if (gameObject2 != null)
			{
				gameObject2.GetComponent<Renderer>().sharedMaterial.SetTexture("_MainTex", null);
			}
		}
	}

	private void onLoadFail(string mess, int id)
	{
		if (id == _requestId && !_isLoadingFinish && _failTexts.Length > 0)
		{
			SpriteText[] failTexts = _failTexts;
			foreach (SpriteText spriteText in failTexts)
			{
				spriteText.Hide(false);
			}
		}
	}

	private void Update()
	{
	}

	public void show(bool isShow)
	{
		if (_gcNames.Length > 0)
		{
			GameObject[] gcNames = _gcNames;
			foreach (GameObject gameObject in gcNames)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(isShow);
				}
			}
		}
		if (_gcIcons.Length <= 0)
		{
			return;
		}
		GameObject[] gcIcons = _gcIcons;
		foreach (GameObject gameObject2 in gcIcons)
		{
			if (gameObject2 != null)
			{
				gameObject2.SetActive(isShow);
			}
		}
	}

	public void load()
	{
		load(false);
	}

	public void load(bool useOriginalSize)
	{
		_useOriginalSize = useOriginalSize;
		_isLoadingFinish = true;
	}

	public void loadName(string[] nickNames)
	{
		int num = 0;
		GameObject[] gcNames = _gcNames;
		foreach (GameObject gameObject in gcNames)
		{
			if (gameObject != null)
			{
				if (num >= nickNames.Length)
				{
					gameObject.SetActive(false);
				}
				else
				{
					gameObject.SetActive(true);
					setGCName(nickNames[num], gameObject, num);
				}
			}
			num++;
		}
	}

	public void onDataLoad(List<GameCenterPlayer> playerList, int id)
	{
		if (id != _requestId || _isLoadingFinish)
		{
			return;
		}
		_requestId = -1;
		_isLoadingFinish = true;
		int num = 0;
		if (_gcNames.Length > 0)
		{
			GameObject[] gcNames = _gcNames;
			foreach (GameObject gameObject in gcNames)
			{
				if (gameObject != null)
				{
					if (num >= playerList.Count)
					{
						gameObject.SetActive(false);
						_failTexts[num].Hide(true);
					}
					else
					{
						gameObject.SetActive(true);
						setGCName(playerList[num].alias, gameObject, num);
					}
				}
				num++;
			}
		}
		if (_gcIcons.Length <= 0)
		{
			return;
		}
		num = 0;
		GameObject[] gcIcons = _gcIcons;
		foreach (GameObject gameObject2 in gcIcons)
		{
			if (gameObject2 != null)
			{
				if (num >= playerList.Count)
				{
					gameObject2.SetActive(false);
				}
				else
				{
					gameObject2.SetActive(true);
					setGCIcon(playerList[num].playerId, gameObject2);
				}
			}
			num++;
		}
	}

	private void setGCName(string nickName, GameObject name, int index)
	{
		Texture2D textTexture = AppInterface.GetTextTexture(nickName);
		SpriteText spriteText = null;
		if (_failTexts.Length > 0)
		{
			spriteText = _failTexts[index];
		}
		if (textTexture != null)
		{
			name.SetActive(true);
			name.GetComponent<Renderer>().sharedMaterial.SetTexture("_MainTex", textTexture);
			PackedSprite component = name.GetComponent<PackedSprite>();
			component.width = textTexture.width;
			component.height = textTexture.height;
			component.init();
			if (spriteText != null)
			{
				spriteText.Hide(true);
			}
		}
		else if (spriteText != null)
		{
			name.SetActive(false);
			spriteText.Hide(false);
		}
	}

	private void setGCIcon(string nickName, GameObject icon)
	{
		Texture2D avatarTextrueWithName = AppInterface.GetAvatarTextrueWithName(nickName);
		if (avatarTextrueWithName != null)
		{
			icon.GetComponent<Renderer>().sharedMaterial.SetTexture("_MainTex", avatarTextrueWithName);
			PackedSprite component = icon.GetComponent<PackedSprite>();
			float width = component.width;
			float height = component.height;
			component.width = avatarTextrueWithName.width;
			component.height = avatarTextrueWithName.height;
			component.init();
			if (_useOriginalSize)
			{
				component.SetSize(width, height);
			}
		}
	}
}
