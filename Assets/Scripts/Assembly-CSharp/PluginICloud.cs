using System;
using System.IO;
using Glu.Plugins.ASocial;
using UnityEngine;

[Serializable]
public class PluginICloud
{
	private static bool _isSystemSupport;

	public static bool _isQueryCompleted;

	private static byte[] _cloudFile;

	private static string _filePathInCloud = string.Empty;

	public static bool IsSystemSupport
	{
		get
		{
			if (PGSNetworkManager.UsingPGS && PlayGameServices.IsPlayServicesSupportedOnDevice())
			{
				return true;
			}
			return false;
		}
	}

	public static bool IsQueryCompleted
	{
		get
		{
			return _isQueryCompleted;
		}
	}

	public static string FilePathInCloud
	{
		get
		{
			return _filePathInCloud;
		}
	}

	public static byte[] CloudFile
	{
		get
		{
			return _cloudFile;
		}
	}

	public static void Init()
	{
		string[] array = SystemInfo.operatingSystem.Substring(SystemInfo.operatingSystem.LastIndexOf(' ') + 1).Split('.');
		int result = 4;
		int.TryParse(array[0], out result);
		_isSystemSupport = result >= 5;
	}

	public static bool CheckICloudAvailable()
	{
		if (PGSNetworkManager.UsingPGS && PlayGameServices.IsPlayServicesSupportedOnDevice())
		{
			return true;
		}
		return false;
	}

	public static void StartLoadFileInCloud(string localFileName)
	{
		_isQueryCompleted = false;
		_filePathInCloud = string.Empty;
		_cloudFile = null;
		if (Application.internetReachability == NetworkReachability.NotReachable || !CheckICloudAvailable())
		{
			_isQueryCompleted = true;
			return;
		}
		FileManager.FindFilePathInCloud(localFileName, delegate(FileData fileData)
		{
			Debug.Log("FileManager.FindFilePathInCloud returned." + ((!fileData.Exists) ? "file lost." : "file found"));
			if (fileData.Exists)
			{
				_filePathInCloud = fileData.Path;
				Debug.Log("cloud file path:" + _filePathInCloud);
				FileManager.LoadFile(_filePathInCloud, delegate(FileData result)
				{
					_cloudFile = result.Data;
					_isQueryCompleted = true;
					Debug.Log("cloud file size:" + _cloudFile.Length);
				});
			}
			else
			{
				_isQueryCompleted = true;
			}
		});
	}

	public static bool SaveFileToCloud(string localFileName, byte[] data)
	{
		if (data != null && data.Length > 0 && Application.internetReachability != NetworkReachability.NotReachable && CheckICloudAvailable())
		{
			string text = Path.Combine(Application.persistentDataPath, localFileName);
			Debug.Log("save:local file is " + text);
			string text2 = FileManager.ConvertLocalPathToCloudPath(text);
			if (text2 != null)
			{
				Debug.Log("save:cloud save path is " + text2);
				FileManager.SaveFile(text2, data);
				return true;
			}
		}
		return false;
	}
}
