// UNITY_SHADER_NO_UPGRADE
// Rebuilt for Unity 6000.3.8f1 from the shipped Unity 4.2.1f4 shader (cab-5ba44afe__-774288830, rule: survey ug6_shader_inventory.tsv port_file (unique name + material count); dump ew2_shadow__cab-5ba44afe_-774288830.txt).
// ShaderLab state copied verbatim; compiled GLES programs translated 1:1 to Cg by gles2cg.py v1.5-ew2 (EW2 copy of KB v1.2).
// Fog: Unity 4 GLES fog patch per pass (gles2cg F9).
Shader "ew2/shadow" {
Properties {
 _ProjectMatrix_l0 ("Project Matrix(0)", Vector) = (1,0,0,0)
 _ProjectMatrix_l1 ("Project Matrix(1)", Vector) = (0,1,0,0)
 _ProjectMatrix_l2 ("Project Matrix(2)", Vector) = (0,0,1,0)
 _ProjectMatrix_l3 ("Project Matrix(3)", Vector) = (0,0,0,1)
 _ShadowColor ("Shadow Color", Color) = (0,0,0,1)
}
SubShader { 
 LOD 200
 Tags { "SHADOWCASTER"="Shadow" "QUEUE"="Geometry" }
 Pass {
  Tags { "SHADOWCASTER"="Shadow" "QUEUE"="Geometry" }
  Cull Off
  Fog { Mode Off }
  Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _ProjectMatrix_l0;
float4 _ProjectMatrix_l1;
float4 _ProjectMatrix_l2;
float4 _ProjectMatrix_l3;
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
	float ew2_ScaleInv = length(float3(unity_ObjectToWorld[0][0], unity_ObjectToWorld[1][0], unity_ObjectToWorld[2][0]));
	float4x4 ew2_World2Object = float4x4(unity_WorldToObject[0] * ew2_ScaleInv, unity_WorldToObject[1] * ew2_ScaleInv, unity_WorldToObject[2] * ew2_ScaleInv, unity_WorldToObject[3]); // gles2cg E1: Unity 4 _World2Object (inverse of the unscaled transform)
  float4x4 tmpvar_1 = 0;
  tmpvar_1[0][0] = _ProjectMatrix_l0.x;
  tmpvar_1[1][0] = _ProjectMatrix_l1.x;
  tmpvar_1[2][0] = _ProjectMatrix_l2.x;
  tmpvar_1[3][0] = _ProjectMatrix_l3.x;
  tmpvar_1[0][1] = _ProjectMatrix_l0.y;
  tmpvar_1[1][1] = _ProjectMatrix_l1.y;
  tmpvar_1[2][1] = _ProjectMatrix_l2.y;
  tmpvar_1[3][1] = _ProjectMatrix_l3.y;
  tmpvar_1[0][2] = _ProjectMatrix_l0.z;
  tmpvar_1[1][2] = _ProjectMatrix_l1.z;
  tmpvar_1[2][2] = _ProjectMatrix_l2.z;
  tmpvar_1[3][2] = _ProjectMatrix_l3.z;
  tmpvar_1[0][3] = _ProjectMatrix_l0.w;
  tmpvar_1[1][3] = _ProjectMatrix_l1.w;
  tmpvar_1[2][3] = _ProjectMatrix_l2.w;
  tmpvar_1[3][3] = _ProjectMatrix_l3.w;
  o.pos = (mul(UNITY_MATRIX_MVP, (mul(ew2_World2Object, (mul(tmpvar_1, (mul(unity_ObjectToWorld, v.vertex))))))));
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
Fallback "Mobile/Diffuse"
}