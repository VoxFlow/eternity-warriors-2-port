// CD-016 (COMPAT_DEBT.md, B28 option A, user decision 2026-11-04), SOURCE_FAITHFUL: Unity 4's per-object ForwardBase light setup,
// rebuilt on the CPU for the translated shipped lit shaders (Diffuse, Mobile/Diffuse x2, Transparent/Diffuse, ew2/Bumped Specular
// Rim (+xray)). Unity 4 handed a non-lightmapped renderer its main directional light, 4 vertex lights (colour x2, the last one
// faded by the cross-blend) and the remaining lights as SH in gamma space (x2, ambient as is); Unity 6 splits, encodes and fades
// differently (Reports/UG6/b28.md: 67 read-out configurations, Dungeon_2nd median 50/255). This component computes the Unity 4
// values for its renderer and the rendering camera in OnWillRenderObject and passes them in the renderer's MaterialPropertyBlock
// (merged with any block already set) under private names _EW2_*; _EW2_U4Lights = 1 marks them valid, and the translated lit
// programs read them instead of Unity 6's inputs (gles2cg E6, Inventory/tools/kb_copies/gles2cg.py v1.6-ew2). Without the
// component (flag 0) the programs read Unity 6's own inputs exactly as before.
// PROVENANCE (port, not a new derivation): copied 2026-11-04 from Star Warfare 2 (read-only source)
//   StarWarfare/2/SW-2-Dev/Assets/Scripts/SW2Compat/SW2U4ForwardLights.cs, last change SW-2-Dev commit 4793aa44 (2026-10-30;
//   component added in a4861654), and SW2U4ObjectSpace.IsUnity4NonUniform from SW2U4ObjectSpace.cs (same commit); SW2 CD-002.
//   SW2 decompiled the steps from the Unity 4.5.4f1 editor with PDB symbols (addresses below are 4.5.4f1) and matched them in the
//   shipped 4.7.2f1 libunity.so: FindAndCullActiveLights 0x582340, FindBestMainDirectionalLight 0x57F890, FrustumCullLocalLights
//   0x57F790 / PointDistanceToFrustum 0x6A1790, CullPerObjectLights 0x580930, SortLights 0x5842B0 (+ insertion sort 0x583A10),
//   LightManager::FindForwardLightsForObject 0x585A60 + CrossBlendForwardLights 0x585830, AddLightToSH +
//   CalculateLightColorAtPointForSH, SetSHConstants 0x582C10, LightManager::SetupForwardBaseLights 0x584700, Light::CalcQuadFac
//   0x579210 (SW2 Reports/20261030_lighting/fwdbase/LIGHTING_02..04). SW2 check: component = 4.5 GPU read-out within 7e-5.
//   EW2 evidence for 4.2.1f4 (the shipped engine): the constants 2.956793, 0.2820948, 2*sqrt(pi), the luminance weights
//   0.59/0.3/0.11 followed by 16.0 are present in the shipped 4.2.1 libunity.so (BLOCKER_LEDGER B28, static, SUPPORTED).
// EW2 changes to the SW2 code (behaviour-neutral unless stated): class names EW2*; Unity 6 APIs (FindObjectsByType, light types
//   other than directional / point / spot skipped as Unity 4 skipped area lights); per-call buffers reused instead of allocated;
//   a renderer that becomes lightmapped clears the flag it set; IsUnity4NonUniform copied in (EW2 has no CD-003 component).
// Not reproduced (as SW2 CD-002): Unity 4 Umbra occlusion culling of lights, CalculateLightScreenBounds, spot cone culling (spots
//   use the point sphere test; EW2 has no runtime spot light, census Reports/UG6/b28_port.md), light probes (none in EW2), linear
//   colour space (EW2 is gamma). Equal sort keys: Unity 4's std::sort is a stable insertion sort below 32 culled lights, so ties
//   keep its light-list order, which is newest first (4.5: 6/6 tie cases reversed against instance order; B28). Lights are taken
//   in instance order reversed. Residual: 32+ culled lights per object (unstable there); scene-loaded lights' order INFERRED.
// 4.2.1f4 RULES (v2, 2026-11-14; Reports/UG6/b28_ida_421.md, the shipped OBB libunity.so sha256 096753a1..., decompiled in IDA;
//   GPU read-out on Unity 4.2.1f4 itself, Inventory/probes/ug6_lightrule/out421): 17 of 23 steps equal the 4.5 code above. The
//   4.2.1 differences now followed here: (1) no frustum cull of point / spot lights (sub_1598D8): every valid light stays
//   active with an on-screen flag; an off-screen light that would be an add light is dropped, uncounted (sub_166894 0x166c64),
//   vertex / SH candidates are kept whether on screen or not; (2) one global main light (sub_13C490): the best directional
//   over all enabled lights, score lum x intensity (x16 with shadows), 0 for Not Important or baked-only, no camera mask and
//   no 0.01 intensity floor, earliest wins ties; per object it is used when layer & mask and no cookie; (3) the active-light
//   test is cullingMask != 0, not & camera mask; (4) active lights keep list order with types mixed (no dir / spot / point
//   grouping); (5) validity: point range >= 1e-8, spot range >= 0.001 and angle >= 0.001. Not followed (unreachable in EW2's
//   shipped data, Reports/UG6/b28_421.md): the on-screen flag of Auto + actually-lightmapped lights beyond the shadow distance
//   or Umbra-hidden (it only gates add lights; shipped quality 0 has pixelLightCount 0 and every light is Auto), spot cone
//   culling (no spot lights), light probes and probe-lit main-light suppression (no probe sets); on-screen for spots uses the
//   sphere test (4.2.1 adds a far-plane depth and a screen rect test).
// Platform: active on every platform. The difference it repairs is between the engines (Unity 4 vs Unity 6 forward-base light
//   inputs), not between devices, and the translated shaders carry the same E6 rule on every graphics API.
// Scope: PER_OBJECT, PER_FRAME (per camera), non-lightmapped renderers listed by Inventory/tools/b28_attach_u4lights.py.
using System.Collections.Generic;
using UnityEngine;

