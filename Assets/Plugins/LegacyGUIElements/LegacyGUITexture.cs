// CD-002 (COMPAT_DEBT.md): stand-in for the members of Unity 4 GUITexture (removed in Unity 6) used by HudFade.
// HudFade is referenced by no scene, prefab or code path in the shipped data (census 2026-11-02), so this only
// keeps it compiling. If it is ever found reachable, convert per KB topic 21 (overlay canvas + RawImage).
using UnityEngine;

public class LegacyGUITexture : MonoBehaviour
{
	public Rect pixelInset;

	public Color color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
}
