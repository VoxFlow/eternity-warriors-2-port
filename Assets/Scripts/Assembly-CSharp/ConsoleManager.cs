using UnityEngine;

public class ConsoleManager : MonoBehaviour
{
	public LegacyGUIText _output = new LegacyGUIText();

	private static ConsoleManager _instance;

	private int[] _currentIdx = new int[7];

	private EW_OUTPUT_TYPE _activeOutput;

	private bool _isActive;

	private bool _isPause;

	private int[] _currentChannelLength = new int[7];

	private int[] _currentChannelLengthPoint = new int[7];

	private OutputString[] _outputContent = new OutputString[7];

	public int _displayWidth = 80;

	public int _displayHeight = 200;

	public int _displayContentWidth = 800;

	private Vector2 _scrollPosition = Vector2.zero;

	private GUIStyle box_style = new GUIStyle();

	public static ConsoleManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(ConsoleManager)) as ConsoleManager;
			}
			return _instance;
		}
	}

	public EW_OUTPUT_TYPE ActiveOutput
	{
		get
		{
			return _activeOutput;
		}
		set
		{
			if (_activeOutput != value)
			{
				ShowOutput(value);
			}
			_activeOutput = value;
		}
	}

	public bool IsActive
	{
		get
		{
			return _isActive;
		}
	}

	private void OnDestroy()
	{
		_instance = null;
	}

	private void Awake()
	{
		_isActive = false;
		_output.enabled = false;
	}

	private void Start()
	{
		_activeOutput = EW_OUTPUT_TYPE.FLURRY;
	}

	public void ProcessPause()
	{
		if (GUILayout.Button("Pause", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			if (_isPause)
			{
				Time.timeScale = 1f;
				_isPause = false;
			}
			else
			{
				Time.timeScale = 0f;
				_isPause = true;
			}
		}
	}

	public void ProcessClear()
	{
		if (GUILayout.Button("Clear", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			ClearConsole();
		}
	}

	public void ProcessNextRecord()
	{
		if (GUILayout.Button("NextRecord", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			ShowOutput(ActiveOutput, NextRecord(ActiveOutput));
		}
	}

	public void ProcessPreRecord()
	{
		if (GUILayout.Button("PreRcord", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			ShowOutput(ActiveOutput, PreRecode(ActiveOutput));
		}
	}

	public void ProcessNextChannel()
	{
		if (GUILayout.Button("NextChannel", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			NextChannel();
		}
	}

	private void NextChannel()
	{
		int activeOutput = (int)ActiveOutput;
		activeOutput = ((activeOutput < 6) ? (activeOutput + 1) : 0);
		ActiveOutput = (EW_OUTPUT_TYPE)activeOutput;
		if (_currentChannelLength[(int)ActiveOutput] == 0)
		{
			OutputToConsole("Set to next Channel", ActiveOutput);
			return;
		}
		_currentChannelLengthPoint[(int)ActiveOutput] = _currentChannelLength[(int)ActiveOutput];
		ShowOutput(ActiveOutput);
	}

	private void OnGUI()
	{
		if (_isActive)
		{
			GUI.BeginGroup(new Rect(0f, _displayWidth, _displayWidth, _displayHeight));
			GUILayout.BeginArea(new Rect(0f, 0f, _displayWidth, _displayHeight));
			GUI.Box(new Rect(0f, 0f, _displayWidth, _displayHeight), string.Empty);
			GUILayout.BeginVertical();
			ProcessNextRecord();
			ProcessPreRecord();
			ProcessNextChannel();
			ProcessPause();
			ProcessClear();
			GUILayout.EndVertical();
			GUILayout.EndArea();
			GUI.EndGroup();
			_output.enabled = false;
			box_style = GUI.skin.box;
			box_style.alignment = TextAnchor.UpperLeft;
			box_style.wordWrap = true;
			GUI.Box(new Rect(_displayWidth + 10, _displayWidth, _displayContentWidth, _displayHeight), _output.text, box_style);
		}
	}

	public void ShowOutput(EW_OUTPUT_TYPE otType)
	{
		if (!_isActive)
		{
			return;
		}
		int num = _currentIdx[(int)otType];
		num -= GameManager.Instance.LateGameConst.ConsoleMaxShowLine - 1;
		if (num < 0)
		{
			num += _outputContent[(int)otType]._content.Length;
		}
		string text = string.Empty;
		for (int i = 0; i < GameManager.Instance.LateGameConst.ConsoleMaxShowLine; i++)
		{
			if (_outputContent[(int)otType]._content[num] != null && _outputContent[(int)otType]._content[num].Length != 0)
			{
				text = text + "(" + otType.ToString() + ")" + _outputContent[(int)otType]._content[num] + "\n";
			}
			num++;
			if (num >= _outputContent[(int)otType]._content.Length)
			{
				num = 0;
			}
		}
		_output.text = text;
	}

	private int NextRecord(EW_OUTPUT_TYPE otType)
	{
		if (_currentChannelLengthPoint[(int)otType] < _currentChannelLength[(int)otType])
		{
			_currentChannelLengthPoint[(int)otType]++;
		}
		return _currentIdx[(int)otType] + _currentChannelLengthPoint[(int)otType] - _currentChannelLength[(int)otType];
	}

	private int PreRecode(EW_OUTPUT_TYPE otType)
	{
		if (_currentChannelLengthPoint[(int)otType] > GameManager.Instance.LateGameConst.ConsoleMaxShowLine)
		{
			_currentChannelLengthPoint[(int)otType]--;
		}
		return _currentIdx[(int)otType] + _currentChannelLengthPoint[(int)otType] - _currentChannelLength[(int)otType];
	}

	public void ShowOutput(EW_OUTPUT_TYPE otType, int idx)
	{
		if (!_isActive)
		{
			return;
		}
		int num = idx;
		num -= GameManager.Instance.LateGameConst.ConsoleMaxShowLine - 1;
		if (num < 0)
		{
			num += _outputContent[(int)otType]._content.Length;
		}
		string text = string.Empty;
		for (int i = 0; i < GameManager.Instance.LateGameConst.ConsoleMaxShowLine; i++)
		{
			if (_outputContent[(int)otType]._content[num] != null && _outputContent[(int)otType]._content[num].Length != 0)
			{
				text = text + "(" + otType.ToString() + ")" + _outputContent[(int)otType]._content[num] + "\n";
			}
			num++;
			if (num >= _outputContent[(int)otType]._content.Length)
			{
				num = 0;
			}
		}
		_output.text = text;
	}

	public void OutputToConsole(string ot, EW_OUTPUT_TYPE otType)
	{
		if (_isActive)
		{
			if (otType == EW_OUTPUT_TYPE.MAX)
			{
				otType = ActiveOutput;
			}
			_currentIdx[(int)otType]++;
			if (_currentIdx[(int)otType] >= _outputContent[(int)otType]._content.Length)
			{
				_currentIdx[(int)otType] = 0;
			}
			_outputContent[(int)otType]._content[_currentIdx[(int)otType]] = ot;
			if (otType == ActiveOutput)
			{
				ShowOutput(otType);
			}
			if (_currentChannelLength[(int)otType] < _outputContent[(int)otType]._content.Length)
			{
				_currentChannelLength[(int)otType]++;
			}
			_currentChannelLengthPoint[(int)otType] = _currentChannelLength[(int)otType];
		}
	}

	public void OpenConsole()
	{
		_output.enabled = true;
		_isActive = true;
		for (int i = 0; i < 7; i++)
		{
			_outputContent[i] = new OutputString();
			_outputContent[i]._content = new string[1000];
			_currentIdx[i] = 0;
		}
	}

	public void CloseConsole()
	{
		_isActive = false;
		_output.enabled = false;
		for (int i = 0; i < _outputContent.Length; i++)
		{
			_outputContent[i] = null;
		}
	}

	public void ClearConsole()
	{
		if (_outputContent != null)
		{
			for (int i = 0; i < _outputContent.Length; i++)
			{
				if (_outputContent[i] != null)
				{
					for (int j = 0; j < _outputContent[i]._content.Length; j++)
					{
						_outputContent[i]._content[j] = string.Empty;
					}
				}
				_currentIdx[i] = 0;
				_currentChannelLength[i] = _currentIdx[i];
				_currentChannelLengthPoint[i] = _currentChannelLength[i];
			}
		}
		ShowOutput(ActiveOutput);
	}
}
