// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (buildplayer-battlefield_1st.sharedassets__4, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_ShadowMap__lefield_1st.sharedassets_4.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/ShadowMap" {
SubShader { 
 LOD 400
 Tags { "SHADOWCASTER"="Shadow" "QUEUE"="Geometry+100" }
 Pass {
  Tags { "SHADOWCASTER"="Shadow" "QUEUE"="Geometry+100" }
  ZTest Less
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _ShadowMapColor;
struct appdata_t {
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  float4 tmpvar_1 = 0;
  tmpvar_1 = _ShadowMapColor;
  _fragOut = tmpvar_1;
	return _fragOut;
}
ENDCG

 }
}
SubShader { 
 LOD 400
 Tags { "SHADOWCASTER"="Static" "QUEUE"="Geometry+100" }
 Pass {
  Tags { "SHADOWCASTER"="Static" "QUEUE"="Geometry+100" }
  Fog { Mode Off }
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct appdata_t {
	float4 vertex : POSITION;
};
struct v2f {
	float4 pos : SV_POSITION;
};
v2f vert(appdata_t v)
{
	v2f o;
	UNITY_INITIALIZE_OUTPUT(v2f, o);
  o.pos = (mul(UNITY_MATRIX_MVP, v.vertex));
	return o;
}
float4 frag(v2f i) : SV_Target
{
	float4 _fragOut = 0;
  _fragOut = float4(0.0, 0.0, 0.0, 0.0);
	return _fragOut;
}
ENDCG

 }
}
}