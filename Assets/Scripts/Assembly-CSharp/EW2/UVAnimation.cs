using UnityEngine;

namespace EW2
{
	public class UVAnimation : MonoBehaviour
	{
		public Vector2 OffsetPerSec;

		public Vector2 TileStepPerSec;

		public Material material;

		private Vector4 originOffsetTiling;

		private void Start()
		{
			if (material != null && material.mainTexture != null)
			{
				originOffsetTiling.z = material.mainTextureOffset.x;
				originOffsetTiling.w = material.mainTextureOffset.y;
				originOffsetTiling.x = material.mainTextureScale.x;
				originOffsetTiling.y = material.mainTextureScale.y;
			}
			base.enabled = material != null && material.mainTexture != null;
		}

		private void Update()
		{
			Vector2 mainTextureOffset = material.mainTextureOffset + OffsetPerSec * Time.deltaTime;
			material.mainTextureOffset = mainTextureOffset;
			mainTextureOffset = material.mainTextureScale + TileStepPerSec * Time.deltaTime;
			material.mainTextureScale = mainTextureOffset;
		}

		private void Reset()
		{
			if (material != null && material.mainTexture != null)
			{
				Vector2 vector = default(Vector2);
				vector.x = originOffsetTiling.z;
				vector.y = originOffsetTiling.w;
				material.mainTextureOffset = vector;
				vector.x = originOffsetTiling.x;
				vector.y = originOffsetTiling.y;
				material.mainTextureScale = vector;
			}
		}

		private void OnDestroy()
		{
			Reset();
		}
	}
}
