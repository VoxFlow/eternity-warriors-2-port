// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-8d54c44f__-1016349063, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump Transparent_Diffuse__cab-8d54c44f_-1016349063.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.7-ew2 (EW2 copy of KB v1.2).
// World normal = UnityObjectToWorldNormal(normal): Unity 4 baked a non-uniform scale into the mesh (gles2cg E1n, L-SYS-15).
// Lit programs read Unity 4's per-object forward-base light inputs (_EW2_*) when EW2U4ForwardLights set them on the renderer (_EW2_U4Lights = 1; gles2cg E6, CD-016, B28); otherwise Unity 6's inputs with E2 / E3.
// Variants with SHADOWS_SCREEN, SHADOWS_NATIVE, DIRLIGHTMAP_ON not translated: shipped QualitySettings m_CurrentQuality 0 "Fastest", shadows 0 at levels 0-3, and no game script sets a quality level (only QualitySettings.antiAliasing; Reports/P27/settings/shipped/SUMMARY.md, UG6 survey 3); DIRLIGHTMAP_ON: every shipped scene has LightmapSettings m_LightmapsMode 0 (Single, 34 lightmapped scenes) or 1 (5 scenes, no lightmaps), never 2 = Directional (Reports/UG6/ug6_scene_lighting.tsv)
// FORWARDADD pass removed: no light reaches a forward-add pass in the shipped game: pixelLightCount 0 at the only reached quality level (0), 807/807 lights m_RenderMode 0 (Auto, none Important), no game script sets pixelLightCount or renderMode.
// forward-base variants LIGHTMAP_ON / LIGHTMAP_OFF VERTEXLIGHT_ON / LIGHTMAP_OFF -> multi_compile __ LIGHTMAP_ON, __ VERTEXLIGHT_ON.
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "Transparent/Diffuse" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
}
SubShader { 
 LOD 200
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
 Pass {
  Name "FORWARD"
  Tags { "LIGHTMODE"="ForwardBase" "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
  // AlphaTest Greater 0 -> applied in frag
  ColorMask RGB
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#pragma multi_compile __ LIGHTMAP_ON
#pragma multi_compile __ VERTEXLIGHT_ON
#include "UnityCG.cginc"
#if defined(LIGHTMAP_ON)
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
float4 _Color;
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 texcoord1 : TEXCOORD1;
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD1 : TEXCOORD0;
	float2 xlv_TEXCOORD0 : TEXCOORD1;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD2;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.xlv_TEXCOORD1 = ((v.texcoord1.xy * unity_LightmapST.xy) + unity_LightmapST.zw);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_2 = (tex2D(_MainTex, i.xlv_TEXCOORD0) * _Color);
  c_1.xyz = (tmpvar_2.xyz * (2.0 * UNITY_SAMPLE_TEX2D(unity_Lightmap, i.xlv_TEXCOORD1).xyz));
  c_1.w = tmpvar_2.w;
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	// original pass state "AlphaTest Greater 0" (fixed-function alpha test, not available to programmable passes in Unity 5+)
	if (!(_fragOut.a > 0)) discard;
	return _fragOut;
}
#elif defined(VERTEXLIGHT_ON)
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
float4 _Color;
float4 _LightColor0;
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float3 xlv_TEXCOORD2 : TEXCOORD0;
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float2 xlv_TEXCOORD0 : TEXCOORD2;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD3;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float3 shlight_1 = 0;
  float3 tmpvar_2 = 0;
  float3 tmpvar_3 = 0;
  float3x3 tmpvar_4 = 0;
  tmpvar_4[0] = unity_ObjectToWorld[0].xyz;
  tmpvar_4[1] = unity_ObjectToWorld[1].xyz;
  tmpvar_4[2] = unity_ObjectToWorld[2].xyz;
  float3 tmpvar_5 = 0;
  tmpvar_5 = (UnityObjectToWorldNormal(normalize(v.normal))); // gles2cg E1n: Unity 4 world normal (L-SYS-15)
  tmpvar_2 = tmpvar_5;
  float4 tmpvar_6 = 0;
  tmpvar_6.w = 1.0;
  tmpvar_6.xyz = tmpvar_5;
  float3 tmpvar_7 = 0;
  float4 normal_8 = 0;
  normal_8 = tmpvar_6;
  float vC_9 = 0;
  float3 x3_10 = 0;
  float3 x2_11 = 0;
  float3 x1_12 = 0;
  float tmpvar_13 = 0;
  tmpvar_13 = dot ((EW2_U4ON ? _EW2_SHAr : unity_SHAr), normal_8);
  x1_12.x = tmpvar_13;
  float tmpvar_14 = 0;
  tmpvar_14 = dot ((EW2_U4ON ? _EW2_SHAg : unity_SHAg), normal_8);
  x1_12.y = tmpvar_14;
  float tmpvar_15 = 0;
  tmpvar_15 = dot ((EW2_U4ON ? _EW2_SHAb : unity_SHAb), normal_8);
  x1_12.z = tmpvar_15;
  float4 tmpvar_16 = 0;
  tmpvar_16 = (normal_8.xyzz * normal_8.yzzx);
  float tmpvar_17 = 0;
  tmpvar_17 = dot ((EW2_U4ON ? _EW2_SHBr : unity_SHBr), tmpvar_16);
  x2_11.x = tmpvar_17;
  float tmpvar_18 = 0;
  tmpvar_18 = dot ((EW2_U4ON ? _EW2_SHBg : unity_SHBg), tmpvar_16);
  x2_11.y = tmpvar_18;
  float tmpvar_19 = 0;
  tmpvar_19 = dot ((EW2_U4ON ? _EW2_SHBb : unity_SHBb), tmpvar_16);
  x2_11.z = tmpvar_19;
  float tmpvar_20 = 0;
  tmpvar_20 = ((normal_8.x * normal_8.x) - (normal_8.y * normal_8.y));
  vC_9 = tmpvar_20;
  float3 tmpvar_21 = 0;
  tmpvar_21 = ((EW2_U4ON ? _EW2_SHC : unity_SHC).xyz * vC_9);
  x3_10 = tmpvar_21;
  tmpvar_7 = ((x1_12 + x2_11) + x3_10);
#if defined(UNITY_COLORSPACE_GAMMA)
  tmpvar_7 = EW2_U4ON ? tmpvar_7 : LinearToGammaSpace(tmpvar_7); // gles2cg E3 (L-SYS-28); E6: Unity 4 SH is gamma already
#endif
  shlight_1 = tmpvar_7;
  tmpvar_3 = shlight_1;
  float3 tmpvar_22 = 0;
  tmpvar_22 = (mul(unity_ObjectToWorld, v.vertex)).xyz;
  float4 tmpvar_23 = 0;
  tmpvar_23 = ((EW2_U4ON ? _EW2_4LightPosX0 : unity_4LightPosX0) - tmpvar_22.x);
  float4 tmpvar_24 = 0;
  tmpvar_24 = ((EW2_U4ON ? _EW2_4LightPosY0 : unity_4LightPosY0) - tmpvar_22.y);
  float4 tmpvar_25 = 0;
  tmpvar_25 = ((EW2_U4ON ? _EW2_4LightPosZ0 : unity_4LightPosZ0) - tmpvar_22.z);
  float4 tmpvar_26 = 0;
  tmpvar_26 = (((tmpvar_23 * tmpvar_23) + (tmpvar_24 * tmpvar_24)) + (tmpvar_25 * tmpvar_25));
  float4 tmpvar_27 = 0;
  tmpvar_27 = (max (float4(0.0, 0.0, 0.0, 0.0), ((((tmpvar_23 * tmpvar_5.x) + (tmpvar_24 * tmpvar_5.y)) + (tmpvar_25 * tmpvar_5.z)) * rsqrt(tmpvar_26))) * (1.0/((1.0 + (tmpvar_26 * (EW2_U4ON ? _EW2_4LightAtten0 : unity_4LightAtten0))))));
  float3 tmpvar_28 = 0;
  tmpvar_28 = (tmpvar_3 + (((((EW2_U4ON ? _EW2_LightColor[0] : (unity_LightColor[0] * 2.0)).xyz * tmpvar_27.x) + ((EW2_U4ON ? _EW2_LightColor[1] : (unity_LightColor[1] * 2.0)).xyz * tmpvar_27.y)) + ((EW2_U4ON ? _EW2_LightColor[2] : (unity_LightColor[2] * 2.0)).xyz * tmpvar_27.z)) + ((EW2_U4ON ? _EW2_LightColor[3] : (unity_LightColor[3] * 2.0)).xyz * tmpvar_27.w)));
  tmpvar_3 = tmpvar_28;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.xlv_TEXCOORD1 = tmpvar_2;
  o.xlv_TEXCOORD2 = tmpvar_3;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_2 = (tex2D(_MainTex, i.xlv_TEXCOORD0) * _Color);
  float tmpvar_3 = 0;
  tmpvar_3 = tmpvar_2.w;
  float4 c_4 = 0;
  c_4.xyz = ((tmpvar_2.xyz * (EW2_U4ON ? _EW2_LightColor0 : _LightColor0).xyz) * (max (0.0, dot (i.xlv_TEXCOORD1, (EW2_U4ON ? _EW2_WorldSpaceLightPos0 : _WorldSpaceLightPos0).xyz)) * 2.0));
  c_4.w = tmpvar_3;
  c_1.xyz = (c_4.xyz + (tmpvar_2.xyz * i.xlv_TEXCOORD2));
  c_1.w = tmpvar_3;
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	// original pass state "AlphaTest Greater 0" (fixed-function alpha test, not available to programmable passes in Unity 5+)
	if (!(_fragOut.a > 0)) discard;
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
float4 _Color;
float4 _LightColor0;
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float3 xlv_TEXCOORD2 : TEXCOORD0;
	float3 xlv_TEXCOORD1 : TEXCOORD1;
	float2 xlv_TEXCOORD0 : TEXCOORD2;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD3;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float3 shlight_1 = 0;
  float3 tmpvar_2 = 0;
  float3 tmpvar_3 = 0;
  float3x3 tmpvar_4 = 0;
  tmpvar_4[0] = unity_ObjectToWorld[0].xyz;
  tmpvar_4[1] = unity_ObjectToWorld[1].xyz;
  tmpvar_4[2] = unity_ObjectToWorld[2].xyz;
  float3 tmpvar_5 = 0;
  tmpvar_5 = (UnityObjectToWorldNormal(normalize(v.normal))); // gles2cg E1n: Unity 4 world normal (L-SYS-15)
  tmpvar_2 = tmpvar_5;
  float4 tmpvar_6 = 0;
  tmpvar_6.w = 1.0;
  tmpvar_6.xyz = tmpvar_5;
  float3 tmpvar_7 = 0;
  float4 normal_8 = 0;
  normal_8 = tmpvar_6;
  float vC_9 = 0;
  float3 x3_10 = 0;
  float3 x2_11 = 0;
  float3 x1_12 = 0;
  float tmpvar_13 = 0;
  tmpvar_13 = dot ((EW2_U4ON ? _EW2_SHAr : unity_SHAr), normal_8);
  x1_12.x = tmpvar_13;
  float tmpvar_14 = 0;
  tmpvar_14 = dot ((EW2_U4ON ? _EW2_SHAg : unity_SHAg), normal_8);
  x1_12.y = tmpvar_14;
  float tmpvar_15 = 0;
  tmpvar_15 = dot ((EW2_U4ON ? _EW2_SHAb : unity_SHAb), normal_8);
  x1_12.z = tmpvar_15;
  float4 tmpvar_16 = 0;
  tmpvar_16 = (normal_8.xyzz * normal_8.yzzx);
  float tmpvar_17 = 0;
  tmpvar_17 = dot ((EW2_U4ON ? _EW2_SHBr : unity_SHBr), tmpvar_16);
  x2_11.x = tmpvar_17;
  float tmpvar_18 = 0;
  tmpvar_18 = dot ((EW2_U4ON ? _EW2_SHBg : unity_SHBg), tmpvar_16);
  x2_11.y = tmpvar_18;
  float tmpvar_19 = 0;
  tmpvar_19 = dot ((EW2_U4ON ? _EW2_SHBb : unity_SHBb), tmpvar_16);
  x2_11.z = tmpvar_19;
  float tmpvar_20 = 0;
  tmpvar_20 = ((normal_8.x * normal_8.x) - (normal_8.y * normal_8.y));
  vC_9 = tmpvar_20;
  float3 tmpvar_21 = 0;
  tmpvar_21 = ((EW2_U4ON ? _EW2_SHC : unity_SHC).xyz * vC_9);
  x3_10 = tmpvar_21;
  tmpvar_7 = ((x1_12 + x2_11) + x3_10);
#if defined(UNITY_COLORSPACE_GAMMA)
  tmpvar_7 = EW2_U4ON ? tmpvar_7 : LinearToGammaSpace(tmpvar_7); // gles2cg E3 (L-SYS-28); E6: Unity 4 SH is gamma already
#endif
  shlight_1 = tmpvar_7;
  tmpvar_3 = shlight_1;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.xlv_TEXCOORD1 = tmpvar_2;
  o.xlv_TEXCOORD2 = tmpvar_3;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_2 = (tex2D(_MainTex, i.xlv_TEXCOORD0) * _Color);
  float tmpvar_3 = 0;
  tmpvar_3 = tmpvar_2.w;
  float4 c_4 = 0;
  c_4.xyz = ((tmpvar_2.xyz * (EW2_U4ON ? _EW2_LightColor0 : _LightColor0).xyz) * (max (0.0, dot (i.xlv_TEXCOORD1, (EW2_U4ON ? _EW2_WorldSpaceLightPos0 : _WorldSpaceLightPos0).xyz)) * 2.0));
  c_4.w = tmpvar_3;
  c_1.xyz = (c_4.xyz + (tmpvar_2.xyz * i.xlv_TEXCOORD2));
  c_1.w = tmpvar_3;
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	// original pass state "AlphaTest Greater 0" (fixed-function alpha test, not available to programmable passes in Unity 5+)
	if (!(_fragOut.a > 0)) discard;
	return _fragOut;
}
#endif
ENDCG

 }
 // ForwardAdd pass removed (gles2cg drop_passes)

}
Fallback "Transparent/VertexLit"
}