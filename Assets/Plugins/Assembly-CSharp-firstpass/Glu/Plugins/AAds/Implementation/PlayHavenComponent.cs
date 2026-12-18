using UnityEngine;

namespace Glu.Plugins.AAds.Implementation
{
	public class PlayHavenComponent : MonoBehaviour
	{
		private void OnPlayHavenCustomActionRequested(string message)
		{
			global::AAds.PlayHaven.OnCustomAction(message);
		}
	}
}
