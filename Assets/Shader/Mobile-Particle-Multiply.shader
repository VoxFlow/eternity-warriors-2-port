// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-65bdc1e8__1815616542, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump Mobile_Particles_Multiply__cab-65bdc1e8_1815616542.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// 2 fixed-function pass(es) rebuilt as the program Unity 4 GLES generated (gles2cg F10).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "Mobile/Particles/Multiply" {
Properties {
 _MainTex ("Particle Texture", 2D) = "white" {}
}
SubShader { 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog {
   Color (1,1,1,1)
  }
  Blend Zero SrcColor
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
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 vertex : POSITION;
	float4 color : COLOR;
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
  float4 vertexColor = v.color;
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
  color = (ew2_texel0).rgba * (i.v_color).rgba;
  float4 ew2_prev1 = color;
  color = lerp((float4(1.0, 1.0, 1.0, 1.0)).rgba, (ew2_prev1).rgba, (ew2_prev1).a);
  _fragOut = color;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(float4(1, 1, 1, 1).rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: white)
#endif
	return _fragOut;
}
ENDCG
 }
}
SubShader { 
 Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
 Pass {
  Tags { "QUEUE"="Transparent" "IGNOREPROJECTOR"="True" "RenderType"="Transparent" }
  ZWrite Off
  Cull Off
  Fog {
   Color (1,1,1,1)
  }
  Blend Zero SrcColor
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
sampler2D _MainTex;
float4 _MainTex_ST;
struct appdata_t {
	float4 vertex : POSITION;
	float4 color : COLOR;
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
  float4 vertexColor = v.color;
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
  color = lerp((float4(1.0, 1.0, 1.0, 1.0)).rgba, (ew2_texel0).rgba, (ew2_texel0).a);
  _fragOut = color;
#if defined(EW2_FOG)
	_fragOut.rgb = lerp(float4(1, 1, 1, 1).rgb, _fragOut.rgb, i.ew2_fogVar); // gles2cg F9 (pass fog: white)
#endif
	return _fragOut;
}
ENDCG
 }
}
}