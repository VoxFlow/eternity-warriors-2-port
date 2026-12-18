public interface TimerDelegate
{
	void onStartTimer(float time, int id, bool isRealTime);

	float onRemoveTimer(int id, bool isRealTime);
}
