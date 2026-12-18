using System.Collections.Generic;
using UnityEngine;

public class MaterialManager : MonoBehaviour
{
	public class MaterialGroup
	{
		public Material[][] mats;

		public int grp;

		public MaterialGroup()
		{
			mats = new Material[5][];
			for (int i = 0; i < 5; i++)
			{
				mats[i] = null;
			}
		}
	}

	public EWShaderSet[] _shaderSets;

	public Material _shadowMaterial;

	public WeaponEffectMaterials[] _WeaponEffectLevels;

	private Dictionary<GameObject, MaterialGroup> _registeredMats;

	private Dictionary<GameObject, Material[]> _topologicMats;

	private Dictionary<GameObject, ShadowRenderer> _shadowRenderers;

	private static MaterialManager _instance;

	private List<ParameterAnimation> _activedParameterList;

	public static MaterialManager Instance
	{
		get
		{
			if (_instance == null || !_instance)
			{
				_instance = Object.FindFirstObjectByType(typeof(MaterialManager)) as MaterialManager;
			}
			return _instance;
		}
	}

	private void OnDestroy()
	{
		if (_instance == this)
		{
			_instance = null;
		}
	}

	public bool IsRegistered(GameObject key)
	{
		return _registeredMats.ContainsKey(key);
	}

	private void Awake()
	{
		_registeredMats = new Dictionary<GameObject, MaterialGroup>();
		_topologicMats = new Dictionary<GameObject, Material[]>();
		_shadowRenderers = new Dictionary<GameObject, ShadowRenderer>();
		_activedParameterList = new List<ParameterAnimation>();
	}

	public ShadowRenderer GetShadowRenderer(GameObject key)
	{
		if (!_shadowRenderers.ContainsKey(key))
		{
			return null;
		}
		return _shadowRenderers[key];
	}

	public void RegisterMaterial(MaterialGroup mats, GameObject key, MaterialGroupType gtype, bool pregenerateAttackEffect, ShadowRenderer shadowRenderer)
	{
		_registeredMats[key] = mats;
		mats.grp = (int)gtype;
		if (mats != null && pregenerateAttackEffect)
		{
			int num = 0;
			Material[][] mats2 = mats.mats;
			foreach (Material[] array in mats2)
			{
				if (array != null)
				{
					num += array.Length;
				}
			}
			Material[] array2 = new Material[num];
			num = 0;
			Material[][] mats3 = mats.mats;
			foreach (Material[] array3 in mats3)
			{
				if (array3 != null)
				{
					Material[] array4 = array3;
					foreach (Material material in array4)
					{
						array2[num] = material;
						num++;
					}
				}
			}
			_topologicMats[key] = array2;
		}
		if (shadowRenderer != null)
		{
			_shadowRenderers[key] = shadowRenderer;
			Material[] mats4 = shadowRenderer.mats;
			foreach (Material material2 in mats4)
			{
				Glu.EngineCompat.EW2U4MaterialQueue.SetShader(material2, _shadowMaterial.shader); // CD-069: Unity 4.2.1 keeps the material's queue override
				Glu.EngineCompat.EW2U4MaterialQueue.CopyProperties(material2, _shadowMaterial); // CD-069
			}
		}
	}

	public void SetMaterial(GameObject key, EWShaderType shaderType)
	{
		if (IsRegistered(key))
		{
			MaterialGroup matGroup = _registeredMats[key];
			for (int i = 0; i < 5; i++)
			{
				SetMaterial(matGroup, (MaterialType)i, shaderType);
			}
		}
	}

	public Material[] GetTopoMaterial(GameObject key)
	{
		if (_topologicMats.ContainsKey(key))
		{
			return _topologicMats[key];
		}
		return null;
	}

	public void AddAnimation(ParameterAnimation anim, GameObject key)
	{
		_activedParameterList.Add(anim);
		anim.key = key;
	}

	public void SetMaterial(GameObject key, MaterialType matType, EWShaderType shaderType)
	{
		MaterialGroup matGroup = _registeredMats[key];
		SetMaterial(matGroup, matType, shaderType);
	}

	private void SetMaterial(MaterialGroup matGroup, MaterialType matType, EWShaderType shaderType)
	{
		if (matGroup.mats[(int)matType] == null)
		{
			return;
		}
		EWShaderSet eWShaderSet = _shaderSets[(int)(matType + 5 * matGroup.grp)];
		if (matType == MaterialType.MaterialType_Armor_Transparent)
		{
			Material[] array = matGroup.mats[(int)matType];
			foreach (Material mat in array)
			{
				eWShaderSet.UpdateMaterialWithSpecular(mat, shaderType);
			}
		}
		else
		{
			Material[] array2 = matGroup.mats[(int)matType];
			foreach (Material mat2 in array2)
			{
				eWShaderSet.UpdateMaterial(mat2, shaderType);
			}
		}
	}

	public void SetWeaponLevel(Renderer r, int level)
	{
		level = Mathf.Clamp(level, 0, _WeaponEffectLevels.Length - 1);
		Material[] sharedMaterials = r.sharedMaterials;
		Material[] array = new Material[_WeaponEffectLevels[level].materials.Length];
		array[0] = sharedMaterials[0];
		for (int i = 1; i < _WeaponEffectLevels[level].materials.Length; i++)
		{
			array[i] = _WeaponEffectLevels[level].materials[i];
		}
		r.sharedMaterials = array;
	}

	private void RemoveAnimation(GameObject key)
	{
		int count = _activedParameterList.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			if (_activedParameterList[num].key == key)
			{
				_activedParameterList.RemoveAt(num);
			}
		}
	}

	public void InactiveMaterial(GameObject key)
	{
		RemoveAnimation(key);
	}

	public void UnregisterMaterial(GameObject key)
	{
		RemoveAnimation(key);
		_registeredMats.Remove(key);
		_topologicMats.Remove(key);
	}

	public void Clear()
	{
		_activedParameterList.Clear();
		_registeredMats.Clear();
		_topologicMats.Clear();
	}

	private void Update()
	{
		int count = _activedParameterList.Count;
		for (int num = count - 1; num >= 0; num--)
		{
			ParameterAnimation parameterAnimation = _activedParameterList[num];
			if (parameterAnimation.UpdateInternal(Time.deltaTime))
			{
				_activedParameterList.RemoveAt(num);
			}
		}
	}
}
