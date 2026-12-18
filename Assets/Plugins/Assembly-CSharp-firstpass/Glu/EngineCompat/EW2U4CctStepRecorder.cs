// EW2 L-SYS-31 push (2026-11-17, CD-032 v6, Reports/LSYS31/push/README.md): records the PhysX 2.8 scene of the last physics step for
// EW2U4CharacterMove: every controller's kinematic proxy position and the kinematic bodies' broad-phase bounds. Runs as the last
// FixedUpdate of each step, i.e. just before the simulation; created (hidden, DontDestroyOnLoad) by the first Register.
using UnityEngine;

namespace Glu.EngineCompat
{
	[DefaultExecutionOrder(32000)]
	public sealed class EW2U4CctStepRecorder : MonoBehaviour
	{
		void FixedUpdate() { EW2U4CharacterMove.OnPhysicsStep(); }
	}
}
