// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-23f4d47c__-1348142752, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_double_uv__cab-23f4d47c_-1348142752.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/double_uv" {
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
  float2 tmpvar_1 = 0;
  tmpvar_1 = v.texcoord.xy;
  float4 tmpvar_2 = 0;
  float4 tmpvar_3 = 0;
  tmpvar_2.xy = tmpvar_1;
  float4 tmpvar_4 = 0;
  tmpvar_4 = (_Color * v.color);
  tmpvar_3 = tmpvar_4;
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
  tmpvar_1.x = (i.xlv_TEXCOORD0.x + (_Time.x * _USpeed));
  tmpvar_1.y = (i.xlv_TEXCOORD0.y + (_Time.y * _VSpeed));
  tmpvar_2.x = (i.xlv_TEXCOORD1.x + (_Time.x * _AdditiveUSpeed));
  tmpvar_2.y = (i.xlv_TEXCOORD1.y + (_Time.y * _AdditiveVSpeed));
  _fragOut = ((tex2D(_MainTex, tmpvar_1.xy) * tex2D(_AdditiveTex, tmpvar_2)) * i.xlv_TEXCOORD3);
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