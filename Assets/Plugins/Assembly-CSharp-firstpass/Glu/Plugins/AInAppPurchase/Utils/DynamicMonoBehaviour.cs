using System;
using UnityEngine;

namespace Glu.Plugins.AInAppPurchase.Utils
{
	internal class DynamicMonoBehaviour : MonoBehaviour, IDisposable
	{
		[SerializeField]
		private string description;

		private bool destroyed;

		public string Description
		{
			get
			{
				return description;
			}
			set
			{
				description = value;
			}
		}

		public event Action<DynamicMonoBehaviour> Paused;

		public event Action<DynamicMonoBehaviour> Resumed;

		public event Action<DynamicMonoBehaviour> Destroyed;

		public static DynamicMonoBehaviour Create(GameObject go, string description = null)
		{
			DynamicMonoBehaviour dynamicMonoBehaviour = go.AddComponent<AIAP_DynamicMonoBehaviour>();
			dynamicMonoBehaviour.enabled = false;
			dynamicMonoBehaviour.Description = description;
			return dynamicMonoBehaviour;
		}

		public void Dispose()
		{
			if (!destroyed)
			{
				destroyed = true;
				UnityEngine.Object.Destroy(this);
			}
		}

		private void OnDestroy()
		{
			if (!destroyed)
			{
				destroyed = true;
				Action<DynamicMonoBehaviour> action = this.Destroyed;
				if (action != null)
				{
					action(this);
				}
			}
		}

		private void OnApplicationPause(bool paused)
		{
			Action<DynamicMonoBehaviour> action = ((!paused) ? this.Resumed : this.Paused);
			if (action != null)
			{
				action(this);
			}
		}
	}
}
