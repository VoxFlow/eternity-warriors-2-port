using System.Collections.Generic;
using UnityEngine;

public class MaterialAnimUtil
{
	public static void RegisterActor(MaterialManager manager, ActionController ac)
	{
		if (manager.IsRegistered(ac.thisObject))
		{
			return;
		}
		bool flag = GameManager.Instance.GetShadowLevel() > 0;
		List<Material> list = new List<Material>();
		int num = LayerMask.NameToLayer("LOD_low");
		MaterialManager.MaterialGroup materialGroup = new MaterialManager.MaterialGroup();
		List<Material>[] array = new List<Material>[5];
		for (int i = 0; i < 5; i++)
		{
			array[i] = new List<Material>();
		}
		IObjectEW[] allEquipments = ac.AllEquipments;
		foreach (IObjectEW objectEW in allEquipments)
		{
			if (!(objectEW != null) || objectEW._bodyRenders == null)
			{
				continue;
			}
			Renderer[] bodyRenders = objectEW._bodyRenders;
			foreach (Renderer renderer in bodyRenders)
			{
				Material[] materials = renderer.materials;
				Material[] array2 = materials;
				foreach (Material material in array2)
				{
					if (flag && renderer.gameObject.layer == num)
					{
						list.Add(material);
					}
					else if (!material.name.StartsWith("effect_"))
					{
						if (material.name.EndsWith("_linen (Instance)"))
						{
							array[4].Add(material);
						}
						else if (material.name.EndsWith("_alpha (Instance)"))
						{
							array[3].Add(material);
						}
						else
						{
							array[2].Add(material);
						}
					}
				}
			}
		}
		if (ac._bodyRenders != null)
		{
			Renderer[] bodyRenders2 = ac._bodyRenders;
			foreach (Renderer renderer2 in bodyRenders2)
			{
				Material[] materials2 = renderer2.materials;
				Material[] array3 = materials2;
				foreach (Material material2 in array3)
				{
					if (flag && renderer2.gameObject.layer == num)
					{
						list.Add(material2);
					}
					else if (material2.name.EndsWith("_linen (Instance)"))
					{
						array[4].Add(material2);
					}
					else if (material2.name.EndsWith("_N (Instance)"))
					{
						array[1].Add(material2);
					}
					else
					{
						array[0].Add(material2);
					}
				}
			}
		}
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			if (array[num2].Count > 0)
			{
				materialGroup.mats[num2] = array[num2].ToArray();
			}
		}
		Transform transform = ac.gameObject.transform.Find("shadow");
		ShadowRenderer shadowRenderer = null;
		if (transform != null && list.Count > 0)
		{
			shadowRenderer = new ShadowRenderer();
			shadowRenderer.mats = list.ToArray();
			shadowRenderer.plane = transform;
		}
		if (ac.IsPlayerSelf)
		{
			manager.RegisterMaterial(materialGroup, ac.thisObject, MaterialGroupType.MaterialGroupType_Hero, true, shadowRenderer);
		}
		else if (ac.IsElite)
		{
			manager.RegisterMaterial(materialGroup, ac.thisObject, MaterialGroupType.MaterialGroupType_Elite, true, shadowRenderer);
		}
		else
		{
			manager.RegisterMaterial(materialGroup, ac.thisObject, MaterialGroupType.MaterialGroupType_Monster, true, shadowRenderer);
		}
	}

	public static void EnableActor(MaterialManager manager, GameObject key, Transform lightPos, SceneSettings lightInfo, bool isSupportXRay)
	{
		if (isSupportXRay)
		{
			manager.SetMaterial(key, EWShaderType.EWShaderType_XRay);
		}
		else
		{
			manager.SetMaterial(key, EWShaderType.EWShaderType_Default);
		}
		if (lightInfo != null && lightInfo._lightEnable && lightPos != null)
		{
			Material[] topoMaterial = manager.GetTopoMaterial(key);
			if (topoMaterial != null)
			{
				PointLightAnimation pointLightAnimation = new PointLightAnimation();
				pointLightAnimation._light = lightPos;
				pointLightAnimation._self = key.transform;
				pointLightAnimation._startCol = lightInfo._startColor;
				pointLightAnimation._endCol = lightInfo._endColor;
				pointLightAnimation._range = lightInfo.radius;
				pointLightAnimation._mats = topoMaterial;
				manager.AddAnimation(pointLightAnimation, key);
			}
		}
	}

	public static void EnableHero(MaterialManager manager, GameObject key, SceneSettings lightInfo, bool isSupportXRay)
	{
		EnableActor(manager, key, null, lightInfo, isSupportXRay);
	}

	public static void EnableActorWithRimLight(MaterialManager manager, GameObject key, Transform lightPos, SceneSettings lightInfo, bool isUseNormalTex, Color rimColor, Color _customColor, bool isSupportXRay)
	{
		EnableActor(manager, key, lightPos, lightInfo, isSupportXRay);
		Material[] topoMaterial = manager.GetTopoMaterial(key);
		if (topoMaterial != null)
		{
			Material[] array = topoMaterial;
			foreach (Material material in array)
			{
				material.SetColor("_RimLightColor", rimColor);
				material.SetColor("_CustomColor", _customColor);
			}
		}
	}

	public static void DisableActor(MaterialManager manager, GameObject key)
	{
		manager.InactiveMaterial(key);
	}

	public static void SetWeaponLevel(MaterialManager manager, int level, IObjectEW weapon)
	{
		int deviceLevel = GameManager.Instance.GetDeviceLevel();
		int num = ((deviceLevel > 2) ? LayerMask.NameToLayer("LOD_high") : LayerMask.NameToLayer("LOD_low"));
		Renderer[] bodyRenders = weapon._bodyRenders;
		foreach (Renderer renderer in bodyRenders)
		{
			if (renderer.gameObject.layer == num)
			{
				manager.SetWeaponLevel(renderer, level);
			}
		}
	}

	public static void FlashActor(MaterialManager manager, GameObject key, Color flashColor, float lastTime)
	{
		Material[] topoMaterial = manager.GetTopoMaterial(key);
		if (topoMaterial != null)
		{
			AttackEffectAnimation attackEffectAnimation = new AttackEffectAnimation();
			attackEffectAnimation._duration = lastTime;
			attackEffectAnimation._color = flashColor;
			attackEffectAnimation.Reset();
			attackEffectAnimation._mats = topoMaterial;
			manager.AddAnimation(attackEffectAnimation, key);
		}
	}

	public static void FadeoutEffect(MaterialManager manager, GameObject key, float delayTime, float animTime)
	{
		Material[] topoMaterial = manager.GetTopoMaterial(key);
		if (topoMaterial != null)
		{
			FadeoutAnimation fadeoutAnimation = new FadeoutAnimation();
			fadeoutAnimation._duration = delayTime + animTime;
			fadeoutAnimation._startWeight = fadeoutAnimation._duration / animTime;
			fadeoutAnimation._mats = topoMaterial;
			fadeoutAnimation.Reset();
			manager.AddAnimation(fadeoutAnimation, key);
		}
	}

	public static void FadeinEffect(MaterialManager manager, GameObject key, float delayTime, float animTime)
	{
		Material[] topoMaterial = manager.GetTopoMaterial(key);
		if (topoMaterial != null)
		{
			FadeinAnimation fadeinAnimation = new FadeinAnimation();
			fadeinAnimation._duration = animTime + delayTime;
			fadeinAnimation._startWeight = (-fadeinAnimation._duration) / animTime;
			fadeinAnimation._mats = topoMaterial;
			fadeinAnimation.Reset();
			manager.AddAnimation(fadeinAnimation, key);
		}
	}
}
