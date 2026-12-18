public class TimerSpan
{
	public float _start;

	public float _end;

	public TimerSpan(float start)
	{
		_start = start;
	}

	public float getSpan()
	{
		TimerManager.Instance.getSpanTime(this);
		return _end - _start;
	}
}
