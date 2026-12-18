// EW2DesktopWheel v1.3 (v1.3 2026-12-17, audit: the "another control" test looks IUIObject up by type, see Pick; v1.2 2026-12-10, final audit c-6: the list is found by EZGUI's own pointer pick, UIManager.uiCameras in
// array order with each entry's mask and rayDepth, a camera whose object is inactive skipped, a hit control ending the search and
// a non-UI hit falling through to the next camera (UIManager.DispatchInput / DispatchHelper); v1.1 sorted Camera.allCameras by depth
// with their culling masks, and allocated and sorted that array on every wheel frame; v1.1 2026-12-07: triggers hit, so a wheel over a gap between items still finds the list: the harness wheel_back case\n// failed with the mouse left where the list had moved a gap under it; v1.0 2026-12-07, COMPAT_DEBT CD-073, PLATFORM_ADAPTER; PC players only; Dragon Slayer CD-64 DSDesktopWheel v1; the
// user: "I want it but it has to be fast & the speed is universal no matter the mouse").
// EZGUI has wheel scrolling built in: in its MOUSE pointer modes UIManager.PollMouse sets inputDelta.z = Input.GetAxis("Mouse
// ScrollWheel") x the real frame time and a list item under that pointer calls list.ScrollWheel(inputDelta.z). The 4.2.1 editor ran
// EZGUI that way (AUTO_TOUCHPAD polls the mouse in the editor, UIManager.Awake), so it still does in the Unity 6 editor, untouched here.
// A PC player runs TOUCHPAD (the phone's mode: the mouse is finger 0, CD-012), where no hover pointer exists, so the wheel reaches no
// list. This adapter scrolls the EZGUI list under the mouse when the wheel turns and no finger is down, by the user's rule:
//  - a fixed distance per wheel notch, StepFraction of the list's visible length (viewableArea along its orientation): every list
//    moves by the same share of what it shows, 3 notches = one screenful;
//  - "no matter the mouse": the raw wheel delta in notches (Input.mouseScrollDelta: Windows WHEEL_DELTA / 120, not the InputManager
//    axis and not the system's lines-per-notch setting); a high-resolution or free-spinning wheel sends fractions of a notch that add
//    up to the same distance; never multiplied by the frame time (EZGUI's x frame time made the step depend on the frame rate);
//  - through the list's own UIScrollList.ScrollWheel (its direction rule and clamping kept); a list with scrollWheelFactor 0 (which
//    EZGUI's own wheel path skips) is skipped too.
// The list is found as EZGUI's pointer finds its controls (v1.2, above); trigger colliders are hit (v1.1: the list's own box).
#if !UNITY_EDITOR && !UNITY_ANDROID && !UNITY_IOS && !UNITY_IPHONE
using UnityEngine;

namespace Glu.Plugins.OffDevice
{
	public class EW2DesktopWheel : MonoBehaviour
	{
		public const float StepFraction = 1f / 3f;


		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		static void Create()
		{
			GameObject go = new GameObject("EW2DesktopWheel");
			go.AddComponent<EW2DesktopWheel>();
			DontDestroyOnLoad(go);
		}

		void Update()
		{
			float notches = Input.mouseScrollDelta.y;
			Vector3 mouse = Input.mousePosition;
			if (notches == 0f || EW2Touch.touchCount > 0) return;
			UIScrollList list = ListUnderMouse(mouse);
			if (list == null || list.scrollWheelFactor == 0f) return;
			float view = list.orientation == UIScrollList.ORIENTATION.HORIZONTAL ? list.viewableArea.x : list.viewableArea.y;
			float distance = notches * StepFraction * view;
			list.ScrollWheel(distance / list.scrollWheelFactor);   // ScrollWheel moves amt x scrollWheelFactor along the content
		}

		static UIScrollList ListUnderMouse(Vector3 mouse)
		{
			UIManager ui = UIManager.instance;
			if (ui == null || ui.uiCameras == null) return null;
			for (int k = 0; k < ui.uiCameras.Length; k++)   // EZGUI's camera order (DispatchInput), not depth
			{
				EZCameraSettings cs = ui.uiCameras[k];
				Camera c = cs != null ? cs.camera : null;
				if (c == null || !c.gameObject.activeInHierarchy) continue;
				RaycastHit hit;
				if (!Physics.Raycast(c.ScreenPointToRay(mouse), out hit, cs.rayDepth, cs.mask, QueryTriggerInteraction.Collide)) continue;   // v1.1: the list's own trigger box (UIScrollList.Start) covers the gaps between items
				UIScrollList l = hit.collider.GetComponentInParent<UIScrollList>();
				if (l != null) return l;
				IUIListObject item = hit.collider.GetComponent(typeof(IUIListObject)) as IUIListObject;
				if (item != null && item.GetScrollList() != null) return item.GetScrollList();
				// v1.2 (audit 2026-12-17): by type, not by name: GetComponent(string) finds script classes only, and IUIObject is an
				// interface, so the by-name lookup was always null and the wheel reached a list behind another control
				if (hit.collider.GetComponent(typeof(IUIObject)) != null) return null;   // another control takes the pointer here (EZGUI: used)
				// a non-UI hit: EZGUI tries the next UI camera (AddNonUIHit)
			}
			return null;
		}
	}
}
#endif
