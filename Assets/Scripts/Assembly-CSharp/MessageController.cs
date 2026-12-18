using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MessageController : MonoBehaviour
{
	public delegate void EventHandle(bool showName, float time, bool immediately, string message_ids, params object[] args);

	private static MessageController _instance;

	private EventHandle HandleShowMessage;

	public SpriteText _messageFontMoveIn;

	public SpriteText _messageFontMoveOut;

	private List<MessageInfo> _messageQueue = new List<MessageInfo>();

	private UIPanel _panelMoveInController;

	private UIPanel _panelMoveOutController;

	private UIPanel _panelBGController;

	private bool _isBgShowing;

	public float SHOW_INTERVAL = 2f;

	private float _timerInterval;

	public string[] _equipmentRareColorTags;

	private PackedSprite _messageBg;

	private PackedSprite _messageLeft;

	private PackedSprite _messageRight;

	public static MessageController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = UnityEngine.Object.FindFirstObjectByType(typeof(MessageController)) as MessageController;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		HandleShowMessage = (EventHandle)Delegate.Remove(HandleShowMessage, global::Glu.EngineCompat.EW2U4Delegate.Of(CombatController.Instance, __ew2t => new EventHandle(__ew2t.OnHandleShowMessage), "OnHandleShowMessage"));
		HandleShowMessage = null;
		_equipmentRareColorTags = null;
		_messageQueue = null;
		_instance = null;
	}

	private void Awake()
	{
		_panelMoveInController = base.transform.Find("messageFontMoveIn").GetComponent<UIPanel>();
		_panelMoveOutController = base.transform.Find("messageFontMoveOut").GetComponent<UIPanel>();
		_panelBGController = base.transform.Find("messageScoll").GetComponent<UIPanel>();
		HandleShowMessage = (EventHandle)Delegate.Combine(HandleShowMessage, global::Glu.EngineCompat.EW2U4Delegate.Of(CombatController.Instance, __ew2t => new EventHandle(__ew2t.OnHandleShowMessage), "OnHandleShowMessage"));
		_panelBGController.transform.localScale.Scale(new Vector3(0f, 0f, 0f));
		_isBgShowing = false;
		_messageBg = base.transform.Find("messageScoll/messagebg").gameObject.GetComponent<PackedSprite>();
		_messageLeft = base.transform.Find("messageScoll/messageleft").gameObject.GetComponent<PackedSprite>();
		_messageRight = base.transform.Find("messageScoll/messageright").gameObject.GetComponent<PackedSprite>();
	}

	private void Start()
	{
		_messageFontMoveIn.Text = string.Empty;
		_messageFontMoveOut.Text = string.Empty;
		_panelBGController.transform.localScale = new Vector3(0f, 1f, 1f);
	}

	private void Update()
	{
		if (IsPanelMoveTransitioning())
		{
			return;
		}
		if (_timerInterval > 0f)
		{
			if (Time.deltaTime < _timerInterval)
			{
				_timerInterval -= Time.deltaTime;
				return;
			}
			_timerInterval = 0f;
			if (_messageQueue.Count > 0)
			{
				StartCoroutine(MessageMoveOut());
			}
		}
		else if (!(_timerInterval < -1f) && _messageQueue.Count > 0)
		{
			StartCoroutine(MessageMoveIn());
		}
	}

	private bool IsPanelMoveTransitioning()
	{
		bool result = false;
		if (_panelMoveInController.IsTransitioning)
		{
			result = true;
		}
		if (_panelMoveOutController.IsTransitioning)
		{
			result = true;
		}
		return result;
	}

	public void AddMessage(string message)
	{
		AddMessage(message, SHOW_INTERVAL, false);
	}

	public void AddMessage(string message, float time)
	{
		AddMessage(message, time, false);
	}

	public void AddMessage(string message, float time, bool immediatle)
	{
		if (!_isBgShowing)
		{
			_panelBGController.BringIn();
			_isBgShowing = true;
		}
		MessageInfo messageInfo = new MessageInfo();
		messageInfo._message = message;
		messageInfo._time = time;
		if (immediatle)
		{
			if (_messageQueue.Count <= 1)
			{
				_messageQueue.Add(messageInfo);
			}
			else
			{
				_messageQueue.Insert(1, messageInfo);
			}
		}
		else
		{
			_messageQueue.Add(messageInfo);
		}
	}

	public void RemoveMessage(string message)
	{
		if (_messageFontMoveIn.Text.Equals(message))
		{
			_timerInterval = 0f;
			StartCoroutine(MessageMoveOut());
			return;
		}
		foreach (MessageInfo item in _messageQueue)
		{
			if (item._message.Equals(message))
			{
				_messageQueue.Remove(item);
				break;
			}
		}
	}

	public void ClearAllMessage()
	{
		_timerInterval = 0f;
		if (_messageQueue.Count > 0)
		{
			StartCoroutine(MessageMoveOut());
		}
		_messageQueue.Clear();
		_panelBGController.transform.localScale = new Vector3(0f, 1f, 1f);
	}

	public void HideMessageBar()
	{
		_messageBg.Hide(true);
		_messageLeft.Hide(true);
		_messageRight.Hide(true);
		_messageFontMoveIn.Hide(true);
		_messageFontMoveOut.Hide(true);
	}

	public void ShowMessageBar()
	{
		_messageBg.Hide(false);
		_messageLeft.Hide(false);
		_messageRight.Hide(false);
		_messageFontMoveIn.Hide(false);
		_messageFontMoveOut.Hide(false);
	}

	[ContextMenu("ShowTestMessage")]
	public void ShowTestMessage()
	{
		AddMessage("Test Message");
	}

	public void ShowMessage(string message_ids)
	{
		ShowMessage(message_ids, null);
	}

	public void ShowMessage(string message_ids, params object[] messageParams)
	{
		HandleShowMessage(true, SHOW_INTERVAL, false, message_ids, messageParams);
	}

	public void ShowMessageNoName(float time, bool immediatle, string message_ids, params object[] messageParams)
	{
		HandleShowMessage(false, time, immediatle, message_ids, messageParams);
	}

	private IEnumerator MessageMoveIn()
	{
		MessageInfo messageInfo = _messageQueue[0];
		_messageFontMoveIn.Text = string.Empty;
		_messageFontMoveIn.Text = messageInfo._message;
		_timerInterval = messageInfo._time;
		_panelMoveInController.Dismiss();
		yield return null;
		_panelMoveInController.BringIn();
	}

	private IEnumerator MessageMoveOut()
	{
		if (_messageQueue.Count != 0)
		{
			MessageInfo messageInfo = _messageQueue[0];
			_messageFontMoveIn.Text = string.Empty;
			_messageFontMoveOut.Text = string.Empty;
			_messageFontMoveOut.Text = messageInfo._message;
			_messageQueue.RemoveAt(0);
			if (_messageQueue.Count == 0)
			{
				_panelBGController.Dismiss();
				_isBgShowing = false;
			}
			_panelMoveOutController.Dismiss();
			yield return null;
			_panelMoveOutController.BringIn();
		}
	}

	public string ResolveString(object args)
	{
		string text = string.Empty;
		if (args != null)
		{
			text = args.ToString();
			if (text.Contains("IDS_"))
			{
				text = LanguageTextManager.GetString(text);
			}
		}
		return text;
	}

	public string ResolveString(string message_ids, params object[] args)
	{
		if (args != null && args.Length > 0)
		{
			List<string> list = new List<string>();
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i] == null)
				{
					continue;
				}
				string text = string.Empty;
				if (args[i].GetType() == typeof(object[]))
				{
					object[] array = (object[])args[i];
					for (int j = 0; j < array.Length; j++)
					{
						list.Add(ResolveString(array[j]));
					}
				}
				else
				{
					text = args[i].ToString();
				}
				if (!text.Contains("IDS_"))
				{
					list.Add(text);
				}
				else
				{
					list.Add(LanguageTextManager.GetString(text));
				}
			}
			string result = string.Format(LanguageTextManager.GetString(message_ids), list.ToArray());
			list = null;
			return result;
		}
		return LanguageTextManager.GetString(message_ids);
	}
}
