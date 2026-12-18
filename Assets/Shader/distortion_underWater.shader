// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-5ba44afe__-934315710, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_FullScreen_distortion_underWater__cab-5ba44afe_-934315710.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// raw GL clip-space position converted to the target API (gles2cg E5, L-SYS-07/08).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/FullScreen/distortion_underWater" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _EffectTex ("Addition (RGB)", 2D) = "white" {}
 _Color ("Color", Color) = (0,0,0,1)
}
SubShader { 
 Tags { "QUEUE"="Geometry" }
 Pass {
  Tags { "QUEUE"="Geometry" }
  ZWrite Off
  Cull Off
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Color;
sampler2D _EffectTex;
sampler2D _MainTex;
struct appdata_t {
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
  float4 tmpvar_1 = 0;
  tmpvar_1.zw = v.vertex.zw;
  tmpvar_1.xy = sign(v.vertex.xy);
  float4 tmpvar_2 = 0;
  tmpvar_2.zw = float2(0.0, 1.0);
  tmpvar_2.xy = tmpvar_1.xy;
  o.pos = tmpvar_2;
	// gles2cg E5: raw GL clip-space position (no projection matrix in it); Unity applies the target API's clip conventions
	// only through its projection matrices (flipped render-texture projection, reversed Z), so they are applied here
	o.pos.y *= _ProjectionParams.x;
#if defined(UNITY_REVERSED_Z)
	o.pos.z = 0.5 * (o.pos.w - o.pos.z);
#endif
  o.xlv_TEXCOORD0 = ((tmpvar_1.xy + 1.0) * 0.5);
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  float4 c_2 = 0;
  float4 bump_3 = 0;
  float4 tmpvar_4 = 0;
  float2 P_5 = 0;
  P_5 = (i.xlv_TEXCOORD0 + _Time.x);
  tmpvar_4 = tex2D(_EffectTex, P_5);
  bump_3 = tmpvar_4;
  float2 tmpvar_6 = 0;
  tmpvar_6 = (i.xlv_TEXCOORD0 + (bump_3 / 80.0).xy);
  float4 tmpvar_7 = 0;
  tmpvar_7 = tex2D(_MainTex, tmpvar_6);
  c_2 = tmpvar_7;
  float4 tmpvar_8 = 0;
  tmpvar_8 = (c_2 + _Color);
  c_2 = tmpvar_8;
  tmpvar_1 = tmpvar_8;
  _fragOut = tmpvar_1;
	return _fragOut;
}
ENDCG

 }
}
Fallback "Mobile/Diffuse"
}