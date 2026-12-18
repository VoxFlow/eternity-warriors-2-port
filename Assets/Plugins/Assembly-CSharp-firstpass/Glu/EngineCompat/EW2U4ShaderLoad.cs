// CD-060 v2 (2026-11-30, KB learn pass 12 item 2, topic 27 L-SYS-74; the user: "I want the exact 4.2.1 mechanism built"), SOURCE_FAITHFUL:
// Unity 4.2.1 creates every GPU program of a shader WHEN THAT SHADER LOADS (IDA with symbols, Reports/LP12/README.md item 2:
// Shader::AwakeFromLoad -> Shader::Parse -> ... -> Program::CreateFromParsedProgram, every keyword variant the device supports ->
// D3D9VertexShader::Create -> CreateVertexShader; the shipped GLES2 library compiles and links at the same point), whatever load brought
// the shader in (a scene, a bundle LoadAsset, Resources.Load). Unity 6 creates each variant at its first draw (SubProgram::Compile from
// ShaderState::FindSubProgramsToUse).
// v1 warmed every loaded shader at each sceneLoaded. On the phone (call-stack samples) the level's first frames still built programs:
// Unity goes on loading assets in those frames (LZ4, AwakeFromLoadQueue), and the shaders they bring were not loaded at sceneLoaded.
// v2: before the first camera renders in a frame (Camera.onPreCull, once per frame), every shader that has arrived since the last check -
// from any load - has all its variants created (ShaderWarmup.WarmupShader), so no shader is ever drawn before its programs exist, as in
// 4.2.1. The check lists the loaded Shader objects (Resources.FindObjectsOfTypeAll) and compares their instance ids with the shaders
// already done.
// Residual: the moment is "before the first draw of the frame in which the shader arrived", not inside the load call itself; nothing
// can draw in between, so no draw sees a missing program. Fixed-function shaders (5 in EW2) are generated programs in Unity 6 and are
// created too (4.2.1 D3D9 drew them without a program).
// Toggle: EW2U4ShaderLoad.Enabled; harness builds: -ew2shaderLoad off. Cost: harness EW2Cost "cd060_scan" (the per-frame check) and
// "cd060_warm" (the creation); v2.1: a pilot event "cd060_warm" per frame that created programs, and an Android atrace section of the same name.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace Glu.EngineCompat
{
	public static class EW2U4ShaderLoad
	{
		static readonly HashSet<int> s_Done = new HashSet<int>();
		static int s_Frame = -1;
		static ShaderWarmupSetup s_Setup;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
		static void Boot()
		{
			// the vertex inputs a warm-up draw provides (needed by Vulkan / D3D12 pipelines; GLES and D3D11 programs do not depend on them)
			s_Setup = new ShaderWarmupSetup
			{
				vdecl = new[]
				{
					new VertexAttributeDescriptor(VertexAttribute.Position, VertexAttributeFormat.Float32, 3),
					new VertexAttributeDescriptor(VertexAttribute.Normal, VertexAttributeFormat.Float32, 3),
					new VertexAttributeDescriptor(VertexAttribute.Tangent, VertexAttributeFormat.Float32, 4),
					new VertexAttributeDescriptor(VertexAttribute.Color, VertexAttributeFormat.UNorm8, 4),
					new VertexAttributeDescriptor(VertexAttribute.TexCoord0, VertexAttributeFormat.Float32, 2),
					new VertexAttributeDescriptor(VertexAttribute.TexCoord1, VertexAttributeFormat.Float32, 2),
				}
			};
			Camera.onPreCull += OnPreCull;
		}

		static void OnPreCull(Camera cam)
		{
			if (Time.frameCount == s_Frame) return;
			s_Frame = Time.frameCount;
			Object[] all = Resources.FindObjectsOfTypeAll(typeof(Shader));
			for (int i = 0; i < all.Length; i++)
			{
				Shader s = (Shader)all[i];
				if (s == null || !s_Done.Add(s.GetInstanceID())) continue;
				ShaderWarmup.WarmupShader(s, s_Setup);
			}
		}

	}
}
