// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-0167bbf5__1773235808, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_XRay_Bumped Specular Rim_xray___cab-0167bbf5_1773235808.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.7-ew2 (EW2 copy of KB v1.2).
// World normal = UnityObjectToWorldNormal(normal): Unity 4 baked a non-uniform scale into the mesh (gles2cg E1n, L-SYS-15).
// Lit programs read Unity 4's per-object forward-base light inputs (_EW2_*) when EW2U4ForwardLights set them on the renderer (_EW2_U4Lights = 1; gles2cg E6, CD-016, B28); otherwise Unity 6's inputs with E2 / E3.
// Variants with SHADOWS_SCREEN, SHADOWS_NATIVE, DIRLIGHTMAP_ON not translated: shipped QualitySettings m_CurrentQuality 0 "Fastest", shadows 0 at levels 0-3, and no game script sets a quality level (only QualitySettings.antiAliasing; Reports/P27/settings/shipped/SUMMARY.md, UG6 survey 3); DIRLIGHTMAP_ON: every shipped scene has LightmapSettings m_LightmapsMode 0 (Single, 34 lightmapped scenes) or 1 (5 scenes, no lightmaps), never 2 = Directional (Reports/UG6/ug6_scene_lighting.tsv)
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/XRay/Bumped Specular Rim(xray)" {
Properties {
 _CustomColor ("CustomColor", Color) = (0,0,0,1)
 _Shininess ("Shininess", Range(0.03,1)) = 0.078125
 _MainTex ("Base (RGB) Gloss (A)", 2D) = "white" {}
 _BumpMap ("Normalmap", 2D) = "bump" {}
 _RimLightTex ("Rim Light Texture", 2D) = "black" {}
 _RimLightColor ("Rim Color", Color) = (0.26,0.19,0.16,0)
 _RimPower ("Rim Power", Range(0.5,8)) = 3
 _AttackColor ("Attack Color", Color) = (0,0,0,0)
 _Ambient ("Ambient", Color) = (0.2,0.2,0.2,1)
 _SpecularColor ("SpecularColor", Color) = (0.2,0.2,0.2,1)
}
SubShader { 
 LOD 200
 Tags { "RenderType"="Opaque" }
 // was: UsePass "ew2/XRay/Base/MAIN" (inlined from x_ray.shader by p6_usepass_inline.py v1, 2026-11-18; same pass, no import-order dependency)
 Pass {
  Name "MAIN"
  Tags { "QUEUE"="Transparent" }
  ZTest Greater
  ZWrite Off
  Blend One One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
#ifndef EW2_FOG_BLOCK
#define EW2_FOG_BLOCK
#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
#define EW2_FOG 1
#endif
// gles2cg F9: Unity 4 GLES fog (patched into the shipped programs at load); z is the GL-convention clip z on every API
float ew2_GLClipZ(float4 p)
{
#if defined(UNITY_REVERSED_Z)
	return p.w - 2.0 * p.z;
#elif defined(SHADER_API_D3D9) || defined(SHADER_API_D3D11_9X)
	return 2.0 * p.z - p.w;
#else
	return p.z;
#endif
}
float ew2_FogVar(float4 clipPos)
{
	float z = ew2_GLClipZ(clipPos);
#if defined(FOG_LINEAR)
	return saturate(unity_FogParams.z * z + unity_FogParams.w);
#elif defined(FOG_EXP)
	return saturate(exp2(-(unity_FogParams.y * z)));
#elif defined(FOG_EXP2)
	float ew2_f = unity_FogParams.x * z;
	return saturate(exp2(-(ew2_f * ew2_f)));
#else
	return 1.0;
#endif
}
#endif
sampler2D _GradientTex;
struct appdata_t {
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD0 : TEXCOORD0;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD1;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
	float ew2_ScaleInv = length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0]));
	float4x4 ew2_World2Object = float4x4(unity_WorldToObject[0] * ew2_ScaleInv, unity_WorldToObject[1] * ew2_ScaleInv, unity_WorldToObject[2] * ew2_ScaleInv, unity_WorldToObject[3]); // gles2cg E1: Unity 4 _World2Object (inverse of the unscaled transform)
  float4 tmpvar_1 = 0;
  tmpvar_1.w = 1.0;
  tmpvar_1.xyz = _WorldSpaceCameraPos;
  float2 tmpvar_2 = 0;
  tmpvar_2.y = 1.0;
  tmpvar_2.x = dot (normalize(((mul(ew2_World2Object, tmpvar_1)).xyz - v.vertex.xyz)), normalize(v.normal));
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_2 = (tex2D(_GradientTex, i.xlv_TEXCOORD0) * float4(0.4, 1.0, 1.0, 1.0));
  c_1 = tmpvar_2;
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	return _fragOut;
}
ENDCG

 }
 Pass {
  Name "FORWARD"
  Tags { "LIGHTMODE"="ForwardBase" "RenderType"="Opaque" }
  ZTest Less
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#pragma multi_compile __ VERTEXLIGHT_ON
#include "UnityCG.cginc"
#if defined(VERTEXLIGHT_ON)
#ifndef EW2_U4LIGHTS_BLOCK
#define EW2_U4LIGHTS_BLOCK
// gles2cg E6 (B28): Unity 4's per-object forward-base light inputs, computed per renderer and camera by EW2U4ForwardLights
// (CD-016) into the renderer's MaterialPropertyBlock; _EW2_U4Lights = 1 marks them valid, else Unity 6's inputs are read
float _EW2_U4Lights;
float4 _EW2_LightColor0;
float4 _EW2_WorldSpaceLightPos0;
float4 _EW2_4LightPosX0;
float4 _EW2_4LightPosY0;
float4 _EW2_4LightPosZ0;
float4 _EW2_4LightAtten0;
float4 _EW2_LightColor[4];
float4 _EW2_SHAr;
float4 _EW2_SHAg;
float4 _EW2_SHAb;
float4 _EW2_SHBr;
float4 _EW2_SHBg;
float4 _EW2_SHBb;
float4 _EW2_SHC;
#define EW2_U4ON (_EW2_U4Lights > 0.5)
#endif
#ifndef EW2_FOG_BLOCK
#define EW2_FOG_BLOCK
#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
#define EW2_FOG 1
#endif
// gles2cg F9: Unity 4 GLES fog (patched into the shipped programs at load); z is the GL-convention clip z on every API
float ew2_GLClipZ(float4 p)
{
#if defined(UNITY_REVERSED_Z)
	return p.w - 2.0 * p.z;
#elif defined(SHADER_API_D3D9) || defined(SHADER_API_D3D11_9X)
	return 2.0 * p.z - p.w;
#else
	return p.z;
#endif
}
float ew2_FogVar(float4 clipPos)
{
	float z = ew2_GLClipZ(clipPos);
#if defined(FOG_LINEAR)
	return saturate(unity_FogParams.z * z + unity_FogParams.w);
#elif defined(FOG_EXP)
	return saturate(exp2(-(unity_FogParams.y * z)));
#elif defined(FOG_EXP2)
	float ew2_f = unity_FogParams.x * z;
	return saturate(exp2(-(ew2_f * ew2_f)));
#else
	return 1.0;
#endif
}
#endif
float4 _AttackColor;
sampler2D _BumpMap;
float4 _CustomColor;
sampler2D _MainTex;
float4 _MainTex_ST;
float4 _RimLightColor;
float _RimPower;
float _Shininess;
float4 _SpecularColor;
struct appdata_t {
	float4 tangent : TANGENT;
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float3 xlv_TEXCOORD3 : TEXCOORD0;
	float3 xlv_TEXCOORD2 : TEXCOORD1;
	float3 xlv_TEXCOORD1 : TEXCOORD2;
	float2 xlv_TEXCOORD0 : TEXCOORD3;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD4;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
	float ew2_ScaleW = 1.0 / length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0])); // gles2cg E1: Unity 4 unity_Scale.w (uniform scale; L-SYS-14)
	float ew2_ScaleInv = length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0]));
	float4x4 ew2_World2Object = float4x4(unity_WorldToObject[0] * ew2_ScaleInv, unity_WorldToObject[1] * ew2_ScaleInv, unity_WorldToObject[2] * ew2_ScaleInv, unity_WorldToObject[3]); // gles2cg E1: Unity 4 _World2Object (inverse of the unscaled transform)
  float4 tmpvar_1 = 0;
  tmpvar_1.xyz = normalize(v.tangent.xyz);
  tmpvar_1.w = v.tangent.w;
  float3 tmpvar_2 = 0;
  tmpvar_2 = normalize(v.normal);
  float3 shlight_3 = 0;
  float3 tmpvar_4 = 0;
  float3 tmpvar_5 = 0;
  float3 tmpvar_6 = 0;
  float3x3 tmpvar_7 = 0;
  tmpvar_7[0] = unity_ObjectToWorld[0].xyz;
  tmpvar_7[1] = unity_ObjectToWorld[1].xyz;
  tmpvar_7[2] = unity_ObjectToWorld[2].xyz;
  float3 tmpvar_8 = 0;
  tmpvar_8 = (UnityObjectToWorldNormal(tmpvar_2)); // gles2cg E1n: Unity 4 world normal (L-SYS-15)
  float3 tmpvar_9 = 0;
  float3 tmpvar_10 = 0;
  tmpvar_9 = tmpvar_1.xyz;
  tmpvar_10 = (((tmpvar_2.yzx * tmpvar_1.zxy) - (tmpvar_2.zxy * tmpvar_1.yzx)) * v.tangent.w);
  float3x3 tmpvar_11 = 0;
  tmpvar_11[0][0] = tmpvar_9.x;
  tmpvar_11[1][0] = tmpvar_10.x;
  tmpvar_11[2][0] = tmpvar_2.x;
  tmpvar_11[0][1] = tmpvar_9.y;
  tmpvar_11[1][1] = tmpvar_10.y;
  tmpvar_11[2][1] = tmpvar_2.y;
  tmpvar_11[0][2] = tmpvar_9.z;
  tmpvar_11[1][2] = tmpvar_10.z;
  tmpvar_11[2][2] = tmpvar_2.z;
  float3 tmpvar_12 = 0;
  tmpvar_12 = (mul(tmpvar_11, (mul(ew2_World2Object, (EW2_U4ON ? _EW2_WorldSpaceLightPos0 : _WorldSpaceLightPos0))).xyz));
  tmpvar_5 = tmpvar_12;
  float4 tmpvar_13 = 0;
  tmpvar_13.w = 1.0;
  tmpvar_13.xyz = _WorldSpaceCameraPos;
  float3 tmpvar_14 = 0;
  tmpvar_14 = normalize((tmpvar_12 + normalize((mul(tmpvar_11, (((mul(ew2_World2Object, tmpvar_13)).xyz * ew2_ScaleW) - v.vertex.xyz))))));
  tmpvar_4 = tmpvar_14;
  float4 tmpvar_15 = 0;
  tmpvar_15.w = 1.0;
  tmpvar_15.xyz = tmpvar_8;
  float3 tmpvar_16 = 0;
  float4 normal_17 = 0;
  normal_17 = tmpvar_15;
  float vC_18 = 0;
  float3 x3_19 = 0;
  float3 x2_20 = 0;
  float3 x1_21 = 0;
  float tmpvar_22 = 0;
  tmpvar_22 = dot ((EW2_U4ON ? _EW2_SHAr : unity_SHAr), normal_17);
  x1_21.x = tmpvar_22;
  float tmpvar_23 = 0;
  tmpvar_23 = dot ((EW2_U4ON ? _EW2_SHAg : unity_SHAg), normal_17);
  x1_21.y = tmpvar_23;
  float tmpvar_24 = 0;
  tmpvar_24 = dot ((EW2_U4ON ? _EW2_SHAb : unity_SHAb), normal_17);
  x1_21.z = tmpvar_24;
  float4 tmpvar_25 = 0;
  tmpvar_25 = (normal_17.xyzz * normal_17.yzzx);
  float tmpvar_26 = 0;
  tmpvar_26 = dot ((EW2_U4ON ? _EW2_SHBr : unity_SHBr), tmpvar_25);
  x2_20.x = tmpvar_26;
  float tmpvar_27 = 0;
  tmpvar_27 = dot ((EW2_U4ON ? _EW2_SHBg : unity_SHBg), tmpvar_25);
  x2_20.y = tmpvar_27;
  float tmpvar_28 = 0;
  tmpvar_28 = dot ((EW2_U4ON ? _EW2_SHBb : unity_SHBb), tmpvar_25);
  x2_20.z = tmpvar_28;
  float tmpvar_29 = 0;
  tmpvar_29 = ((normal_17.x * normal_17.x) - (normal_17.y * normal_17.y));
  vC_18 = tmpvar_29;
  float3 tmpvar_30 = 0;
  tmpvar_30 = ((EW2_U4ON ? _EW2_SHC : unity_SHC).xyz * vC_18);
  x3_19 = tmpvar_30;
  tmpvar_16 = ((x1_21 + x2_20) + x3_19);