public class EW2U4ForwardLights : MonoBehaviour
{
	// Unity 4 disableAddLights = !subshader.SupportsForwardAddLights (DoForwardShaderRenderLoop): written by the attach tool from
	// the shipped ShaderLab text of the renderer's lit material (the translations drop ForwardAdd; the shipped shaders keep it).
	public bool shaderHasForwardAdd = true;

	private Renderer m_Renderer;
	private MaterialPropertyBlock m_Block;
	private bool m_Written;
	private readonly EW2U4Lights.Result m_Result = new EW2U4Lights.Result();


	private void Awake()
	{
		m_Renderer = GetComponent<Renderer>();
	}

	private void OnWillRenderObject()
	{
		if (m_Renderer == null)
		{
			m_Renderer = GetComponent<Renderer>();
			if (m_Renderer == null)
			{
				return;
			}
		}
		Camera cam = Camera.current;
		if (cam == null)
		{
			return;
		}
		if (m_Block == null)
		{
			m_Block = new MaterialPropertyBlock();
		}
		if (EW2U4Lights.IsLightmapped(m_Renderer))
		{
			// Unity 4 handed a lightmapped renderer no vertex light or SH (b28.md rule 7): Unity 6's own inputs, flag cleared
			if (m_Written)
			{
				m_Renderer.GetPropertyBlock(m_Block);
				m_Block.SetFloat(EW2U4Lights.ID_On, 0f);
				m_Renderer.SetPropertyBlock(m_Block);
				m_Written = false;
			}
			return;
		}
		EW2U4Lights.Compute(cam, m_Renderer, shaderHasForwardAdd, m_Result);
		m_Renderer.GetPropertyBlock(m_Block);
		m_Result.Write(m_Block);
		m_Renderer.SetPropertyBlock(m_Block);
		m_Written = true;
	}
}

public static class EW2U4Lights
{
	public class Result
	{
		public Vector4 lightColor0;
		public Vector4 worldSpaceLightPos0;
		public readonly Vector4[] sh = new Vector4[7]; // SHAr, SHAg, SHAb, SHBr, SHBg, SHBb, SHC
		public Vector4 lightPosX, lightPosY, lightPosZ, lightAtten;
		public readonly Vector4[] lightColor = new Vector4[4];
		public int vertexLightCount;
		public readonly List<Light> shLights = new List<Light>();
		public readonly List<Light> vertexLights = new List<Light>();
		public readonly List<Light> addLights = new List<Light>();
		public Light mainLight;

