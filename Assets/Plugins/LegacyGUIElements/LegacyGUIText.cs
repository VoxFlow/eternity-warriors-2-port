// CD-002 (COMPAT_DEBT.md): stand-in for the members of Unity 4 GUIText (removed in Unity 6) that EW2 code touches.
// ConsoleManager uses its GUIText only as a text holder (disabled in Start, drawn through GUI.Box(_output.text));
// GCTestObject and the GameCenterMultiplayerGUIManager* test scripts are referenced by no scene, prefab or code path.
// Serializable so the field is never null after load, as the original's serialized reference was not.
using System;

[Serializable]
public class LegacyGUIText
{
	public string text = "";

	public bool enabled = true;
}