#if defined(UNITY_COLORSPACE_GAMMA)
  tmpvar_16 = EW2_U4ON ? tmpvar_16 : LinearToGammaSpace(tmpvar_16); // gles2cg E3 (L-SYS-28); E6: Unity 4 SH is gamma already
#endif
  shlight_3 = tmpvar_16;
  tmpvar_6 = shlight_3;
  float3 tmpvar_31 = 0;
  tmpvar_31 = (mul(unity_ObjectToWorld, v.vertex)).xyz;
  float4 tmpvar_32 = 0;
  tmpvar_32 = ((EW2_U4ON ? _EW2_4LightPosX0 : unity_4LightPosX0) - tmpvar_31.x);
  float4 tmpvar_33 = 0;
  tmpvar_33 = ((EW2_U4ON ? _EW2_4LightPosY0 : unity_4LightPosY0) - tmpvar_31.y);
  float4 tmpvar_34 = 0;
  tmpvar_34 = ((EW2_U4ON ? _EW2_4LightPosZ0 : unity_4LightPosZ0) - tmpvar_31.z);
  float4 tmpvar_35 = 0;
  tmpvar_35 = (((tmpvar_32 * tmpvar_32) + (tmpvar_33 * tmpvar_33)) + (tmpvar_34 * tmpvar_34));
  float4 tmpvar_36 = 0;
  tmpvar_36 = (max (float4(0.0, 0.0, 0.0, 0.0), ((((tmpvar_32 * tmpvar_8.x) + (tmpvar_33 * tmpvar_8.y)) + (tmpvar_34 * tmpvar_8.z)) * rsqrt(tmpvar_35))) * (1.0/((1.0 + (tmpvar_35 * (EW2_U4ON ? _EW2_4LightAtten0 : unity_4LightAtten0))))));
  float3 tmpvar_37 = 0;
  tmpvar_37 = (tmpvar_6 + (((((EW2_U4ON ? _EW2_LightColor[0] : (unity_LightColor[0] * 2.0)).xyz * tmpvar_36.x) + ((EW2_U4ON ? _EW2_LightColor[1] : (unity_LightColor[1] * 2.0)).xyz * tmpvar_36.y)) + ((EW2_U4ON ? _EW2_LightColor[2] : (unity_LightColor[2] * 2.0)).xyz * tmpvar_36.z)) + ((EW2_U4ON ? _EW2_LightColor[3] : (unity_LightColor[3] * 2.0)).xyz * tmpvar_36.w)));
  tmpvar_6 = tmpvar_37;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.xlv_TEXCOORD1 = tmpvar_4;
  o.xlv_TEXCOORD2 = tmpvar_5;
  o.xlv_TEXCOORD3 = tmpvar_6;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float3 tmpvar_2 = 0;
  tmpvar_2 = i.xlv_TEXCOORD1;
  float3 tmpvar_3 = 0;
  float3 tmpvar_4 = 0;
  float rim_5 = 0;
  float4 tmpvar_6 = 0;
  tmpvar_6 = tex2D(_MainTex, i.xlv_TEXCOORD0);
  float3 tmpvar_7 = 0;
  tmpvar_7 = ((tex2D(_BumpMap, i.xlv_TEXCOORD0).xyz * 2.0) - 1.0);
  float3 tmpvar_8 = 0;
  tmpvar_8 = (tmpvar_6.xyz + _AttackColor.xyz);
  tmpvar_3 = tmpvar_8;
  float tmpvar_9 = 0;
  tmpvar_9 = (1.0 - clamp ((dot (tmpvar_2, tmpvar_7) + (_SinTime.w * _SinTime.w)), 0.0, 1.0));
  rim_5 = tmpvar_9;
  float3 tmpvar_10 = 0;
  tmpvar_10 = (_RimLightColor.xyz * pow (rim_5, _RimPower));
  tmpvar_4 = tmpvar_10;
  float4 c_11 = 0;
  float spec_12 = 0;
  float tmpvar_13 = 0;
  tmpvar_13 = max (0.0, dot (tmpvar_7, i.xlv_TEXCOORD2));
  float tmpvar_14 = 0;
  tmpvar_14 = max (0.0, dot (tmpvar_7, i.xlv_TEXCOORD1));
  float tmpvar_15 = 0;
  tmpvar_15 = (pow (tmpvar_14, (_Shininess * 128.0)) * tmpvar_6.w);
  spec_12 = tmpvar_15;
  float3 tmpvar_16 = 0;
  tmpvar_16 = ((((tmpvar_3 * _CustomColor.xyz) * tmpvar_13) + ((_CustomColor.xyz * spec_12) * _SpecularColor.xyz)) * 1.5);
  c_11.xyz = tmpvar_16;
  c_11.w = 0.0;
  c_1.w = c_11.w;
  c_1.xyz = (c_11.xyz + (tmpvar_3 * i.xlv_TEXCOORD3));
  c_1.xyz = (c_1.xyz + tmpvar_4);
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	return _fragOut;
}
#else
#ifndef EW2_U4LIGHTS_BLOCK
#define EW2_U4LIGHTS_BLOCK
// gles2cg E6 (B28): Unity 4's per-object forward-base light inputs, computed per renderer and camera by EW2U4ForwardLights
// (CD-016) into the renderer's MaterialPropertyBlock; _EW2_U4Lights = 1 marks them valid, else Unity 6's inputs are read
float _EW2_U4Lights;
float4 _EW2_LightColor0;
float4 _EW2_WorldSpaceLightPos0;
float4 _EW2_4LightPosX0;
float4 _EW2_4LightPosY0;
float4 _EW2_4LightPosZ0;
float4 _EW2_4LightAtten0;
float4 _EW2_LightColor[4];
float4 _EW2_SHAr;
float4 _EW2_SHAg;
float4 _EW2_SHAb;
float4 _EW2_SHBr;
float4 _EW2_SHBg;
float4 _EW2_SHBb;
float4 _EW2_SHC;
#define EW2_U4ON (_EW2_U4Lights > 0.5)
#endif
#ifndef EW2_FOG_BLOCK
#define EW2_FOG_BLOCK
#if defined(FOG_LINEAR) || defined(FOG_EXP) || defined(FOG_EXP2)
#define EW2_FOG 1
#endif
// gles2cg F9: Unity 4 GLES fog (patched into the shipped programs at load); z is the GL-convention clip z on every API
float ew2_GLClipZ(float4 p)
{
#if defined(UNITY_REVERSED_Z)
	return p.w - 2.0 * p.z;
#elif defined(SHADER_API_D3D9) || defined(SHADER_API_D3D11_9X)
	return 2.0 * p.z - p.w;
#else
	return p.z;
#endif
}
float ew2_FogVar(float4 clipPos)
{
	float z = ew2_GLClipZ(clipPos);
#if defined(FOG_LINEAR)
	return saturate(unity_FogParams.z * z + unity_FogParams.w);
#elif defined(FOG_EXP)
	return saturate(exp2(-(unity_FogParams.y * z)));
#elif defined(FOG_EXP2)
	float ew2_f = unity_FogParams.x * z;
	return saturate(exp2(-(ew2_f * ew2_f)));
#else
	return 1.0;
#endif
}
#endif
float4 _AttackColor;
sampler2D _BumpMap;
float4 _CustomColor;
sampler2D _MainTex;
float4 _MainTex_ST;
float4 _RimLightColor;
float _RimPower;
float _Shininess;
float4 _SpecularColor;
struct appdata_t {
	float4 tangent : TANGENT;
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float3 xlv_TEXCOORD3 : TEXCOORD0;
	float3 xlv_TEXCOORD2 : TEXCOORD1;
	float3 xlv_TEXCOORD1 : TEXCOORD2;
	float2 xlv_TEXCOORD0 : TEXCOORD3;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD4;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
	float ew2_ScaleW = 1.0 / length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0])); // gles2cg E1: Unity 4 unity_Scale.w (uniform scale; L-SYS-14)
	float ew2_ScaleInv = length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0]));
	float4x4 ew2_World2Object = float4x4(unity_WorldToObject[0] * ew2_ScaleInv, unity_WorldToObject[1] * ew2_ScaleInv, unity_WorldToObject[2] * ew2_ScaleInv, unity_WorldToObject[3]); // gles2cg E1: Unity 4 _World2Object (inverse of the unscaled transform)
  float4 tmpvar_1 = 0;
  tmpvar_1.xyz = normalize(v.tangent.xyz);
  tmpvar_1.w = v.tangent.w;
  float3 tmpvar_2 = 0;
  tmpvar_2 = normalize(v.normal);
  float3 shlight_3 = 0;
  float3 tmpvar_4 = 0;
  float3 tmpvar_5 = 0;
  float3 tmpvar_6 = 0;
  float3x3 tmpvar_7 = 0;
  tmpvar_7[0] = unity_ObjectToWorld[0].xyz;
  tmpvar_7[1] = unity_ObjectToWorld[1].xyz;
  tmpvar_7[2] = unity_ObjectToWorld[2].xyz;
  float3 tmpvar_8 = 0;
  float3 tmpvar_9 = 0;
  tmpvar_8 = tmpvar_1.xyz;
  tmpvar_9 = (((tmpvar_2.yzx * tmpvar_1.zxy) - (tmpvar_2.zxy * tmpvar_1.yzx)) * v.tangent.w);
  float3x3 tmpvar_10 = 0;
  tmpvar_10[0][0] = tmpvar_8.x;
  tmpvar_10[1][0] = tmpvar_9.x;
  tmpvar_10[2][0] = tmpvar_2.x;
  tmpvar_10[0][1] = tmpvar_8.y;
  tmpvar_10[1][1] = tmpvar_9.y;
  tmpvar_10[2][1] = tmpvar_2.y;
  tmpvar_10[0][2] = tmpvar_8.z;
  tmpvar_10[1][2] = tmpvar_9.z;
  tmpvar_10[2][2] = tmpvar_2.z;
  float3 tmpvar_11 = 0;
  tmpvar_11 = (mul(tmpvar_10, (mul(ew2_World2Object, (EW2_U4ON ? _EW2_WorldSpaceLightPos0 : _WorldSpaceLightPos0))).xyz));
  tmpvar_5 = tmpvar_11;
  float4 tmpvar_12 = 0;
  tmpvar_12.w = 1.0;
  tmpvar_12.xyz = _WorldSpaceCameraPos;
  float3 tmpvar_13 = 0;
  tmpvar_13 = normalize((tmpvar_11 + normalize((mul(tmpvar_10, (((mul(ew2_World2Object, tmpvar_12)).xyz * ew2_ScaleW) - v.vertex.xyz))))));
  tmpvar_4 = tmpvar_13;
  float4 tmpvar_14 = 0;
  tmpvar_14.w = 1.0;
  tmpvar_14.xyz = (UnityObjectToWorldNormal(tmpvar_2)); // gles2cg E1n: Unity 4 world normal (L-SYS-15)
  float3 tmpvar_15 = 0;
  float4 normal_16 = 0;
  normal_16 = tmpvar_14;
  float vC_17 = 0;
  float3 x3_18 = 0;
  float3 x2_19 = 0;
  float3 x1_20 = 0;
  float tmpvar_21 = 0;
  tmpvar_21 = dot ((EW2_U4ON ? _EW2_SHAr : unity_SHAr), normal_16);
  x1_20.x = tmpvar_21;
  float tmpvar_22 = 0;
  tmpvar_22 = dot ((EW2_U4ON ? _EW2_SHAg : unity_SHAg), normal_16);
  x1_20.y = tmpvar_22;
  float tmpvar_23 = 0;
  tmpvar_23 = dot ((EW2_U4ON ? _EW2_SHAb : unity_SHAb), normal_16);
  x1_20.z = tmpvar_23;
  float4 tmpvar_24 = 0;
  tmpvar_24 = (normal_16.xyzz * normal_16.yzzx);
  float tmpvar_25 = 0;
  tmpvar_25 = dot ((EW2_U4ON ? _EW2_SHBr : unity_SHBr), tmpvar_24);
  x2_19.x = tmpvar_25;
  float tmpvar_26 = 0;
  tmpvar_26 = dot ((EW2_U4ON ? _EW2_SHBg : unity_SHBg), tmpvar_24);
  x2_19.y = tmpvar_26;
  float tmpvar_27 = 0;
  tmpvar_27 = dot ((EW2_U4ON ? _EW2_SHBb : unity_SHBb), tmpvar_24);
  x2_19.z = tmpvar_27;
  float tmpvar_28 = 0;
  tmpvar_28 = ((normal_16.x * normal_16.x) - (normal_16.y * normal_16.y));
  vC_17 = tmpvar_28;
  float3 tmpvar_29 = 0;
  tmpvar_29 = ((EW2_U4ON ? _EW2_SHC : unity_SHC).xyz * vC_17);
  x3_18 = tmpvar_29;
  tmpvar_15 = ((x1_20 + x2_19) + x3_18);
