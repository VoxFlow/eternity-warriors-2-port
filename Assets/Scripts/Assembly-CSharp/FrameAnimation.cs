using UnityEngine;

public class FrameAnimation : MonoBehaviour
{
	public int xFrames;

	public int yFrames;

	public Material material;

	public float Step;

	public int playTimes;

	private Vector4 originOffsetTiling;

	private float m_lastTime;

	private float _ew2Window;   // CD-033

	private float uvStepX;

	private float uvStepY;

	private int _horiSteps;

	private int _vertSteps;

	private int _playedTime;

	private void Start()
	{
		if (material != null && material.mainTexture != null)
		{
			originOffsetTiling.z = material.mainTextureOffset.x;
			originOffsetTiling.w = material.mainTextureOffset.y;
			originOffsetTiling.x = material.mainTextureScale.x;
			originOffsetTiling.y = material.mainTextureScale.y;
			m_lastTime = 0f;
			uvStepX = 1f / (float)xFrames;
			uvStepY = 1f / (float)yFrames;
			_horiSteps = 0;
			_vertSteps = 0;
			Vector2 mainTextureScale = default(Vector2);
			mainTextureScale.x = uvStepX;
			mainTextureScale.y = uvStepY;
			material.mainTextureScale = mainTextureScale;
			Vector2 mainTextureOffset = default(Vector2);
			mainTextureOffset.x = uvStepX * (float)_horiSteps;
			mainTextureOffset.y = 1f - uvStepY * (float)(_vertSteps + 1);
			material.mainTextureOffset = mainTextureOffset;
			_playedTime = 1;
		}
		base.enabled = material != null && material.mainTexture != null;
	}

	private void Update()
	{
		// CD-033: the timer resets to 0 at each step, so its period is a whole number of frames (Step 0.04: 2 frames at the shipped 30 fps);
		// at other rates it runs on the shipped 1/30 s grid. Shipped pacing: the original line.
		if (!Glu.EngineCompat.EW2FrameRate.ShippedFrameDue(ref _ew2Window)) return;
		// v3: the windows run on real time, so a shipped frame adds its GAME time (timeScale / 30), as the original's deltaTime did
		m_lastTime += Glu.EngineCompat.EW2FrameRate.Shipped ? Time.deltaTime : (float)(Time.timeScale / Glu.EngineCompat.EW2FramePacing.ShippedRate); // L-SYS-75: deltaTime is a rounded float; Reports/FLOAT_LOCALS
		if (m_lastTime >= Step)
		{
			_horiSteps++;
			_vertSteps = (_vertSteps + _horiSteps / xFrames) % yFrames;
			_horiSteps %= xFrames;
			Vector2 mainTextureOffset = default(Vector2);
			mainTextureOffset.x = uvStepX * (float)_horiSteps;
			mainTextureOffset.y = 1f - uvStepY * (float)(_vertSteps + 1);
			material.mainTextureOffset = mainTextureOffset;
			m_lastTime = 0f;
			_playedTime++;
			if (_playedTime == xFrames * yFrames * playTimes)
			{
				base.enabled = false;
			}
		}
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
