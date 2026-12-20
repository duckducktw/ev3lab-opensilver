using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class IEnumerableExtensions
{
	public static IEnumerable<T> SingleItemAsEnumerable<T>(this T item)
	{
		yield return item;
	}
}
