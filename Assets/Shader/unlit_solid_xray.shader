// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-0167bbf5__-1400884286, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_XRay_unlighting_solid__xray___cab-0167bbf5_-1400884286.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// 1 fixed-function pass(es) rebuilt as the program Unity 4 GLES generated (gles2cg F10).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/XRay/unlighting(solid)(xray)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _AttackColor ("Attack Color", Color) = (0,0,0,0)
 _MainColor ("Main Color", Color) = (0.5,0.5,0.5,1)
}
SubShader { 
 LOD 100
 Tags { "SHADOWCASTER"="Shadow" "QUEUE"="Geometry" }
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
  Tags { "SHADOWCASTER"="Shadow" "QUEUE"="Geometry" }
  ZTest Less
  Cull Off
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#pragma multi_compile_fog
#include "UnityCG.cginc"
// gles2cg F10: the program Unity 4 GLES generated for this fixed-function pass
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
float4 _MainColor;
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 vertex : POSITION;
	float4 texcoord : TEXCOORD0;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 v_color : TEXCOORD0;
	float2 v_texCoord0 : TEXCOORD1;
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
  float4 vertexColor = float4(1.0, 1.0, 1.0, 1.0);
  o.v_texCoord0 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.v_color = vertexColor;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 color = i.v_color;
  float4 ew2_texel0 = tex2D(_MainTex, i.v_texCoord0);
  float4 ew2_prev0 = i.v_color;
  color = (ew2_texel0).rgba * (_MainColor).rgba * float(2.0);
  float4 ew2_prev1 = color;
  color = ((ew2_prev1).rgba + (_AttackColor).rgba);
  _fragOut = color;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	return _fragOut;
}
ENDCG
 }
}
Fallback "Mobile/Diffuse"
}