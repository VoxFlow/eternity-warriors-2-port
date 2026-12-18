using System;

public class NotifyBase
{
	protected int notifyChanged;

	public EventHandler<EventArgs> Changed;

	public void BeginUpdate()
	{
		notifyChanged++;
	}

	public void EndUpdate(bool notify)
	{
		notifyChanged--;
		if (notify)
		{
			OnChanged();
		}
	}

	public void EndUpdate()
	{
		EndUpdate(true);
	}

	protected void OnChanged()
	{
		if (notifyChanged == 0 && Changed != null)
		{
			Changed(this, EventArgs.Empty);
		}
	}
}
