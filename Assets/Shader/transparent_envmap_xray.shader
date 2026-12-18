// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-0167bbf5__108271742, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_XRay_rimlight_envmap_transparent__xray___cab-0167bbf5_108271742.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/XRay/rimlight&envmap(transparent)(xray)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _SpecuTex ("Specular Texture", 2D) = "black" {}
 _RimLightTex ("Rim Light Texture", 2D) = "black" {}
 _EnvTex ("Environment map", CUBE) = "" {}
 _AttackColor ("Attack Color", Color) = (0,0,0,0)
 _MainColor ("Main Color", Color) = (0.5,0.5,0.5,1)
}
SubShader { 
 LOD 400
 Tags { "QUEUE"="Transparent" }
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
  Tags { "QUEUE"="Transparent" }
  ZTest Less
  Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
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
float4 _AttackColor;
samplerCUBE _EnvTex;
float4 _MainColor;
sampler2D _MainTex;
sampler2D _SpecuTex;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD1 : TEXCOORD0;
	float4 xlv_TEXCOORD0 : TEXCOORD1;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD2;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float4 tmpvar_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_1.xy = v.texcoord.xy;
  float4 tmpvar_3 = 0;
  tmpvar_3 = (mul(unity_ObjectToWorld, v.vertex));
  float3x3 tmpvar_4 = 0;
  tmpvar_4[0] = unity_ObjectToWorld[0].xyz;
  tmpvar_4[1] = unity_ObjectToWorld[1].xyz;
  tmpvar_4[2] = unity_ObjectToWorld[2].xyz;
  tmpvar_2.xyz = (mul(tmpvar_4, normalize(v.normal)));
  tmpvar_1.zw = tmpvar_3.xy;
  tmpvar_2.w = tmpvar_3.z;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_1;
  o.xlv_TEXCOORD1 = tmpvar_2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 spe_1 = 0;
  float4 env_2 = 0;
  float4 c_3 = 0;
  float4 tmpvar_4 = 0;
  tmpvar_4 = tex2D(_MainTex, i.xlv_TEXCOORD0.xy);
  c_3 = tmpvar_4;
  float3 tmpvar_5 = 0;
  tmpvar_5.xy = i.xlv_TEXCOORD0.zw;
  tmpvar_5.z = i.xlv_TEXCOORD1.w;
  float3 tmpvar_6 = 0;
  tmpvar_6 = normalize((_WorldSpaceCameraPos - tmpvar_5));
  float3 tmpvar_7 = 0;
  tmpvar_7 = (tmpvar_6 - (2.0 * (dot (i.xlv_TEXCOORD1.xyz, tmpvar_6) * i.xlv_TEXCOORD1.xyz)));
  float4 tmpvar_8 = 0;
  tmpvar_8 = texCUBE(_EnvTex, tmpvar_7);
  env_2 = tmpvar_8;
  float4 tmpvar_9 = 0;
  tmpvar_9 = tex2D(_SpecuTex, i.xlv_TEXCOORD0.xy);
  spe_1 = tmpvar_9;
  c_3.xyz = (c_3.xyz * ((env_2.xyz * ((spe_1.x * 2.0) * max (0.0, dot (tmpvar_6, i.xlv_TEXCOORD1.xyz)))) + 1.0));
  c_3.xyz = (c_3.xyz * (_MainColor.xyz * 2.0));
  c_3.xyz = (c_3.xyz + _AttackColor.xyz);
  _fragOut = c_3;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	return _fragOut;
}
ENDCG

 }
}
SubShader { 
 LOD 200
 Tags { "QUEUE"="Transparent" }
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
  Tags { "QUEUE"="Transparent" }
  ZTest Less
  Cull Off
  Blend SrcAlpha OneMinusSrcAlpha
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
float4 _AttackColor;
samplerCUBE _EnvTex;
float4 _MainColor;
sampler2D _MainTex;
sampler2D _SpecuTex;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD1 : TEXCOORD0;
	float4 xlv_TEXCOORD0 : TEXCOORD1;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD2;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float4 tmpvar_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_1.xy = v.texcoord.xy;
  float4 tmpvar_3 = 0;
  tmpvar_3 = (mul(unity_ObjectToWorld, v.vertex));
  float3x3 tmpvar_4 = 0;
  tmpvar_4[0] = unity_ObjectToWorld[0].xyz;
  tmpvar_4[1] = unity_ObjectToWorld[1].xyz;
  tmpvar_4[2] = unity_ObjectToWorld[2].xyz;
  tmpvar_2.xyz = (mul(tmpvar_4, normalize(v.normal)));
  tmpvar_1.zw = tmpvar_3.xy;
  tmpvar_2.w = tmpvar_3.z;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_1;
  o.xlv_TEXCOORD1 = tmpvar_2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_2 = tex2D(_MainTex, i.xlv_TEXCOORD0.xy);
  c_1.w = tmpvar_2.w;
  float3 tmpvar_3 = 0;
  tmpvar_3.xy = i.xlv_TEXCOORD0.zw;
  tmpvar_3.z = i.xlv_TEXCOORD1.w;
  float3 tmpvar_4 = 0;
  tmpvar_4 = normalize((_WorldSpaceCameraPos - tmpvar_3));
  float3 tmpvar_5 = 0;
  tmpvar_5 = (tmpvar_4 - (2.0 * (dot (i.xlv_TEXCOORD1.xyz, tmpvar_4) * i.xlv_TEXCOORD1.xyz)));
  c_1.xyz = (tmpvar_2.xyz * ((texCUBE(_EnvTex, tmpvar_5).xyz * (tex2D(_SpecuTex, i.xlv_TEXCOORD0.xy).x * 2.0)) + 1.0));
  float3 tmpvar_6 = 0;
  tmpvar_6 = (c_1.xyz * (_MainColor.xyz * 2.0));
  c_1.xyz = tmpvar_6;
  float3 tmpvar_7 = 0;
  tmpvar_7 = (c_1.xyz + _AttackColor.xyz);
  c_1.xyz = tmpvar_7;
  _fragOut = c_1;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	return _fragOut;
}
ENDCG

 }
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  Blend SrcAlpha OneMinusSrcAlpha
  SetTexture [_MainTex] { ConstantColor [_MainColor] combine texture * constant double }
  SetTexture [_MainTex] { ConstantColor [_AttackColor] combine texture + constant }
 }
}
Fallback "Mobile/Diffuse"
}