		public void Write(MaterialPropertyBlock b)
		{
			b.SetFloat(ID_On, 1f);
			b.SetVector(ID_LightColor0, lightColor0);
			b.SetVector(ID_WorldSpaceLightPos0, worldSpaceLightPos0);
			for (int i = 0; i < 7; i++)
			{
				b.SetVector(ID_SH[i], sh[i]);
			}
			b.SetVector(ID_PosX, lightPosX);
			b.SetVector(ID_PosY, lightPosY);
			b.SetVector(ID_PosZ, lightPosZ);
			b.SetVector(ID_Atten, lightAtten);
			b.SetVectorArray(ID_LightColor, lightColor);
		}
	}

	public static readonly int ID_On = Shader.PropertyToID("_EW2_U4Lights");
	public static readonly int ID_LightColor0 = Shader.PropertyToID("_EW2_LightColor0");
	public static readonly int ID_WorldSpaceLightPos0 = Shader.PropertyToID("_EW2_WorldSpaceLightPos0");
	public static readonly int[] ID_SH = {
		Shader.PropertyToID("_EW2_SHAr"), Shader.PropertyToID("_EW2_SHAg"), Shader.PropertyToID("_EW2_SHAb"),
		Shader.PropertyToID("_EW2_SHBr"), Shader.PropertyToID("_EW2_SHBg"), Shader.PropertyToID("_EW2_SHBb"), Shader.PropertyToID("_EW2_SHC") };
	public static readonly int ID_PosX = Shader.PropertyToID("_EW2_4LightPosX0");
	public static readonly int ID_PosY = Shader.PropertyToID("_EW2_4LightPosY0");
	public static readonly int ID_PosZ = Shader.PropertyToID("_EW2_4LightPosZ0");
	public static readonly int ID_Atten = Shader.PropertyToID("_EW2_4LightAtten0");
	public static readonly int ID_LightColor = Shader.PropertyToID("_EW2_LightColor");

	// kRenderModeSortBias (4.5 0x1F290DC): Auto 0, Important +1000, Not Important -1000
	private static readonly float[] kRenderModeSortBias = { 0f, 1000f, -1000f };
	private const int kMaxVertexLights = 4;

	private class ActiveLight
	{
		public Light light;
		public LightType type;
		public Vector3 position;
		public Vector3 lightDir; // TransformDirection(0, 0, -1)
		public Color color;
		public float intensity;
		public float range;
		public int renderMode;
		public int cullingMask;
		public bool shadows;
		public bool cookie;
		public bool onScreen; // 4.2.1 ActiveLight+5 (directional: always)
	}

	private struct CulledLight
	{
		public int index;
		public float sortIntensity;
	}

	// per camera, per frame: Unity 4 ActiveLights (main directional first, other directionals, then on-screen spot, point)
	private static int s_Frame = -1;
	private static Camera s_Camera;
	private static Light[] s_AllLights;
	private static readonly List<ActiveLight> s_Active = new List<ActiveLight>();
	private static ActiveLight s_Main; // 4.2.1: the LightManager's one global main light
	private static readonly Plane[] s_Planes = new Plane[6];
	private static readonly List<CulledLight> s_Culled = new List<CulledLight>();
	private static readonly List<ActiveLight> s_VertexTmp = new List<ActiveLight>();
	private static readonly List<ActiveLight> s_AddTmp = new List<ActiveLight>();
	private static readonly float[,] s_SH = new float[9, 3];
	private static readonly float[] s_Basis = new float[9];
	private static readonly float[] s_Col = new float[3];
	private static readonly float[] s_PX = new float[4], s_PY = new float[4], s_PZ = new float[4], s_At = new float[4];

	public static bool IsLightmapped(Renderer r)
	{
		int i = r.lightmapIndex;
		return i >= 0 && i < 0xFFFE;
	}

	// The light list is taken once per frame; tests call Invalidate after changing lights.
	public static void Invalidate()
	{
		s_Frame = -1;
		s_AllLights = null;
	}

	private static float Luminance(Color c)
	{
		return c.g * 0.59f + c.r * 0.3f + c.b * 0.11f;
	}

	private static bool IsBakedOnly(Light l)
	{
		// Unity 4: m_ActuallyLightmapped && m_Lightmapping == BakedOnly. Carried into Unity 6 by the scene's LightingDataAsset
		// (Inventory/tools/ug6_lightingdata.py: BakedOnly -> Baked, isBaked; Auto -> Mixed Subtractive), read back here.
		LightBakingOutput o = l.bakingOutput;
		return o.isBaked && o.lightmapBakeType == LightmapBakeType.Baked;
	}

