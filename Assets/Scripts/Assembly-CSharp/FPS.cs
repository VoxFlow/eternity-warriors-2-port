using System.Collections;
using UnityEngine;

public class FPS : MonoBehaviour
{
	public float updateInterval = 0.5f;

	private float accum;

	private float frames;

	private float timeleft;

	private float fps;

	private float lastSample;

	private bool enable;

	private string fpsText = string.Empty;

	private SpriteText text;

	private IEnumerator Start()
	{
		text = GetComponent<SpriteText>();
		timeleft = updateInterval;
		enable = false;
		yield return new EW2U4WaitForSeconds(2f); // CD-041: Unity 4.2.1 WaitForSeconds frame
		enable = true;
	}

	private void Update()
	{
		if (enable)
		{
			frames += 1f;
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float num = realtimeSinceStartup - lastSample;
			lastSample = realtimeSinceStartup;
			timeleft -= num;
			accum += 1f / num;
			if (timeleft <= 0f)
			{
				fps = accum / frames;
				timeleft = updateInterval;
				accum = 0f;
				frames = 0f;
				fpsText = fps.ToString("f1");
				text.Text = fpsText;
			}
		}
	}
}
