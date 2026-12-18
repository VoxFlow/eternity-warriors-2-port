// CD-052 (COMPAT_DEBT.md, 2026-11-18, user decision "Migrate the APIs"), SOURCE_FAITHFUL: two Unity 6000.3.8f1 obsolete members whose
// replacement is not one public call, written out as the engine's own managed body does them (IL read from UnityEngine.CoreModule
// 6000.3.8f1 by Inventory/tools/release_verify/EW2IlDump.cs, Reports/Release/ildump/il_6000.3.8f1.txt):
//   Application.RegisterLogCallback(cb) = RegisterLogCallback(cb, false): remove the callback registered by the previous call from
//     logMessageReceived and logMessageReceivedThreaded, remember cb, and add it to logMessageReceived when not null (a REPLACE:
//     logMessageReceived += alone would stack callbacks);
//   SystemInfo.supportsRenderTextures = the constant true (a property, so the shipped `if` keeps its shape and the compiler does
//     not report the dead branch).
// Call sites rewritten by Inventory/tools/p6_api_migrate.py. Scope: PER_CALL.
using UnityEngine;

public static class EW2U4Api
{
	static Application.LogCallback s_Registered;

	public static void RegisterLogCallback(Application.LogCallback handler)
	{
		if (s_Registered != null)
		{
			Application.logMessageReceived -= s_Registered;
			Application.logMessageReceivedThreaded -= s_Registered;
		}
		s_Registered = handler;
		if (handler != null) Application.logMessageReceived += handler;
	}

	public static bool SupportsRenderTextures { get { return true; } }
}
