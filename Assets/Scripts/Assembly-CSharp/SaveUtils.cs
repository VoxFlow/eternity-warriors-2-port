using System;
using UnityEngine;

public static class SaveUtils
{
	public static string GetPrefabName(this GameObject go)
	{
		PrefabName component = go.GetComponent<PrefabName>();
		if (component != null)
		{
			return component.Name;
		}
		return null;
	}

	public static GameObject InstantiatePrefab(string name)
	{
		GameObject gameObject = Resources.Load(name) as GameObject;
		if (gameObject == null)
		{
			return null;
		}
		return UnityEngine.Object.Instantiate(gameObject) as GameObject;
	}

	public static SaveObject SaveGameObject(GameObject go, SaveDocument document)
	{
		SaveObject saveObject = new SaveObject();
		saveObject["PrefabName"] = go.GetPrefabName();
		SaveComponents(go, saveObject, document);
		return saveObject;
	}

	public static void SaveComponents(GameObject go, SaveObject saveObject, SaveDocument document)
	{
		Component[] componentsInChildren = go.GetComponentsInChildren<Component>(true);
		Component[] array = componentsInChildren;
		foreach (Component component in array)
		{
			ISaveable saveable = component as ISaveable;
			if (saveable != null)
			{
				string name = component.GetType().Name;
				if (saveObject[name] != null)
				{
					Debug.LogWarning("Component " + name + " already present on the GameObject");
				}
				SaveObject saveObject2 = new SaveObject();
				saveable.Save(saveObject2, document);
				saveObject[name] = saveObject2;
			}
		}
	}

	public static GameObject LoadGameObject(SaveValue saveValue, SaveDocument document)
	{
		SaveObject saveObject = saveValue as SaveObject;
		string text = (SaveString)saveObject["PrefabName"];
		GameObject gameObject = InstantiatePrefab(text);
		if (gameObject == null)
		{
			Debug.LogWarning("Prefab " + text + " not found");
			return null;
		}
		LoadComponents(gameObject, saveObject, document);
		return gameObject;
	}

	public static void LoadComponents(GameObject go, SaveObject saveObject, SaveDocument document)
	{
		Component[] componentsInChildren = go.GetComponentsInChildren<Component>(true);
		Component[] array = componentsInChildren;
		foreach (Component component in array)
		{
			ISaveable saveable = component as ISaveable;
			if (saveable != null)
			{
				string name = component.GetType().Name;
				SaveObject saveObject2 = saveObject[name] as SaveObject;
				if (saveObject2 != null)
				{
					saveable.Load(saveObject2, document);
				}
				else
				{
					Debug.LogWarning("Saveable component " + name + " not found on save", go);
				}
			}
		}
	}

	public static SaveArray SaveVector3(Vector3 vector)
	{
		SaveArray saveArray = new SaveArray();
		saveArray.Add(vector.x);
		saveArray.Add(vector.y);
		saveArray.Add(vector.z);
		return saveArray;
	}

	public static Vector3 LoadVector3(SaveValue saveValue)
	{
		SaveArray saveArray = saveValue as SaveArray;
		if (saveArray == null)
		{
			return Vector3.zero;
		}
		return new Vector3((float)saveArray[0], (float)saveArray[1], (float)saveArray[2]);
	}

	public static SaveString SaveEnum<T>(T enumValue)
	{
		return new SaveString(enumValue.ToString());
	}

	public static T LoadEnum<T>(SaveValue saveValue)
	{
		SaveString saveString = saveValue as SaveString;
		if (saveString == null)
		{
			return default(T);
		}
		return (T)Enum.Parse(typeof(T), saveString);
	}

	public static SaveNumber SaveDateTime(DateTime dateTime)
	{
		return new SaveNumber(dateTime.Ticks);
	}

	public static DateTime LoadDateTime(SaveValue saveValue)
	{
		return new DateTime((long)saveValue, DateTimeKind.Utc);
	}

	public static SaveNumber SaveTimeSpan(TimeSpan timeSpan)
	{
		return new SaveNumber(timeSpan.Ticks);
	}

	public static TimeSpan LoadTimeSpan(SaveValue saveValue)
	{
		return new TimeSpan((long)saveValue);
	}
}
