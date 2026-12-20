using System;

namespace NationalInstruments.Core.TestUtilities;

public struct PerformanceCounterSnapshot
{
	public DateTime Time;

	public long BytesJitted;

	public long Generation0Collections;

	public long Generation1Collections;

	public long Generation2Collections;

	public long InducedCollections;

	public long MemoryAllocated;
}
