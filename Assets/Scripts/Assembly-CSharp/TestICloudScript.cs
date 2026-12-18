using System.Collections;
using System.IO;
using UnityEngine;

public class TestICloudScript : MonoBehaviour
{
	private const string kCloudSaveName = "save.data";

	private bool _showButton;

	private static string ICloudSaveFilePath
	{
		get
		{
			return Path.Combine(Application.persistentDataPath, "save.data");
		}
	}

	private void OnGUI()
	{
		if (_showButton)
		{
			if (GUILayout.Button("Load", GUILayout.Height(64f)))
			{
				ICloudLoadButton();
			}
			if (GUILayout.Button("Save", GUILayout.Height(64f)))
			{
				ICloudSave();
			}
		}
	}

	public void CheckICloud()
	{
		string[] array = SystemInfo.operatingSystem.Substring(SystemInfo.operatingSystem.LastIndexOf(' ') + 1).Split('.');
		int result = 4;
		int.TryParse(array[0], out result);
		if (result < 5)
		{
			_showButton = false;
		}
		else
		{
			FileManager.CheckCloudStorageAvailability();
			_showButton = FileManager.CloudStorageAvailable;
		}
		Debug.Log("CheckICloud(): " + result + " CloudStorageAvailable: " + FileManager.CloudStorageAvailable);
	}

	private void ICloudLoadButton()
	{
		StartCoroutine(ICloudLoad());
	}

	private IEnumerator ICloudLoad()
	{
		if (Application.internetReachability == NetworkReachability.NotReachable || !FileManager.CloudStorageAvailable)
		{
			yield break;
		}
		string cloudSavePath = null;
		bool fileExists = true;
		FileManager.FindFilePathInCloud("save.data", delegate(FileData fileData)
		{
			if (fileData.Exists)
			{
				cloudSavePath = fileData.Path;
			}
			fileExists = fileData.Exists;
		});
		while (string.IsNullOrEmpty(cloudSavePath) && fileExists)
		{
			yield return null;
		}
		if (fileExists)
		{
			Debug.Log("iCloudLoad(): File Found In iCloud");
			byte[] fileBuffer = null;
			bool loadComplete = false;
			FileManager.LoadFile(cloudSavePath, delegate(FileData result)
			{
				fileBuffer = result.Data;
				loadComplete = true;
			});
			while (!loadComplete)
			{
				yield return null;
			}
			Debug.Log("iCloudLoad(): Load complete");
			if (fileBuffer != null)
			{
				FileManager.SaveFile(ICloudSaveFilePath, fileBuffer);
			}
		}
		else
		{
			Debug.Log("iCloudLoad(): File Not Found In iCloud");
		}
	}

	private void ICloudSave()
	{
		if (Application.internetReachability != NetworkReachability.NotReachable && FileManager.CloudStorageAvailable)
		{
			string path = FileManager.ConvertLocalPathToCloudPath(ICloudSaveFilePath);
			byte[] fileBuffer1 = null;
			FileManager.LoadFile(ICloudSaveFilePath, delegate(FileData result)
			{
				fileBuffer1 = result.Data;
			});
			if (fileBuffer1 != null)
			{
				FileManager.SaveFile(path, fileBuffer1);
			}
		}
	}
}
