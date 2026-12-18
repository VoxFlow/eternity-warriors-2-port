using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

public static class Utils
{
	public enum IphoneGeneration
	{
		iPhone1 = 0,
		iPhone3G = 1,
		iPhone3GS = 2,
		iPhone4 = 3,
		iPhone4S = 4,
		iPod1Gen = 5,
		iPod2Gen = 6,
		iPod3Gen = 7,
		iPod4Gen = 8,
		iPad1 = 9,
		iPad2 = 10,
		iPad3 = 11,
		Unknown = 12
	}

	public static void Tint(GameObject obj, Color tint)
	{
		MeshFilter component = obj.GetComponent<MeshFilter>();
		Color[] array = new Color[component.mesh.vertexCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = tint;
		}
		component.mesh.colors = array;
	}

	public static void SetParent(this Transform transform, Transform parent)
	{
		Vector3 position = transform.position;
		Quaternion localRotation = transform.localRotation;
		Vector3 localScale = transform.localScale;
		Glu.EngineCompat.EW2U4Parent.Set(transform, parent); // PORT (CD-039): Unity 4.2.1 sibling order
		transform.localPosition = position;
		transform.localRotation = localRotation;
		transform.localScale = localScale;
	}

	public static void ResetXform(this Transform transform)
	{
		transform.localPosition = Vector3.zero;
		transform.localEulerAngles = Vector3.zero;
		transform.localScale = Vector3.one;
	}

	public static bool HasFlag(int iValue, int source)
	{
		return (source & (1 << iValue)) != 0;
	}

	public static void SetFlag(int iValue, ref int source)
	{
		source |= 1 << (iValue & 0x1F);
	}

	public static void ClearFlag(int iValue, int source)
	{
		source &= ~(1 << (iValue & 0x1F));
	}

	public static GameObject GetNode(string nodeName, GameObject rootNode)
	{
		if (rootNode == null || nodeName == null || nodeName.Length == 0)
		{
			return null;
		}
		Transform[] componentsInChildren = rootNode.GetComponentsInChildrenU4<Transform>();
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			if (transform.gameObject != rootNode && transform.gameObject.name == nodeName)
			{
				return transform.gameObject;
			}
		}
		return rootNode;
	}

	private static string GetIPhoneHWMachine()
	{
		return null;
	}

	public static IphoneGeneration GetIphoneGeneration()
	{
		IphoneGeneration result = IphoneGeneration.Unknown;
		if (GetIPhoneHWMachine().StartsWith("iPhone1,1"))
		{
			result = IphoneGeneration.iPhone1;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPhone1,2"))
		{
			result = IphoneGeneration.iPhone3G;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPhone2"))
		{
			result = IphoneGeneration.iPhone3GS;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPhone3"))
		{
			result = IphoneGeneration.iPhone4;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPhone4"))
		{
			result = IphoneGeneration.iPhone4S;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPod1"))
		{
			result = IphoneGeneration.iPod1Gen;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPod2"))
		{
			result = IphoneGeneration.iPod2Gen;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPod3"))
		{
			result = IphoneGeneration.iPod3Gen;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPod4"))
		{
			result = IphoneGeneration.iPod4Gen;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPad1"))
		{
			result = IphoneGeneration.iPad1;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPad2"))
		{
			result = IphoneGeneration.iPad2;
		}
		else if (GetIPhoneHWMachine().StartsWith("iPad3"))
		{
			result = IphoneGeneration.iPad3;
		}
		return result;
	}

	public static string Md5Sum(string strToEncrypt)
	{
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		byte[] bytes = uTF8Encoding.GetBytes(strToEncrypt);
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] array = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = string.Empty;
		for (int i = 0; i < array.Length; i++)
		{
			text += Convert.ToString(array[i], 16).PadLeft(2, '0');
		}
		return text.PadLeft(32, '0');
	}

	public static string EncodeBase64(string code_type, string code)
	{
		string empty = string.Empty;
		byte[] bytes = Encoding.GetEncoding(code_type).GetBytes(code);
		try
		{
			return Convert.ToBase64String(bytes);
		}
		catch
		{
			return code;
		}
	}

	public static string DecodeBase64(string code_type, string code)
	{
		string empty = string.Empty;
		byte[] bytes = Convert.FromBase64String(code);
		try
		{
			return Encoding.GetEncoding(code_type).GetString(bytes);
		}
		catch
		{
			return code;
		}
	}

	public static void ChangeLayerAllByName(GameObject rootObj, string layerName)
	{
		Transform[] componentsInChildren = rootObj.GetComponentsInChildren<Transform>(true);
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = EW2Layers.NameToLayer(layerName);   // CD-023: LayerMask.NameToLayer via EW2Layers (the shipped layer names and numbers)
		}
	}

	public static void ChangeLayerAll(GameObject rootObj, int layer)
	{
		Transform[] componentsInChildren = rootObj.GetComponentsInChildren<Transform>(true);
		Transform[] array = componentsInChildren;
		foreach (Transform transform in array)
		{
			transform.gameObject.layer = layer;
		}
	}
}