	// Unity 4 classification (SW2U4ObjectSpace.IsUnity4NonUniform, decompiled 4.5.4f1 Transform::
	// CalculateTransformMatrixDisableNonUniformScale): non-uniform when any node of the chain has a scale other than x == y == z > 0
	public static bool IsUnity4NonUniform(Transform t)
	{
		for (Transform n = t; n != null; n = n.parent)
		{
			Vector3 s = n.localScale;
			float tol = 1e-5f * Mathf.Abs(s.x);
			if (!(Mathf.Abs(s.x - s.y) <= tol && Mathf.Abs(s.x - s.z) <= tol && s.x > 0f))
			{
				return true;
			}
		}
		return false;
	}

	private static void BuildActiveLights(Camera cam)
	{
		if (s_AllLights == null || s_Frame != Time.frameCount)
		{
			s_AllLights = Object.FindObjectsByType<Light>(FindObjectsSortMode.InstanceID);
			// newest first, as Unity 4's light list (equal sort keys keep list order in its stable insertion sort; B28)
			System.Array.Reverse(s_AllLights);
			s_Camera = null;
		}
		if (s_Frame == Time.frameCount && s_Camera == cam)
		{
			return;
		}
		s_Frame = Time.frameCount;
		s_Camera = cam;
		s_Active.Clear();
		s_PoolUsed = 0;
		GeometryUtility.CalculateFrustumPlanes(cam, s_Planes);
		// 4.2.1 main light (sub_13C490): over every enabled light, not per camera; strict max of a positive score, earliest first
		s_Main = null;
		Light main = null;
		float best = 0f;
		for (int i = 0; i < s_AllLights.Length; i++)
		{
			Light l = s_AllLights[i];
			if (l == null || !l.isActiveAndEnabled || l.type != LightType.Directional)
			{
				continue;
			}
			float v = 0f;
			if (l.renderMode != LightRenderMode.ForceVertex && !IsBakedOnly(l))
			{
				v = Luminance(l.color) * l.intensity;
				if (l.shadows != LightShadows.None)
				{
					v *= 16f;
				}
			}
			if (v > best)
			{
				main = l;
				best = v;
			}
		}
		// FindAndCullActiveLights (4.2.1 sub_1598D8): list order, types mixed, no frustum cull
		for (int i = 0; i < s_AllLights.Length; i++)
		{
			Light l = s_AllLights[i];
			if (l == null || !l.isActiveAndEnabled || IsBakedOnly(l))
			{
				continue;
			}
			LightType type = l.type;
			if (type != LightType.Directional && type != LightType.Point && type != LightType.Spot)
			{
				continue; // Unity 4: area lights are never realtime (Unity 6 also has disc lights: same class)
			}
			if (l.cullingMask == 0 || l.intensity < 0.01f)
			{
				continue;
			}
			if (type == LightType.Point && !(l.range >= 1e-8f))
			{
				continue;
			}
			if (type == LightType.Spot && !(l.range >= 0.001f && l.spotAngle >= 0.001f))
			{
				continue;
			}
			ActiveLight a = Make(l);
			// on screen: the light sphere meets the view frustum (4.2.1 sub_207C9C; spots also test far depth and a screen rect)
			a.onScreen = type == LightType.Directional || PointDistanceToFrustum(a.position) < l.range;
			s_Active.Add(a);
			if (l == main)
			{
				s_Main = a;
			}
		}
		if (main != null && s_Main == null)
		{
			// the global main light need not pass the active-light test (no 0.01 floor in sub_13C490)
			s_Main = Make(main);
			s_Main.onScreen = true;
		}
	}

	// second review 2026-12-02 (S11): the ActiveLight records are reused from one rebuild to the next (a rebuild per camera per
	// frame). Every field is set here or right after (onScreen), and no record outlives the next rebuild: Compute reads them only
	// after its own BuildActiveLights.
	private static readonly List<ActiveLight> s_Pool = new List<ActiveLight>();
	private static int s_PoolUsed;

