using System;

[Serializable]
public class DashDetailInfo
{
	public string _aniName;

	public bool _isLoop;

	public bool _isSpeedMove;

	public bool _isOffsetMove;

	public bool _seekTarget;

	public float _seekTime;

	public float _seekAngle;

	public float _moveSpeed;

	public float _damageScale;

	public float _stepLastTime;
}
