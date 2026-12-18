using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HttpMeta
{
	private string _op;

	private Dictionary<string, string> _param;

	private Hashtable _recTable;

	private HttpManager.HttpError _error = HttpManager.HttpError.none;

	private bool _inBg;

	private int _resendDelayID = -1;

	private int _resendTimeoutID = -1;

	private int _resendDelay = -1;

	private int _resendTimeout = -1;

	private int _resendTimesMax = -1;

	private int _resendTimes;

	public bool InBg
	{
		get
		{
			return _inBg;
		}
		set
		{
			_inBg = value;
		}
	}

	public Hashtable RcvTable
	{
		get
		{
			return _recTable;
		}
		set
		{
			_recTable = value;
		}
	}

	public int ResendTimesMax
	{
		get
		{
			return _resendTimesMax;
		}
		set
		{
			_resendTimesMax = value;
		}
	}

	public int ResendTimes
	{
		get
		{
			return _resendTimes;
		}
		set
		{
			_resendTimes = value;
		}
	}

	public int ResendDelayID
	{
		get
		{
			return _resendDelayID;
		}
		set
		{
			_resendDelayID = value;
		}
	}

	public int ResendTimeoutID
	{
		get
		{
			return _resendTimeoutID;
		}
		set
		{
			_resendTimeoutID = value;
		}
	}

	public int ResendDelay
	{
		get
		{
			return _resendDelay;
		}
		set
		{
			_resendDelay = value;
		}
	}

	public int ResendTimeout
	{
		get
		{
			return _resendTimeout;
		}
		set
		{
			_resendTimeout = value;
		}
	}

	public HttpManager.HttpError Error
	{
		get
		{
			return _error;
		}
	}

	public string OP
	{
		get
		{
			return _op;
		}
	}

	public HttpMeta(string input, bool isReceive)
	{
		if (isReceive)
		{
			decode(input);
			return;
		}
		_op = input;
		_param = new Dictionary<string, string>();
		_param.Add("method", input);
	}

	public void addParam(string key, string v)
	{
		_param.Add(key, v);
	}

	public string getParam(string key)
	{
		return _param[key];
	}

	public bool hasParam(string key)
	{
		return _param.ContainsKey(key);
	}

	public bool hasKey(string key)
	{
		return _recTable.ContainsKey(key);
	}

	public ArrayList getArray(string key)
	{
		return getArray(key, _recTable);
	}

	public ArrayList getArray(string key, Hashtable ht)
	{
		if (!ht.Contains(key))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("9");
			return null;
		}
		if (ht[key].GetType() != typeof(ArrayList))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("10");
			return null;
		}
		return (ArrayList)ht[key];
	}

	public double getDouble(string key)
	{
		return getDouble(key, _recTable);
	}

	public double getDouble(string key, Hashtable ht)
	{
		if (!ht.Contains(key))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("1");
			return 0.0;
		}
		try
		{
			return Convert.ToDouble(ht[key].ToString());
		}
		catch (Exception ex)
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("2");
			Debug.Log("Exception : " + ex);
			return 0.0;
		}
	}

	public int getInt(string key)
	{
		return getInt(key, _recTable);
	}

	public int getInt(string key, Hashtable ht)
	{
		if (!ht.Contains(key))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("3");
			return 0;
		}
		try
		{
			return Convert.ToInt32(ht[key].ToString());
		}
		catch (Exception ex)
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("4");
			Debug.Log("Exception : " + ex);
			return 0;
		}
	}

	public string getString(string key)
	{
		return getString(key, _recTable);
	}

	public string getString(string key, Hashtable ht)
	{
		if (!ht.Contains(key))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("5");
			return string.Empty;
		}
		return ht[key].ToString();
	}

	public Hashtable getHashTable(string key)
	{
		return getHashTable(key, _recTable);
	}

	public Hashtable getHashTable(string key, Hashtable ht)
	{
		if (!ht.Contains(key))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("6");
			return null;
		}
		if (ht[key].GetType() != typeof(Hashtable))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("7");
			return null;
		}
		return (Hashtable)ht[key];
	}

	public string encode()
	{
		string code = MiniJSON.jsonEncode(_param);
		code = Utils.EncodeBase64("utf-8", code);
		string text = string.Empty;
		for (int i = 0; i < code.Length; i++)
		{
			text = ((!HttpManager._encodeMap.ContainsKey(code[i])) ? (text + code[i]) : (text + HttpManager._encodeMap[code[i]]));
		}
		return text;
	}

	private void decode(string input)
	{
		string text = string.Empty;
		for (int i = 0; i < input.Length; i++)
		{
			text = ((!HttpManager._decodeMap.ContainsKey(input[i])) ? (text + input[i]) : (text + HttpManager._decodeMap[input[i]]));
		}
		text = Utils.DecodeBase64("utf-8", text);
		Logger.log(LOG_TYPE.PvPLobby, "recevie   :" + text);
		_recTable = (Hashtable)MiniJSON.jsonDecode(text);
		if (!_recTable.Contains("method"))
		{
			_error = HttpManager.HttpError.server_error;
			Debug.Log("8");
		}
		else
		{
			_op = _recTable["method"].ToString();
		}
	}

	public bool isError()
	{
		return _error != HttpManager.HttpError.none;
	}

	public bool reportError()
	{
		if (_error == HttpManager.HttpError.none)
		{
			return false;
		}
		Debug.Log(_op);
		HttpManager.Instance.reportError(_error);
		return true;
	}
}
