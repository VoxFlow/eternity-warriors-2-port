using System;
using UnityEngine;

namespace Glu.Plugins.AInAppPurchase.Utils
{
	public class SingletonHelper2<T> where T : IDisposable
	{
		private T _instance;

		private Action<T> _onInitializing;

		public bool Initialized { get; private set; }

		public event Action<T> Initializing
		{
			add
			{
				AddInitializingWorkaround(value);
			}
			remove
			{
				_onInitializing = (Action<T>)Delegate.Remove(_onInitializing, value);
			}
		}

		public event Action<T> Destroying;

		private static void Destroy(T instance, Action<T> onDisposing)
		{
			if (onDisposing != null)
			{
				onDisposing(instance);
			}
			if (instance != null)
			{
				instance.Dispose();
			}
		}

		public void Init(T instance, Action initializer = null)
		{
			try
			{
				AssertNotInitialized();
				Action<T> onInitializing = _onInitializing;
				if (onInitializing != null)
				{
					onInitializing(instance);
				}
				if (initializer != null)
				{
					initializer();
				}
			}
			catch
			{
				Destroy(instance, this.Destroying);
				throw;
			}
			_onInitializing = null;
			_instance = instance;
			Initialized = true;
		}

		public void Destroy()
		{
			if (Initialized)
			{
				T instance = _instance;
				Action<T> destroying = this.Destroying;
				_onInitializing = null;
				this.Destroying = null;
				_instance = default(T);
				Initialized = false;
				Destroy(instance, destroying);
			}
		}

		public void Call(Action<T> action)
		{
			action(GetInstance());
		}

		public V Call<V>(Func<T, V> func)
		{
			return func(GetInstance());
		}

		public void CallIfInitialized(Action<T> action)
		{
			T instance = _instance;
			if (Initialized)
			{
				action(instance);
			}
		}

		public V CallIfInitialized<V>(V def, Func<T, V> func)
		{
			T instance = _instance;
			if (Initialized)
			{
				return func(instance);
			}
			return def;
		}

		public T GetInstance()
		{
			if (Initialized)
			{
				return _instance;
			}
			throw new InvalidOperationException("Not initialized");
		}

		public void AssertNotInitialized()
		{
			if (Initialized)
			{
				throw new InvalidOperationException("Already initialized");
			}
		}

		public void AutoDestroy(GameObject gameObject)
		{
			DynamicMonoBehaviour dmb = DynamicMonoBehaviour.Create(gameObject, typeof(T).Name);
			dmb.Destroyed += delegate
			{
				Destroy();
			};
			this.Destroying = (Action<T>)Delegate.Combine(this.Destroying, (Action<T>)delegate
			{
				dmb.Dispose();
			});
		}

		private void AddInitializingWorkaround(Action<T> action)
		{
			if (Initialized)
			{
				action(_instance);
			}
			else
			{
				_onInitializing = (Action<T>)Delegate.Combine(_onInitializing, action);
			}
		}
	}
}
