using System;
using System.Collections;

internal class PushData
{
	private string app_id;

	private string Mac_id;

	private string token;

	private string game;

	private string[] tags;

	private long time;

	public string GenPushData()
	{
		if (AppManager._isStageBuild)
		{
			app_id = "sandbox:" + EW_CONST.PRODUCT_ID;
		}
		else
		{
			app_id = "production:" + EW_CONST.PRODUCT_ID;
		}
		Mac_id = GetUserInfo.GetMacaddress();
		token = PushNotifications.GetInstance().GetDeviceToken();
		game = EW_CONST.PRODUCT_ID;
		tags = new string[1];
		tags[0] = LanguageTextManager.CurSystemLang;
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0);
		time = (DateTime.UtcNow - dateTime).Ticks / 10000000;
		return toJsonString();
	}

	private string toJsonString()
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("app_id", app_id);
		hashtable.Add("mac_id", Mac_id);
		hashtable.Add("token", token);
		hashtable.Add("game", game);
		ArrayList arrayList = new ArrayList();
		string[] array = tags;
		foreach (string value in array)
		{
			arrayList.Add(value);
		}
		hashtable.Add("tags", arrayList);
		hashtable.Add("time", time);
		return MiniJSON.jsonEncode(hashtable);
	}
}