#if defined(UNITY_COLORSPACE_GAMMA)
  tmpvar_15 = EW2_U4ON ? tmpvar_15 : LinearToGammaSpace(tmpvar_15); // gles2cg E3 (L-SYS-28); E6: Unity 4 SH is gamma already
#endif
  shlight_3 = tmpvar_15;
  tmpvar_6 = shlight_3;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.xlv_TEXCOORD1 = tmpvar_4;
  o.xlv_TEXCOORD2 = tmpvar_5;
  o.xlv_TEXCOORD3 = tmpvar_6;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float3 tmpvar_2 = 0;
  tmpvar_2 = i.xlv_TEXCOORD1;
  float3 tmpvar_3 = 0;
  float3 tmpvar_4 = 0;
  float rim_5 = 0;
  float4 tmpvar_6 = 0;
  tmpvar_6 = tex2D(_MainTex, i.xlv_TEXCOORD0);
  float3 tmpvar_7 = 0;
  tmpvar_7 = ((tex2D(_BumpMap, i.xlv_TEXCOORD0).xyz * 2.0) - 1.0);
  float3 tmpvar_8 = 0;
  tmpvar_8 = (tmpvar_6.xyz + _AttackColor.xyz);
  tmpvar_3 = tmpvar_8;
  float tmpvar_9 = 0;
  tmpvar_9 = (1.0 - clamp ((dot (tmpvar_2, tmpvar_7) + (_SinTime.w * _SinTime.w)), 0.0, 1.0));
  rim_5 = tmpvar_9;
  float3 tmpvar_10 = 0;
  tmpvar_10 = (_RimLightColor.xyz * pow (rim_5, _RimPower));
  tmpvar_4 = tmpvar_10;
  float4 c_11 = 0;
  float spec_12 = 0;
  float tmpvar_13 = 0;
  tmpvar_13 = max (0.0, dot (tmpvar_7, i.xlv_TEXCOORD2));
  float tmpvar_14 = 0;
  tmpvar_14 = max (0.0, dot (tmpvar_7, i.xlv_TEXCOORD1));
  float tmpvar_15 = 0;
  tmpvar_15 = (pow (tmpvar_14, (_Shininess * 128.0)) * tmpvar_6.w);
  spec_12 = tmpvar_15;
  float3 tmpvar_16 = 0;
  tmpvar_16 = ((((tmpvar_3 * _CustomColor.xyz) * tmpvar_13) + ((_CustomColor.xyz * spec_12) * _SpecularColor.xyz)) * 1.5);
  c_11.xyz = tmpvar_16;
  c_11.w = 0.0;
  c_1.w = c_11.w;
  c_1.xyz = (c_11.xyz + (tmpvar_3 * i.xlv_TEXCOORD3));
  c_1.xyz = (c_1.xyz + tmpvar_4);
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	return _fragOut;
}
#endif
ENDCG

 }
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
  SetTexture [_MainTex] { ConstantColor [_MainColor] combine texture * constant double }
  SetTexture [_MainTex] { ConstantColor [_AttackColor] combine previous + constant }
 }
}
Fallback "Mobile/Diffuse"
}