	private static ActiveLight Make(Light l)
	{
		if (s_PoolUsed == s_Pool.Count) s_Pool.Add(new ActiveLight());
		ActiveLight a = s_Pool[s_PoolUsed++];
		a.onScreen = false;
		a.light = l;
		a.type = l.type;
		a.position = l.transform.position;
		a.lightDir = l.transform.TransformDirection(new Vector3(0f, 0f, -1f));
		a.color = l.color;
		a.intensity = l.intensity;
		a.range = l.range;
		a.renderMode = (int)l.renderMode;
		a.cullingMask = l.cullingMask;
		a.shadows = l.shadows != LightShadows.None;
		a.cookie = l.cookie != null;
		return a;
	}

	// PointDistanceToFrustum (4.5 0x6A1790): the least negative plane distance, negated; 0 inside every plane
	private static float PointDistanceToFrustum(Vector3 p)
	{
		float maxNeg = float.NegativeInfinity;
		for (int i = 0; i < s_Planes.Length; i++)
		{
			float d = s_Planes[i].GetDistanceToPoint(p);
			if (d < 0f && d > maxNeg)
			{
				maxNeg = d;
			}
		}
		return float.IsNegativeInfinity(maxNeg) ? 0f : -maxNeg;
	}

	private struct ObjectInfo
	{
		public Bounds worldAABB;
		public Bounds localAABB; // Unity 4 TransformInfo.localAABB (already in the scaled-mesh space for non-uniform transforms)
		public Vector3 position;
		public Quaternion rotation;
		public float scale; // Unity 4 1 / invScale: the uniform scale, 1 for non-uniform transforms and skinned renderers
	}

	// TransformAABB (affine): centre transformed, extents by the absolute matrix
	private static Bounds TransformAABB(Bounds b, Matrix4x4 m)
	{
		Vector3 e = b.extents;
		Vector3 x = new Vector3(Mathf.Abs(m.m00) * e.x + Mathf.Abs(m.m01) * e.y + Mathf.Abs(m.m02) * e.z,
			Mathf.Abs(m.m10) * e.x + Mathf.Abs(m.m11) * e.y + Mathf.Abs(m.m12) * e.z,
			Mathf.Abs(m.m20) * e.x + Mathf.Abs(m.m21) * e.y + Mathf.Abs(m.m22) * e.z);
		return new Bounds(m.MultiplyPoint3x4(b.center), 2f * x);
	}

