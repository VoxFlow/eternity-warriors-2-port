// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-0167bbf5__680847437, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_test_fadeout__cab-0167bbf5_680847437.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/test/fadeout" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _SpecuTex ("Specular (RGB)", 2D) = "white" {}
 _FadeoutTex ("Fade Out (RGB)", 2D) = "black" {}
 _FadeoutStep ("Fade Step (RGB)", 2D) = "gray" {}
 _Timeline ("Weight", Float) = 1
}
SubShader { 
 LOD 400
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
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
sampler2D _FadeoutStep;
sampler2D _FadeoutTex;
float4 _FadeoutTex_ST;
sampler2D _MainTex;
float _Timeline;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD : TEXCOORD0;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD1;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float4 tmpvar_1 = 0;
  tmpvar_1.xy = v.texcoord.xy;
  tmpvar_1.zw = ((v.texcoord.xy * _FadeoutTex_ST.xy) + _FadeoutTex_ST.zw);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD = tmpvar_1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 final_1 = 0;
  float4 f_2 = 0;
  float4 c_3 = 0;
  float4 tmpvar_4 = 0;
  tmpvar_4 = tex2D(_MainTex, i.xlv_TEXCOORD.xy);
  c_3.xyz = tmpvar_4.xyz;
  float4 tmpvar_5 = 0;
  tmpvar_5 = tex2D(_FadeoutTex, i.xlv_TEXCOORD.zw);
  f_2 = tmpvar_5;
  float2 tmpvar_6 = 0;
  tmpvar_6.y = 0.0;
  tmpvar_6.x = (f_2.x + _Timeline);
  float4 tmpvar_7 = 0;
  tmpvar_7 = tex2D(_FadeoutStep, tmpvar_6);
  final_1 = tmpvar_7;
  c_3.w = 1.0;
  float4 tmpvar_8 = 0;
  tmpvar_8 = (c_3 * (final_1 * 2.0));
  c_3 = tmpvar_8;
  _fragOut = tmpvar_8;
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
 Pass {
  Tags { "QUEUE"="Transparent" }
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
sampler2D _FadeoutStep;
sampler2D _FadeoutTex;
float4 _FadeoutTex_ST;
sampler2D _MainTex;
float _Timeline;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD : TEXCOORD0;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD1;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float4 tmpvar_1 = 0;
  tmpvar_1.xy = v.texcoord.xy;
  tmpvar_1.zw = ((v.texcoord.xy * _FadeoutTex_ST.xy) + _FadeoutTex_ST.zw);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD = tmpvar_1;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  float s_2 = 0;
  float4 f_3 = 0;
  float4 c_4 = 0;
  float4 tmpvar_5 = 0;
  tmpvar_5 = tex2D(_MainTex, i.xlv_TEXCOORD.xy);
  c_4 = tmpvar_5;
  float4 tmpvar_6 = 0;
  tmpvar_6 = tex2D(_FadeoutTex, i.xlv_TEXCOORD.zw);
  f_3 = tmpvar_6;
  float tmpvar_7 = 0;
  tmpvar_7 = (f_3.x + _Timeline);
  s_2 = tmpvar_7;
  float2 tmpvar_8 = 0;
  tmpvar_8.y = 0.0;
  tmpvar_8.x = s_2;
  float4 tmpvar_9 = 0;
  tmpvar_9 = tex2D(_FadeoutStep, tmpvar_8);
  float4 tmpvar_10 = 0;
  tmpvar_10 = (c_4 * (tmpvar_9 * 2.0));
  c_4 = tmpvar_10;
  tmpvar_1 = tmpvar_10;
  _fragOut = tmpvar_1;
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
  SetTexture [_MainTex] { combine texture }
 }
}
Fallback "Mobile/Diffuse"
}