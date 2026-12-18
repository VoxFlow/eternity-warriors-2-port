using UnityEngine;

public class EWShaderSet : ScriptableObject
{
	public MaterialConstructor[] shaderLib;

	private void OnEnable()
	{
		if (shaderLib == null)
		{
			shaderLib = new MaterialConstructor[4];
			for (int i = 0; i < 4; i++)
			{
				shaderLib[i] = new MaterialConstructor();
				shaderLib[i].name = ((EWShaderType)i).ToString().Replace("EWShaderType_", string.Empty);
			}
		}
	}

	public void UpdateMaterial(Material mat, EWShaderType type)
	{
		shaderLib[(int)type].UpdateMaterial(mat);
	}

	public void UpdateMaterialWithSpecular(Material mat, EWShaderType type)
	{
		shaderLib[(int)type].UpdateMaterialWithSpecular(mat);
	}
}