	// Unity 4 Renderer::UpdateTransformInfo / SkinnedMeshRenderer::UpdateTransformInfo (4.5 PDB): uniform chain (every node
	// x == y == z > 0): world matrix with the scale, invScale = 1 / (product of the x scales), local box = mesh bounds;
	// otherwise rotation-only matrix, invScale 1, local box = mesh bounds through M = R^-1 L (the CPU-scaled mesh).
	// Skinned (RS-2 v3, 2026-11-17, Reports/UG6/RS2/README.md; shipped 4.2.1f4 libunity SkinnedMeshRenderer::UpdateTransformInfo
	// sub_198AC0, m_UpdateWhenOffscreen 0 as in every EW2 prefab): the space is the ACTOR, GetActorTransform sub_198730 = the root
	// bone (m_RootBone, +264), else the renderer's own Transform; the probe anchor plays no part. Matrix = TR(actor position,
	// rotation) without scale (sub_26A654), invScale 1; local box = m_AABB through TR^-1 x actor.localToWorld (sub_26A50C,
	// sub_45AA28 / sub_45ACD0, sub_2076B8; the box itself when the actor chain has no scale). Before v3 the anchor (probe anchor
	// or the renderer's Transform) was used, which rotates and inflates the box and moves the light-sphere test.
	private static ObjectInfo GetObjectInfo(Renderer r)
	{
		ObjectInfo o = new ObjectInfo();
		o.worldAABB = r.bounds;
		SkinnedMeshRenderer smr = r as SkinnedMeshRenderer;
		if (smr != null)
		{
			Transform actor = smr.rootBone != null ? smr.rootBone : smr.transform;
			o.position = actor.position;
			o.rotation = actor.rotation;
			o.scale = 1f;
			Matrix4x4 toLocal = Matrix4x4.TRS(o.position, o.rotation, Vector3.one).inverse * actor.localToWorldMatrix;
			o.localAABB = TransformAABB(smr.localBounds, toLocal);
			return o;
		}
		Transform t = r.transform;
		MeshFilter mf = r.GetComponent<MeshFilter>();
		Bounds mesh = mf != null && mf.sharedMesh != null ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, Vector3.zero);
		o.position = t.position;
		o.rotation = t.rotation;
		if (IsUnity4NonUniform(t))
		{
			o.scale = 1f;
			Matrix4x4 m = Matrix4x4.TRS(Vector3.zero, Quaternion.Inverse(o.rotation), Vector3.one) * t.localToWorldMatrix;
			m.m03 = 0f;
			m.m13 = 0f;
			m.m23 = 0f;
			o.localAABB = TransformAABB(mesh, m);
		}
		else
		{
			float s = 1f;
			for (Transform n = t; n != null; n = n.parent)
			{
				s *= n.localScale.x;
			}
			o.scale = s;
			o.localAABB = mesh;
		}
		return o;
	}

	private static bool IntersectAABBSphere(Bounds b, Vector3 c, float r)
	{
		Vector3 q = b.ClosestPoint(c);
		return (q - c).sqrMagnitude <= r * r;
	}

	// CullPerObjectLights for a non-lightmapped object: layer mask, then for local lights world AABB vs the light's AABB and
	// the light sphere vs the object's local box (in the object's unscaled space)
	private static bool AffectsObject(ActiveLight a, ObjectInfo o, int layerMask)
	{
		if ((layerMask & a.cullingMask) == 0)
		{
			return false;
		}
		if (a.type == LightType.Directional)
		{
			return true;
		}
		Bounds lb = new Bounds(a.position, Vector3.one * (2f * a.range));
		if (!o.worldAABB.Intersects(lb))
		{
			return false;
		}
		Vector3 local = Quaternion.Inverse(o.rotation) * (a.position - o.position) / o.scale;
		return IntersectAABBSphere(o.localAABB, local, a.range / o.scale);
	}

	public static void Compute(Camera cam, Renderer r, bool shaderHasForwardAdd, Result res)
	{
		BuildActiveLights(cam);
		ObjectInfo o = GetObjectInfo(r);
		int layerMask = 1 << r.gameObject.layer;
		Vector3 center = o.worldAABB.center;

		// SortLights
		s_Culled.Clear();
		for (int i = 0; i < s_Active.Count; i++)
		{
			ActiveLight a = s_Active[i];
			if (!AffectsObject(a, o, layerMask))
			{
				continue;
			}
			float v = Luminance(a.color) * a.intensity;
			if (a.type == LightType.Directional)
			{
				if (a.shadows)
				{
					v *= 16f;
				}
			}
			else
			{
				v *= Attenuate(a.range, (center - a.position).sqrMagnitude);
			}
			CulledLight c;
			c.index = i;
			c.sortIntensity = kRenderModeSortBias[a.renderMode] + v;
			// descending; equal keys keep list order (std::sort runs insertion sort below 32 elements)
			int k = s_Culled.Count;
			while (k > 0 && s_Culled[k - 1].sortIntensity < c.sortIntensity)
			{
				k--;
			}
			s_Culled.Insert(k, c);
		}

		// FindForwardLightsForObject (non-vertex-lit path, object not lightmapped)
		Color amb = RenderSettings.ambientLight;
		float[,] sh = s_SH;
		System.Array.Clear(sh, 0, sh.Length);
		sh[0, 0] = amb.r * 3.5449078f;
		sh[0, 1] = amb.g * 3.5449078f;
		sh[0, 2] = amb.b * 3.5449078f;
		res.shLights.Clear();
		res.vertexLights.Clear();
		res.addLights.Clear();
		ActiveLight mainLight = null;
		int maxAutoAddLights = QualitySettings.pixelLightCount;
		bool disableAddLights = !shaderHasForwardAdd;
		if (s_Main != null)
		{
			ActiveLight m = s_Main;
			if ((layerMask & m.cullingMask) != 0 && !m.cookie)
			{
				mainLight = m;
			}
		}
		List<ActiveLight> addLights = s_AddTmp;
		addLights.Clear();
		s_VertexTmp.Clear();
		int lastAutoAddLightIndex = -1;
		for (int i = 0; i < s_Culled.Count; i++)
		{
			int idx = s_Culled[i].index;
			ActiveLight a = s_Active[idx];
			int renderMode = a.renderMode;
			if (mainLight != null)
			{
				if (a == mainLight)
				{
					continue; // 4.2.1: skipped by pointer
				}
			}
			else if (a.type == LightType.Directional && renderMode != 2 && !a.cookie)
			{
				mainLight = a;
				continue;
			}
			if ((renderMode != 1 && (renderMode == 2 || addLights.Count >= maxAutoAddLights)) || disableAddLights)
			{
				if (a.type == LightType.Directional || s_VertexTmp.Count >= kMaxVertexLights)
				{
					AddLightToSH(a, o, 1f, sh);
					res.shLights.Add(a.light);
				}
				else
				{
					s_VertexTmp.Add(a);
				}
			}
			else if (!a.onScreen)
			{
				continue; // 4.2.1 0x166c64: an off-screen would-be add light is dropped and not counted
			}
			else
			{
				addLights.Add(a);
				if (addLights.Count == maxAutoAddLights && renderMode != 1)
				{
					lastAutoAddLightIndex = i;
				}
			}
		}

		// CrossBlendForwardLights
		int count = s_Culled.Count;
		int lastVertexLightIndex = addLights.Count + s_VertexTmp.Count - 1;
		float lastAddLightBlend = 1f, lastVertexLightBlend = 1f;
		if (lastAutoAddLightIndex > 0 && lastAutoAddLightIndex < count - 1)
		{
			float next = s_Culled[lastAutoAddLightIndex + 1].sortIntensity;
			float d = s_Culled[lastAutoAddLightIndex - 1].sortIntensity - next;
			if (d < kRenderModeSortBias[1])
			{
				float f = Mathf.Clamp01((s_Culled[lastAutoAddLightIndex].sortIntensity - next) / (d + 0.001f));
				lastAddLightBlend = f;
				ActiveLight a = s_Active[s_Culled[lastAutoAddLightIndex].index];
				if (a.type != LightType.Directional)
				{
					// the light array [add..., vertex...] is shifted up by one from the last add entry, so the last add light
					// (normally the boundary light) is also drawn as the first vertex light
					s_VertexTmp.Insert(0, addLights[addLights.Count - 1]);
					if (s_VertexTmp.Count > kMaxVertexLights)
					{
						s_VertexTmp.RemoveAt(kMaxVertexLights);
						lastVertexLightIndex--;
					}
				}
				else
				{
					AddLightToSH(a, o, 1f - f, sh);
					res.shLights.Add(a.light);
				}
			}
		}
		if (s_VertexTmp.Count > 0 && lastVertexLightIndex > 0 && lastVertexLightIndex < count - 1)
		{
			// the index counts in the sorted list that still holds the main light (b28.md rule 6: with a main directional light
			// Unity 4 fades the last occupied vertex slot against its neighbours in that list)
			float next = s_Culled[lastVertexLightIndex + 1].sortIntensity;
			float d = s_Culled[lastVertexLightIndex - 1].sortIntensity - next;
			if (d < kRenderModeSortBias[1])
			{
				lastVertexLightBlend = Mathf.Clamp01((s_Culled[lastVertexLightIndex].sortIntensity - next) / (d + 0.001f));
			}
		}

		// SetupForwardBaseLights
		SetSHConstants(sh, res.sh);
		res.vertexLightCount = s_VertexTmp.Count;
		float[] px = s_PX, py = s_PY, pz = s_PZ, at = s_At;
		for (int k = 0; k < 4; k++)
		{
			res.lightColor[k] = Vector4.zero;
			px[k] = 0f;
			py[k] = 0f;
			pz[k] = 0f;
			at[k] = 1f;
		}
		for (int k = 0; k < s_VertexTmp.Count; k++)
		{
			ActiveLight a = s_VertexTmp[k];
			float intensity = a.intensity * 2f;
			if (k == 0 && lastAddLightBlend != 1f)
			{
				intensity *= 1f - lastAddLightBlend;
			}
			else if (k == s_VertexTmp.Count - 1)
			{
				intensity *= lastVertexLightBlend;
			}
			res.lightColor[k] = new Vector4(a.color.r * intensity, a.color.g * intensity, a.color.b * intensity, a.color.a * intensity);
			px[k] = a.position.x;
			py[k] = a.position.y;
			pz[k] = a.position.z;
			at[k] = 25f / (a.range * a.range); // Light::CalcQuadFac
			res.vertexLights.Add(a.light);
		}
		res.lightPosX = new Vector4(px[0], px[1], px[2], px[3]);
		res.lightPosY = new Vector4(py[0], py[1], py[2], py[3]);
		res.lightPosZ = new Vector4(pz[0], pz[1], pz[2], pz[3]);
		res.lightAtten = new Vector4(at[0], at[1], at[2], at[3]);
		for (int k = 0; k < addLights.Count; k++)
		{
			res.addLights.Add(addLights[k].light);
		}
		res.mainLight = mainLight != null ? mainLight.light : null;
		if (mainLight != null)
		{
			// Light::SetPropsToShaderLab(blend 1): colour x intensity (gamma); direction TransformDirection(0, 0, -1), w 0
			Color c = mainLight.color * mainLight.intensity;
			res.lightColor0 = new Vector4(c.r, c.g, c.b, c.a);
			res.worldSpaceLightPos0 = new Vector4(mainLight.lightDir.x, mainLight.lightDir.y, mainLight.lightDir.z, 0f);
		}
		else
		{
			res.lightColor0 = Vector4.zero;
			res.worldSpaceLightPos0 = Vector4.zero;
		}
	}

	// Light::AttenuateApprox
	private static float Attenuate(float range, float sqrDist)
	{
		return 1f / (25f / (range * range) * sqrDist + 1f);
	}

	// AddLightToSH + CalculateLightColorAtPointForSH (gamma colour space)
	private static void AddLightToSH(ActiveLight a, ObjectInfo o, float blend, float[,] sh)
	{
		Vector3 dir;
		float lum = a.intensity;
		if (a.type == LightType.Directional)
		{
			dir = a.lightDir;
		}
		else
		{
			Vector3 d = a.position - o.worldAABB.center;
			float len = d.magnitude;
			dir = len > 1e-5f ? d / len : Vector3.zero;
			Vector3 e = o.localAABB.extents * o.scale;
			float objectSizeSqr = e.sqrMagnitude;
			float r2 = a.range * a.range;
			if (objectSizeSqr > r2)
			{
				lum = r2 / objectSizeSqr * a.intensity;
			}
			float sqrDist = (o.worldAABB.center - a.position).sqrMagnitude;
			lum *= Attenuate(a.range, Mathf.Max(sqrDist, objectSizeSqr));
		}
		float x = dir.x, y = dir.y, z = dir.z;
		float[] basis = s_Basis;
		basis[0] = 0.282094806f;
		basis[1] = -0.488602519f * y;
		basis[2] = 0.488602519f * z;
		basis[3] = -0.488602519f * x;
		basis[4] = 1.09254849f * x * y;
		basis[5] = -1.09254849f * y * z;
		basis[6] = (z * z - 0.333333343f) * 0.946174681f;
		basis[7] = -1.09254849f * x * z;
		basis[8] = (x * x - y * y) * 0.546274245f;
		float w = blend * 2f;
		float[] col = s_Col;
		col[0] = a.color.r * lum * w * 2.95679307f;
		col[1] = a.color.g * lum * w * 2.95679307f;
		col[2] = a.color.b * lum * w * 2.95679307f;
		for (int i = 0; i < 9; i++)
		{
			for (int c = 0; c < 3; c++)
			{
				sh[i, c] += col[c] * basis[i];
			}
		}
	}

	// SetSHConstants (4.5 0x582C10 / 4.7 sub_FEB7C)
	private static void SetSHConstants(float[,] sh, Vector4[] o)
	{
		float sqrtPi = Mathf.Sqrt(Mathf.PI);
		float c0 = 1f / (2f * sqrtPi);
		float c1 = Mathf.Sqrt(3f) / (3f * sqrtPi);
		float c2 = Mathf.Sqrt(15f) / (8f * sqrtPi);
		float c3 = Mathf.Sqrt(5f) / (16f * sqrtPi);
		float c4 = 0.5f * c2;
		for (int c = 0; c < 3; c++)
		{
			o[c] = new Vector4(-c1 * sh[3, c], -c1 * sh[1, c], c1 * sh[2, c], c0 * sh[0, c] - c3 * sh[6, c]);
			o[3 + c] = new Vector4(c2 * sh[4, c], -c2 * sh[5, c], 3f * c3 * sh[6, c], -c2 * sh[7, c]);
		}
		o[6] = new Vector4(c4 * sh[8, 0], c4 * sh[8, 1], c4 * sh[8, 2], 1f);
	}
}
