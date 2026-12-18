using System;
using UnityEngine;

[Serializable]
public class MaterialConstructor
{
	public string name;

	public Material mat;

	public bool reserveMainTexture;

	public virtual void UpdateMaterial(Material m)
	{
		Glu.EngineCompat.EW2U4XRayQueue.Release(m); // CD-079: Unity 4.2.1 x-ray draw order (the 4.2.1 queue back before the swap)
		Texture mainTexture = m.mainTexture;
		Texture texture = null;
		if (mat.HasProperty("_BumpMap"))
		{
			texture = m.GetTexture("_BumpMap");
		}
		Glu.EngineCompat.EW2U4MaterialQueue.SetShader(m, mat.shader); // CD-069: Unity 4.2.1 keeps the material's queue override
		Glu.EngineCompat.EW2U4MaterialQueue.CopyProperties(m, mat); // CD-069
		if (reserveMainTexture)
		{
			m.mainTexture = mainTexture;
			if (texture != null)
			{
				m.SetTexture("_BumpMap", texture);
			}
		}
		Glu.EngineCompat.EW2U4XRayQueue.Apply(m); // CD-079: an x-ray material at 2000 draws at 2002
	}

	public virtual void UpdateMaterialWithSpecular(Material m)
	{
		Texture texture = null;
		if (mat.HasProperty("_SpecuTex"))
		{
			texture = m.GetTexture("_SpecuTex");
		}
		UpdateMaterial(m);
		if (texture != null)
		{
			m.SetTexture("_SpecuTex", texture);
		}
	}
}
