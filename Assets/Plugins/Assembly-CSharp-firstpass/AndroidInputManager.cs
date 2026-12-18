using System;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using EW2Touch = Glu.Plugins.OffDevice.EW2Touch; // P5 input CD-012 (p5_touch_rewrite.py): mouse = touch finger 0
#endif

public class AndroidInputManager : MonoBehaviour
{
	private static List<AndroidJoystick> joystickList;

	private static AndroidInputManager instance;

	private int show_index;

	public static List<AndroidJoystick> GetConnectedJoysticks()
	{
		if (instance == null)
		{
			GameObject gameObject = new GameObject("AndroidInputManager", typeof(AndroidInputManager));
			EW2U4DontDestroy.Apply(gameObject);
			instance = gameObject.GetComponent<AndroidInputManager>();
			joystickList = new List<AndroidJoystick>();
			RefreshDevices();
		}
		return joystickList;
	}

	private void OnApplicationPause(bool pause)
	{
		if (!pause)
		{
			RefreshDevices();
		}
	}

	// CD-007 v4.1 (2026-12-11, LP14-38, fresh-context review finding 15): Update rescans when the device set changed. In 4.2.1 both
	// counts it compared came from one list: the shipped engine (libunity.so in the OBB) fills Input.GetJoystickNames from the
	// player's own getConnectedJoysticks / getJoystickName (the JNI names and its AndroidJoystickInfo list are in the binary), the
	// same Java list RefreshDevices builds, so after one rescan they matched until a device came or went. In Unity 6 the names come
	// from Unity's own device list, so on a phone where the two lists differ, "list count != name count" would rescan (JNI queries and
	// a log) every frame. On Android the trigger is therefore a change of Unity 6's count since the last rescan: once per device
	// change, as shipped. Off Android the list is built from these very names (CD-014), so the shipped comparison stays.
	// Not covered: a device Unity 6 does not count coming or going (the Java list then waits for the next pause / resume rescan).
	static int s_SeenUnityCount = -1;

	internal static bool RescanDue(bool android, int listCount, int unityCount, ref int seenUnityCount)
	{
		if (!android)
		{
			return listCount != unityCount;
		}
		if (unityCount == seenUnityCount)
		{
			return false;
		}
		seenUnityCount = unityCount;
		return true;
	}

	private static void RefreshDevices()
	{
#if !(UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK)
		s_SeenUnityCount = Glu.Plugins.OffDevice.EW2Pad.ConnectedCount();   // CD-007 v4.1: the count this rescan saw
#endif
		// CD-007 (COMPAT_DEBT.md), PLATFORM_ADAPTER: the device list comes from the Android player's Java InputDevice queries;
		// off Android there is no Java player (every call throws), so no Java query is made there.
		if (Application.platform != RuntimePlatform.Android)
		{
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
			// P5 input (CD-014, PLATFORM_ADAPTER): the list is built from Unity's connected joysticks (Glu/OffDevice/EW2Pad.cs)
			Glu.Plugins.OffDevice.EW2Pad.RefreshDevices(joystickList);
#endif
			return;
		}
		if (Input.GetJoystickNames().Length > 0)
		{
			string text = "================C# API=======================\n";
			text += "Connected Joysticks:\n";
			for (int i = 0; i < Input.GetJoystickNames().Length; i++)
			{
				string text2 = text;
				text = text2 + "\tJoystick " + i + " (" + Input.GetJoystickNames()[i] + ")\n";
			}
				// CD-007 v4 (2026-12-10, a project report; final audit 2026-12-02 S3 #3): the shipped code asked the Unity 4
				// player (com.unity3d.player.UnityPlayer, a FrameLayout) for requestFocus / getConnectedJoysticks / getJoystickName /
				// getJoystickAxes. Unity 6's player object has none of them, so on a device listing a joystick-class input this threw
				// before the list was filled and repeated every frame (phone B: 7,507 uncaught in 2 min). The focus request goes
				// to the player View (PlayerView, shared with RefreshFocus), and the three joystick queries are Unity 4's own Android
				// implementation (com.unity3d.player.f in the shipped classes.dex) made on android.view.InputDevice: same order, same
				// results, same "no player: return".
				AndroidJavaObject androidJavaObject2 = PlayerView();
				if (androidJavaObject2 == null)
				{
					return;
				}
				using (androidJavaObject2)
				{
					androidJavaObject2.Call<bool>("requestFocus", new object[0]);
					int[] array = U4ConnectedJoysticks();
					if (array == null)
					{
						return;
					}
					joystickList.Clear();
					text = "================Java API=======================\n";
					text += "Connected Joysticks:\n";
					for (int j = 0; j < array.Length; j++)
					{
						string text3 = U4JoystickName(array[j]);
						int[] array2 = U4JoystickAxes(array[j]);
						string text2 = text;
						text = text2 + "\tJoystick " + j + " (" + text3 + ")\n";
						if (array2 != null)
						{
							for (int k = 0; k < array2.Length; k++)
							{
								text2 = text;
								text = text2 + "\t\tAxis " + k + " (" + array2[k] + ")\n";
							}
						}
						if (!U4HasGamepadButtons(array[j]))
						{
							text += "\t\t(CD-007 v5: no gamepad buttons, not listed)\n";
							continue;
						}
						AndroidJoystick item = new AndroidJoystick(text3, j, array2);
						joystickList.Add(item);
					}
					Debug.Log(text);
					return;
				}
			}
		Debug.Log("No Joysticks/Gamepads connected");
	}

