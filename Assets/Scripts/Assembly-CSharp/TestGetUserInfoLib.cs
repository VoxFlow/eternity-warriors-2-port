using UnityEngine;

public class TestGetUserInfoLib : MonoBehaviour
{
	private string m_labelMessage;

	private void Start()
	{
	}

	private void OnGUI()
	{
		GUILayout.BeginArea(new Rect(0f, 0f, 450f, 500f));
		if (GUILayout.Button("GetMacaddress", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string macaddress = GetUserInfo.GetMacaddress();
			PostLogMessage(macaddress);
		}
		if (GUILayout.Button("GetUDID", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string uDID = GetUserInfo.GetUDID();
			PostLogMessage(uDID);
		}
		if (GUILayout.Button("GetOpenUDID", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string openUDID = GetUserInfo.GetOpenUDID();
			PostLogMessage(openUDID);
		}
		if (GUILayout.Button("GetSecureUDID", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string secureUDID = GetUserInfo.GetSecureUDID();
			PostLogMessage(secureUDID);
		}
		if (GUILayout.Button("GetCurrentVersionString", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string currentVersionString = GetUserInfo.GetCurrentVersionString();
			PostLogMessage(currentVersionString);
		}
		if (GUILayout.Button("GetCurrentBuildString", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string currentBuildString = GetUserInfo.GetCurrentBuildString();
			PostLogMessage(currentBuildString);
		}
		if (GUILayout.Button("GetIOSVersionString", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string iOSVersionString = GetUserInfo.GetIOSVersionString();
			PostLogMessage(iOSVersionString);
		}
		if (GUILayout.Button("GetCurrentPlatformName", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			string currentPlatformName = GetUserInfo.GetCurrentPlatformName();
			PostLogMessage(currentPlatformName);
		}
		if (GUILayout.Button("ClearMessage", GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true)))
		{
			ClearMessage();
		}
		GUILayout.EndArea();
		GUI.Label(new Rect(10f, 500f, 450f, 1000f), m_labelMessage);
	}

	private void Update()
	{
	}

	private void ClearMessage()
	{
		m_labelMessage = string.Empty;
	}

	private void PostLogMessage(string msg)
	{
		m_labelMessage = msg + "\n" + m_labelMessage;
	}
}
