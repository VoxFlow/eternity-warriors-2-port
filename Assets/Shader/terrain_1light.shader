// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-89ea12df__1032645023, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_light static_solid___cab-89ea12df_1032645023.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/light static(solid)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _LightPos ("Light Position", Vector) = (0,0,0,0)
 _LightColor ("Light Color", Vector) = (1,1,1,1)
 _Brightmap ("Brightness map", 2D) = "white" {}
 _InvLightRange ("Inverse light range", Float) = 1
 _ProjectOffset ("Project Offset", Vector) = (1,1,0,0)
}
SubShader { 
 LOD 400
 Tags { "SHADOWCASTER"="Static" "RenderType"="Geometry" }
 Pass {
  Tags { "SHADOWCASTER"="Static" "RenderType"="Geometry" }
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
float3 _DirectlightPos;
float _InvLightRange;
float4 _LightColor;
float4 _LightPos;
sampler2D _MainTex;
float4 _ProjectOffset;
sampler2D _ShadowMap;
float4x4 _ShadowMapMatrix;
struct appdata_t {
	float4 texcoord1 : TEXCOORD1;
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD3 : TEXCOORD0;
	float4 xlv_TEXCOORD2 : TEXCOORD1;
	float4 xlv_TEXCOORD1 : TEXCOORD2;
	float4 xlv_TEXCOORD0 : TEXCOORD3;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD4;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float3 tmpvar_1 = 0;
  tmpvar_1 = normalize(v.normal);
  float4 tmpvar_2 = 0;
  float4 tmpvar_3 = 0;
  float4 tmpvar_4 = 0;
  float4 tmpvar_5 = 0;
  tmpvar_2.xy = v.texcoord.xy;
  tmpvar_2.zw = ((v.texcoord1.xy * unity_LightmapST.xy) + unity_LightmapST.zw);
  tmpvar_3.xyz = (_LightPos.xyz - v.vertex.xyz);
  tmpvar_3.w = max (0.0, dot (tmpvar_1, tmpvar_3.xyz));
  tmpvar_4.xy = ((v.vertex.xz - _ProjectOffset.xy) / _ProjectOffset.zw);
  tmpvar_5.xy = (mul((mul(_ShadowMapMatrix, unity_ObjectToWorld)), v.vertex)).xy;
  tmpvar_5.z = dot (normalize((_DirectlightPos - v.vertex.xyz)), tmpvar_1);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_2;
  o.xlv_TEXCOORD1 = tmpvar_3;
  o.xlv_TEXCOORD2 = tmpvar_4;
  o.xlv_TEXCOORD3 = tmpvar_5;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 project2_1 = 0;
  float4 lightmap_2 = 0;
  float4 c_3 = 0;
  float4 tmpvar_4 = 0;
  tmpvar_4 = tex2D(_MainTex, i.xlv_TEXCOORD0.xy);
  float4 tmpvar_5 = 0;
  tmpvar_5 = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.xlv_TEXCOORD0.zw);
  lightmap_2.w = tmpvar_5.w;
  lightmap_2.xyz = (tmpvar_4.xyz * (2.0 * tmpvar_5.xyz));
  float3 tmpvar_6 = 0;
  tmpvar_6 = (tmpvar_4.xyz * (_LightColor.xyz * max (0.0, ((i.xlv_TEXCOORD1.w + tmpvar_4.w) * (rsqrt(dot (i.xlv_TEXCOORD1.xyz, i.xlv_TEXCOORD1.xyz)) - _InvLightRange)))));
  c_3.xyz = tmpvar_6;
  c_3.w = 1.0;
  c_3.xyz = (c_3.xyz + lightmap_2.xyz);
  float4 tmpvar_7 = 0;
  tmpvar_7 = tex2D(_ShadowMap, i.xlv_TEXCOORD3.xy);
  project2_1 = tmpvar_7;
  int tmpvar_8 = 0;
  if ((i.xlv_TEXCOORD3.z > 0.0)) {
    tmpvar_8 = 1;
  } else {
    tmpvar_8 = 0;
  };
  project2_1.w = (tmpvar_7.w * float(tmpvar_8));
  c_3.xyz = ((tmpvar_7.xyz * project2_1.w) + (c_3.xyz * (1.0 - project2_1.w)));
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
 LOD 300
 Tags { "QUEUE"="Geometry" }
 Pass {
  Tags { "QUEUE"="Geometry" }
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
sampler2D _Brightmap;
float _InvLightRange;
float4 _LightColor;
float4 _LightPos;
sampler2D _MainTex;
struct appdata_t {
	float4 texcoord1 : TEXCOORD1;
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD1 : TEXCOORD0;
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
  tmpvar_1.xy = v.texcoord.xy;
  tmpvar_1.zw = v.texcoord1.xy;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_1;
  o.xlv_TEXCOORD1 = (((v.vertex.xz - _LightPos.xz) * (_InvLightRange * 0.5)) + 0.5);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float3 light_1 = 0;
  float4 lightmap_2 = 0;
  float4 c_3 = 0;
  float4 tmpvar_4 = 0;
  tmpvar_4 = tex2D(_MainTex, i.xlv_TEXCOORD0.xy);
  c_3.w = tmpvar_4.w;
  float4 tmpvar_5 = 0;
  tmpvar_5 = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.xlv_TEXCOORD0.zw);
  lightmap_2.w = tmpvar_5.w;
  lightmap_2.xyz = (tmpvar_4.xyz * (2.0 * tmpvar_5.xyz));
  float3 tmpvar_6 = 0;
  tmpvar_6 = _LightColor.xyz;
  light_1 = tmpvar_6;
  float3 tmpvar_7 = 0;
  tmpvar_7 = (light_1 * tex2D(_Brightmap, i.xlv_TEXCOORD1).xyz);
  light_1 = tmpvar_7;
  c_3.xyz = (tmpvar_4.xyz * (tmpvar_7 * (0.8 + tmpvar_4.w)));
  c_3.xyz = (c_3.xyz + lightmap_2.xyz);
  c_3.w = 1.0;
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
 Tags { "QUEUE"="Geometry" }
 Pass {
  Tags { "QUEUE"="Geometry" }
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
sampler2D _Brightmap;
float _InvLightRange;
float4 _LightColor;
float4 _LightPos;
sampler2D _MainTex;
struct appdata_t {
	float4 texcoord1 : TEXCOORD1;
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD1 : TEXCOORD0;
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
  tmpvar_1.xy = v.texcoord.xy;
  tmpvar_1.zw = v.texcoord1.xy;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_1;
  o.xlv_TEXCOORD1 = (((v.vertex.xz - _LightPos.xz) * (_InvLightRange * 0.5)) + 0.5);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float3 light_1 = 0;
  float4 lightmap_2 = 0;
  float4 c_3 = 0;
  float4 tmpvar_4 = 0;
  tmpvar_4 = tex2D(_MainTex, i.xlv_TEXCOORD0.xy);
  float4 tmpvar_5 = 0;
  tmpvar_5 = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.xlv_TEXCOORD0.zw);
  lightmap_2.w = tmpvar_5.w;
  lightmap_2.xyz = (tmpvar_4.xyz * (2.0 * tmpvar_5.xyz));
  float3 tmpvar_6 = 0;
  tmpvar_6 = _LightColor.xyz;
  light_1 = tmpvar_6;
  float3 tmpvar_7 = 0;
  tmpvar_7 = (light_1 * tex2D(_Brightmap, i.xlv_TEXCOORD1).xyz);
  light_1 = tmpvar_7;
  c_3.xyz = (tmpvar_4.xyz * tmpvar_7);
  c_3.w = 1.0;
  c_3.xyz = (c_3.xyz + lightmap_2.xyz);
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
 LOD 100
 Tags { "QUEUE"="Geometry" }
 Pass {
  Tags { "QUEUE"="Geometry" }
  SetTexture [_MainTex] { combine texture }
 }
}
Fallback "Mobile/Diffuse"
}