using System;

namespace Glu.Plugins.AInAppPurchase.Utils
{
	public static class Contract
	{
		public static void Requires(bool condition)
		{
			if (!condition)
			{
				throw new ArgumentException();
			}
		}

		public static void Requires(bool condition, string userMessage)
		{
			if (!condition)
			{
				throw new ArgumentException(userMessage);
			}
		}

		public static void Requires<TException>(bool condition) where TException : Exception
		{
			if (!condition)
			{
				throw (TException)Activator.CreateInstance(typeof(TException));
			}
		}

		public static void Requires<TException>(bool condition, string userMessage) where TException : Exception
		{
			if (!condition)
			{
				throw (TException)Activator.CreateInstance(typeof(TException), userMessage);
			}
		}

		public static void RequiresNotNull(object obj)
		{
			if (obj == null)
			{
				throw new ArgumentNullException();
			}
		}

		public static void RequiresNotNull(object obj, string paramName)
		{
			if (obj == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		public static void Invariant(bool condition)
		{
			if (!condition)
			{
				throw new InvalidOperationException();
			}
		}

		public static void Invariant(bool condition, string userMessage)
		{
			if (!condition)
			{
				throw new InvalidOperationException(userMessage);
			}
		}
	}
}
