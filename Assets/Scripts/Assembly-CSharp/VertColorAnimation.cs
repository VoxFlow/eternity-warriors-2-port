using UnityEngine;

public class VertColorAnimation : MonoBehaviour
{
	public MeshFilter mesh;

	public Color start;

	public Color play;

	public Color end;

	public float fadeIn;

	public float fadeOut;

	protected Color[] colors;

	protected AnimationState animState;

	protected Animation refAnim;

	private void Start()
	{
		colors = mesh.mesh.colors;
		animState = null;
		refAnim = base.gameObject.GetComponent<Animation>();
		if (refAnim != null)
		{
			animState = refAnim["start"];
		}
		base.enabled = base.enabled && animState != null;
	}

	private void Update()
	{
		if (!refAnim.isPlaying)
		{
			return;
		}
		Color white = Color.white;
		float num = animState.time / animState.length;
		if (num <= fadeIn)
		{
			white = Color.Lerp(start, play, num);
			for (int i = 0; i < colors.Length; i++)
			{
				colors[i] = white;
			}
			mesh.mesh.colors = colors;
		}
		else if (num >= fadeOut)
		{
			white = Color.Lerp(play, end, num - fadeOut);
			for (int j = 0; j < colors.Length; j++)
			{
				colors[j] = white;
			}
			mesh.mesh.colors = colors;
		}
	}
}
