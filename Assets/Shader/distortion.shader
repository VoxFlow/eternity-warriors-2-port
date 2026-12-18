// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (0e13022774b15f0469309519b2ba52ac__1, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_Distortion_Base__74b15f0469309519b2ba52ac_1.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/Distortion/Base" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _EffectTex ("Addition (RGB)", 2D) = "white" {}
 _Amplitude ("Amplitude", Range(3,200)) = 10
 _Intensity ("Intensity", Range(0,10)) = 4
}
SubShader { 
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Amplitude;
sampler2D _EffectTex;
float _Intensity;
sampler2D _MainTex;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD0 : TEXCOORD0;
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
  o.xlv_TEXCOORD0 = v.texcoord.xy;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  float4 bump_2 = 0;
  float4 tmpvar_3 = 0;
  float2 P_4 = 0;
  P_4 = (i.xlv_TEXCOORD0 - _Time.x);
  tmpvar_3 = tex2D(_EffectTex, P_4);
  bump_2 = tmpvar_3;
  float2 tmpvar_5 = 0;
  tmpvar_5 = (i.xlv_TEXCOORD0 + (bump_2 / _Amplitude).xy);
  float4 tmpvar_6 = 0;
  tmpvar_6 = tex2D(_MainTex, tmpvar_5);
  float4 tmpvar_7 = 0;
  tmpvar_7 = (tmpvar_6 * _Intensity);
  tmpvar_1 = tmpvar_7;
  _fragOut = tmpvar_1;
	return _fragOut;
}
ENDCG

 }
 Pass {
  Tags { "QUEUE"="Transparent" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Amplitude;
sampler2D _EffectTex;
float _Intensity;
sampler2D _MainTex;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD0 : TEXCOORD0;
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
  o.xlv_TEXCOORD0 = v.texcoord.xy;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  float4 bump_2 = 0;
  float4 tmpvar_3 = 0;
  float2 P_4 = 0;
  P_4 = (i.xlv_TEXCOORD0 - _Time.x);
  tmpvar_3 = tex2D(_EffectTex, P_4);
  bump_2 = tmpvar_3;
  float2 tmpvar_5 = 0;
  tmpvar_5 = (i.xlv_TEXCOORD0 + (bump_2 / _Amplitude).xy);
  float4 tmpvar_6 = 0;
  tmpvar_6 = tex2D(_MainTex, tmpvar_5);
  float4 tmpvar_7 = 0;
  tmpvar_7 = (tmpvar_6 * _Intensity);
  tmpvar_1 = tmpvar_7;
  _fragOut = tmpvar_1;
	return _fragOut;
}
ENDCG

 }
}
Fallback "Mobile/Diffuse"
}