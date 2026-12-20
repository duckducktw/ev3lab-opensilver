using System;
using System.Diagnostics;
using System.Globalization;

namespace NationalInstruments.Core.Logging;

public sealed class Timer : IDisposable
{
	internal static readonly Timer DisabledInstance = new Timer(enabled: false);

	private readonly Action<Timer> _disposalAction;

	private readonly Stopwatch _stopwatch;

	public bool Enabled { get; private set; }

	public TimeSpan Time { get; private set; }

	private Timer(bool enabled)
	{
		Enabled = enabled;
	}

	public Timer()
		: this(null)
	{
	}

	public Timer(Action<Timer> disposalAction)
	{
		Enabled = true;
		_disposalAction = disposalAction;
		_stopwatch = new Stopwatch();
		_stopwatch.Start();
	}

	public void Dispose()
	{
		if (Enabled)
		{
			if (_stopwatch.IsRunning)
			{
				_stopwatch.Stop();
				Time = _stopwatch.Elapsed;
			}
			if (_disposalAction != null)
			{
				_disposalAction(this);
			}
		}
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Enabled = {0}, Time = {1:0.000} ms", new object[2] { Enabled, Time.TotalMilliseconds });
	}
}