	// CD-007 v4 (2026-12-10): the player View, found once and the route kept. Unity 4: the activity's player field held the
	// player, itself a View (FrameLayout). Unity 6: mUnityPlayer is a UnityPlayerForActivityOrService whose View is getView().
	// v2 / v3 took the first field that held anything; on phone B (Android 12) the activity's "a" holds an object
	// that is not the player, so v3 tried requestFocus and getView on it, both threw, and it stopped requesting focus for good.
	// Now an object counts only if it IS an android.view.View (directly or through getView()), routes tried in the shipped order
	// ("a", then "mUnityPlayer"). A field that holds null (the player not made yet) leaves the route untried for the next frame;
	// a route that throws later is dropped and the search runs again. No route: no request (as off Android).
	static int s_ViewRoute;   // 0 untried, 1 "a" is a View, 2 "a".getView(), 3 "mUnityPlayer" is a View, 4 "mUnityPlayer".getView(), 5 none
	static AndroidJavaClass s_ViewClass;
	const int SourceJoystick = 0x1000010;   // android.view.InputDevice.SOURCE_JOYSTICK, the mask Unity 4's player tested
	const int SourceGamepad = 0x401;        // android.view.InputDevice.SOURCE_GAMEPAD: the device has gamepad buttons (A, B, X, Y, ...)

	static bool IsView(AndroidJavaObject o)
	{
		if (s_ViewClass == null)
		{
			s_ViewClass = new AndroidJavaClass("android.view.View");
		}
		return AndroidJNI.IsInstanceOf(o.GetRawObject(), s_ViewClass.GetRawClass());
	}

	static AndroidJavaObject ViewOnRoute(AndroidJavaObject activity, int route, ref bool heldNull)
	{
		AndroidJavaObject o = activity.Get<AndroidJavaObject>(route <= 2 ? "a" : "mUnityPlayer");
		if (o == null)
		{
			heldNull = true;
			return null;
		}
		if (route == 1 || route == 3)
		{
			if (IsView(o)) return o;
			o.Dispose();
			return null;
		}
		using (o)
		{
			AndroidJavaObject v = o.Call<AndroidJavaObject>("getView");
			if (v != null && IsView(v)) return v;
			if (v != null) v.Dispose();
			return null;
		}
	}

