using System;
using System.Globalization;
using System.Linq;
using NationalInstruments.Core.Logging;

namespace NationalInstruments.Core.TestUtilities;

public static class TestLogExtensions
{
	public static readonly int VisualStudioProfilerCheckpointMarkId = 1337;

	public static void LogCheckpoint(this ILog log, string name, params object[] nameArgs)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled)
		{
			string message = string.Format(CultureInfo.InvariantCulture, "Checkpoint: " + name, nameArgs);
			log.WriteLine(message);
		}
	}

	public static IDisposable MeasurePerformanceCountersAndSampleMemoryUsage(this ILog log, bool performGarbageCollection, string regionName, params object[] regionNameArgs)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled && (TestEnvironment.PerformanceCountersEnabled || TestEnvironment.MemoryProfilingEnabled))
		{
			IDisposable sampleMemory = log.SampleMemoryUsage(regionName, regionNameArgs);
			IDisposable trackPerformanceCounters = log.MeasurePerformanceCounters(performGarbageCollection, regionName, regionNameArgs);
			return new DisposeAction(() =>
			{
				trackPerformanceCounters.Dispose();
				sampleMemory.Dispose();
			});
		}
		return DisposeAction.DisabledInstance;
	}

	public static IDisposable MeasurePerformanceCounters(this ILog log, bool performGarbageCollection, string regionName, params object[] regionNameArgs)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled && TestEnvironment.PerformanceCountersEnabled)
		{
			string formattedRegionName = string.Format(CultureInfo.InvariantCulture, regionName, regionNameArgs);
			PerformanceCounterSnapshot start = PerformanceCounters.TakeSnapshot(performGarbageCollection, calculateMemoryBeforeSnapshot: false);
			return new DisposeAction(() =>
			{
				PerformanceCounterSnapshot performanceCounterSnapshot = PerformanceCounters.TakeSnapshot(performGarbageCollection, calculateMemoryBeforeSnapshot: true);
				string text = ((formattedRegionName == "Overall") ? string.Empty : ("[" + formattedRegionName + "]"));
				log.WriteMeasurement("StartJIT" + text, start.BytesJitted, "bytes");
				log.WriteMeasurement("FinalJIT" + text, performanceCounterSnapshot.BytesJitted, "bytes");
				log.WriteMeasurement("StartGC0" + text, start.Generation0Collections);
				log.WriteMeasurement("FinalGC0" + text, performanceCounterSnapshot.Generation0Collections);
				log.WriteMeasurement("StartGC1" + text, start.Generation1Collections);
				log.WriteMeasurement("FinalGC1" + text, performanceCounterSnapshot.Generation1Collections);
				log.WriteMeasurement("StartGC2" + text, start.Generation2Collections);
				log.WriteMeasurement("FinalGC2" + text, performanceCounterSnapshot.Generation2Collections);
				log.WriteMeasurement("StartInducedGC" + text, start.InducedCollections);
				log.WriteMeasurement("FinalInducedGC" + text, performanceCounterSnapshot.InducedCollections);
			});
		}
		return DisposeAction.DisabledInstance;
	}

	public static IDisposable SampleMemoryUsage(this ILog log, string regionName, params object[] regionNameArgs)
	{
		log.VerifyArgumentIsNotNull("log");
		if (log.WriteLineEnabled && TestEnvironment.MemoryProfilingEnabled)
		{
			string formattedRegionName = string.Format(CultureInfo.InvariantCulture, regionName, regionNameArgs);
			int startIndex = MemoryProfiler.StartSampling(performGarbageCollection: true);
			return new DisposeAction(() =>
			{
				int num = MemoryProfiler.StopSampling(performGarbageCollection: true);
				log.WriteLine("{0} | Samples: {1}, Delta: {2:+0;-0}, Trend: {3}", formattedRegionName, num - startIndex, MemoryProfiler.Samples[num - 1].MemoryAllocated - MemoryProfiler.Samples[startIndex].MemoryAllocated, string.Join(" ", from sample in MemoryProfiler.Samples.Skip(startIndex).Take(num - startIndex)
					select sample.MemoryAllocated));
			});
		}
		return DisposeAction.DisabledInstance;
	}
}
