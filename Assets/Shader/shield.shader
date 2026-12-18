// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-23f4d47c__-1702826415, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_dragon_shield__cab-23f4d47c_-1702826415.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/dragon/shield" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,0)
 _MainTex ("Main Tex (RGB)", 2D) = "white" {}
 _USpeed ("U Speed", Float) = 0
 _VSpeed ("V Speed", Float) = 0
 _AdditiveTex ("Additive Tex (RGB)", 2D) = "white" {}
 _AdditiveUSpeed ("Additive U Speed", Float) = 0
 _AdditiveVSpeed ("Additive V Speed", Float) = 0
}
SubShader { 
 LOD 200
 Tags { "QUEUE"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" }
  ZWrite Off
  Fog { Mode Off }
  Blend SrcAlpha One
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
sampler2D _AdditiveTex;
float _AdditiveUSpeed;
float _AdditiveVSpeed;
float4 _Color;
sampler2D _MainTex;
float _USpeed;
float _VSpeed;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
	float3 normal : NORMAL;
	float4 color : COLOR;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD3 : TEXCOORD0;
	float2 xlv_TEXCOORD1 : TEXCOORD1;
	float4 xlv_TEXCOORD0 : TEXCOORD2;
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
	float ew2_ScaleInv = length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0]));
	float4x4 ew2_World2Object = float4x4(unity_WorldToObject[0] * ew2_ScaleInv, unity_WorldToObject[1] * ew2_ScaleInv, unity_WorldToObject[2] * ew2_ScaleInv, unity_WorldToObject[3]); // gles2cg E1: Unity 4 _World2Object (inverse of the unscaled transform)
  float2 tmpvar_1 = 0;
  tmpvar_1 = v.texcoord.xy;
  float4 tmpvar_2 = 0;
  float4 tmpvar_3 = 0;
  tmpvar_2.xy = tmpvar_1;
  float4 tmpvar_4 = 0;
  tmpvar_4.w = 1.0;
  tmpvar_4.xyz = _WorldSpaceCameraPos;
  float4 tmpvar_5 = 0;
  tmpvar_5 = (mul(ew2_World2Object, tmpvar_4));
  tmpvar_2.z = dot (normalize(((tmpvar_5.xyz / tmpvar_5.w) - v.vertex.xyz)), normalize(v.normal));
  float4 tmpvar_6 = 0;
  tmpvar_6 = (_Color * v.color);
  tmpvar_3 = tmpvar_6;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
  o.xlv_TEXCOORD0 = tmpvar_2;
  o.xlv_TEXCOORD1 = tmpvar_1;
  o.xlv_TEXCOORD3 = tmpvar_3;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  float2 tmpvar_2 = 0;
  tmpvar_1.zw = i.xlv_TEXCOORD0.zw;
  float4 addTex_3 = 0;
  float4 l_4 = 0;
  tmpvar_1.x = (i.xlv_TEXCOORD0.x + (_Time.x * _USpeed));
  tmpvar_1.y = (i.xlv_TEXCOORD0.y + (_Time.y * _VSpeed));
  float4 tmpvar_5 = 0;
  tmpvar_5 = tex2D(_MainTex, tmpvar_1.xy);
  l_4.xyz = tmpvar_5.xyz;
  tmpvar_2.x = (i.xlv_TEXCOORD1.x + (_Time.x * _AdditiveUSpeed));
  tmpvar_2.y = (i.xlv_TEXCOORD1.y + (_Time.y * _AdditiveVSpeed));
  float4 tmpvar_6 = 0;
  tmpvar_6 = tex2D(_AdditiveTex, tmpvar_2);
  addTex_3.xyz = tmpvar_6.xyz;
  float tmpvar_7 = 0;
  tmpvar_7 = (tmpvar_5.w * i.xlv_TEXCOORD0.z);
  l_4.w = tmpvar_7;
  float tmpvar_8 = 0;
  tmpvar_8 = (tmpvar_6.w * i.xlv_TEXCOORD0.z);
  addTex_3.w = tmpvar_8;
  _fragOut = ((l_4 * addTex_3) * i.xlv_TEXCOORD3);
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
  ZWrite Off
  Fog { Mode Off }
  Blend SrcAlpha One
  SetTexture [_MainTex] { ConstantColor [_Color] combine texture, texture alpha * constant alpha }
 }
}
}