// CD-013 v3 (PLATFORM_ADAPTER, desktop input; the user's PC control schema, 2026-12-02: "Yes, implement this schema"):
//   left click  attack (hold)            right click  block / parry (hold)       Space  charge (dash attack)
//   Q  weapon skill    E  special (when its button shows)    1  health potion    2  rage potion    P  pause (Esc as before)
// Glu's HUD keys (J attack, K skill, L block, I charge, O potion, H dodge; ButtonInput.InputHandlerMouseKeyboard) stay as they
// are, WASD / arrows move and Esc is Back through the shipped code. Every action enters the game through the shipped
// ButtonInput.ButtonAction, the path the HUD buttons and Glu's keys use, so its own rules apply (hidden buttons, cool-downs,
// PlayerAcceptInput, the tutorials).
// Left click: a press that starts during a fight (the combat HUD updating, game time running, input accepted, no game pad) and
// not over a UI control (a ray from every EZ GUI camera hits no collider in its mask) is claimed from EW2Touch (rule 7): it makes
// no finger, so neither EZ GUI nor the on-screen joystick sees it, and it holds ATTACK until released. Every other left press is
// the finger it was (menus, popups, the pause and potion buttons). The dynamic joystick zone has no EZ GUI collider, so a press
// there during a fight is an attack too: on PC the hero moves with WASD / arrows (corrected 2026-12-02, milestone review).
// Not claimed (v1.2): while an in-combat window has the pad cursor (IGMPadCtrlManager.CurPadCtrl) or the game is paused.
// Phones and tablets (v1.1): nothing; touch is the original's input.
// Right click is read as KeyCode.Mouse1 through EW2Keys, so the dialog rule applies and harness scripts can press it.
// Keys and buttons are read only while no game pad is enabled, as Glu's key handler.
#if !UNITY_ANDROID || UNITY_EDITOR || EW2_DESKTOP_SDK
using Glu.Plugins.OffDevice;
using UnityEngine;

public static class EW2DesktopControls
{
	static readonly KeyCode[] s_Keys = { KeyCode.Q, KeyCode.E, KeyCode.Space, KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.P };
	static readonly ButtonInput.BUTTONID[] s_Ids =
	{
		ButtonInput.BUTTONID.SKILL1, ButtonInput.BUTTONID.SPECIAL, ButtonInput.BUTTONID.SKILL3,
		ButtonInput.BUTTONID.POWER, ButtonInput.BUTTONID.POWER2, ButtonInput.BUTTONID.PAUSE
	};

	static ButtonInput s_Input;
	static int s_Frame = -1;
	static bool s_Attack;

	// ButtonInput.Update, every frame of the combat HUD
	public static void Update(ButtonInput bi)
	{
		// v1.1 (2026-12-02, the user on phone A with RC1: "After 1st mission 1 tutorial block all my next combat HUD presses are all
		// block actions"): the Android build compiles the desktop code paths (EW2_DESKTOP_SDK), and on a touch device Unity also
		// reports touches as mouse buttons, so this schema's right click (KeyCode.Mouse1 = block) fired on HUD presses once the
		// block skill was unlocked. The schema is the PC's: on a phone or tablet it does nothing (touch is the original's input;
		// Glu's own J/K/L/I/O/H keys stay in ButtonInput for a keyboard), and no press is claimed from EW2Touch.
		if (Application.isMobilePlatform)
		{
			EW2Touch.ClaimPress = null;
			return;
		}
		s_Input = bi;
		s_Frame = Glu.EngineCompat.EW2Tick.Count;   // CD-081: game frames (ticks); Time.frameCount when the tick is off
		EW2Touch.ClaimPress = Claim;
		if (GamePadManager.Instance.GamePadEnabled)
		{
			if (s_Attack) { bi.ButtonAction(false, ButtonInput.BUTTONID.ATTACK); s_Attack = false; }
			return;
		}
		for (int i = 0; i < s_Keys.Length; i++)
		{
			if (EW2Keys.GetKeyDown(s_Keys[i])) bi.ButtonAction(true, s_Ids[i]);
		}
		for (int i = 0; i < s_Keys.Length; i++)
		{
			if (EW2Keys.GetKeyUp(s_Keys[i])) bi.ButtonAction(false, s_Ids[i]);
		}
		// right click: block, as Glu's L key (the block tutorial completes as a touch on the block button does)
		if (EW2Keys.GetKeyDown(KeyCode.Mouse1))
		{
			if (TutorialManager.Instance.IsTutorialBlock && !TutorialManager.Instance.IsTutorialBlockFinish)
			{
				CombatController.Instance.PressBlockButton();
			}
			else
			{
				bi.ButtonAction(true, ButtonInput.BUTTONID.SKILL2);
			}
		}
		if (EW2Keys.GetKeyUp(KeyCode.Mouse1)) bi.ButtonAction(false, ButtonInput.BUTTONID.SKILL2);
		// left click: attack while the claimed press is held (a press and release inside one frame: pressed now, released next frame)
		bool down = EW2Touch.ClaimedDown, held = EW2Touch.ClaimedHeld;
		if (down && !s_Attack)
		{
			bi.ButtonAction(true, ButtonInput.BUTTONID.ATTACK);
			s_Attack = true;
		}
		else if (s_Attack && !held && !down)
		{
			bi.ButtonAction(false, ButtonInput.BUTTONID.ATTACK);
			s_Attack = false;
		}
	}

	// EW2Touch rule 7: is this left press an attack?
	static bool Claim(Vector2 pos)
	{
		if (Application.isMobilePlatform) return false;   // v1.1: never on a touch device
		if (s_Input == null || Glu.EngineCompat.EW2Tick.Count - s_Frame > 1) return false;   // no combat HUD updating
		if (GamePadManager.Instance.GamePadEnabled || Time.timeScale == 0f) return false;   // pad play, pause, tips, popups
		// v1.2 (milestone review 2026-12-02): an in-combat window (pause outside SinglePlay keeps time running; IGMs, popups) sets
		// CurPadCtrl, and ButtonAction(ATTACK) then clicks that window's selected button (ButtonInput.ButtonAction): a click is a finger
		IGMPadCtrlManager igm = IGMPadCtrlManager.Instance;
		if ((igm != null && (bool)igm.CurPadCtrl) || CombatController._inPause) return false;
		if (CombatController.Instance == null || !CombatController.Instance.PlayerAcceptInput) return false;
		return !OverUI(pos);
	}

	static bool OverUI(Vector2 pos)
	{
		UIManager m = UIManager.instance;
		if (m == null || m.uiCameras == null) return false;
		for (int i = 0; i < m.uiCameras.Length; i++)
		{
			EZCameraSettings s = m.uiCameras[i];
			if (s == null || s.camera == null || !s.camera.enabled || !s.camera.gameObject.activeInHierarchy) continue;
			if (Physics.Raycast(s.camera.ScreenPointToRay(pos), s.rayDepth, s.mask)) return true;
		}
		return false;
	}
}
#endif
