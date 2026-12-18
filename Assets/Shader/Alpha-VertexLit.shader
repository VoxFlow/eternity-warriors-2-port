// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-8d54c44f__-1548502211, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump Transparent_VertexLit__cab-8d54c44f_-1548502211.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// fixed-function pass with Lighting On kept as is (gles2cg F10 rebuilds unlit passes only).
// 2 fixed-function pass(es) rebuilt as the program Unity 4 GLES generated (gles2cg F10).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "Transparent/VertexLit" {
Properties {
 _Color ("Main Color", Color) = (1,1,1,1)
 _SpecColor ("Spec Color", Color) = (1,1,1,0)
 _Emission ("Emissive Color", Color) = (0,0,0,0)
 _Shininess ("Shininess", Range(0.1,1)) = 0.7
 _MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
 Pass {
  Tags { "LIGHTMODE"="Vertex" "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  Lighting On
  SeparateSpecular On
  Material {
   Ambient [_Color]
   Diffuse [_Color]
   Emission [_Emission]
   Specular [_SpecColor]
   Shininess [_Shininess]
  }
  ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
  AlphaTest Greater 0
  ColorMask RGB
  SetTexture [_MainTex] { combine texture * primary double, texture alpha * primary alpha }
 }
 Pass {
  Tags { "LIGHTMODE"="VertexLM" "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
  // AlphaTest Greater 0 -> applied in frag
  ColorMask RGB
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
float4 _Color;
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 vertex : POSITION;
	float4 texcoord : TEXCOORD0;
	float4 texcoord1 : TEXCOORD1;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 v_color : TEXCOORD0;
	float2 v_texCoord0 : TEXCOORD1;
	float2 v_texCoord1 : TEXCOORD2;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD3;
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
  o.v_texCoord0 = ((v.texcoord1.xy * unity_LightmapST.xy) + unity_LightmapST.zw);
  o.v_texCoord1 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.v_color = vertexColor;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 color = i.v_color;
  float4 ew2_texel0 = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.v_texCoord0);
  float4 ew2_prev0 = i.v_color;
  color = (ew2_texel0).rgba * (_Color).rgba;
  float4 ew2_texel1 = tex2D(_MainTex, i.v_texCoord1);
  float4 ew2_prev1 = color;
  color.rgb = (ew2_texel1).rgb * (ew2_prev1).rgb * float(2.0);
  color.a = (ew2_texel1).a * (i.v_color).a;
  _fragOut = color;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	// original pass state "AlphaTest Greater 0" (fixed-function alpha test, not available to programmable passes in Unity 5+)
	if (!(_fragOut.a > 0)) discard;
	return _fragOut;
}
ENDCG
 }
 Pass {
  Tags { "LIGHTMODE"="VertexLMRGBM" "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
  // AlphaTest Greater 0 -> applied in frag
  ColorMask RGB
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
float4 _Color;
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 vertex : POSITION;
	float4 texcoord : TEXCOORD0;
	float4 texcoord1 : TEXCOORD1;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 v_color : TEXCOORD0;
	float2 v_texCoord0 : TEXCOORD1;
	float2 v_texCoord2 : TEXCOORD2;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD3;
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
  o.v_texCoord0 = ((v.texcoord1.xy * unity_LightmapST.xy) + unity_LightmapST.zw);
  o.v_texCoord2 = ((v.texcoord.xy * _MainTex_ST.xy) + _MainTex_ST.zw);
  o.v_color = vertexColor;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 color = i.v_color;
  float4 ew2_texel0 = UNITY_SAMPLE_TEX2D(unity_Lightmap, i.v_texCoord0);
  float4 ew2_prev0 = i.v_color;
  color = (ew2_texel0).rgba * (ew2_texel0).aaaa * float(2.0);
  float4 ew2_prev1 = color;
  color = (ew2_prev1).rgba * (_Color).rgba;
  float4 ew2_texel2 = tex2D(_MainTex, i.v_texCoord2);
  float4 ew2_prev2 = color;
  color.rgb = (ew2_texel2).rgb * (ew2_prev2).rgb * float(4.0);
  color.a = (ew2_texel2).a * (i.v_color).a;
  _fragOut = color;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(unity_FogColor.rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: scene)
#endif
	// original pass state "AlphaTest Greater 0" (fixed-function alpha test, not available to programmable passes in Unity 5+)
	if (!(_fragOut.a > 0)) discard;
	return _fragOut;
}
ENDCG
 }
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
 Pass {
  Tags { "LIGHTMODE"="Always" "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  Lighting On
  SeparateSpecular On
  Material {
   Ambient [_Color]
   Diffuse [_Color]
   Emission [_Emission]
   Specular [_SpecColor]
   Shininess [_Shininess]
  }
  ZWrite Off
  Blend SrcAlpha OneMinusSrcAlpha
  AlphaTest Greater 0
  ColorMask RGB
  SetTexture [_MainTex] { combine texture * primary double, texture alpha * primary alpha }
 }
}
}