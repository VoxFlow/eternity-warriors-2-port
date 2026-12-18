// EW2 CD-036 (2026-11-10, camp10 / EW2MiscProbe v12): Unity 4.2.1's delegate to a non-virtual instance method of a NULL reference.
// `new D(x.M)` compiles to `<push x>; ldftn M; newobj D::.ctor`. Unity 4.2.1's Mono builds that delegate without a check: Target null,
// Delegate.Combine / Remove work on it (equal to another null-target delegate of the same method, so Remove takes it out of a list and
// finds nothing in a list of real handlers), the method that made it goes on, and INVOKING it throws InvalidProgramException whatever M
// does. Unity 6's Mono throws ArgumentException ("Value does not fall within the expected range") at the creation, so the rest of the
// method never runs (camp10: MessageController.OnDestroy 56x, CombatController.Instance gone: HandleShowMessage and _instance were left
// set). A virtual M (ldvirtftn) throws NullReferenceException on both engines: not covered.
// Sites: the IL census of the SHIPPED assemblies (Inventory/tools/nulldeleg, Reports/P27/nulldeleg/shipped.tsv) lists 547 instance-
// method delegate creations; 493 have a target that cannot be null (this, an iterator's captured this, a closure, a fresh object).
// Of the 54 others, 8 cannot be null either (a guarded `(bool)referenceMechanism`, 3 on a just-assigned statsLogging, 4 on just-created
// locals). The 46 left go through Of() (rewritten by Inventory/tools/p27_nulldeleg_rewrite.py, --check): CombatController.Instance (6),
// PluginManager.Instance (3), _dashBase (2), EZ GUI's parms.transition (33), Tapjoy's value.Invoke (2).
// Unity 6 equivalent: a non-null target builds the delegate exactly as before; a null one returns one cached delegate per (delegate
// type, declaring type, method) with a null Target whose body throws InvalidProgramException (probe v12 u6: same creation, Combine,
// Remove and invoke results as 4.2.1's). Not reproduced: the stub's Method is the stub, not M (the game never reads it).
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace Glu.EngineCompat
{
	public static class EW2U4Delegate
	{
		static readonly Dictionary<string, Delegate> s_Stubs = new Dictionary<string, Delegate>();

		// `new TDel(target.M)` with 4.2.1's result when target is null; make is `t => new TDel(t.M)`, method is M's name
		public static TDel Of<TTarget, TDel>(TTarget target, Func<TTarget, TDel> make, string method) where TTarget : class where TDel : class
		{
			if ((object)target != null) return make(target);   // reference test, as the IL's: a destroyed UnityEngine.Object is not null here
			return NullTarget<TDel>(typeof(TTarget), method);
		}

		static TDel NullTarget<TDel>(Type declaring, string method) where TDel : class
		{
			string key = typeof(TDel).AssemblyQualifiedName + "|" + declaring.AssemblyQualifiedName + "|" + method;
			Delegate d;
			if (!s_Stubs.TryGetValue(key, out d))
			{
				MethodInfo inv = typeof(TDel).GetMethod("Invoke");
				ParameterInfo[] pi = inv.GetParameters();
				Type[] ps = new Type[pi.Length];
				for (int i = 0; i < pi.Length; i++) ps[i] = pi[i].ParameterType;
#if ENABLE_IL2CPP
				// v2 (milestone review 2026-12-02): IL2CPP has no Reflection.Emit (the RC1 phone A soak: PlatformNotSupportedException at
				// DynamicMethod..ctor in MessageController.OnDestroy, so Android ran Unity 6's abort, not 4.2.1's result). Here the stub
				// is a static generic thrower of the same signature bound with Delegate.CreateDelegate: Target null, invoking throws
				// InvalidProgramException, Combine / Remove as before. Residual: two null-target stubs of the SAME signature for
				// different methods compare equal (on 4.2.1 they differ by method); Remove of one from a list holding only the other
				// is the only place that could show it.
				d = Delegate.CreateDelegate(typeof(TDel), Thrower(inv.ReturnType, ps));
#else
				DynamicMethod dm = new DynamicMethod("EW2U4NullTarget_" + declaring.Name + "_" + method, inv.ReturnType, ps, typeof(EW2U4Delegate).Module, true);
				ILGenerator il = dm.GetILGenerator();
				il.Emit(OpCodes.Newobj, typeof(InvalidProgramException).GetConstructor(Type.EmptyTypes));
				il.Emit(OpCodes.Throw);
				d = dm.CreateDelegate(typeof(TDel));
#endif
				s_Stubs[key] = d;
			}
			return d as TDel;
		}

#if ENABLE_IL2CPP
		static MethodInfo Thrower(Type ret, Type[] ps)
		{
			bool v = ret == typeof(void);
			string name = (v ? "V" : "R") + ps.Length;
			MethodInfo m = typeof(EW2U4Delegate).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static);
			if (m == null) throw new NotSupportedException("EW2U4Delegate: no thrower for " + ps.Length + " parameters");
			if (!m.IsGenericMethodDefinition) return m;
			Type[] ga = v ? ps : Append(ps, ret);
			return m.MakeGenericMethod(ga);
		}

		static Type[] Append(Type[] a, Type t)
		{
			Type[] r = new Type[a.Length + 1];
			Array.Copy(a, r, a.Length);
			r[a.Length] = t;
			return r;
		}

		[UnityEngine.Scripting.Preserve] static void V0() { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V1<A>(A a) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V2<A, B>(A a, B b) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V3<A, B, C>(A a, B b, C c) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V4<A, B, C, D>(A a, B b, C c, D e) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R0<R>() { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R1<A, R>(A a) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R2<A, B, R>(A a, B b) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R3<A, B, C, R>(A a, B b, C c) { throw new InvalidProgramException(); }
		// v2.1 (2026-12-02, RC3 on phone A: "no thrower for 5 parameters" at MessageController.OnDestroy, whose EventHandle is
		// (bool, float, bool, string, object[])): the 46 sites' delegates take 0, 1, 2, 3 or 5 parameters (Action, Action<GameObject>,
		// Action<int, float>, Action<int, float, float>, MessageController.EventHandle, EZAnimation.CompletionDelegate,
		// AnimationViewer(Simple).EventHandle, Tapjoy's two handlers); throwers now go to 8 for both void and returning delegates.
		[UnityEngine.Scripting.Preserve] static void V5<A, B, C, D, E>(A a, B b, C c, D d, E e) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V6<A, B, C, D, E, F>(A a, B b, C c, D d, E e, F f) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V7<A, B, C, D, E, F, G>(A a, B b, C c, D d, E e, F f, G g) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static void V8<A, B, C, D, E, F, G, H>(A a, B b, C c, D d, E e, F f, G g, H h) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R4<A, B, C, D, R>(A a, B b, C c, D d) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R5<A, B, C, D, E, R>(A a, B b, C c, D d, E e) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R6<A, B, C, D, E, F, R>(A a, B b, C c, D d, E e, F f) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R7<A, B, C, D, E, F, G, R>(A a, B b, C c, D d, E e, F f, G g) { throw new InvalidProgramException(); }
		[UnityEngine.Scripting.Preserve] static R R8<A, B, C, D, E, F, G, H, R>(A a, B b, C c, D d, E e, F f, G g, H h) { throw new InvalidProgramException(); }
#endif
	}
}
