using UnityEngine;

public class TestConnection : MonoBehaviour
{
	private string testStatus = "Testing network connection capabilities.";

	private string testMessage = "Test in progress";

	private string shouldEnableNatMessage = string.Empty;

	private bool doneTesting;

	private bool probingPublicIP;

	private int serverPort = 9999;

	private bool useNat;

	private void OnGUI()
	{
		GUILayout.Label("Current Status: " + testStatus);
		GUILayout.Label("Test result : " + testMessage);
		GUILayout.Label(shouldEnableNatMessage);
		if (!doneTesting)
		{
			DoTestConnection();
		}
	}

	private void DoTestConnection()
	{
		float num = 0f;
		ConnectionTesterStatus connectionTesterStatus = Network.TestConnection();
		switch (connectionTesterStatus)
		{
		case ConnectionTesterStatus.Error:
			testMessage = "Problem determining NAT capabilities";
			doneTesting = true;
			break;
		case ConnectionTesterStatus.Undetermined:
			testMessage = "Undetermined NAT capabilities";
			doneTesting = false;
			break;
		case ConnectionTesterStatus.PublicIPIsConnectable:
			testMessage = "Directly connectable public IP address.";
			useNat = false;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.PublicIPPortBlocked:
			testMessage = "Non-connectable public IP address (port " + serverPort + " blocked), running a server is impossible.";
			useNat = false;
			if (!probingPublicIP)
			{
				connectionTesterStatus = Network.TestConnectionNAT();
				probingPublicIP = true;
				testStatus = "Testing if blocked public IP can be circumvented";
				num = Time.time + 10f;
			}
			else if (Time.time > num)
			{
				probingPublicIP = false;
				useNat = true;
				doneTesting = true;
			}
			break;
		case ConnectionTesterStatus.PublicIPNoServerStarted:
			testMessage = "Public IP address but server not initialized, it must be started to check server accessibility. Restart connection test when ready.";
			break;
		case ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted:
			testMessage = "Limited NAT punchthrough capabilities. Cannot connect to all types of NAT servers. Running a server is ill advised as not everyone can connect.";
			useNat = true;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.LimitedNATPunchthroughSymmetric:
			testMessage = "Limited NAT punchthrough capabilities. Cannot connect to all types of NAT servers. Running a server is ill advised as not everyone can connect.";
			useNat = true;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.NATpunchthroughAddressRestrictedCone:
			testMessage = "NAT punchthrough capable. Can connect to all servers and receive connections from all clients. Enabling NAT punchthrough functionality.";
			useNat = true;
			doneTesting = true;
			break;
		case ConnectionTesterStatus.NATpunchthroughFullCone:
			testMessage = "NAT punchthrough capable. Can connect to all servers and receive connections from all clients. Enabling NAT punchthrough functionality.";
			useNat = true;
			doneTesting = true;
			break;
		default:
			testMessage = "Error in test routine, got " + connectionTesterStatus;
			break;
		}
		if (doneTesting)
		{
			if (useNat)
			{
				shouldEnableNatMessage = "When starting a server the NAT punchthrough feature should be enabled (useNat parameter)";
			}
			else
			{
				shouldEnableNatMessage = "NAT punchthrough not needed";
			}
			testStatus = "Done testing" + connectionTesterStatus;
		}
	}

	private bool CanConnectTo(ConnectionTesterStatus type1, ConnectionTesterStatus type2)
	{
		if (type1 == ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted && type2 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric)
		{
			return false;
		}
		if (type1 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric && type2 == ConnectionTesterStatus.LimitedNATPunchthroughPortRestricted)
		{
			return false;
		}
		if (type1 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric && type2 == ConnectionTesterStatus.LimitedNATPunchthroughSymmetric)
		{
			return false;
		}
		return true;
	}
}