	static AndroidJavaObject PlayerView()
	{
		if (s_ViewRoute == 5)
		{
			return null;
		}
		using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
		{
			using (AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
			{
				if (androidJavaObject == null)
				{
					return null;
				}
				bool heldNull = false;
				if (s_ViewRoute != 0)
				{
					try
					{
						AndroidJavaObject v = ViewOnRoute(androidJavaObject, s_ViewRoute, ref heldNull);
						if (v != null || heldNull) return v;
					}
					catch (Exception)
					{
					}
					s_ViewRoute = 0;   // the kept route stopped giving the View: search again
				}
				for (int r = 1; r <= 4; r++)
				{
					try
					{
						AndroidJavaObject v = ViewOnRoute(androidJavaObject, r, ref heldNull);
						if (v != null)
						{
							s_ViewRoute = r;
							return v;
						}
					}
					catch (Exception)
					{
					}
				}
				if (!heldNull)
				{
					s_ViewRoute = 5;
				}
				return null;
			}
		}
	}

	// CD-007 v5 (2026-12-11, DEVIATED on the user's instruction "Gamepad buttons only"): RefreshDevices lists only devices that also
	// have SOURCE_GAMEPAD. Shipped, any joystick-class input counted as a gamepad: on phone B the fingerprint sensor
	// (uinput-fpc: one key, DPAD_CENTER, built in, no gamepad buttons) is SOURCE_JOYSTICK, so the original (seen 2026-12-11) and the
	// port showed the gamepad help, hid the touch attack button after the tutorial's first attack (ButtonInput.StopPartilce) and left a
	// touch player unable to attack. The fidelity target (the 4.2.1 editor, no pad) shows the touch HUD; devices that report gamepad
	// buttons (SOURCE_GAMEPAD) still count. Joystick-class devices without it (some flight or arcade sticks, D-pad-only remotes) are
	// no longer listed, which the shipped game did (part of the user's choice; corrected 2026-12-17, audit M2). A skipped device keeps its slot: each listed pad keeps the shipped deviceId (its index among ALL
	// joystick-class devices), which names its "Joystick <deviceId+1>" input rows. The list may now hold fewer devices than Unity
	// names; the Android player (EW2Build adds EW2_DESKTOP_SDK) rescans on a change of Unity's count (RescanDue, CD-007 v4.1), not
	// on that difference. Test: Inventory/probes/android_java_rules (I1-I5, plants in run_plants.py). a project report
	static bool U4HasGamepadButtons(int id)
	{
		using (AndroidJavaClass dev = new AndroidJavaClass("android.view.InputDevice"))
		{
			using (AndroidJavaObject d = dev.CallStatic<AndroidJavaObject>("getDevice", id))
			{
				return d != null && (d.Call<int>("getSources") & SourceGamepad) == SourceGamepad;
			}
		}
	}

	// Unity 4.2 com.unity3d.player.f.a(): InputDevice.getDeviceIds() with SOURCE_JOYSTICK in getSources(), ascending
	static int[] U4ConnectedJoysticks()
	{
		using (AndroidJavaClass dev = new AndroidJavaClass("android.view.InputDevice"))
		{
			int[] ids = dev.CallStatic<int[]>("getDeviceIds");
			List<int> list = new List<int>();
			if (ids != null)
			{
				for (int i = 0; i < ids.Length; i++)
				{
					using (AndroidJavaObject d = dev.CallStatic<AndroidJavaObject>("getDevice", ids[i]))
					{
						if (d != null && (d.Call<int>("getSources") & SourceJoystick) == SourceJoystick) list.Add(ids[i]);
					}
				}
			}
			int[] r = list.ToArray();
			Array.Sort(r);
			return r;
		}
	}

	// Unity 4.2 f.a(int): InputDevice.getDevice(id).getName(), null for no device
	static string U4JoystickName(int id)
	{
		using (AndroidJavaClass dev = new AndroidJavaClass("android.view.InputDevice"))
		{
			using (AndroidJavaObject d = dev.CallStatic<AndroidJavaObject>("getDevice", id))
			{
				return d != null ? d.Call<string>("getName") : null;
			}
		}
	}

	// Unity 4.2 f.b(int): the axes of the device's motion ranges whose source has SOURCE_JOYSTICK, ascending; null for no device
	static int[] U4JoystickAxes(int id)
	{
		using (AndroidJavaClass dev = new AndroidJavaClass("android.view.InputDevice"))
		{
			using (AndroidJavaObject d = dev.CallStatic<AndroidJavaObject>("getDevice", id))
			{
				if (d == null) return null;
				using (AndroidJavaObject ranges = d.Call<AndroidJavaObject>("getMotionRanges"))
				{
					List<int> axes = new List<int>();
					int n = ranges.Call<int>("size");
					for (int i = 0; i < n; i++)
					{
						using (AndroidJavaObject mr = ranges.Call<AndroidJavaObject>("get", i))
						{
							if ((mr.Call<int>("getSource") & SourceJoystick) == SourceJoystick) axes.Add(mr.Call<int>("getAxis"));
						}
					}
					int[] r = axes.ToArray();
					Array.Sort(r);
					return r;
				}
			}
		}
	}

	private void RefreshFocus()
	{
		// CD-007: requests input focus for the Android UnityPlayer view; a desktop window has no such view
		if (Application.platform != RuntimePlatform.Android)
		{
			return;
		}
		AndroidJavaObject view = PlayerView();
		if (view != null)
		{
			using (view)
			{
				view.Call<bool>("requestFocus", new object[0]);
			}
		}
	}

	private void Update()
	{
		RefreshFocus();
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
		if (joystickList.Count != Input.GetJoystickNames().Length)
#else
		// P5 input (CD-014): Windows keeps an empty name per unplugged slot, so compare with the connected (non-empty) count.
		// CD-007 v4.1 (LP14-38): on Android see RescanDue.
		if (RescanDue(Application.platform == RuntimePlatform.Android, joystickList.Count, Glu.Plugins.OffDevice.EW2Pad.ConnectedCount(), ref s_SeenUnityCount))
#endif
		{
			RefreshDevices();
		}
	}

	private void OnGUI()
	{
		if (EW2Shipped.DebugBuild && joystickList.Count > 0)
		{
#if UNITY_ANDROID && !UNITY_EDITOR && !EW2_DESKTOP_SDK
			if (Input.touchCount > 2)
#else
			if (EW2Touch.touchCount > 2)
#endif
			{
				show_index++;
				show_index %= joystickList.Count;
			}
			GUI.Label(new Rect(5f, 5f, 400f, 20f), "JoySticks: " + joystickList.Count);
			GUI.Label(new Rect(20f, 30f, 400f, 400f), joystickList[show_index].debugList());
		}
	}
}
