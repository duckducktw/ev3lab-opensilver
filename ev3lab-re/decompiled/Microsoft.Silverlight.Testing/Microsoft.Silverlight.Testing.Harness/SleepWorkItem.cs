using System;

namespace Microsoft.Silverlight.Testing.Harness;

public class SleepWorkItem : WorkItem
{
	private TimeSpan _delay;

	private DateTime? _expires;

	public SleepWorkItem(TimeSpan delay)
	{
		_delay = delay;
		_expires = null;
	}

	public override bool Invoke()
	{
		if (!_expires.HasValue)
		{
			_expires = DateTime.Now + _delay;
		}
		DateTime now = DateTime.Now;
		DateTime? expires = _expires;
		if (now > expires)
		{
			WorkItemComplete();
		}
		return base.Invoke();
	}
}
