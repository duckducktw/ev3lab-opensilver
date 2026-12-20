using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;

namespace NationalInstruments.Core.Logging;

public sealed class LapTimer : IDisposable
{
	private sealed class SingleLapTimer : IDisposable
	{
		internal static readonly SingleLapTimer DisabledInstance = new SingleLapTimer
		{
			_enabled = false
		};

		private readonly LapTimer _timer;

		private bool _enabled;

		private SingleLapTimer()
		{
		}

		public SingleLapTimer(LapTimer timer)
		{
			timer.VerifyArgumentIsNotNull("timer");
			_enabled = true;
			_timer = timer;
			_timer._stopwatch.Restart();
		}

		public void Dispose()
		{
			if (_enabled)
			{
				_timer._stopwatch.Stop();
				_timer._lapTimes.Add(_timer._stopwatch.Elapsed);
			}
		}
	}

	private const int InitialCapacity = 128;

	public static readonly LapTimer DisabledInstance = new LapTimer(enabled: false);

	private readonly Action<LapTimer> _disposalAction;

	private readonly List<TimeSpan> _lapTimes = new List<TimeSpan>(128);

	private readonly Stopwatch _stopwatch;

	public bool Enabled { get; private set; }

	public ReadOnlyCollection<TimeSpan> LapTimes => _lapTimes.AsReadOnly();

	private LapTimer(bool enabled)
	{
		Enabled = enabled;
	}

	public LapTimer()
		: this(null)
	{
	}

	public LapTimer(Action<LapTimer> disposalAction)
	{
		Enabled = true;
		_disposalAction = disposalAction;
		_stopwatch = new Stopwatch();
	}

	public void Dispose()
	{
		if (Enabled && _disposalAction != null)
		{
			_disposalAction(this);
		}
	}

	public IDisposable TimeLap()
	{
		if (Enabled)
		{
			if (_stopwatch.IsRunning)
			{
				throw new InvalidOperationException("A lap is already running.");
			}
			return new SingleLapTimer(this);
		}
		return SingleLapTimer.DisabledInstance;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Enabled = {0}, LapTimes = {1}", new object[2]
		{
			Enabled,
			string.Join(", ", LapTimes.Select((TimeSpan time) => time.TotalMilliseconds.ToString("0.000", CultureInfo.InvariantCulture) + " ms"))
		});
	}
}
