using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using UnityEngine;

public static class AppInterface
{
#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern string _APP_GetTexturePathOfText(string str, string fileName);

	private static string APP_GetTexturePathOfText(string str, string fileName)
	{
		string text = Application.temporaryCachePath + "/" + fileName;
		Color color = new Color(1f, 1f, 0.7f, 1f);
		Color color2 = new Color(0f, 0f, 0f, 0f);
		Texture2D texture2D = new Texture2D(256, 32);
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 32; j++)
			{
				texture2D.SetPixel(i, j, color2);
			}
		}
		for (int k = 0; k < 256; k++)
		{
			for (int l = 0; l < 32; l++)
			{
				if (k == l * 8)
				{
					texture2D.SetPixel(k, l, color);
					texture2D.SetPixel(256 - k, l, color);
				}
			}
		}
		for (int m = 0; m < 128; m++)
		{
			texture2D.SetPixel(m, 15, Color.red);
			texture2D.SetPixel(m, 16, Color.red);
			texture2D.SetPixel(m, 17, Color.red);
		}
		texture2D.Apply();
		File.WriteAllBytes(text, texture2D.EncodeToPNG());
		UnityEngine.Object.Destroy(texture2D);
		return text;
	}

	public static Texture2D GetAvatarTextrue(string filePath)
	{
		if (string.IsNullOrEmpty(filePath))
		{
			return null;
		}
		if (File.Exists(filePath))
		{
			Texture2D texture2D = new Texture2D(256, 256, TextureFormat.RGBA32, false);
			byte[] data = File.ReadAllBytes(filePath);
			texture2D.LoadImage(data);
			return texture2D;
		}
		return null;
	}

	public static Texture2D GetAvatarTextrueWithName(string playerId)
	{
		if (string.IsNullOrEmpty(playerId))
		{
			return null;
		}
		string text = playerId + "_Avatar.png";
		string path = Application.temporaryCachePath + "/" + text;
		if (File.Exists(path))
		{
			Texture2D texture2D = new Texture2D(256, 256, TextureFormat.RGBA32, false);
			byte[] data = File.ReadAllBytes(path);
			texture2D.LoadImage(data);
			return texture2D;
		}
		return null;
	}

	public static Texture2D GetTextTexture(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		Texture2D texture2D = new Texture2D(256, 256, TextureFormat.RGBA32, false);
		string stringTextruePath = GetStringTextruePath(str);
		if (!string.IsNullOrEmpty(stringTextruePath))
		{
			byte[] data = File.ReadAllBytes(stringTextruePath);
			texture2D.LoadImage(data);
		}
		else
		{
			UnityEngine.Object.Destroy(texture2D);
			texture2D = null;
		}
		return texture2D;
	}

	private static string GetStringTextruePath(string str)
	{
		if (string.IsNullOrEmpty(str))
		{
			return null;
		}
		string empty = string.Empty;
		string text = EncodeFileName(str) + ".png";
		string text2 = Application.temporaryCachePath + "/" + text;
		if (File.Exists(text2))
		{
			empty = text2;
		}
		else
		{
			empty = APP_GetTexturePathOfText(str, text);
			if (!File.Exists(text2))
			{
				empty = string.Empty;
			}
		}
		return empty;
	}

	private static string EncodeFileName(string toEncode)
	{
		byte[] bytes = Encoding.UTF8.GetBytes(toEncode);
		return Convert.ToBase64String(bytes).Replace('/', '-');
	}

#if EW2_DESKTOP_SDK
	[DllImport("main")] // p6_android_desktop_sdk v2: resolved at the call (IL2CPP), as Mono resolved "__Internal"
#else
	[DllImport("__Internal")]
#endif
	private static extern int _APP_GetCPUTime();

	public static int APP_GetCPUTime()
	{
		return (int)(DateTime.Now - new DateTime(1970, 1, 1)).TotalSeconds;
	}
}
