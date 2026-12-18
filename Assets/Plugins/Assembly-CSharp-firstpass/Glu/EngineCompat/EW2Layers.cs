// CD-023 (COMPAT_DEBT.md), SOURCE_FAITHFUL (KB topic 27 L-API-27; MB CD-050): Unity 4's LayerMask.NameToLayer for the game's own
// layer names. The shipped TagManager names user layer 16 "UI" (and 29 "UI2"). Unity 4.2 left built-in layer 5 unnamed, so
// NameToLayer("UI") found 16; Unity 6 names built-in layer 5 "UI" (not renameable) and returns the lowest match, 5. Particles and
// button effects the game moves to "UI" then land on a layer its UI camera does not draw.
// Rule: the game's user layers (8-31) are matched first, in index order; anything else goes to the engine as before.
using UnityEngine;

public static class EW2Layers
{
	public static int NameToLayer(string layerName)
	{
		for (int i = 8; i < 32; i++)
		{
			if (LayerMask.LayerToName(i) == layerName)
			{
				return i;
			}
		}
		return LayerMask.NameToLayer(layerName);
	}
}
