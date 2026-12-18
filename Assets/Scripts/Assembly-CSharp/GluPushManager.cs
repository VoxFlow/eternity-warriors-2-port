using System.Collections;
using UnityEngine;

public class GluPushManager : MonoBehaviour
{
	private static GluPushManager _instance;

	public static GluPushManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindFirstObjectByType(typeof(GluPushManager)) as GluPushManager;
			}
			return _instance;
		}
	}

	[ContextMenu("testPushData")]
	private void testPushData()
	{
		RegisterDeviceInfoToPushServer();
	}

	public void Start()
	{
		RegisterDeviceInfoToPushServer();
	}

	public void RegisterDeviceInfoToPushServer()
	{
		StartCoroutine(DoRequestPushRegister());
	}

	private IEnumerator DoRequestPushRegister()
	{
		while (PushNotifications.GetInstance() == null || PushNotifications.GetInstance().GetDeviceToken() == null)
		{
			yield return new EW2U4WaitForSeconds(1f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		}
		WWWForm form = new WWWForm();
		string strUrl_Stage = GameManager.Instance.LateGameConst.registerPush_Url_Stage;
		string strUrl_Live = GameManager.Instance.LateGameConst.registerPush_Url_Live;
		string strUrl = string.Empty;
		strUrl = ((!AppManager._isStageBuild) ? strUrl_Live : strUrl_Stage);
		PushData pushData = new PushData();
		string data = pushData.GenPushData();
		Debug.Log("register push : " + strUrl + ", post data = " + data);
		Logger.log(LOG_TYPE.PushData, "[gen push data] : " + data);
		form.AddField("data", data);
#pragma warning disable 0618   // CD-052 WWW: no Unity 6 replacement (Reports/Release/API_MIGRATION.md); kept as shipped (p6_api_migrate.py)
		using (WWW www = new WWW(EW2DeadHost.Url(strUrl), form))   // CD-011 v2: dead Glu host -> local failure
#pragma warning restore 0618
		{
			Debug.Log("[register push] : SEND REQUEST");
			yield return www;
			if (!string.IsNullOrEmpty(www.error))
			{
				Logger.logError(LOG_TYPE.PushData, "[register push error] " + www.error);
				Debug.Log("[register push error] " + www.error);
				yield break;
			}
			Logger.log(LOG_TYPE.PushData, "[register push , get response :] " + www.responseHeaders.ToStringFull());
			Logger.log(LOG_TYPE.PushData, "[register push , get response :] " + www.text);
			Debug.Log("[register push , get response Header:] " + www.responseHeaders.ToStringFull());
			Debug.Log("[register push , get response :] " + www.text);
		}
	}
}
