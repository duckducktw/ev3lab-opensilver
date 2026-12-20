using System;
using System.Windows.Threading;

namespace NationalInstruments.Core.TestUtilities;

internal static class MemoryProfiler
{
	private static DispatcherTimer _timer;

	private static readonly TimeSpan _sampleInterval;

	private static readonly int _maximumSamples;

	internal static MemoryTrendSample[] Samples;

	private static int _numSamples;

	private static int _samplingInstances;

	static MemoryProfiler()
	{
		_sampleInterval = TimeSpan.FromMilliseconds(10.0);
		_maximumSamples = (int)(TimeSpan.FromMinutes(6.0).TotalSeconds / _sampleInterval.TotalSeconds);
	}

	internal static void Initialize()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		if (Samples == null)
		{
			Samples = new MemoryTrendSample[_maximumSamples];
		}
		_numSamples = 0;
		_samplingInstances = 0;
		_timer = new DispatcherTimer();
		_timer.Interval = _sampleInterval;
		_timer.Tick += (object s, EventArgs e) =>
		{
			SampleMemory();
		};
	}

	internal static void Cleanup()
	{
		if (_timer != null)
		{
			_timer.Stop();
			_timer = null;
		}
	}

	private static void SampleMemory()
	{
		lock (_timer)
		{
			if (_numSamples < _maximumSamples)
			{
				ref MemoryTrendSample reference = ref Samples[_numSamples];
				reference = new MemoryTrendSample
				{
					Time = DateTime.UtcNow,
					MemoryAllocated = GC.GetTotalMemory(forceFullCollection: true)
				};
				_numSamples++;
			}
		}
	}

	internal static int StartSampling(bool performGarbageCollection)
	{
		lock (_timer)
		{
			if (performGarbageCollection)
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
			int numSamples = _numSamples;
			SampleMemory();
			_samplingInstances++;
			if (_samplingInstances == 1)
			{
				_timer.Start();
			}
			return numSamples;
		}
	}

	internal static int StopSampling(bool performGarbageCollection)
	{
		lock (_timer)
		{
			_samplingInstances--;
			if (_samplingInstances == 0)
			{
				_timer.Stop();
			}
			if (performGarbageCollection)
			{
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
			SampleMemory();
			return _numSamples;
		}
	}
}
