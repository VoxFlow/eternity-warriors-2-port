using System.Collections.Generic;
using UnityEngine;

public class AndroidJoystick
{
	private string name;

	private int deviceId;

	private List<AndroidAxis> mappedAxis;

	public AndroidJoystick(string name, int deviceId, int[] axis)
	{
		this.name = name;
		this.deviceId = deviceId;
		mappedAxis = new List<AndroidAxis>();
		for (int i = 0; i < axis.Length; i++)
		{
			AndroidAxis item = (AndroidAxis)axis[i];
			mappedAxis.Add(item);
		}
	}

	private string getMappedAxisName(AndroidAxis axis)
	{
		int num = mappedAxis.IndexOf(axis);
		return "Joystick " + (deviceId + 1) + " Axis " + (num + 1);
	}

	private string getMappedButtonName(AndroidButton button)
	{
		return "Joystick " + (deviceId + 1) + " Button " + (int)button;
	}

	// P5 input (CD-014, PLATFORM_ADAPTER): off Android the rows come from the desktop button/axis table (Glu/OffDevice/EW2Pad.cs);
	// the Android build keeps the shipped reads.
	public float GetAxis(AndroidAxis axis)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return Input.GetAxis(getMappedAxisName(axis));
#else
		return Glu.Plugins.OffDevice.EW2Pad.GetAxis(deviceId, axis, false);
#endif
	}

	public float GetAxisRaw(AndroidAxis axis)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return Input.GetAxisRaw(getMappedAxisName(axis));
#else
		return Glu.Plugins.OffDevice.EW2Pad.GetAxis(deviceId, axis, true);
#endif
	}

	public bool GetButtonDown(AndroidButton button)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return Input.GetButtonDown(getMappedButtonName(button));
#else
		return Glu.Plugins.OffDevice.EW2Pad.GetButtonDown(deviceId, button);
#endif
	}

	public bool GetButtonUp(AndroidButton button)
	{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		return Input.GetButtonUp(getMappedButtonName(button));
#else
		return Glu.Plugins.OffDevice.EW2Pad.GetButtonUp(deviceId, button);
#endif
	}

	public string debugList()
	{
		string text = "AndroidJoystick " + deviceId + ": " + name + "\n";
		for (int i = 0; i < mappedAxis.Count; i++)
		{
			string text2 = text;
			text = string.Concat(text2, "\t[", getMappedAxisName(mappedAxis[i]), "] ", mappedAxis[i], " : ", GetAxis(mappedAxis[i]), "\n");
		}
		for (int j = 0; j < 15; j++)
		{
			string text2 = text;
			text = string.Concat(text2, "\t[", getMappedButtonName((AndroidButton)j), "] ", (AndroidButton)j, " : ", (!GetButtonDown((AndroidButton)j)) ? "Up" : "Down", "\n");
		}
		return text;
	}
}
