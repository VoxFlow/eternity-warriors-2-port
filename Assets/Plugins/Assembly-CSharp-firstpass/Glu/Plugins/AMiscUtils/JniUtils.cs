using System;
using UnityEngine;

namespace Glu.Plugins.AMiscUtils
{
	public static class JniUtils
	{
		public static AndroidJavaClass FindClass(string name)
		{
			PushFrame();
			try
			{
				return new AndroidJavaClass(name);
			}
			finally
			{
				PopFrame();
			}
		}

		public static AndroidJavaObject Instantiate(string name, params object[] args)
		{
			PushFrame();
			try
			{
				return new AndroidJavaObject(name, args);
			}
			finally
			{
				PopFrame();
			}
		}

		public static void CallStaticSafe(this AndroidJavaClass cls, string methodName, params object[] args)
		{
			PushFrame();
			try
			{
				cls.CallStatic(methodName, args);
			}
			finally
			{
				PopFrame();
			}
		}

		public static T CallStaticSafe<T>(this AndroidJavaClass cls, string methodName, params object[] args)
		{
			PushFrame();
			try
			{
				return cls.CallStatic<T>(methodName, args);
			}
			finally
			{
				PopFrame();
			}
		}

		public static void CallSafe(this AndroidJavaObject obj, string methodName, params object[] args)
		{
			PushFrame();
			try
			{
				obj.Call(methodName, args);
			}
			finally
			{
				PopFrame();
			}
		}

		public static T CallSafe<T>(this AndroidJavaObject obj, string methodName, params object[] args)
		{
			PushFrame();
			try
			{
				return obj.Call<T>(methodName, args);
			}
			finally
			{
				PopFrame();
			}
		}

		private static void PushFrame()
		{
			AndroidJNI.PushLocalFrame(0);
		}

		private static void PopFrame()
		{
			AndroidJNI.PopLocalFrame(IntPtr.Zero);
		}
	}
}
