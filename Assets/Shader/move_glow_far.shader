// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-8d54c44f__-1516401258, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_menu_moving glow far_transparent___cab-8d54c44f_-1516401258.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/menu/moving glow far(transparent)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _BrightFloor ("Brightness Low", Float) = 0
 _BrightCeil ("Brightness High", Float) = 1
}
SubShader { 
 LOD 200
 Tags { "QUEUE"="Transparent-1" }
 Pass {
  Tags { "QUEUE"="Transparent-1" }
  ZWrite Off
  Cull Off
  Blend SrcAlpha One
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
float _BrightCeil;
float _BrightFloor;
sampler2D _MainTex;
struct appdata_t {
	float4 texcoord : TEXCOORD0;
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
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = v.texcoord.xy;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 c_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_2 = tex2D(_MainTex, i.xlv_TEXCOORD0);
  c_1.xyz = tmpvar_2.xyz;
  float tmpvar_3 = 0;
  tmpvar_3 = (_SinTime.w * _SinTime.w);
  float tmpvar_4 = 0;
  tmpvar_4 = (tmpvar_2.w * ((tmpvar_3 * _BrightCeil) + ((1.0 - tmpvar_3) * _BrightFloor)));
  c_1.w = tmpvar_4;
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
 Tags { "QUEUE"="Transparent-1" }
 Pass {
  Tags { "QUEUE"="Transparent-1" }
  ZWrite Off
  Cull Off
  Blend SrcAlpha One
  SetTexture [_MainTex] { combine texture }
 }
}
Fallback "Mobile/Diffuse"
}