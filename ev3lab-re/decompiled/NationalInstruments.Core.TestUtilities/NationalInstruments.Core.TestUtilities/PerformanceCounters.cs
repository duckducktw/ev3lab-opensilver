using System;

namespace NationalInstruments.Core.TestUtilities;

internal static class PerformanceCounters
{
	internal static void Initialize()
	{
	}

	internal static void Cleanup()
	{
	}

	public static PerformanceCounterSnapshot TakeSnapshot(bool performGarbageCollection, bool calculateMemoryBeforeSnapshot)
	{
		if (TestEnvironment.PerformanceCountersEnabled)
		{
			long memoryAllocated = 0L;
			if (calculateMemoryBeforeSnapshot)
			{
				memoryAllocated = GC.GetTotalMemory(performGarbageCollection);
			}
			PerformanceCounterSnapshot result = new PerformanceCounterSnapshot
			{
				Time = DateTime.UtcNow
			};
			if (!calculateMemoryBeforeSnapshot)
			{
				memoryAllocated = GC.GetTotalMemory(performGarbageCollection);
			}
			result.MemoryAllocated = memoryAllocated;
			return result;
		}
		return default;
	}
}
