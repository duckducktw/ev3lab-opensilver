namespace NationalInstruments.Core.TestUtilities;

public static class TestEnvironment
{
	private static bool? _performanceCountersEnabledCache = null;

	private static bool? _frameRatePerformanceCountersEnabledCache = null;

	private static bool? _memoryProfilingEnabledCache = null;

	public static bool PerformanceCountersEnabled
	{
		get
		{
			if (!_performanceCountersEnabledCache.HasValue)
			{
				_performanceCountersEnabledCache = false;
			}
			return _performanceCountersEnabledCache.Value;
		}
		internal set
		{
			_performanceCountersEnabledCache = value;
		}
	}

	public static bool FrameRatePerformanceCountersEnabled
	{
		get
		{
			if (!_frameRatePerformanceCountersEnabledCache.HasValue)
			{
				_frameRatePerformanceCountersEnabledCache = false;
			}
			return _frameRatePerformanceCountersEnabledCache.Value;
		}
	}

	public static bool MemoryProfilingEnabled
	{
		get
		{
			if (!_memoryProfilingEnabledCache.HasValue)
			{
				_memoryProfilingEnabledCache = false;
			}
			return _memoryProfilingEnabledCache.Value;
		}
	}
}
