// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-8d54c44f__308978509, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_rune__cab-8d54c44f_308978509.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/rune" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _EffectTex ("Addition (RGB)", 2D) = "white" {}
 _DistortionTex ("DistortionTex (RGB)", 2D) = "white" {}
 _Amplitude ("Amplitude", Range(3,200)) = 10
 _Intensity ("Intensity", Range(1,10)) = 1
}
SubShader { 
 Pass {
  ZWrite Off
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float _Amplitude;
sampler2D _DistortionTex;
sampler2D _EffectTex;
float _Intensity;
sampler2D _MainTex;
struct appdata_t {
	float4 texcoord1 : TEXCOORD1;
	float4 texcoord : TEXCOORD0;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float2 xlv_TEXCOORD1 : TEXCOORD0;
	float2 xlv_TEXCOORD0 : TEXCOORD1;
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
  o.xlv_TEXCOORD0 = v.texcoord.xy;
  o.xlv_TEXCOORD1 = v.texcoord1.xy;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  float2 tmpvar_2 = 0;
  tmpvar_2.x = i.xlv_TEXCOORD1.x;
  float4 c_3 = 0;
  float4 mask_4 = 0;
  float4 bump_5 = 0;
  float4 tmpvar_6 = 0;
  float2 P_7 = 0;
  P_7 = (i.xlv_TEXCOORD0 - _Time.x);
  tmpvar_6 = tex2D(_DistortionTex, P_7);
  bump_5 = tmpvar_6;
  float2 tmpvar_8 = 0;
  tmpvar_8 = (i.xlv_TEXCOORD0 + (bump_5 / _Amplitude).xy);
  tmpvar_2.y = (i.xlv_TEXCOORD1.y - (_Time.x * 15.0));
  float4 tmpvar_9 = 0;
  float2 P_10 = 0;
  P_10 = (tmpvar_2 / 6.0);
  tmpvar_9 = tex2D(_EffectTex, P_10);
  mask_4 = tmpvar_9;
  float4 tmpvar_11 = 0;
  tmpvar_11 = tex2D(_MainTex, tmpvar_8);
  c_3 = tmpvar_11;
  float4 tmpvar_12 = 0;
  tmpvar_12 = (c_3 * _Intensity);
  c_3.xyz = tmpvar_12.xyz;
  c_3.w = (tmpvar_12.w * mask_4.x);
  tmpvar_1 = c_3;
  _fragOut = tmpvar_1;
	return _fragOut;
}
ENDCG

 }
}
Fallback "Mobile/Diffuse"
}