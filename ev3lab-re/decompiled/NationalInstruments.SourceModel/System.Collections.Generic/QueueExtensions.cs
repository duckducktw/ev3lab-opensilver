using System.Diagnostics.CodeAnalysis;

namespace System.Collections.Generic;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
public static class QueueExtensions
{
	public static void EnqueueRange<T>(this Queue<T> that, IEnumerable<T> range)
	{
		foreach (T item in range)
		{
			that.Enqueue(item);
		}
	}
}
