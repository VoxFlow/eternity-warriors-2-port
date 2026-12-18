// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-89ea12df__353990768, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_unlit static_solid___cab-89ea12df_353990768.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/unlit static(solid)" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _ProjectOffset ("Project Offset", Vector) = (1,1,0,0)
 _ProjectTexMask ("Project Mask (RGB)", 2D) = "white" {}
}
SubShader { 
 LOD 400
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
sampler2D _MainTex;
sampler2D _ProjectTexMask;
sampler2D _ShadowMap;
float4x4 _ShadowMapMatrix;
struct appdata_t {
	float4 texcoord1 : TEXCOORD1;
	float4 texcoord : TEXCOORD0;
	float4 color : COLOR;
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
	float4 xlv_TEXCOORD2 : TEXCOORD0;
	float4 xlv_TEXCOORD1 : TEXCOORD1;
	float4 xlv_TEXCOORD0 : TEXCOORD2;
#if defined(EW2_FOG)
	float ew2_fogVar : TEXCOORD3;
#endif
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  float4 tmpvar_1 = 0;
  float4 tmpvar_2 = 0;
  tmpvar_1.xy = v.texcoord.xy;
  tmpvar_1.zw = v.texcoord1.xy;
  tmpvar_2.xy = (mul((mul(_ShadowMapMatrix, unity_ObjectToWorld)), v.vertex)).xy;
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
#if defined(EW2_FOG)
	o.ew2_fogVar = ew2_FogVar(o.pos);
#endif
  o.xlv_TEXCOORD0 = tmpvar_1;
  o.xlv_TEXCOORD1 = v.color;
  o.xlv_TEXCOORD2 = tmpvar_2;
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 project_1 = 0;
  float4 c_2 = 0;
  float4 tmpvar_3 = 0;
  tmpvar_3 = tex2D(_MainTex, i.xlv_TEXCOORD0.xy);
  c_2.w = tmpvar_3.w;
  c_2.xyz = (tmpvar_3.xyz * (2.0 * UNITY_SAMPLE_TEX2D(unity_Lightmap, i.xlv_TEXCOORD0.zw).xyz));
  float4 tmpvar_4 = 0;
  tmpvar_4 = tex2D(_ShadowMap, i.xlv_TEXCOORD2.xy);
  project_1.xyz = tmpvar_4.xyz;
  project_1.w = (tmpvar_4.w * tex2D(_ProjectTexMask, i.xlv_TEXCOORD2.xy).x);
  c_2.xyz = ((tmpvar_4.xyz * project_1.w) + (c_2.xyz * (1.0 - project_1.w)));
  _fragOut = c_2;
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
  Tags { "LIGHTMODE"="Vertex" "QUEUE"="Geometry" }
  SetTexture [_MainTex] { combine texture }
 }
 Pass {
  Tags { "LIGHTMODE"="VertexLM" "QUEUE"="Geometry" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "texcoord1", TexCoord0
   Bind "texcoord", TexCoord1
  }
  SetTexture [unity_Lightmap] { combine texture }
  SetTexture [_MainTex] { combine texture * previous double, texture alpha * primary alpha }
 }
 Pass {
  Tags { "LIGHTMODE"="VertexLMRGBM" "QUEUE"="Geometry" }
  BindChannels {
   Bind "vertex", Vertex
   Bind "texcoord1", TexCoord0
   Bind "texcoord", TexCoord1
  }
  SetTexture [unity_Lightmap] { combine texture * texture alpha double }
  SetTexture [_MainTex] { combine texture * previous quad, texture alpha * primary alpha }
 }
}
Fallback "Mobile/Diffuse"
}