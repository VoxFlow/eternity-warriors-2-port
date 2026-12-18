using System;
using System.IO;
using System.Text;
using UnityEngine;

public static class CachingUtils
{
	public static string CacheDirectory
	{
		get
		{
			switch (Application.platform)
			{
			case RuntimePlatform.OSXEditor:
			case RuntimePlatform.OSXPlayer:
				return Path.Combine(Environment.GetEnvironmentVariable("HOME"), "Library/Caches/Unity");
			case RuntimePlatform.WindowsPlayer:
			case RuntimePlatform.WindowsEditor:
				return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Unity\\WebPlayer\\Cache");
			case RuntimePlatform.IPhonePlayer:
				return Path.Combine(Application.temporaryCachePath.Substring(0, Application.temporaryCachePath.Length - 6), "UnityCache");
			default:
				return Path.Combine(Application.persistentDataPath, "UnityCache");
			}
		}
	}

	public static string GetAppIdentifierForCache(string companyName, string productName)
	{
		return "Shared";
	}

	public static string GetCacheDirectory(string companyName, string productName)
	{
		return Path.Combine(CacheDirectory, GetAppIdentifierForCache(companyName, productName));
	}

	private static string ConvertToLegalPathNameWithUnityBug(string name)
	{
		StringBuilder stringBuilder = new StringBuilder(name);
		for (int num = stringBuilder.Length; num > 0; num--)
		{
			char c = stringBuilder[num - 1];
			if (!char.IsLetterOrDigit(c) && !char.IsWhiteSpace(c))
			{
				stringBuilder[num] = '_';
			}
		}
		return stringBuilder.ToString();
	}

	private static string ConvertToLegalPathName(string name)
	{
		string text = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
		StringBuilder stringBuilder = new StringBuilder(name);
		string text2 = text;
		foreach (char oldChar in text2)
		{
			stringBuilder.Replace(oldChar, '_');
		}
		return stringBuilder.ToString();
	}

	public static int GetVersionFromHash(byte[] hash)
	{
		int num = BitConverter.ToInt32(hash, 0);
		if (num < 0)
		{
			num = -num;
		}
		return num;
	}

	public static int GetVersionFromId(string id)
	{
		int num = Convert.ToInt32(id, 16);
		if (num < 0)
		{
			num = -num;
		}
		return num;
	}
}
